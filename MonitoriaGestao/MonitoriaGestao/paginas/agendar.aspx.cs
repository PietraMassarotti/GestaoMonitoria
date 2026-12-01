using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Web.UI.WebControls;

public partial class agendar : System.Web.UI.Page
{
    // Evento executado automaticamente sempre que a página é carregada/requisitada.
    protected void Page_Load(object sender, EventArgs e)
    {
        // Se não houver perfil na Session ou o perfil não for "Aluno", bloqueia o acesso.
        if (Session["PerfilUsuario"] == null || Session["PerfilUsuario"].ToString() != "Aluno")
        {
            // Redireciona o usuário para a tela de login.
            Response.Redirect("~/paginas/login.aspx");
            // Interrompe a execução do Page_Load após o redirecionamento.
            return;
        }

        // Executa apenas na primeira abertura da página (não em cliques/AutoPostBack).
        if (!IsPostBack)
        {
            // Carrega as disciplinas no primeiro DropDownList.
            CarregarDisciplinas();
            // Inicializa o DropDownList de monitores apenas com a opção padrão.
            ResetarMonitores();
            // Inicializa o DropDownList de disponibilidades apenas com a opção padrão.
            ResetarDisponibilidades();
        }
    }

    // Limpa os monitores atuais e insere a opção neutra "Selecione..." com valor "0".
    private void ResetarMonitores()
    {
        // Remove todos os itens existentes do DropDownList de monitores.
        ddlMonitor.Items.Clear();
        // Insere o item inicial na posição 0 (texto visível e valor "0").
        ddlMonitor.Items.Insert(0, new ListItem("Selecione...", "0"));
    }

    // Limpa as disponibilidades atuais e insere a opção neutra "Selecione..." com valor "0".
    private void ResetarDisponibilidades()
    {
        // Remove todos os itens existentes do DropDownList de disponibilidades.
        ddlDisponibilidade.Items.Clear();
        // Insere o item inicial na posição 0 (texto visível e valor "0").
        ddlDisponibilidade.Items.Insert(0, new ListItem("Selecione...", "0"));
    }

    // Busca as disciplinas no banco e popula ddlDisciplina.
    private void CarregarDisciplinas()
    {
        // Obtém a string de conexão chamada "ConnectionString" do Web.config.
        string strConexao = ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString;
        // Cria o objeto de conexão com o SQL Server.
        SqlConnection conn = new SqlConnection(strConexao);
        // Cria o comando SQL ordenando as disciplinas pelo nome.
        SqlCommand cmd = new SqlCommand("SELECT id_disciplina, nome_disciplina FROM tb_disciplinas ORDER BY nome_disciplina", conn);

        // Abre a conexão com o banco de dados.
        conn.Open();
        // Executa a consulta e obtém um leitor somente leitura para frente.
        SqlDataReader dr = cmd.ExecuteReader();
        // Define o DataReader como fonte de dados do DropDownList.
        ddlDisciplina.DataSource = dr;
        // Define qual coluna será exibida como texto para o usuário.
        ddlDisciplina.DataTextField = "nome_disciplina";
        // Define qual coluna será guardada como Value interno de cada item.
        ddlDisciplina.DataValueField = "id_disciplina";
        // Efetiva o preenchimento dos itens no controle.
        ddlDisciplina.DataBind();
        // Fecha o DataReader para liberar o recurso da consulta.
        dr.Close();
        // Fecha a conexão com o banco.
        conn.Close();

        // Adiciona "Selecione..." ("0") no topo da lista após o DataBind.
        ddlDisciplina.Items.Insert(0, new ListItem("Selecione...", "0"));
    }

