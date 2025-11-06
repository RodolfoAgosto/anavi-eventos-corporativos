<%@ Page Title="" Language="C#" MasterPageFile="~/PrincipalClienteM.Master" AutoEventWireup="true" CodeBehind="GenerarPassword.aspx.cs" Inherits="ANAVI.GenerarPassword" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server"></asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="cph" runat="server">

   <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>

   <div class="container-fluid" style="padding-top: 110px; padding-bottom: 170px; background-color: #f5f3f0; min-height:400px; height:auto; width: auto">
      <div class="row justify-content-center" style="padding-top: 10px; padding-bottom: 10px">
         <div class="col-11 col-sm-8 col-md-6 col-xl-4 align-content-center">
            <div class="card" style="width: 100%; padding-top: 22px; padding-bottom: 22px" > 
               <div class="container">
                  <asp:Panel ID="pnlReseteo" runat="server" Visible="true">
                     <div class="row justify-content-md-center" >
                        <div class="col col-lg-8 align-content-center">		
                           <div class="form-group align-content-center">
                              <asp:Label for="labelInputEmail" ID="lbllUsuario" runat="server" Text="E-mail o usuario" Width="500px"></asp:Label>
                              <br/> 
                              <asp:TextBox ID="txtInputUsuario" runat="server" class="form-control" aria-describedby="emailHelp" placeholder="Ingrese su E-mail o usuario" Width="100%"></asp:TextBox>
                              <asp:Label ID="lblTextBoxInputUsuario" runat="server" ForeColor="Red"></asp:Label>
                              <asp:RequiredFieldValidator ID="rfvUsuario" runat="server" ErrorMessage="Completá este dato." ControlToValidate="txtInputUsuario" ForeColor="Red"></asp:RequiredFieldValidator>
                           </div>
                        </div>
                     </div>
                     <div class="row justify-content-md-center" >
                        <div class="col col-lg-8 align-content-center">		
                           <div class="form-group align-content-center">
                              <asp:Button type="submit" class="btn btn-primary" ID="btnGenerarPassword" runat="server" Text="Restablecer contraseña" Width="100%" OnClick="btnGenerarPassword_Click" />
                           </div>
                        </div>
                     </div>
                  </asp:Panel>
                  <asp:Panel ID="pnlMailEnviado" runat="server" Visible="false">
                     <div class="row justify-content-md-center" >
                        <div class="col col-lg-8 align-content-center">		
                           <div class="form-group align-content-center">
                              <asp:Label ID="lblMensaje" runat="server" Font-Size="X-Large" Text="La nueva contraseña ha sido enviada a su casilla de correo."></asp:Label>
                           </div>
                        </div>
                     </div>
                     <div class="row justify-content-md-center" >
                        <div class="col col-lg-8 align-content-center">		
                           <div class="form-group align-content-center">
                              <asp:Button type="submit" class="btn btn-primary" ID="btnReintentar" runat="server" Text="Ingresar" Width="100%" OnClick="btnReintentar_Click"  />
                           </div>
                        </div>
                     </div>
                  </asp:Panel>
               </div>
            </div>
         </div>
      </div>
   </div>

</asp:Content>
