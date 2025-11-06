<%@ Page Title="" Language="C#" MasterPageFile="~/Empleado.Master" AutoEventWireup="true" CodeBehind="ResumenPorOrganizador.aspx.cs" Inherits="ANAVI.ResumenPorOrganizador" %>

<%@ Register Assembly="System.Web.DataVisualization, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35" Namespace="System.Web.UI.DataVisualization.Charting" TagPrefix="asp" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="cph" runat="server">
   <div class="container-fluid" style="background-color: #f5f3f0; height: auto; width: auto">
      <div class="row justify-content-md-center" style="padding-top: 0px; padding-bottom: 22px">
         <div class="col col-lg-11" style="clip: rect(22px, auto, auto, auto)">
            <%-- Mi cuenta --%>
            <div class="container-fluid" style="background-color: #f5f3f0; padding: 0px">
               <div class="row" style="margin:0px; padding:0px">
                  <div class="col align-baseline" style="padding: 10px 0px 10px 0px">
                     <asp:Label ID="lblResumenPorOrganizador1" runat="server" Font-Size="X-Large" Text="Informes"></asp:Label>
                  </div>
               </div>
            </div>
            <%-- Card --%>
            <div class="card" style="width: 100%; padding-top: 22px; padding-bottom: 22px; padding-left: 0px; padding-right: 0px; margin-bottom: 25px;">
               <div class="container-fluid" style="background-color: #ffffff">                                         
                  <%--Titulo Búsqueda avanzada--%>
                  <div class="row">
                     <div class="col-12" style="text-align: start">
                        <asp:Label ID="lblResumenPorOrganizador" runat="server" Text="Resúmen por Organizador" Font-Size="Large"></asp:Label>
                     </div>
                  </div>
                  <hr style="margin-top: 5px" />          
                  <%--Filtros de fechas--%> 
                  <div class="row justify-content-md-start">
                     <div class="col-12 col-sm-auto">                                   
                        <asp:Label ID="lblDesde" runat="server" Text="Fecha Desde:" Font-Size="Small"></asp:Label>
                        <br />
                        <div class="input-group input-group-sm mb-3">
                           <asp:TextBox ID="txtDesde" class="rounded form-control" runat="server" TextMode="Date"  ></asp:TextBox>
                        </div>
                     </div>
                     <div class="col-12 col-sm-auto">                                   
                        <asp:Label ID="lblHasta" runat="server" Text="Fecha Hasta:" Font-Size="Small"></asp:Label>
                        <br />
                        <div class="input-group input-group-sm mb-3">
                           <asp:TextBox ID="txtHasta" class="rounded form-control" runat="server" TextMode="Date"  ></asp:TextBox>
                        </div>
                     </div>  
                     <div class="col-12 col-sm-2" style="padding-top:24px">
                         <asp:Button ID="btnBuscar" Width="100%" class="btn btn-primary btn-sm" runat="server" Text="Buscar" OnClick="btnBuscar_Click" />
                     </div>
                  </div> 
                  <div class="row justify-content-md-center" style="padding-left: 0px; padding-right: 0px">
                     <div class="col-12" style="overflow: auto;">
                        <asp:Chart runat="server" Width="1110px" Height="380px" ID="chartResumen">
                           <Titles>
                              <asp:Title Text="Resúmen por organizador"></asp:Title>  
                           </Titles> 
                           <series>
                              <asp:Series Name="Series1">
                                 <Points>
                                 </Points> 
                              </asp:Series>
                           </series>
                           <chartareas>
                              <asp:ChartArea Name="ChartArea1">
                                 <AxisX Title="Organizador"></AxisX>
                                 <AxisY Title="Importe Gestionado"></AxisY>
                              </asp:ChartArea>
                           </chartareas>
                        </asp:Chart>
                     </div>
                  </div>
               </div>
            </div>
         </div>
      </div>
   </div>
</asp:Content>
