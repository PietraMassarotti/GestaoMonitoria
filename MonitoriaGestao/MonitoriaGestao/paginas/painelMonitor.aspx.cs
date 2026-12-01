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
    protected void Page_Load(object sender, EventArgs e)
    {
        //Garante que apenas um Monitor autenticado acesse a página.
        if (Session["PerfilUsuario"] == null || Session["PerfilUsuario"].ToString() != "Monitor")
        {
            //Se não é um monitor leva para a página de login
            Response.Redirect("~/paginas/login.aspx");
            return;
        }

        //Carrega as monitorias apenas na primeira vez que a tela abre (!IsPostBack)
        if (!IsPostBack)
        {
            CarregarMonitorias();
        }
    }

    private void CarregarMonitorias()
    {
        //Conexão com  o banco de dados
        string strConexao = ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString;
        SqlConnection conn = new SqlConnection(strConexao);
        SqlCommand cmd = new SqlCommand();
        cmd.Connection = conn;
        //Busca as monitorias do monitor logado (pelo RM na Session) unindo disciplinas e alunos, ordena as monitorias da data mais recente a mais antiga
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

        //Vincula ao GridView
        gvMonitorias.DataSource = dt;
        gvMonitorias.DataBind();

        //Percorre as linhas para exibir apenas os botões de ação permitidos conforme o status atual ("Agendada" ou "Em andamento").
        //Para cada monitoria encontrada realiza essa ação
        for (int i = 0; i < gvMonitorias.Rows.Count; i++)
        {
            //Busca o status da monitoria
            string status = dt.Rows[i]["status"].ToString().Trim();

            //Procura os botões específicos para cada linha retornada
            Button btnAndamento = (Button)gvMonitorias.Rows[i].FindControl("btnAndamento");
            Button btnFinalizada = (Button)gvMonitorias.Rows[i].FindControl("btnFinalizada");
            Button btnCancelar = (Button)gvMonitorias.Rows[i].FindControl("btnCancelar");

            //Se status é igual a "Agendada", podemos dar andamento ou cancelar a monitoria
            if (status == "Agendada")
            {
                btnAndamento.Visible = true;
                btnCancelar.Visible = true;
            }
            else if (status == "Em andamento") //Se status é igual a "Em andamento", podemos finalizar ou cancelar a monitoria
            {
                btnFinalizada.Visible = true;
                btnCancelar.Visible = true;
            }
        }
    }

    //O evento Row_Command roda toda vez que qualquer botão de qualquer linha da grid view é clicado
    protected void gvMonitorias_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        //Dentro do CommandArgument está armazenado o id da monitoria, desse modo sabemos qual monitoria deve ter o status alterado
        int idAgendamento = Convert.ToInt32(e.CommandArgument);
        string novoStatus = "";

        //Identifica qual botão da linha foi clicado pelo CommandName
        //Define o novo status da monitoria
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

        //Conexão com  o banco de dados
        string strConexao = ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString;
        SqlConnection conn = new SqlConnection(strConexao);
        SqlCommand cmd = new SqlCommand();
        cmd.Connection = conn;
        // atualiza o registro no banco filtrando pelo id_agendamento e RM do monitor.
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

        //Exibe feedback e recarrega a grade
        lblMensagem.Visible = true;
        lblMensagem.Text = "Status atualizado para: " + novoStatus + ".";
        CarregarMonitorias();
    }
}