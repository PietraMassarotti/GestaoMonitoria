<%@ Page Title="" Language="C#" MasterPageFile="~/paginas/cabecalho/menu.master" AutoEventWireup="true" CodeFile="agendar.aspx.cs" Inherits="agendar" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <!-- Card principal que centraliza e estiliza o formulário de agendamento. -->
    <div class="cardBox agendarCard">
        <h1 class="tituloPagina">Agendar monitoria</h1>

        <!-- Grade com os três campos encadeados do agendamento. -->
        <div class="formGrid">
            <!-- 1º passo: escolha da disciplina. AutoPostBack="true" faz a página ir ao servidor
                 assim que muda a seleção, disparando ddlDisciplina_SelectedIndexChanged no .cs. -->
            <div class="campoGrupo">
                <label for="ddlDisciplina">Disciplina</label>
                <asp:DropDownList ID="ddlDisciplina" runat="server" CssClass="controleForm" AutoPostBack="true" OnSelectedIndexChanged="ddlDisciplina_SelectedIndexChanged"></asp:DropDownList>
            </div>

            <!-- 2º passo: escolha do monitor filtrado pela disciplina. Também tem AutoPostBack="true"
                 para carregar os horários livres assim que o aluno seleciona o monitor. -->
            <div class="campoGrupo">
                <label for="ddlMonitor">Monitor</label>
                <asp:DropDownList ID="ddlMonitor" runat="server" CssClass="controleForm" AutoPostBack="true" OnSelectedIndexChanged="ddlMonitor_SelectedIndexChanged"></asp:DropDownList>
            </div>

            <!-- 3º passo: escolha do dia, data e horário disponíveis (ocupa as colunas inteiras
                 da grade com "1 / -1"). Preenchido no .cs a partir do monitor escolhido. -->
            <div class="campoGrupo" style="grid-column: 1 / -1;">
                <label for="ddlDisponibilidade">Dia, data e horário disponíveis na semana</label>
                <asp:DropDownList ID="ddlDisponibilidade" runat="server" CssClass="controleForm"></asp:DropDownList>
            </div>
        </div>

        <!-- Área do botão de envio que dispara btnAgendar_Click no code-behind. -->
        <div class="areaBotao">
            <asp:Button ID="btnAgendar" runat="server" Text="Agendar" CssClass="btnPrimario" OnClick="btnAgendar_Click" />
        </div>

        <!-- Label de feedback: começa oculto (Visible="false") e é exibido pelo .cs quando
             há validação pendente, horário ocupado ou indisponibilidade. -->
        <asp:Label ID="lblMensagem" runat="server" CssClass="msgFeedback" Visible="false"></asp:Label>
    </div>
</asp:Content>