    // Disparado quando o aluno muda a disciplina selecionada (AutoPostBack="true").
    protected void ddlDisciplina_SelectedIndexChanged(object sender, EventArgs e)
    {
        // Limpa a lista de monitores porque a disciplina mudou.
        ResetarMonitores();
        // Limpa a lista de horários porque o monitor ainda não foi escolhido.
        ResetarDisponibilidades();

        // Se o aluno voltou para "Selecione...", não precisa consultar monitores.
        if (ddlDisciplina.SelectedValue == "0")
        {
            // Encerra o evento mais cedo.
            return;
        }

        // Busca a connection string no Web.config.
        string strConexao = ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString;
        // Instancia a conexão com o SQL Server.
        SqlConnection conn = new SqlConnection(strConexao);
        // Prepara a query filtrando monitores pela disciplina escolhida.
        SqlCommand cmd = new SqlCommand("SELECT rm, nome FROM tb_monitores WHERE id_disciplina = @id_disciplina ORDER BY nome", conn);
        // Passa o valor selecionado no DropDownList de forma parametrizada.
        cmd.Parameters.AddWithValue("@id_disciplina", ddlDisciplina.SelectedValue);

        // Abre a conexão com o banco.
        conn.Open();
        // Executa o SELECT e lê os monitores encontrados.
        SqlDataReader dr = cmd.ExecuteReader();
        // Associa os resultados ao DropDownList de monitores.
        ddlMonitor.DataSource = dr;
        // Nome do monitor aparece na tela.
        ddlMonitor.DataTextField = "nome";
        // RM do monitor fica salvo como Value.
        ddlMonitor.DataValueField = "rm";
        // Gera os itens no DropDownList.
        ddlMonitor.DataBind();
        // Fecha o leitor de dados.
        dr.Close();
        // Fecha a conexão com o banco.
        conn.Close();

        // Insere a opção inicial "Selecione..." no índice 0.
        ddlMonitor.Items.Insert(0, new ListItem("Selecione...", "0"));
    }

    // Disparado quando o aluno escolhe ou troca o monitor (AutoPostBack="true").
    protected void ddlMonitor_SelectedIndexChanged(object sender, EventArgs e)
    {
        // Atualiza os horários disponíveis para o monitor escolhido.
        CarregarHorariosDaSemana();
    }

    // Traduz o nome do dia da semana em número de 0 (Segunda) a 6 (Domingo).
    private int ObterIndiceDiaSemana(string diaSemana)
    {
        // Remove espaços extras e coloca em minúsculo para comparar com segurança.
        switch (diaSemana.Trim().ToLower())
        {
            // Segunda-feira fica a 0 dias da segunda de referência.
            case "segunda":
            case "segunda-feira": return 0;
            // Terça-feira fica a 1 dia da segunda de referência.
            case "terça":
            case "terca":
            case "terça-feira":
            case "terca-feira": return 1;
            // Quarta-feira fica a 2 dias da segunda de referência.
            case "quarta":
            case "quarta-feira": return 2;
            // Quinta-feira fica a 3 dias da segunda de referência.
            case "quinta":
            case "quinta-feira": return 3;
            // Sexta-feira fica a 4 dias da segunda de referência.
            case "sexta":
            case "sexta-feira": return 4;
            // Sábado fica a 5 dias da segunda de referência.
            case "sábado":
            case "sabado": return 5;
            // Domingo fica a 6 dias da segunda de referência.
            case "domingo": return 6;
            // Caso venha um valor não previsto, retorna 0 como padrão.
            default: return 0;
        }
    }

    // Descobre a data correspondente ao dia da semana na semana de referência.
    private DateTime ObterDataNaSemanaAtual(string diaSemana)
    {
        // Pega a data de hoje sem horário (00:00:00).
        DateTime hoje = DateTime.Today;
        // Calcula quantos dias se passaram desde a segunda; se hoje for domingo, usa -1
        // para avançar a segunda-feira de referência para o dia seguinte.
        int diasDesdeSegunda = (hoje.DayOfWeek == DayOfWeek.Sunday)
            ? -1
            : ((int)hoje.DayOfWeek - (int)DayOfWeek.Monday);

        // Encontra a data da segunda-feira de referência.
        DateTime segundaDaSemana = hoje.AddDays(-diasDesdeSegunda);
        // Obtém o deslocamento (0 a 6) do dia desejado.
        int offsetDia = ObterIndiceDiaSemana(diaSemana);

        // Soma o deslocamento à segunda-feira para obter a data exata.
        return segundaDaSemana.AddDays(offsetDia);
    }

