using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class confirmar : System.Web.UI.Page
{
  
    protected void Page_Load(object sender, EventArgs e)
    {
        //Apenas na primeira vez que a tela abre (!IsPostBack)
        if (!IsPostBack)
        {
            // lê nome do aluno e data/horário gravados na Session pela tela de agendamento
            string nomeAluno = Session["NomeAlunoAgendamento"] as string;
            string dataSelecionada = Session["DataAgendamentoSelecionada"] as string;

            //Se algum dados for nulo (como em acesso direto pela URL sem agendar antes), redireciona de volta para agendar.aspx;
            if (string.IsNullOrEmpty(nomeAluno) || string.IsNullOrEmpty(dataSelecionada))
            {
                Response.Redirect("~/paginas/agendar.aspx");
                return;
            }

            //Se os dados não forem nulos mMonta a mensagem em lblConfirmacao.
            lblConfirmacao.Text = "Parabéns, " + nomeAluno + "! Sua monitoria foi agendada para " + dataSelecionada + ".";
        }
    }
}