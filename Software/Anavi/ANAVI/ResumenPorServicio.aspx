<%@ Page Title="" Language="C#" MasterPageFile="~/Empleado.Master" AutoEventWireup="true" CodeBehind="ResumenPorServicio.aspx.cs" Inherits="ANAVI.ResumenPorServicio" %>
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
                     <asp:Label ID="lblInformes" runat="server" Font-Size="X-Large" Text="Informes"></asp:Label>
                  </div>
               </div>
            </div>
            <%-- Card --%>
            <div class="card" style="width: 100%; padding-top: 22px; padding-bottom: 22px; padding-left: 0px; padding-right: 0px; margin-bottom: 25px;">
               <div class="container-fluid" style="background-color: #ffffff">                                         
                  <%--Titulo Búsqueda avanzada--%>
                  <div class="row">
                     <div class="col-12" style="text-align: start">
                        <asp:Label ID="lblResumenPorServicio" runat="server" Text="Resúmen por Servicio" Font-Size="Large"></asp:Label>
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
       
<asp:Chart ID="chartResumen" runat="server" Width="1110px" Height="380px">
    <Titles>
        <asp:Title Text="Resúmen por servicio" Font="Trebuchet MS, 12pt, style=Bold" />
    </Titles>

    <Series>
        <asp:Series 
            Name="Series1"
            ChartType="Pie"
            Label="#VALX: #PERCENT{P1}"
            LegendText="#VALX"
            Font="Trebuchet MS, 8pt"
            BorderColor="White"
            BorderWidth="2"
            CustomProperties="PieLabelStyle=Outside, PieLineColor=Black, PieDrawingStyle=Concave, MinimumRelativePieSize=40, CollectedThreshold=3, CollectedThresholdUsePercent=True, CollectedLabel=Otros" />
    </Series>

    <Legends>
        <asp:Legend 
            Name="Default"
            Docking="Right"
            Alignment="Center"
            LegendStyle="Column"
            Font="Trebuchet MS, 8.25pt, style=Bold"
            BackColor="Transparent"
            IsTextAutoFit="true" />
    </Legends>

    <ChartAreas>
        <asp:ChartArea Name="ChartArea1" BackColor="Transparent">
            <Area3DStyle Enable3D="false" />
        </asp:ChartArea>
    </ChartAreas>
</asp:Chart>

   

                         </div>
                  </div>
               </div>
            </div>
         </div>
      </div>
   </div>

</asp:Content>