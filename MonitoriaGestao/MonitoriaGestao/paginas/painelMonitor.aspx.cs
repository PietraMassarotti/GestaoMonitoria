using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Reflection.Emit;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class painelMonitor : System.Web.UI.Page
{
    // Garante que apenas um Monitor autenticado acesse a página e carrega
    // as monitorias apenas na primeira vez que a tela abre (!IsPostBack).
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["PerfilUsuario"] == null || Session["PerfilUsuario"].ToString() != "Monitor")
        {
            Response.Redirect("~/paginas/login.aspx");
            return;
        }

        if (!IsPostBack)
        {
            CarregarMonitorias();
        }
    }

    // Busca as monitorias do monitor logado (pelo RM na Session) unindo disciplinas
    // e alunos, vincula ao GridView e percorre as linhas para exibir apenas os botões
    // de ação permitidos conforme o status atual ("Agendada" ou "Em andamento").
    private void CarregarMonitorias()
    {
        string strConexao = ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString;
        SqlConnection conn = new SqlConnection(strConexao);
        SqlCommand cmd = new SqlCommand();
        cmd.Connection = conn;
        cmd.CommandText = @"
            SELECT
                a.id_agendamento,
                a.data_agendamento,
                a.dia_semana,
                a.horario,
                a.status,
                d.nome_disciplina,
                al.nome AS nome_aluno
            FROM tb_agendamentos a
            INNER JOIN tb_disciplinas d ON a.id_disciplina = d.id_disciplina
            INNER JOIN tb_alunos al ON a.ra = al.ra
            WHERE a.rm = @rm
            ORDER BY a.data_agendamento DESC, a.id_agendamento DESC";
        cmd.Parameters.AddWithValue("@rm", Session["RM"].ToString());

        conn.Open();
        SqlDataAdapter da = new SqlDataAdapter(cmd);
        DataTable dt = new DataTable();
        da.Fill(dt);

        conn.Close();

        gvMonitorias.DataSource = dt;
        gvMonitorias.DataBind();

        for (int i = 0; i < gvMonitorias.Rows.Count; i++)
        {
            string status = dt.Rows[i]["status"].ToString().Trim();

            Button btnAndamento = (Button)gvMonitorias.Rows[i].FindControl("btnAndamento");
            Button btnFinalizada = (Button)gvMonitorias.Rows[i].FindControl("btnFinalizada");
            Button btnCancelar = (Button)gvMonitorias.Rows[i].FindControl("btnCancelar");

            if (status == "Agendada")
            {
                btnAndamento.Visible = true;
                btnCancelar.Visible = true;
            }
            else if (status == "Em andamento")
            {
                btnFinalizada.Visible = true;
                btnCancelar.Visible = true;
            }
        }
    }

    // Identifica qual botão da linha foi clicado pelo CommandName, define o novo
    // status ("Em andamento", "Finalizada" ou "Cancelada"), atualiza o registro no
    // banco filtrando pelo id_agendamento e RM do monitor, exibe feedback e recarrega a grade.
    protected void gvMonitorias_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        int idAgendamento = Convert.ToInt32(e.CommandArgument);
        string novoStatus = "";

        if (e.CommandName == "MarcarAndamento")
        {
            novoStatus = "Em andamento";
        }
        else if (e.CommandName == "MarcarFinalizada")
        {
            novoStatus = "Finalizada";
        }
        else if (e.CommandName == "MarcarCancelar")
        {
            novoStatus = "Cancelada";
        }
        else
        {
            return;
        }

        string strConexao = ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString;
        SqlConnection conn = new SqlConnection(strConexao);
        SqlCommand cmd = new SqlCommand();
        cmd.Connection = conn;
        cmd.CommandText = @"
            UPDATE tb_agendamentos
            SET status = @status
            WHERE id_agendamento = @id AND rm = @rm";
        cmd.Parameters.AddWithValue("@status", novoStatus);
        cmd.Parameters.AddWithValue("@id", idAgendamento);
        cmd.Parameters.AddWithValue("@rm", Session["RM"].ToString());

        conn.Open();
        cmd.ExecuteNonQuery();
        conn.Close();

        lblMensagem.Visible = true;
        lblMensagem.Text = "Status atualizado para: " + novoStatus + ".";
        CarregarMonitorias();
    }
}