    // Monta as opções livres de dia, data e horário do monitor selecionado.
    private void CarregarHorariosDaSemana()
    {
        // Limpa e reseta o DropDownList de disponibilidades antes de preencher.
        ResetarDisponibilidades();

        // Se nenhum monitor foi selecionado, interrompe aqui.
        if (ddlMonitor.SelectedValue == "0")
        {
            // Sai do método sem abrir conexão.
            return;
        }

        // Lê a connection string do Web.config.
        string strConexao = ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString;
        // Cria e abre a conexão com o banco.
        SqlConnection conn = new SqlConnection(strConexao);
        conn.Open();

        // Consulta os dias da semana e horários cadastrados para o monitor.
        SqlCommand cmdDisp = new SqlCommand("SELECT dia_semana, horario FROM tb_disponibilidades WHERE rm = @rm ORDER BY id_disponibilidade", conn);
        // Informa o RM do monitor selecionado.
        cmdDisp.Parameters.AddWithValue("@rm", ddlMonitor.SelectedValue);

        // Lista temporária para guardar cada par [dia_semana, horario] lido do banco.
        List<string[]> listaDisp = new List<string[]>();
        // Executa a consulta de disponibilidades.
        SqlDataReader dr = cmdDisp.ExecuteReader();
        // Percorre cada linha retornada pelo banco.
        while (dr.Read())
        {
            // Adiciona dia e horário na lista em memória para fechar o DataReader logo em seguida.
            listaDisp.Add(new string[] { dr["dia_semana"].ToString(), dr["horario"].ToString() });
        }
        // Fecha o DataReader antes de executar outros comandos na mesma conexão.
        dr.Close();

        // Percorre cada disponibilidade fixa encontrada para o monitor.
        foreach (string[] item in listaDisp)
        {
            // Extrai o nome do dia da semana.
            string diaSemana = item[0];
            // Extrai a faixa/horário.
            string horario = item[1];
            // Calcula a data correspondente para esse dia da semana.
            DateTime dataCalculada = ObterDataNaSemanaAtual(diaSemana);

            // Prepara consulta para checar se já existe agendamento nesse horário e data.
            SqlCommand cmdOcupado = new SqlCommand();
            // Associa o comando à conexão aberta.
            cmdOcupado.Connection = conn;
            // Conta quantos agendamentos existem para o monitor, data e horário.
            cmdOcupado.CommandText = @"
                SELECT COUNT(*)
                FROM tb_agendamentos
                WHERE rm = @rm AND data_agendamento = @data AND horario = @horario";
            // Parâmetro do monitor.
            cmdOcupado.Parameters.AddWithValue("@rm", ddlMonitor.SelectedValue);
            // Parâmetro apenas com a parte de data (.Date).
            cmdOcupado.Parameters.AddWithValue("@data", dataCalculada.Date);
            // Parâmetro do horário.
            cmdOcupado.Parameters.AddWithValue("@horario", horario);

            // Executa o COUNT(*) e converte o resultado para int.
            int jaAgendado = (int)cmdOcupado.ExecuteScalar();
            // Só adiciona o horário na lista se ninguém ainda tiver agendado.
            if (jaAgendado == 0)
            {
                // Texto amigável mostrado para o aluno escolher na tela.
                string texto = diaSemana + " - " + dataCalculada.ToString("dd/MM/yyyy") + " - " + horario;
                // Valor interno com os 3 dados separados por '|' para facilitar o Split depois.
                string valor = diaSemana + "|" + dataCalculada.ToString("yyyy-MM-dd") + "|" + horario;
                // Adiciona o item ao DropDownList de disponibilidades.
                ddlDisponibilidade.Items.Add(new ListItem(texto, valor));
            }
        }

        // Fecha a conexão após verificar todas as disponibilidades.
        conn.Close();

        // Garante que "Selecione..." ("0") esteja no início da lista.
        ddlDisponibilidade.Items.Insert(0, new ListItem("Selecione...", "0"));

        // Se Items.Count for 1, só existe o "Selecione...", ou seja, não há horários livres.
        if (ddlDisponibilidade.Items.Count == 1)
        {
            // Exibe a mensagem de aviso na tela.
            lblMensagem.Visible = true;
            lblMensagem.Text = "Todos os horários deste monitor na semana já estão ocupados.";
        }
        else
        {
            // Esconde a mensagem caso existam horários disponíveis.
            lblMensagem.Visible = false;
        }
    }

