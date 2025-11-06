<%@ Page Title="" Language="C#" MasterPageFile="~/Empleado.Master" AutoEventWireup="true" CodeBehind="CambiarPassword.aspx.cs" Inherits="ANAVI.CambiarPassword" %>

<asp:Content ID="Content2" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="cph" runat="server">

   <div class="container-fluid" style="padding-top: 48px; padding-bottom: 64px; background-color: #f5f3f0; height:100%; width: auto">
      <div class="row justify-content-center" style="padding-top: 22px; padding-bottom: 22px">
         <div class="col-11 col-sm-8 col-md-6 col-lg-4 align-content-center">
            <div class="card" style="width: 100%; padding-top: 22px; padding-bottom: 22px" >
               <div class="row justify-content-center" >
                  <div class="col-11 align-content-center">		
                     <div class="form-group align-content-center justify-content-center">
                        <asp:Label for="labelInputEmail" ID="lblCambiarPassword" runat="server" Text="Cambiar contraseña" Font-Size="XX-Large" Font-Bold="True" CssClass="align-content-center text-center" Width="100%"></asp:Label>
                     </div>
                  </div>
               </div>           
               <div class="row justify-content-center" style="padding-top: 4px; padding-bottom: 4px">
                  <div class="col-11 col-sm-8">		
                     <div class="form-group">
                        <asp:Label ID="lblContraseñaActual" runat="server" Text="Contraseña actual"></asp:Label>
                        <asp:TextBox ID="txtInputPassword" runat="server" type="password" class="form-control"></asp:TextBox>
                        <asp:Label ID="lblTxtInputPassword" runat="server" ForeColor="Red"></asp:Label>
                        <asp:RequiredFieldValidator ID="rfvPassword" runat="server" ErrorMessage="Completá este dato." ControlToValidate="txtInputPassword" ForeColor="Red" Display="Dynamic"></asp:RequiredFieldValidator>
                     </div>
                  </div>
               </div> 
               <div class="row justify-content-center">
                  <div class="col-11 col-sm-8">		
                     <div class="form-group">
                        <asp:Label ID="lblPassword" runat="server" Text="Nueva Contraseña"></asp:Label>
                        <br />
                        <asp:TextBox type="password" ID="txtPassword" runat="server" class="form-control" CausesValidation="True" MaxLength="12"></asp:TextBox>
                        <asp:RegularExpressionValidator  ID="RegularExpressionValidatorTextBoxPassword" runat="server" ControlToValidate="txtPassword" ErrorMessage="La contraseña debe ser de 8-12 caracteres con al menos un numero y una mayúscula" ForeColor="Red" ValidationExpression="((?=.*\d)(?=.*[a-z])(?=.*[A-Z]).{8,12})" Display="Dynamic"></asp:RegularExpressionValidator>
                        <asp:RequiredFieldValidator ID="rfvTextBoxPassword" runat="server" ErrorMessage="Completá este campo." ControlToValidate="txtPassword" ForeColor="Red" Display="Dynamic"></asp:RequiredFieldValidator>
                     </div>
                  </div>
               </div>
               <div class="row justify-content-center">
                     <div class="col-11 col-sm-8">
                        <div class="form-group">
                           <asp:Label ID="lblReingresarPassword" runat="server" Text="Volvé a ingresar tu contraseña"></asp:Label>
                           <br />
                           <asp:TextBox type="password" ID="txtReingresarPassword" runat="server" class="form-control" CausesValidation="True"  MaxLength="12"></asp:TextBox>
                           <asp:CompareValidator ID="CompareValidatorTextBoxReingresarPassword" runat="server" ControlToCompare="txtPassword" ControlToValidate="txtReingresarPassword" ErrorMessage="Las contraseñas no coinciden." ForeColor="Red" Display="Dynamic"></asp:CompareValidator>   
                           <asp:RequiredFieldValidator ID="rfvTextBoxReingresarPassword" runat="server" ErrorMessage="Completá este campo." ControlToValidate="txtReingresarPassword" ForeColor="Red" Display="Dynamic"></asp:RequiredFieldValidator>
                        </div>
                     </div>
                  </div>
               <div class="row justify-content-center" style="padding-top: 4px; padding-bottom: 4px">
                     <div class="col-11 col-sm-8">		
                        <asp:Button ID="btnCambiar" class="btn btn-primary" runat="server" Text="Cambiar" Width="100%" OnClick="btnCambiar_Click" />
                     </div>
                  </div>             
            </div>
         </div>
      </div>
   </div>

</asp:Content>
