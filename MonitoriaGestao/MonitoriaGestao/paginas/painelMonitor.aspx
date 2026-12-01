<%@ Page Title="" Language="C#" MasterPageFile="~/paginas/cabecalho/menu.master" AutoEventWireup="true" CodeFile="painelMonitor.aspx.cs" Inherits="painelMonitor" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" Runat="Server">
    <div class="cardBox">
        <h1 class="tituloPagina">Minhas monitorias</h1>

        <!-- GridView que exibe os agendamentos do monitor logado, com OnRowCommand tratando os cliques dos botões. -->
         <!-- 
            TemplateField com botões de ação por linha:
            Eval(): Lê o campo id_agentamento da linha
            CommandArgument armazena o id_agendamento da linha 
            Visible="false" é controlado no apsx.cs (para exibir os botões) conforme o status atual da monitoria. 
        -->
        <!-- Columns e BoundField: Colunas vinculadas diretamente aos campos retornados pela consulta SQL. -->
        <asp:GridView ID="gvMonitorias" runat="server" AutoGenerateColumns="false" CssClass="tabelaMonitor" EmptyDataText="Nenhuma monitoria agendada para você no momento." OnRowCommand="gvMonitorias_RowCommand">
            <Columns>
                <asp:BoundField DataField="data_agendamento" HeaderText="Data" DataFormatString="{0:dd/MM/yyyy}" />
                <asp:BoundField DataField="dia_semana" HeaderText="Dia" />
                <asp:BoundField DataField="horario" HeaderText="Horário" />
                <asp:BoundField DataField="nome_disciplina" HeaderText="Disciplina" />
                <asp:BoundField DataField="nome_aluno" HeaderText="Aluno" />
                <asp:BoundField DataField="status" HeaderText="Status" />

                <asp:TemplateField HeaderText="Alterar status">
                    <ItemTemplate>
                        <asp:Button ID="btnAndamento" runat="server" Text="Em andamento" CommandName="MarcarAndamento" CommandArgument='<%# Eval("id_agendamento") %>' CssClass="btnStatusAndamento" Visible = "false"/>
                        <asp:Button ID="btnFinalizada" runat="server" Text="Finalizada" CommandName="MarcarFinalizada" CommandArgument='<%# Eval("id_agendamento") %>' CssClass="btnStatusFinalizada" Visible = "false"/>
                        <asp:Button ID="btnCancelar" runat="server" Text="Cancelar" CommandName="MarcarCancelar" CommandArgument='<%# Eval("id_agendamento") %>' CssClass="btnStatusFinalizada" Visible = "false"/>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>

        <!-- Label para exibir mensagem após alterar o status de uma monitoria. -->
        <asp:Label ID="lblMensagem" runat="server" CssClass="msgFeedback" Visible="false"></asp:Label>
    </div>
</asp:Content>