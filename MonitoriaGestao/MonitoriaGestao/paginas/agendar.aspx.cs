using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Web.UI.WebControls;

public partial class agendar : System.Web.UI.Page
{
    // Verifica se o usuário autenticado é um aluno e carrega os controles iniciais apenas na primeira carga da página.
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["PerfilUsuario"] == null || Session["PerfilUsuario"].ToString() != "Aluno")
        {
            Response.Redirect("~/paginas/login.aspx");
            return;
        }

        if (!IsPostBack)
        {
            CarregarDisciplinas();
            ResetarMonitores();
            ResetarDisponibilidades();
        }
    }

    // Limpa o DropDownList de monitores e reinicia com a opção padrão.
    private void ResetarMonitores()
    {
        ddlMonitor.Items.Clear();
        ddlMonitor.Items.Insert(0, new ListItem("Selecione...", "0"));
    }

    // Limpa o DropDownList de disponibilidades e reinicia com a opção padrão.
    private void ResetarDisponibilidades()
    {
        ddlDisponibilidade.Items.Clear();
        ddlDisponibilidade.Items.Insert(0, new ListItem("Selecione...", "0"));
    }

    // Consulta todas as disciplinas cadastradas no banco e popula o primeiro DropDownList.
    private void CarregarDisciplinas()
    {
        string strConexao = ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString;
        SqlConnection conn = new SqlConnection(strConexao);
        SqlCommand cmd = new SqlCommand("SELECT id_disciplina, nome_disciplina FROM tb_disciplinas ORDER BY nome_disciplina", conn);

        conn.Open();
        SqlDataReader dr = cmd.ExecuteReader();
        ddlDisciplina.DataSource = dr;
        ddlDisciplina.DataTextField = "nome_disciplina";
        ddlDisciplina.DataValueField = "id_disciplina";
        ddlDisciplina.DataBind();
        dr.Close();
        conn.Close();

        ddlDisciplina.Items.Insert(0, new ListItem("Selecione...", "0"));
    }

    // Ao selecionar uma disciplina, limpa as seleções anteriores e carrega apenas os monitores vinculados a ela.
    protected void ddlDisciplina_SelectedIndexChanged(object sender, EventArgs e)
    {
        ResetarMonitores();
        ResetarDisponibilidades();

        if (ddlDisciplina.SelectedValue == "0")
        {
            return;
        }

        string strConexao = ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString;
        SqlConnection conn = new SqlConnection(strConexao);
        SqlCommand cmd = new SqlCommand("SELECT rm, nome FROM tb_monitores WHERE id_disciplina = @id_disciplina ORDER BY nome", conn);
        cmd.Parameters.AddWithValue("@id_disciplina", ddlDisciplina.SelectedValue);

        conn.Open();
        SqlDataReader dr = cmd.ExecuteReader();
        ddlMonitor.DataSource = dr;
        ddlMonitor.DataTextField = "nome";
        ddlMonitor.DataValueField = "rm";
        ddlMonitor.DataBind();
        dr.Close();
        conn.Close();

        ddlMonitor.Items.Insert(0, new ListItem("Selecione...", "0"));
    }

    // Atualiza a lista de dias e horários disponíveis sempre que o aluno troca o monitor.
    protected void ddlMonitor_SelectedIndexChanged(object sender, EventArgs e)
    {
        CarregarHorariosDaSemana();
    }

    // Converte o nome do dia da semana para o padrão DayOfWeek do C# (0 = Domingo até 6 = Sábado).
    // O QUE faz: transforma o texto que vem do banco (ex.: "Quinta-feira") em um número (4).
    // PRA QUÊ / POR QUÊ: só dá para calcular distância entre dias;
    private int ObterIndiceDiaSemana(string diaSemana)
    {
        switch (diaSemana)
        {
            case "Domingo": return 0;
            case "Segunda-feira": return 1;
            case "Terça-feira": return 2;
            case "Quarta-feira": return 3;
            case "Quinta-feira": return 4;
            case "Sexta-feira": return 5;
            case "Sábado": return 6;
            default: return 0;
        }
    }

    // Calcula a próxima data válida a partir de hoje para o dia da semana informado.
    // O QUE faz: descobre qual data exata do calendário corresponde ao próximo dia da semana em que o monitor atende.
    // PRA QUÊ: a tabela tb_disponibilidades só guarda o nome do dia (ex.: "Quinta-feira"), não a data,
    // e o método AddDays(...) exige um número inteiro dizendo quantos dias somar a partir de hoje.
    // COMO (exemplo considerando hoje = Terça-feira, 01/12/2026 -> indiceHoje = 2):
    // - Alvo "Quinta-feira" (indiceAlvo = 4): diferencaDias = 4 - 2 = 2 -> 01/12 + 2 dias = 03/12/2026 (ainda vai chegar nesta semana).
    // - Alvo "Segunda-feira" (indiceAlvo = 1): diferencaDias = 1 - 2 = -1; como deu negativo (< 0), o dia já passou nesta semana,
    //   então somamos + 7 -> diferencaDias vira 6 -> 01/12 + 6 dias = 07/12/2026 (joga para a próxima semana, nunca no passado).
    private DateTime ObterProximaDataDisponivel(string diaSemana)
    {
        DateTime hoje = DateTime.Today;
        int indiceAlvo = ObterIndiceDiaSemana(diaSemana);
        int indiceHoje = (int)hoje.DayOfWeek;

        int diferencaDias = indiceAlvo - indiceHoje;
        if (diferencaDias < 0)
        {
            diferencaDias += 7;
        }

        return hoje.AddDays(diferencaDias);
    }

    private void CarregarHorariosDaSemana()
    {
        ResetarDisponibilidades();

        if (ddlMonitor.SelectedValue == "0")
        {
            return;
        }

        string strConexao = ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString;
        SqlConnection conn = new SqlConnection(strConexao);
        conn.Open();

        // Recupera todas as disponibilidades semanais cadastradas para o monitor escolhido.
        SqlCommand cmdDisp = new SqlCommand("SELECT dia_semana, horario FROM tb_disponibilidades WHERE rm = @rm ORDER BY id_disponibilidade", conn);
        cmdDisp.Parameters.AddWithValue("@rm", ddlMonitor.SelectedValue);

        List<string[]> listaDisp = new List<string[]>();
        SqlDataReader dr = cmdDisp.ExecuteReader();
        while (dr.Read())
        {
            listaDisp.Add(new string[] { dr["dia_semana"].ToString(), dr["horario"].ToString() });
        }
        dr.Close();

        // Para cada disponibilidade, calcula a próxima data e verifica se já existe agendamento marcado naquele dia e horário.
        foreach (string[] item in listaDisp)
        {
            string diaSemana = item[0];
            string horario = item[1];
            DateTime dataCalculada = ObterProximaDataDisponivel(diaSemana);

            SqlCommand cmdOcupado = new SqlCommand();
            cmdOcupado.Connection = conn;
            cmdOcupado.CommandText = @"
            SELECT COUNT(*)
            FROM tb_agendamentos
            WHERE rm = @rm AND data_agendamento = @data AND horario = @horario";
            cmdOcupado.Parameters.AddWithValue("@rm", ddlMonitor.SelectedValue);
            cmdOcupado.Parameters.AddWithValue("@data", dataCalculada.Date);
            cmdOcupado.Parameters.AddWithValue("@horario", horario);

            int jaAgendado = (int)cmdOcupado.ExecuteScalar();
            if (jaAgendado == 0)
            {
                string texto = diaSemana + " - " + dataCalculada.ToString("dd/MM/yyyy") + " - " + horario;
                string valor = diaSemana + "|" + dataCalculada.ToString("yyyy-MM-dd") + "|" + horario;
                ddlDisponibilidade.Items.Add(new ListItem(texto, valor));
            }
        }

        conn.Close();

        ddlDisponibilidade.Items.Insert(0, new ListItem("Selecione...", "0"));

        // Exibe um aviso caso todos os horários calculados para o monitor já estejam ocupados.
        if (ddlDisponibilidade.Items.Count == 1)
        {
            lblMensagem.Visible = true;
            lblMensagem.Text = "Todos os horários deste monitor na semana já estão ocupados.";
        }
        else
        {
            lblMensagem.Visible = false;
        }
    }

    // Valida os campos selecionados, realiza uma nova checagem de disponibilidade, insere o agendamento no banco e redireciona para a confirmação.
    protected void btnAgendar_Click(object sender, EventArgs e)
    {
        lblMensagem.Visible = false;

        // Garante que disciplina, monitor e horário tenham sido selecionados antes de prosseguir.
        if (ddlDisciplina.SelectedValue == "0")
        {
            lblMensagem.Visible = true;
            lblMensagem.Text = "Selecione uma disciplina.";
            return;
        }

        if (ddlMonitor.SelectedValue == "0")
        {
            lblMensagem.Visible = true;
            lblMensagem.Text = "Selecione um monitor.";
            return;
        }

        if (ddlDisponibilidade.SelectedValue == "0")
        {
            lblMensagem.Visible = true;
            lblMensagem.Text = "Escolha um horário disponível.";
            return;
        }

        // Extrai dia da semana, data e horário armazenados no Value do item selecionado.
        string[] partes = ddlDisponibilidade.SelectedValue.Split('|');
        string diaSemana = partes[0];
        DateTime dataSelecionada = DateTime.Parse(partes[1]);
        string horario = partes[2];

        string strConexao = ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString;
        SqlConnection conn = new SqlConnection(strConexao);
        conn.Open();

        // Confere novamente no banco se o horário continua livre para evitar agendamentos duplicados simultâneos.
        SqlCommand cmdVerifica = new SqlCommand();
        cmdVerifica.Connection = conn;
        cmdVerifica.CommandText = @"
            SELECT COUNT(*)
            FROM tb_agendamentos
            WHERE rm = @rm AND data_agendamento = @data_agendamento AND horario = @horario";
        cmdVerifica.Parameters.AddWithValue("@rm", ddlMonitor.SelectedValue);
        cmdVerifica.Parameters.AddWithValue("@data_agendamento", dataSelecionada.Date);
        cmdVerifica.Parameters.AddWithValue("@horario", horario);

        int ocupados = (int)cmdVerifica.ExecuteScalar();
        if (ocupados > 0)
        {
            conn.Close();
            lblMensagem.Visible = true;
            lblMensagem.Text = "Esse horário acabou de ser reservado. Escolha outro.";
            CarregarHorariosDaSemana();
            return;
        }

        // Grava o novo agendamento na tabela tb_agendamentos com o status inicial 'Agendada'.
        SqlCommand cmdInsert = new SqlCommand();
        cmdInsert.Connection = conn;
        cmdInsert.CommandText = @"
            INSERT INTO tb_agendamentos (ra, rm, id_disciplina, dia_semana, data_agendamento, horario, status)
            VALUES (@ra, @rm, @id_disciplina, @dia_semana, @data_agendamento, @horario, 'Agendada')";
        cmdInsert.Parameters.AddWithValue("@ra", Session["RA"].ToString());
        cmdInsert.Parameters.AddWithValue("@rm", ddlMonitor.SelectedValue);
        cmdInsert.Parameters.AddWithValue("@id_disciplina", ddlDisciplina.SelectedValue);
        cmdInsert.Parameters.AddWithValue("@dia_semana", diaSemana);
        cmdInsert.Parameters.AddWithValue("@data_agendamento", dataSelecionada.Date);
        cmdInsert.Parameters.AddWithValue("@horario", horario);
        cmdInsert.ExecuteNonQuery();
        conn.Close();

        // Armazena os dados formatados na Session para exibição na tela de confirmação.
        string nomeAluno = Session["NomeUsuario"].ToString();
        string dataFormatada = dataSelecionada.ToString("dd/MM/yyyy") + " (" + diaSemana + " - " + horario + ")";

        Session["NomeAlunoAgendamento"] = nomeAluno;
        Session["DataAgendamentoSelecionada"] = dataFormatada;

        Response.Redirect("~/paginas/confirmacao.aspx");
    }
}
