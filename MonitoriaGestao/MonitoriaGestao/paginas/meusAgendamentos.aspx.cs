using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI.WebControls;

public partial class meusAgendamentos : System.Web.UI.Page
{
    // Garante que apenas um aluno logado acesse a tela e carrega a tabela
    // apenas na primeira vez que a página abre.
    protected void Page_Load(object sender, EventArgs e)
    {
        // Bloqueia o acesso se não houver perfil na Session ou se não for "Aluno".
        if (Session["PerfilUsuario"] == null || Session["PerfilUsuario"].ToString() != "Aluno")
        {
            // Redireciona para a tela de login.
            Response.Redirect("~/paginas/login.aspx");
            // Encerra o Page_Load após redirecionar.
            return;
        }

        // Executa apenas na carga inicial da página (não em postbacks de botões ou combos).
        if (!IsPostBack)
        {
            // Carrega a grade com os agendamentos do aluno logado.
            CarregarMeusAgendamentos();
        }
    }

    // Busca os agendamentos do aluno logado unindo com disciplinas e monitores
    // para exibir nomes legíveis no GridView.
    private void CarregarMeusAgendamentos()
    {
        // Lê a string de conexão do Web.config.
        string strConexao = ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString;
        // Cria a conexão com o SQL Server.
        SqlConnection conn = new SqlConnection(strConexao);
        // Instancia o comando SQL.
        SqlCommand cmd = new SqlCommand();
        // Vincula o comando à conexão.
        cmd.Connection = conn;
        // Consulta os agendamentos do aluno juntando disciplina e monitor, ordenando pelos mais recentes.
        cmd.CommandText = "SELECT a.id_agendamento, a.data_agendamento, a.dia_semana, a.horario, a.status, d.nome_disciplina, m.nome AS nome_monitor FROM tb_agendamentos a INNER JOIN tb_disciplinas d ON a.id_disciplina = d.id_disciplina INNER JOIN tb_monitores m ON a.rm = m.rm WHERE a.ra = @ra ORDER BY a.data_agendamento DESC, a.id_agendamento DESC;";
        // Passa o RA do aluno salvo na Session como parâmetro seguro.
        cmd.Parameters.AddWithValue("@ra", Session["RA"].ToString());

        // Abre a conexão com o banco.
        conn.Open();
        // Cria o adaptador para executar o SELECT e preencher uma tabela em memória.
        SqlDataAdapter da = new SqlDataAdapter(cmd);
        // Cria o DataTable que receberá os registros.
        DataTable dt = new DataTable();
        // Executa a consulta e preenche o DataTable.
        da.Fill(dt);
        // Fecha a conexão com o banco.
        conn.Close();

        // Define o DataTable como fonte de dados do GridView.
        gvMeusAgendamentos.DataSource = dt;
        // Renderiza as linhas na grade da página.
        gvMeusAgendamentos.DataBind();
    }

    // Identifica qual botão da linha do GridView foi clicado ("Editar" ou "Cancelar")
    // e pega o id_agendamento guardado no CommandArgument.
    protected void gvMeusAgendamentos_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        // Converte o CommandArgument da linha clicada para o ID numérico do agendamento.
        int idAgendamento = Convert.ToInt32(e.CommandArgument);

