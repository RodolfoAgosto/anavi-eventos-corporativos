<%@ Page Title="" Language="C#" MasterPageFile="~/PrincipalClienteM.Master" AutoEventWireup="true" CodeBehind="LogIn.aspx.cs" Inherits="ANAVI.LogIn" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server"></asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="cph" runat="server">

   <div class="container-fluid" style="padding-top: 48px; padding-bottom: 64px; background-color: #f5f3f0; height:100%; width: auto">
      <div class="row justify-content-center" style="padding-top: 22px; padding-bottom: 22px">
         <div class="col-10 col-sm-8 col-md-6 col-lg-4 align-content-center">
            <div class="card" style="width: 100%; padding-top: 22px; padding-bottom: 22px" >  
               <div class="row justify-content-center" style="padding-top: 4px; padding-bottom: 4px">
                  <div class="col-8">		
                     <div class="form-group">
                        <asp:Label for="lblInputEmail" ID="lblUsuario" runat="server" Text="E-mail o usuario"></asp:Label>
                        <asp:TextBox ID="txtInputUsuario" runat="server" class="form-control" aria-describedby="emailHelp" placeholder="Ingrese su E-mail o usuario"></asp:TextBox>
                        <asp:Label ID="lblInputUsuario" runat="server" ForeColor="Red"></asp:Label>
                        <asp:RequiredFieldValidator ID="rfvValidatorUsuario" runat="server" ErrorMessage="Completá este dato." ControlToValidate="txtInputUsuario" ForeColor="Red" Display="Dynamic"></asp:RequiredFieldValidator>
                     </div>
                  </div>
               </div>
               <div class="row justify-content-center" style="padding-top: 4px; padding-bottom: 4px">
                  <div class="col-8">		
                     <div class="form-group">
                        <label for="labelInputPassword">Clave</label>
                        <asp:TextBox ID="txtInputPassword" runat="server" type="password" class="form-control" placeholder="Ingrese su clave"></asp:TextBox>
                        <asp:Label ID="lblTxtInputPassword" runat="server" ForeColor="Red"></asp:Label>
                        <asp:RequiredFieldValidator ID="rfvPassword" runat="server" ErrorMessage="Completá este dato." ControlToValidate="txtInputPassword" ForeColor="Red" Display="Dynamic"></asp:RequiredFieldValidator>
                     </div>
                  </div>
               </div>
               <div class="row justify-content-center" style="padding-top: 4px; padding-bottom: 4px">
                  <div class="col-8">		
                     <asp:Button type="submit" class="btn btn-primary" ID="btnIngresar" runat="server" Text="Ingresar" OnClick="btnIngresar_Click" Width="100%" />
                  </div>
               </div>
               <div class="row justify-content-center" style="padding-top: 4px; padding-bottom: 4px">
                  <div class="col-8">
                     <asp:Button type="submit" class="btn btn-primary" ID="btnCrearCuenta" runat="server" Text="Crear Cuenta" OnClick="btnCrearCuenta_Click" Width="100%" CausesValidation="False"/>
                  </div>
               </div>
               <div class="row justify-content-center" style="padding-top: 4px; padding-bottom: 4px">
                  <div class="col-8">		
                     <asp:Button type="submit" class="btn btn-primary" ID="btnGenerarPassword" runat="server" Text="No sé mi clave" Width="100%" CausesValidation="False" OnClick="btnGenerarPassword_Click"/>
                  </div>
               </div>     
            </div>
         </div>
      </div>
   </div>

</asp:Content>