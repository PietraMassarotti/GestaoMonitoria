using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class minhaConta : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        //Garante que existe alguém logado na Session de qualquer perfil: Aluno, Monitor ou Coordenador
        if (Session["PerfilUsuario"] == null)
        {
            Response.Redirect("~/paginas/login.aspx");
            return;
        }

        //Carrega os dados da conta apenas no primeiro acesso.
        if (!IsPostBack)
        {
            CarregarDadosConta();
        }
    }

    // Preenche os Labels da tela com os dados salvos na Session
    private void CarregarDadosConta()
    {
        string perfil = Session["PerfilUsuario"] as string;

        lblPerfil.Text = perfil;
        lblNome.Text = Session["NomeUsuario"].ToString();
        lblEmail.Text = Session["EmailUsuario"].ToString();

        //adapta o rótulo e o valor do identificador conforme o perfil (RA, RM ou ID Coordenação)
        if (perfil == "Aluno")
        {
            lblTipoId.Text = "RA";
            lblIdentificador.Text = Session["RA"].ToString();
        }
        else if (perfil == "Monitor")
        {
            lblTipoId.Text = "RM";
            lblIdentificador.Text = Session["RM"].ToString();
        }
        else if (perfil == "Coordenador")
        {
            lblTipoId.Text = "ID Coordenação";
            lblIdentificador.Text = Session["IdCoordenador"].ToString();
        }
    }

    //Alterar senha do usuário exigindo confirmação da senha atual.
    protected void btnAlterarSenha_Click(object sender, EventArgs e)
    {
        //Valida os campos
        if (!Page.IsValid)
        {
            return;
        }

        string perfil = Session["PerfilUsuario"].ToString();
        string senhaAtual = txtSenhaAtual.Text.Trim();
        string novaSenha = txtNovaSenha.Text.Trim();

        string tabela = "";
        string colunaId = "";
        string valorId = "";

        //Mapeia qual tabela e coluna de ID pertencem ao perfil atual (Aluno, Monitor ou Coordenador)
        if (perfil == "Aluno")
        {
            tabela = "tb_alunos";
            colunaId = "ra";
            valorId = Session["RA"].ToString();
        }
        else if (perfil == "Monitor")
        {
            tabela = "tb_monitores";
            colunaId = "rm";
            valorId = Session["RM"].ToString();
        }
        else if (perfil == "Coordenador")
        {
            tabela = "tb_coordenadores";
            colunaId = "id_coordenador";
            valorId = Session["IdCoordenador"].ToString();
        }

        //Conexão com o banco de dados
        string strConexao = ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString;
        SqlConnection conn = new SqlConnection(strConexao);
        conn.Open();

        // Confere se a senha atual está correta antes de permitir a alteração.
        SqlCommand cmdVerifica = new SqlCommand();
        cmdVerifica.Connection = conn;
        //Conta a quantidade de linhas dentro da tabela onde o ID (do usuário logado) e senha (senha atual informada pelo usuário) aparecem juntos
        //Se o COUNT contar mais de 0 linhas (retornar > 0) então encontrou uma linha onde o ID logado e a senha informada aparecem juntos no banco de dados
        //Ou seja, a senha informada pelo usuário condiz com a senha correta armazenada no banco de dados
        cmdVerifica.CommandText = "SELECT COUNT(*) FROM " + tabela + " WHERE " + colunaId + " = @id AND senha = @senhaAtual";
        cmdVerifica.Parameters.AddWithValue("@id", valorId);
        cmdVerifica.Parameters.AddWithValue("@senhaAtual", senhaAtual);

        //ExecuteScalar(): executa a consulta e devolve apenas o valor da primeira coluna da primeira linha do resultado, ignorando todo o resto
        //Como a consulta retorna apenas o valor do COUNT funciona
        int confere = (int)cmdVerifica.ExecuteScalar();

        //Se o COUNT retornar 0 (zero linhas encontradas com o conjunto ID e senha) então a senha informada não bate com a senha correta armazenada no banco de dados
        if (confere == 0)
        {
            //Fecha a conexão e envia mensagem de erro
            conn.Close();
            lblMensagem.Visible = true;
            lblMensagem.Text = "A senha atual está incorreta.";
            return;
        }

        //Atualiza a senha no banco para o registro correspondente ao usuário logado.
        SqlCommand cmdUpdate = new SqlCommand();
        cmdUpdate.Connection = conn;
        cmdUpdate.CommandText = "UPDATE " + tabela + " SET senha = @novaSenha WHERE " + colunaId + " = @id";
        cmdUpdate.Parameters.AddWithValue("@novaSenha", novaSenha);
        cmdUpdate.Parameters.AddWithValue("@id", valorId);
        cmdUpdate.ExecuteNonQuery();
        conn.Close();

        //Limpa os inputs e envia mensagem de senha alterada com sucesso
        txtSenhaAtual.Text = "";
        txtNovaSenha.Text = "";
        lblMensagem.Visible = true;
        lblMensagem.Text = "Senha alterada com sucesso.";
    }
}