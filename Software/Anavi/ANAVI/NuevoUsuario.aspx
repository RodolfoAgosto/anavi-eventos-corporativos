<%@ Page Title="" Language="C#" MasterPageFile="~/PrincipalClienteM.Master" AutoEventWireup="true" CodeBehind="NuevoUsuario.aspx.cs" Inherits="ANAVI.NuevoUsuario" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>      

<asp:Content ID="Content2" ContentPlaceHolderID="cph" runat="server">
                
   <div class="container-fluid" style="padding-top: 48px; padding-bottom: 64px; background-color: #f5f3f0; height:auto; width: auto">
      <div class="row justify-content-center" style="padding-top: 47px; padding-bottom: 47px">
         <div class="col-11 col-sm-8 col-md-6 col-xl-4 align-content-center">
            <div class="card" style="width: 100%; padding-top: 42px; padding-bottom: 42px" > 
               <div class="container">
                  <div class="row justify-content-md-center" >
                     <div class="col col-lg-8 align-content-center">		
                        <div class="form-group align-content-center justify-content-center">
                           <asp:Label for="labelInputEmail" ID="lblCrearCuenta" runat="server" Text="Crear cuenta" Font-Size="XX-Large" Font-Bold="True" CssClass="align-content-center text-center" Width="100%"></asp:Label>
                        </div>
                     </div>
                  </div>
                  <div class="row justify-content-md-center" >
                     <div class="col col-lg-8">		
                        <div class="form-group">
                           <asp:Label ID="lblEmail" runat="server" Text="Email"></asp:Label>
                           <br />
                           <asp:TextBox ID="txtEmail" runat="server" class="form-control" AutoPostBack="True" CausesValidation="True"></asp:TextBox> 
                           <asp:RequiredFieldValidator ID="rfvTexBoxEmail" runat="server" ErrorMessage="Completá este campo." ControlToValidate="txtEmail" ForeColor="Red" Display="Dynamic"></asp:RequiredFieldValidator>
                           <asp:RegularExpressionValidator ID="RegularExpressionValidatorMail" runat="server" ErrorMessage="Revisá tu mail" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*" ControlToValidate="txtEmail" ForeColor="Red" Display="Dynamic"></asp:RegularExpressionValidator>
                           <asp:Label ID="lblEmailExistente" runat="server" Enabled="False" ForeColor="Red" Text="Ya existe un usuario con el email ingresado" Visible="False"></asp:Label>
                        </div>                      
                       </div>
                  </div>
                  <div class="row justify-content-md-center">
                     <div class="col col-lg-8">
                        <asp:CheckBox ID="CheckBoxSoyProveedor" runat="server" data-toggle="tooltip" data-placement="top" title="Elegí esta opción si ofreces servicios para eventos." />
                        <asp:Label ID="lblProveedor" runat="server" Text="Soy proveedor" ></asp:Label>
                     </div>
                  </div>
                  <div class="row justify-content-md-center" style="padding-top: 4px; padding-bottom: 4px">
                     <div class="col col-lg-8">		
                        <asp:Button ID="btnIngresar" class="btn btn-primary" runat="server" Text="Ingresar" OnClick="ButtonIngresar_Click" Width="100%" />
                     </div>
                  </div>     
               </div>
            </div>
         </div>
      </div>
   </div>
       
</asp:Content>   
