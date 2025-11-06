<%@ Page Title="" Language="C#" MasterPageFile="~/PrincipalClienteM.Master" AutoEventWireup="true" CodeBehind="ConfirmarEvento.aspx.cs" Inherits="ANAVI.ConfirmarEvento" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

    <link href="CSS/StyleSheet1.css" rel="stylesheet" />
    <script src="Scripts/jquery-3.3.1.min.js"></script>

</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="cph" runat="server">

   <%--Volver--%>
   <div class="container-fluid" style="background-color: #f5f3f0; height: auto; width: auto">
      <div class="row" style="padding: 10px 0px 10px 0px; align-content: start">
         <div class="col-12">
            <asp:LinkButton ID="lblVolver" runat="server" ForeColor="#360ead" CausesValidation="False" Font-Bold="True" Font-Size="Small" Text="<< Volver a la página anterior" OnClick="lblVolver_Click"></asp:LinkButton>
         </div>
      </div>
   </div>
   <%--Card--%>
   <div class="container-fluid" style="background-color: #f5f3f0; height: auto; width: auto">
      <div class="row">
         <div class="col">
            <asp:Label ID="lblYaCasiEstas" runat="server" Font-Size="Larger" Text="¡Ya casi estás! Revisá tus datos y finalizá tu compra"></asp:Label>
         </div>
      </div>
      <div class="row justify-content-md-center" style="padding-top: 22px; padding-bottom: 22px">
         <div class="col col-lg-11" style="clip: rect(22px, auto, auto, auto)">
            <%-- Requisitos del cliente --%>
            <div class="card rounded h-10" style="width: auto; height: auto; background-color: #FFFFFF;margin-bottom: 15px">
               <div class="card-body">
                  <div class="container-fluid">
                     <%-- Título detalle evento --%>
                     <div class="row">
                        <div class="col-12" style="padding-left:0px; padding-right:0px; padding-top: 5px; padding-bottom: 0px;">
                           <asp:Label ID="lblTituloDetalle" runat="server" Text="Detalle del evento" Font-Size="Large"></asp:Label>
                           <hr style="margin-top: 5px" />
                        </div>
                     </div>
                     <%-- Requisitos del cliente --%>
                     <div class="row">
                        <div class="col-sm-auto" style="padding-left: 0px">
                           <asp:Label ID="lblTituloFechaEvento" runat="server" Text="Fecha del evento" Font-Size="Small" Font-Bold="True" ForeColor="#360ead"></asp:Label>
                           <br />
                           <asp:Image ID="imgFecha" runat="server" Width="23px" Height="23px" ImageUrl="~/Images/ic_calendar.ico" />
                           <asp:Label ID="lblFechaEvento" runat="server" Text="" Font-Bold="True"></asp:Label>
                           <br />
                           <asp:Label ID="lblCantidadAsistentesTitulo" runat="server" Text="Cantidad de asistentes" Font-Size="Small" Font-Bold="True" ForeColor="#360ead"></asp:Label>
                           <br />
                           <asp:Image ID="imgCantidadAsistentes" runat="server" Width="29px" Height="29px" ImageUrl="~/Images/Asistentes.jpg" />
                           <asp:Label ID="lblCantidadAsistentes" runat="server" Text="" Font-Bold="True"></asp:Label>
                           <br />
                           <asp:Label ID="lblPresupuestoTitulo" runat="server" Text="Presupuesto" Font-Size="Small" Font-Bold="True" ForeColor="#360ead"></asp:Label>
                           <br />
                           <asp:Image ID="imgPresupuesto" runat="server" Width="27px" Height="27px" ImageUrl="~/Images/ic_presupuesto.ico" />
                           <asp:Label ID="lblPresupuesto" runat="server" Text="" Font-Bold="True"></asp:Label>
                        </div>
                     </div>
                  </div>
               </div>
            </div>           
            <%-- Servicios contratados --%>
            <div class="card rounded h-10" style="width: auto; height: auto; background-color: #FFFFFF; margin-bottom: 15px">
               <div class="card-body">
                  <div class="container-fluid">
                     <%-- Título servicios contratados --%>
                     <div class="row">
                        <div class="col-12" style="padding-left:0px; padding-right:0px; padding-top: 15px; padding-bottom: 10px;">
                           <asp:Label ID="lblServiciosContratados" runat="server" Text="Servicios contratados" Font-Size="Large"></asp:Label>
                           <hr style="margin-top: 5px" />
                        </div>
                     </div>
                     <div class="container-fluid">
                        <div class="row justify-content-center">
                           <div class="col-10">
                              <div class="card-group rounded" style="background-color: #f5f3f0;">
                                 <asp:Repeater ID="rptPanelServicios" runat="server" OnItemDataBound="RepeaterPanelServicios_ItemDataBound">
                                    <ItemTemplate>
                                       <div class="card text-center">
                                          <div class="card-header text-center">
                                             <asp:Label ID="lblNumeroServicio" CssClass="numberCircleUnSelected" runat="server" ForeColor="White" Font-Size="Small"></asp:Label>
                                             <br />
                                             <asp:Label ID="lblTipoDeServicio" runat="server" Font-Size="X-Small" ForeColor="#360EAD"></asp:Label>
                                          </div>
                                          <div class="card-body">
                                             <br />
                                             <asp:Label ID="lblNombreServicio" runat="server" Font-Size="Medium" Font-Bold="True" Height="45"></asp:Label>
                                             <br />
                                             <asp:Image ID="imgPrecio" runat="server" ImageUrl="~/Images/Monedas.jpg" />
                                             <asp:Label ID="lblPrecioServicioTitulo" runat="server" Font-Size="Small" Text="Precio: "></asp:Label>
                                             <asp:Label ID="lblPrecioServicio" runat="server" Font-Size="Small"></asp:Label>
                                             <br />
                                             <asp:Image ID="imgCapacidad" runat="server" ImageUrl="~/Images/Asistentes.jpg" />
                                             <asp:Label ID="lblCapacidadTitulo" runat="server" Font-Size="Small" Text="Capacidad:"></asp:Label>
                                             <asp:Label ID="lblCapacidad" runat="server" Font-Size="Small"></asp:Label>
                                          </div>
                                       </div>
                                    </ItemTemplate>
                                 </asp:Repeater>
                              </div>
                           </div>
                        </div>
                     </div>
                  </div>
               </div>
            </div>            
            <%-- Comentarios --%>
            <div class="card rounded h-10" style="width: auto; height: auto; background-color: #FFFFFF; margin-bottom: 15px">
               <div class="card-body">
                  <div class="container-fluid">
                     <%-- Título comentarios --%>
                     <div class="row">
                        <div class="col-12" style="padding-left:0px; padding-right:0px; padding-top: 15px; padding-bottom: 10px;">
                           <asp:Label ID="lblComentarios" runat="server" Text="Comentarios" Font-Size="Large"></asp:Label>
                           <hr style="margin-top: 5px" />
                        </div>
                     </div>
                     <div class="row">
                        <div class="col-12" style="padding: 0px">
                           <div class="container-fluid" style="padding: 0px">
                              <div class="row justify-content-center">
                                 <div class="col-12">
                                    <div class="card-group rounded" style="background-color: #FFFFFF;">
                                       <asp:TextBox class="input-group" ID="txtComentarios" runat="server" TextMode="MultiLine" Height="200"></asp:TextBox>
                                       <asp:RequiredFieldValidator ID="rfvComentarios" runat="server" ErrorMessage="RequiredFieldValidator" ForeColor="Red" ControlToValidate="txtComentarios" Text="* Ingresá tus comentarios. Cualquier aclaración, preferencia o especificación nos ayudará a brindarte un mejor servicio." Style="background-color: #FFFFFF;"></asp:RequiredFieldValidator>
                                    </div>
                                 </div>
                              </div>
                           </div>
                        </div>
                     </div>
                  </div>
               </div>
            </div>                      
            <%-- Confirmación --%>
            <div class="container-fluid">
               <%-- Importe Total --%>
               <div class="row justify-content-end">
                        <div class="col-auto" style="margin-top:15px;" >
                            <asp:Label ID="lbImporteTotal" runat="server" Text="TOTAL: $" Font-Size="Large" Font-Bold="True"></asp:Label>
                        </div>
                    </div>
               <%-- Boton de confirmación --%>
               <div class="row justify-content-end">
                  <div class="col-auto" style="margin-top:15px;">
                     <asp:Button class="rounded-pill btn btn-lg" ID="btnConfirmarEvento" runat="server" Text="Confirmar Evento" OnClick="GenerarEvento" BackColor="#f05f37" ForeColor="White" BorderStyle="None" Font-Bold="True" Font-Size="Medium" />
                  </div>
               </div>
            </div>
         </div>
      </div>
   </div>

</asp:Content>
