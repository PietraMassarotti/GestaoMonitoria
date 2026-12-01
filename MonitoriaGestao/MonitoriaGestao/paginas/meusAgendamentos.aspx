<%@ Page Title="" Language="C#" MasterPageFile="~/paginas/cabecalho/menu.master" AutoEventWireup="true" CodeFile="meusAgendamentos.aspx.cs" Inherits="meusAgendamentos" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <!-- Card principal que agrupa título, tabela, painel de edição e mensagem. -->
    <div class="cardBox">
        <h1 class="tituloPagina">Meus agendamentos</h1>

        <!-- GridView que lista as monitorias do aluno logado. AutoGenerateColumns="false"
             permite escolher exatamente quais colunas aparecem; DataKeyNames guarda
             id_agendamento como chave da linha e OnRowCommand centraliza os cliques dos botões. -->
        <asp:GridView ID="gvMeusAgendamentos" runat="server" AutoGenerateColumns="false" DataKeyNames="id_agendamento" CssClass="tabelaLista" EmptyDataText="Você ainda não possui monitorias agendadas." OnRowCommand="gvMeusAgendamentos_RowCommand">
            <Columns>
                <!-- Colunas vinculadas aos campos retornados pela consulta SQL no .cs. -->
                <asp:BoundField DataField="data_agendamento" HeaderText="Data" DataFormatString="{0:dd/MM/yyyy}" />
                <asp:BoundField DataField="dia_semana" HeaderText="Dia" />
                <asp:BoundField DataField="horario" HeaderText="Horário" />
                <asp:BoundField DataField="nome_disciplina" HeaderText="Disciplina" />
                <asp:BoundField DataField="nome_monitor" HeaderText="Monitor" />
                <asp:BoundField DataField="status" HeaderText="Status" />

                <!-- Coluna personalizada com botões por linha: cada botão envia o id_agendamento
                     via CommandArgument e o tipo de ação via CommandName para o RowCommand. -->
                <asp:TemplateField HeaderText="Ações">
                    <ItemTemplate>
                        <!-- Dispara AbrirEdicao no .cs para carregar os dados daquela linha no painel. -->
                        <asp:Button ID="btnEditar" runat="server" Text="Editar" CommandName="EditarAgendamento" CommandArgument='<%# Eval("id_agendamento") %>' CssClass="btnEditar" CausesValidation="false" />
                        <!-- OnClientClick abre uma confirmação no navegador antes do postback; se o aluno
                             confirmar, o .cs executa ExcluirAgendamento e remove do banco. -->
                        <asp:Button ID="btnExcluir" runat="server" Text="Cancelar" CommandName="ExcluirAgendamento" CommandArgument='<%# Eval("id_agendamento") %>' CssClass="btnExcluir" CausesValidation="false" OnClientClick="return confirm('Deseja realmente cancelar este agendamento?');" />
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>

        <!-- asp:Panel funciona como uma caixa/div controlada no C# (.aspx.cs).
             Começa com Visible="false" para não ocupar espaço na tela enquanto o aluno só
             está vendo a tabela; quando ele clica em "Editar", o C# muda pnlEdicao.Visible = true
             e exibe todo esse bloco de edição de uma só vez. -->
        <asp:Panel ID="pnlEdicao" runat="server" Visible="false" CssClass="painelEdicao">
            <h2 class="subtituloSecao">Alterar agendamento</h2>

            <!-- HiddenField guarda o id_agendamento na página sem aparecer visualmente na tela,
                 para o C# saber qual registro atualizar ou ignorar ao checar conflito de horário. -->
            <asp:HiddenField ID="hfIdAgendamento" runat="server" />

            <!-- Combos encadeados (Disciplina -> Monitor -> Dia/data/horário disponível)
                 que atualizam em tempo real via AutoPostBack="true" ao trocar a seleção. -->
            <div class="formGrid">
                <div class="campoGrupo">
                    <label for="ddlEdicaoDisciplina">Disciplina</label>
                    <asp:DropDownList ID="ddlEdicaoDisciplina" runat="server" CssClass="controleForm" AutoPostBack="true" OnSelectedIndexChanged="ddlEdicaoDisciplina_SelectedIndexChanged"></asp:DropDownList>
                </div>

                <div class="campoGrupo">
                    <label for="ddlEdicaoMonitor">Monitor</label>
                    <asp:DropDownList ID="ddlEdicaoMonitor" runat="server" CssClass="controleForm" AutoPostBack="true" OnSelectedIndexChanged="ddlEdicaoMonitor_SelectedIndexChanged"></asp:DropDownList>
                </div>

                <div class="campoGrupo" style="grid-column: 1 / -1;">
                    <label for="ddlNovaDisponibilidade">Dia, data e horário disponíveis na semana</label>
                    <asp:DropDownList ID="ddlNovaDisponibilidade" runat="server" CssClass="controleForm"></asp:DropDownList>
                </div>
            </div>

            <!-- Botões de ação do painel: CausesValidation="false" evita que validações travem
                 o clique, e "Fechar" apenas esconde o Panel novamente no C#. -->
            <div class="areaBotao">
                <asp:Button ID="btnSalvarEdicao" runat="server" Text="Salvar alteração" CssClass="btnPrimario" CausesValidation="false" OnClick="btnSalvarEdicao_Click" />
                <asp:Button ID="btnCancelarEdicao" runat="server" Text="Fechar" CssClass="btnExcluir" CausesValidation="false" OnClick="btnCancelarEdicao_Click" />
            </div>
        </asp:Panel>

        <!-- Label de feedback da página: começa oculto e é exibido pelo .cs após cancelar,
             editar, validar campos ou encontrar horário ocupado. -->
        <asp:Label ID="lblMensagem" runat="server" CssClass="msgFeedback" Visible="false"></asp:Label>
    </div>
</asp:Content>
