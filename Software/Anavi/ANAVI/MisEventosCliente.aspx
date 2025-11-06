<%@ Page Title="" Language="C#" MasterPageFile="~/PrincipalClienteM.Master" AutoEventWireup="true" CodeBehind="MisEventosCliente.aspx.cs" Inherits="ANAVI.MisEventosCliente" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

    <script src="https://kit.fontawesome.com/e9be0fd633.js"></script>
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <script src="Scripts/jquery-3.3.1.min.js"></script>
    <link href="CSS/StyleSheet1.css" rel="stylesheet" />

</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="cph" runat="server">
    
   <div class="container-fluid" style="background-color: #f5f3f0; height: auto; width: auto">
      <div class="row justify-content-md-center" style="padding-top: 0px; padding-bottom: 22px">
         <div class="col col-lg-11" style="clip: rect(22px, auto, auto, auto)">
            <%-- Mi cuenta --%>
            <div class="container-fluid" style="background-color: #f5f3f0; padding: 0px">
               <div class="row" style="margin:0px; padding:0px">
                  <div class="col align-baseline" style="padding: 10px 0px 10px 0px">
                     <asp:Label ID="lblMisEventos" runat="server" Font-Size="X-Large" Text="Mis eventos"></asp:Label>
                  </div>
               </div>
            </div>
            <%-- Servicios--%>
            <div class="container-fluid" style="background-color: #f5f3f0; height: auto; width: auto; padding: 0px">
               <div class="row" style="margin:0px; padding: 0px">
                  <div class="col-12" style="padding: 0px">
                     <asp:Repeater ID="rptEventos" runat="server" OnItemDataBound="rptEventos_ItemDataBound" OnItemCommand="rptEventos_ItemCommand">
                        <ItemTemplate>
                           <div class="card" style="width: 100%; padding-top: 22px; padding-bottom: 22px; padding-left: 0px; padding-right: 0px; margin-bottom: 25px;">
                              <div class="container-fluid" style="background-color: #ffffff">                   
                                 <div class="card-body text-center">
                                    <div class="row justify-content-center">
                                       <div class="col-12 col-sm-6 col-md-4 col-lg-2">
                                          <asp:Image ID="imgFechaDelEvento" runat="server" ImageUrl="~/Images/ic_calendar.ico"  Height="22" Width="22" />
                                          <asp:Label ID="lblFechaDelEventoTitulo" runat="server" Text="Fecha del Evento:" Font-Bold="True"></asp:Label>
                                          <br />
                                          <asp:Label ID="lblFechaDelEvento" runat="server" Text=""></asp:Label>
                                       </div>
                                       <div class="col-12 col-sm-6 col-md-4 col-lg-2">
                                          <asp:Image ID="imgEstado" runat="server" ImageUrl="~/Images/ico_estado.ico" Height="26" Width="26" />  
                                          <asp:Label ID="lblEstadoTitulo" runat="server" Text="Estado:" Font-Bold="True"></asp:Label>
                                          <br />
                                          <asp:Label ID="lblEstado" runat="server"></asp:Label>
                                       </div>
                                       <div class="col-12 col-sm-6 col-md-4 col-lg-2">
                                          <asp:Image ID="imgCantidadDeAsistentes" runat="server" ImageUrl="~/Images/Asistentes.jpg" Height="26" Width="26" />
                                          <asp:Label ID="lblCantidadDeAsistentesTitulo" runat="server" Text="Asistentes:" Font-Bold="True"></asp:Label>
                                          <br />
                                          <asp:Label ID="lblCantidadDeAsistentes" runat="server"></asp:Label>
                                       </div>
                                       <div class="col-12 col-sm-6 col-md-4 col-lg-2">
                                          <asp:Image ID="imgPresupuesto" runat="server" ImageUrl="~/Images/ic_presupuesto.ico" Height="22" Width="22" />
                                          <asp:Label ID="lblPresupuestoTitulo" runat="server" Text="Presupuesto:" Font-Bold="True"></asp:Label>
                                          <br />
                                          <asp:Label ID="lblPresupuesto" runat="server" Text=""></asp:Label>
                                       </div>
                                       <div class="col-12 col-sm-6 col-md-4 col-lg-2">
                                          <asp:Image ID="imgPrecio" runat="server" ImageUrl="~/Images/Monedas.jpg" Height="26" Width="26" />
                                          <asp:Label ID="lblImporteTitulo" runat="server" Text="Importe:" Font-Bold="True"></asp:Label>
                                          <br />
                                          <asp:Label ID="lblImporte" runat="server" Text=""></asp:Label>
                                       </div>
                                       <div class="col-12 col-sm-6 col-md-4 col-lg-2 justify-content-center align-content-end" style="margin-top:10px;">
                                          <asp:Button ID="btnVerDetalle" class="btn btn-primary" runat="server" CommandName="btnVerDetalle" CommandArgument='<%# DataBinder.Eval(Container.DataItem, "ID") %>' Text="Detalle" />
                                       </div>
                                    </div>
                                 </div>
                              </div>
                           </div>
                        </ItemTemplate>
                     </asp:Repeater>
                     <%-- Paginación--%>
                     <div  style="margin-top: 20px;">
                         <ul class="pagination justify-content-center" >
                            <li class="page-item" ID="liFirst" runat="server">
                               <asp:LinkButton class="page-link" ID="lbtnFirst" runat="server" OnClick="lbtnFirst_Click">First</asp:LinkButton>
                            </li>
                            <li class="page-item" ID="liPrevious" runat="server">
                               <asp:LinkButton class="page-link" ID="lbtnPrevious" runat="server" OnClick="lbtnPrevious_Click">&laquo;</asp:LinkButton>
                            </li> 
                            <asp:Repeater ID="rPagination" runat="server" OnItemDataBound="rPagination_ItemDataBound" OnItemCommand="rPagination_ItemCommand">
             <ItemTemplate >
                <li class="page-item" ID="liPaging" runat="server">                  
                   <asp:LinkButton class="page-link" ID="lbtnPaging" runat="server" CommandArgument='<%# Eval("PageIndex") %>' CommandName="newPage" Text='<%# Eval("PageText") %> ' > </asp:LinkButton>
                </li>                  
             </ItemTemplate>
          </asp:Repeater>
                            <li class="page-item" ID="liNext" runat="server">
                               <asp:LinkButton class="page-link" ID="lbtnNext" runat="server" OnClick="lbtnNext_Click">&raquo;</asp:LinkButton>
                            </li>
                            <li class="page-item" ID="liLast" runat="server">
                               <asp:LinkButton class="page-link" ID="lbtnLast" runat="server" OnClick="lbtnLast_Click">Last</asp:LinkButton>
                            </li>
                         </ul>
                      </div>
                  </div>
               </div>
            </div>
         </div>
      </div>
   </div>

</asp:Content>