    // Valida, confere conflito, grava o agendamento e redireciona para confirmação.
    protected void btnAgendar_Click(object sender, EventArgs e)
    {
        // Esconde mensagens anteriores antes de validar novamente.
        lblMensagem.Visible = false;

        // Valida se uma disciplina foi escolhida.
        if (ddlDisciplina.SelectedValue == "0")
        {
            lblMensagem.Visible = true;
            lblMensagem.Text = "Selecione uma disciplina.";
            return;
        }

        // Valida se um monitor foi escolhido.
        if (ddlMonitor.SelectedValue == "0")
        {
            lblMensagem.Visible = true;
            lblMensagem.Text = "Selecione um monitor.";
            return;
        }

        // Valida se um horário foi escolhido.
        if (ddlDisponibilidade.SelectedValue == "0")
        {
            lblMensagem.Visible = true;
            lblMensagem.Text = "Escolha um horário disponível.";
            return;
        }

        // Separa o Value ("dia|yyyy-MM-dd|horario") em partes.
        string[] partes = ddlDisponibilidade.SelectedValue.Split('|');
        // Primeira parte: dia da semana.
        string diaSemana = partes[0];
        // Segunda parte: converte a string de data para DateTime.
        DateTime dataSelecionada = DateTime.Parse(partes[1]);
        // Terceira parte: horário.
        string horario = partes[2];

        // Abre conexão com o banco para checar disponibilidade e inserir.
        string strConexao = ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString;
        SqlConnection conn = new SqlConnection(strConexao);
        conn.Open();

        // Faz uma segunda verificação caso outro aluno tenha reservado o mesmo horário
        // enquanto a página estava aberta.
        SqlCommand cmdVerifica = new SqlCommand();
        cmdVerifica.Connection = conn;
        cmdVerifica.CommandText = @"
            SELECT COUNT(*)
            FROM tb_agendamentos
            WHERE rm = @rm AND data_agendamento = @data_agendamento AND horario = @horario";
        cmdVerifica.Parameters.AddWithValue("@rm", ddlMonitor.SelectedValue);
        cmdVerifica.Parameters.AddWithValue("@data_agendamento", dataSelecionada.Date);
        cmdVerifica.Parameters.AddWithValue("@horario", horario);

        // Lê quantos agendamentos já existem para aquele slot.
        int ocupados = (int)cmdVerifica.ExecuteScalar();
        // Se já houver ocupação, avisa o aluno e recarrega os horários livres.
        if (ocupados > 0)
        {
            conn.Close();
            lblMensagem.Visible = true;
            lblMensagem.Text = "Esse horário acabou de ser reservado. Escolha outro.";
            CarregarHorariosDaSemana();
            return;
        }

        // Monta o comando de inserção do novo agendamento com status inicial 'Agendada'.
        SqlCommand cmdInsert = new SqlCommand();
        cmdInsert.Connection = conn;
        cmdInsert.CommandText = @"
            INSERT INTO tb_agendamentos (ra, rm, id_disciplina, dia_semana, data_agendamento, horario, status)
            VALUES (@ra, @rm, @id_disciplina, @dia_semana, @data_agendamento, @horario, 'Agendada')";
        // Pega o RA do aluno logado armazenado na Session.
        cmdInsert.Parameters.AddWithValue("@ra", Session["RA"].ToString());
        // Pega o RM do monitor selecionado.
        cmdInsert.Parameters.AddWithValue("@rm", ddlMonitor.SelectedValue);
        // Pega o ID da disciplina selecionada.
        cmdInsert.Parameters.AddWithValue("@id_disciplina", ddlDisciplina.SelectedValue);
        // Grava o dia da semana.
        cmdInsert.Parameters.AddWithValue("@dia_semana", diaSemana);
        // Grava a data do agendamento.
        cmdInsert.Parameters.AddWithValue("@data_agendamento", dataSelecionada.Date);
        // Grava o horário.
        cmdInsert.Parameters.AddWithValue("@horario", horario);
        // Executa o INSERT no banco de dados.
        cmdInsert.ExecuteNonQuery();
        // Fecha a conexão após gravar.
        conn.Close();

        // Recupera o nome do aluno da Session para exibir na tela de confirmação.
        string nomeAluno = Session["NomeUsuario"].ToString();
        // Monta o texto formatado com data, dia e horário.
        string dataFormatada = dataSelecionada.ToString("dd/MM/yyyy") + " (" + diaSemana + " - " + horario + ")";

        // Salva nome e data formatada na Session para a próxima página ler.
        Session["NomeAlunoAgendamento"] = nomeAluno;
        Session["DataAgendamentoSelecionada"] = dataFormatada;

        // Redireciona para a página de confirmação do agendamento.
        Response.Redirect("~/paginas/confirmacao.aspx");
    }
}
