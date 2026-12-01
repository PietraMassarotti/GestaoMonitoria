<%@ Page Title="" Language="C#" MasterPageFile="~/paginas/cabecalho/menu.master" AutoEventWireup="true" CodeFile="minhaConta.aspx.cs" Inherits="minhaConta" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <div class="cardBox contaCard">
        <h1 class="tituloPagina">Minha conta</h1>

         <!-- As labels são preenchidas com as informações do usuário no Backend -->
        <div class="formGrid">
            <div class="campoGrupo">
                <label>Perfil</label>
                <asp:Label ID="lblPerfil" runat="server" CssClass="dadoConta"></asp:Label>
            </div>

            <div class="campoGrupo">
                <label>
                    <asp:Label ID="lblTipoId" runat="server" Text="Identificador"></asp:Label></label>
                <asp:Label ID="lblIdentificador" runat="server" CssClass="dadoConta"></asp:Label>
            </div>

            <div class="campoGrupo">
                <label>Nome</label>
                <asp:Label ID="lblNome" runat="server" CssClass="dadoConta"></asp:Label>
            </div>

            <div class="campoGrupo">
                <label>E-mail</label>
                <asp:Label ID="lblEmail" runat="server" CssClass="dadoConta"></asp:Label>
            </div>
        </div>

        <hr class="divisorConta" />

        <!-- Alterar senha -->
        <h2 class="subtitulo-conta">Alterar senha</h2>

        <div class="formGrid">
            <div class="campoGrupo">
                <!-- Senha atual -->
                <label for="txtSenhaAtual">Senha atual</label>
                <asp:TextBox ID="txtSenhaAtual" runat="server" CssClass="inputClaro" TextMode="Password"></asp:TextBox>
                 <!-- Serve para validar campos obrigatórios. Se o usuário deixar o campo vazio e clicar em um botão que valida, o erro é exibido e o envio é bloqueado. -->
                 <!-- 
                    ControlToValidate, define qual controle será verificado
                    ErrorMessage, texto mostrado quando a verificação falha
                -->
                <asp:RequiredFieldValidator ID="rfvSenhaAtual" runat="server" ControlToValidate="txtSenhaAtual" ErrorMessage="Informe a senha atual." CssClass="azul" Display="Dynamic"></asp:RequiredFieldValidator>
            </div>

            <div class="campoGrupo">
                <!-- Senha nova -->
                <label for="txtNovaSenha">Nova senha</label>
                <asp:TextBox ID="txtNovaSenha" runat="server" CssClass="inputClaro" TextMode="Password"></asp:TextBox>
                 <!-- Serve para validar campos obrigatórios. Se o usuário deixar o campo vazio e clicar em um botão que valida, o erro é exibido e o envio é bloqueado. -->
                <!-- 
                    ControlToValidate, define qual controle será verificado
                    ErrorMessage, texto mostrado quando a verificação falha
                -->
                <asp:RequiredFieldValidator ID="rfvNovaSenha" runat="server" ControlToValidate="txtNovaSenha" ErrorMessage="Informe a nova senha." CssClass="azul" Display="Dynamic"></asp:RequiredFieldValidator>
            </div>
        </div>

        <div class="areaBotao">
            <asp:Button ID="btnAlterarSenha" runat="server" Text="Salvar nova senha" CssClass="btnPrimario" OnClick="btnAlterarSenha_Click" />
        </div>

        <!-- Exibe mensagem de sucesso ou de falha em alterar a senha -->
        <asp:Label ID="lblMensagem" runat="server" CssClass="msgFeedback" Visible="false"></asp:Label>
    </div>
</asp:Content>