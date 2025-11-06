<%@ Page Title="" Language="C#" MasterPageFile="~/Empleado.Master" AutoEventWireup="true" CodeBehind="Integridad.aspx.cs" Inherits="ANAVI.Integridad" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="cph" runat="server">

   <%--Contenido--%> 
   <div class="container" style="background-color: #f5f3f0; min-height:350px; margin-bottom:10px;">
      <%--Título Mi Reputación--%>
      <div class="row">                       
         <div class="col align-baseline" style="padding-top: 10px; padding-bottom: 10px;">
            <asp:Label ID="lblTituloIntegridad" runat="server" Font-Size="X-Large"  Text="Forzar Integridad"></asp:Label>
         </div>
      </div>
      <%--Card--%>
      <div class="row justify-content-center">
         <div class="col-11 col-sm-8 col-md-6 col-lg-4 align-content-center">
            <div class="card" style="width: 100%; padding-top: 24px; padding-bottom: 24px; margin-bottom: 70px; margin-top: 70px;">
               <div class="container">
                  <div class="row justify-content-center" style="padding-top:60px; padding-bottom:60px; align-content:center">
                     <div class="col-11 col-sm-8" style="align-content:center ; padding-left:0px; padding-right:0px; padding-top: 0px; padding-bottom: 0px;">
                        <asp:Button type="submit" class="btn btn-primary" ID="btnForzarIntegridad" runat="server" Text="Iniciar proceso de Integridad"  Width="100%" CausesValidation="False" OnClick="btnForzarIntegridad_Click"/> 
                     </div>
                  </div>
               </div>
            </div>
         </div>
      </div>
   </div>

</asp:Content>