        // Verifica se o comando disparado é o de cancelar/excluir.
        if (e.CommandName == "ExcluirAgendamento")
        {
            // Chama o método que remove o agendamento do banco.
            ExcluirAgendamento(idAgendamento);
        }
        // Verifica se o comando disparado é o de editar.
        else if (e.CommandName == "EditarAgendamento")
        {
            // Abre o painel de edição carregando os dados do agendamento.
            AbrirEdicao(idAgendamento);
        }
    }

    // Remove o agendamento do banco (filtrando também pelo RA do aluno logado),
    // fecha o painel de edição se estiver aberto e atualiza a lista.
    private void ExcluirAgendamento(int idAgendamento)
    {
        // Obtém a connection string do Web.config.
        string strConexao = ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString;
        // Cria a conexão com o SQL Server.
        SqlConnection conn = new SqlConnection(strConexao);
        // Prepara o DELETE garantindo que o registro pertence ao aluno logado (@ra).
        SqlCommand cmd = new SqlCommand("DELETE FROM tb_agendamentos WHERE id_agendamento = @id AND ra = @ra", conn);
        // Define o parâmetro do ID do agendamento.
        cmd.Parameters.AddWithValue("@id", idAgendamento);
        // Define o parâmetro do RA do aluno logado.
        cmd.Parameters.AddWithValue("@ra", Session["RA"].ToString());

        // Abre a conexão.
        conn.Open();
        // Executa o DELETE no banco.
        cmd.ExecuteNonQuery();
        // Fecha a conexão.
        conn.Close();

        // Esconde o painel de edição caso estivesse aberto.
        pnlEdicao.Visible = false;
        // Torna visível a mensagem de feedback.
        lblMensagem.Visible = true;
        // Informa que o cancelamento foi concluído.
        lblMensagem.Text = "Agendamento cancelado com sucesso.";
        // Recarrega o GridView para refletir a remoção.
        CarregarMeusAgendamentos();
    }

    // Carrega todas as disciplinas no combo de edição.
    private void CarregarDisciplinasEdicao()
    {
        // Lê a connection string do Web.config.
        string strConexao = ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString;
        // Cria a conexão com o SQL Server.
        SqlConnection conn = new SqlConnection(strConexao);
        // Busca todas as disciplinas ordenadas por nome.
        SqlCommand cmd = new SqlCommand("SELECT id_disciplina, nome_disciplina FROM tb_disciplinas ORDER BY nome_disciplina", conn);

        // Abre a conexão.
        conn.Open();
        // Executa a leitura das disciplinas.
        SqlDataReader dr = cmd.ExecuteReader();
        // Associa o DataReader ao DropDownList de disciplina da edição.
        ddlEdicaoDisciplina.DataSource = dr;
        // Nome da disciplina aparece para o usuário.
        ddlEdicaoDisciplina.DataTextField = "nome_disciplina";
        // ID da disciplina fica salvo como Value.
        ddlEdicaoDisciplina.DataValueField = "id_disciplina";
        // Preenche os itens no controle.
        ddlEdicaoDisciplina.DataBind();
        // Fecha o DataReader.
        dr.Close();
        // Fecha a conexão.
        conn.Close();

        // Insere a opção inicial "Selecione..." com valor "0" no topo.
        ddlEdicaoDisciplina.Items.Insert(0, new ListItem("Selecione...", "0"));
    }

    // Carrega os monitores da disciplina escolhida no painel de edição.
    private void CarregarMonitoresEdicao()
    {
        // Limpa os itens atuais do combo de monitores da edição.
        ddlEdicaoMonitor.Items.Clear();
        // Recoloca a opção padrão "Selecione..." com valor "0".
        ddlEdicaoMonitor.Items.Insert(0, new ListItem("Selecione...", "0"));

        // Se nenhuma disciplina válida foi escolhida, não consulta monitores.
        if (ddlEdicaoDisciplina.SelectedValue == "0")
        {
            // Encerra o método.
            return;
        }

        // Lê a connection string do Web.config.
        string strConexao = ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString;
        // Cria a conexão com o banco.
        SqlConnection conn = new SqlConnection(strConexao);
        // Filtra monitores vinculados à disciplina selecionada na edição.
        SqlCommand cmd = new SqlCommand("SELECT rm, nome FROM tb_monitores WHERE id_disciplina = @id_disciplina ORDER BY nome", conn);
        // Passa o ID da disciplina selecionada como parâmetro.
        cmd.Parameters.AddWithValue("@id_disciplina", ddlEdicaoDisciplina.SelectedValue);

        // Abre a conexão.
        conn.Open();
        // Executa o SELECT e lê os monitores.
        SqlDataReader dr = cmd.ExecuteReader();
        // Associa os resultados ao DropDownList de monitores da edição.
        ddlEdicaoMonitor.DataSource = dr;
        // Nome do monitor aparece na lista.
        ddlEdicaoMonitor.DataTextField = "nome";
        // RM do monitor fica guardado como Value.
        ddlEdicaoMonitor.DataValueField = "rm";
        // Preenche os itens no controle.
        ddlEdicaoMonitor.DataBind();
        // Fecha o DataReader.
        dr.Close();
        // Fecha a conexão.
        conn.Close();

        // Insere "Selecione..." ("0") na primeira posição.
        ddlEdicaoMonitor.Items.Insert(0, new ListItem("Selecione...", "0"));
    }

    // Ao mudar a disciplina na edição, atualiza os monitores e limpa os horários.
    protected void ddlEdicaoDisciplina_SelectedIndexChanged(object sender, EventArgs e)
    {
        // Atualiza a lista de monitores conforme a nova disciplina escolhida.
        CarregarMonitoresEdicao();
        // Reseta/atualiza os horários disponíveis para o novo estado do combo de monitor.
        CarregarHorariosDisponiveisEdicao();
    }

    // Ao mudar o monitor na edição, carrega os horários livres dele na semana.
    protected void ddlEdicaoMonitor_SelectedIndexChanged(object sender, EventArgs e)
    {
        // Busca e exibe os horários disponíveis do monitor selecionado.
        CarregarHorariosDisponiveisEdicao();
    }

    // Busca os dados atuais do agendamento escolhido, preenche os combos
    // e abre o painel de edição na tela.
    private void AbrirEdicao(int idAgendamento)
    {
        // Guarda temporariamente a disciplina atual do agendamento ("0" se não encontrar).
        string idDisciplinaAtual = "0";
        // Guarda temporariamente o RM do monitor atual do agendamento ("0" se não encontrar).
        string rmAtual = "0";

        // Lê a connection string do Web.config.
        string strConexao = ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString;
        // Cria a conexão com o banco.
        SqlConnection conn = new SqlConnection(strConexao);
        // Prepara a consulta para buscar o agendamento do aluno logado.
        SqlCommand cmd = new SqlCommand();
        cmd.Connection = conn;
        cmd.CommandText = "SELECT id_agendamento, id_disciplina, rm FROM tb_agendamentos WHERE id_agendamento = @id AND ra = @ra;";
        // Parâmetro do ID do agendamento selecionado.
        cmd.Parameters.AddWithValue("@id", idAgendamento);
        // Parâmetro do RA do aluno logado para garantir que edita apenas o próprio agendamento.
        cmd.Parameters.AddWithValue("@ra", Session["RA"].ToString());

        // Abre a conexão.
        conn
