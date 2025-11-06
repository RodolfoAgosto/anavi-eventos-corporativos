<%@ Page Language="C#" MasterPageFile="~/PrincipalClienteM.Master" AutoEventWireup="true" CodeBehind="DetalleEventoCliente.aspx.cs" Inherits="ANAVI.DetalleEventoCliente1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

    <script src="https://kit.fontawesome.com/e9be0fd633.js"></script>
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <script src="Scripts/jquery-3.3.1.min.js"></script>
    <link href="CSS/StyleSheet1.css" rel="stylesheet" />

</asp:Content>

   <asp:Content ID="Content2" ContentPlaceHolderID="cph" runat="server">

      <style type="text/css">
          .empty {
              color: #CCCCCC;
              width: 23px;
              height: 23px;
          }

          .filled {
              color: #FF9900;
              width: 23px;
              height: 23px;
          }

          .star {
              color: #4cff00;
              width: 23px;
              height: 23px;
          }

          .fa {
              font-size: 19px;
          }
      </style>

      <asp:ScriptManager ID="asm" runat="server" />
       
      <%--Volver--%>
      <div class="container-fluid" style="background-color: #f5f3f0; height: auto; width: auto">
         <div class="row" style="padding: 10px 0px 10px 0px; align-content: start">
            <div class="col-12">
               <asp:LinkButton ID="lblVolver" runat="server" PostBackUrl="~/MisEventosCliente.aspx" ForeColor="#360ead" CausesValidation="False" Font-Bold="True" Font-Size="Small" Text="<< Volver a la página anterior"></asp:LinkButton>
            </div>
         </div>
      </div>
      <%--Card--%>
      <div class="container-fluid" style="background-color: #f5f3f0; min-height:700px;">
         <div class="row justify-content-md-center" style="padding-top: 0px; padding-bottom: 22px">
            <div class="col col-lg-11" style="clip: rect(22px, auto, auto, auto)">
               <div class="card" style="margin-bottom:30px;">
                  <div class="card-body">
                     <div class="container-fluid">
                        <asp:Panel ID="pnlMensajeCalificar" runat="server">
                           <div class="alert alert-danger alert-dismissible fade show" role="alert">
                              <strong>¡El evento ha sido realizado!</strong>
                                 Podes calificar el evento y los servicios individuales por separado. Esto nos ayuda a mejorar la calidad del servicio.
                              <button type="button" class="close" data-dismiss="alert" aria-label="Close">
                                 <span aria-hidden="true">&times;</span>
                              </button>
                           </div>
                        </asp:Panel>
                        <%-- Detalle --%>
                        <div class="row">
                           <div class="col-12" style="padding-left:0px; padding-right:0px; padding-top: 5px; padding-bottom: 0px;">
                              <asp:Label ID="lblDetalle" runat="server" Text="Detalle" Font-Size="Large"></asp:Label>
                              <hr style="margin-top: 5px" />
                           </div>
                        </div>
                        <div class="row justify-content-center" style="padding-bottom: 15px">
                           <div class="col-12 col-md-6 col-lg-auto">
                              <asp:Image ID="imgFechaDelEvento" runat="server" ImageUrl="~/Images/ic_calendar.ico" Height="22" Width="22" />
                              <asp:Label ID="lblFechaDelEventoTitulo" runat="server" Text="Fecha del Evento:" Font-Bold="True"></asp:Label>
                              <br />
                              <asp:Label ID="lblFechaDelEvento" runat="server" Text=""></asp:Label>
                           </div>
                           <div class="col-12 col-md-6 col-lg-auto justify-content-center">
                                    <asp:Image ID="imgEstado" runat="server" ImageUrl="~/Images/ico_estado.ico" Height="26" Width="26" />
                                    <asp:Label ID="lblEstadoTitulo" runat="server" Text="Estado:" Font-Bold="True"></asp:Label>
                                    <br />
                                    <asp:Label ID="lblEstado" runat="server"></asp:Label>
                                </div>
                           <div class="col-12 col-md-6 col-lg-auto">
                              <asp:Image ID="imgCantidadDeAsistentes" runat="server" ImageUrl="~/Images/Asistentes.jpg" Height="26" Width="26" />
                              <asp:Label ID="lblCantidadDeAsistentesTitulo" runat="server" Text="Asistentes:" Font-Bold="True"></asp:Label>
                              <br />
                              <asp:Label ID="lblCantidadDeAsistentes" runat="server"></asp:Label>
                           </div>
                           <div class="col-12 col-md-6 col-lg-auto">
                              <asp:Image ID="imgPresupuesto" runat="server" ImageUrl="~/Images/ic_presupuesto.ico" Height="22" Width="22" />
                              <asp:Label ID="lblPresupuestoTitulo" runat="server" Text="Presupuesto:" Font-Bold="True"></asp:Label>
                              <br />
                              <asp:Label ID="lblPresupuesto" runat="server" Text=""></asp:Label>
                           </div>
                           <div class="col-12 col-md-6 col-lg-auto">
                              <asp:Image ID="imgPrecio" runat="server" ImageUrl="~/Images/Monedas.jpg" Height="26" Width="26" />
                              <asp:Label ID="lblImporteTitulo" runat="server" Text="Importe:" Font-Bold="True"></asp:Label>
                              <br />
                              <asp:Label ID="lblImporte" runat="server" Text=""></asp:Label>
                           </div>
                           <div class="col-12 col-md-6 col-lg-auto justify-content-center">
                              <asp:Button ID="btnAprobarEvento" class="btn btn-primary" runat="server" Text="APROBAR" Visible="false" OnClick="btnAprobarEvento_Click" />
                              <asp:Button ID="btnCancelarEvento" class="btn btn-primary" runat="server" Text="CANCELAR" Visible="false" OnClick="btnCancelarEvento_Click" />
                              <asp:Panel ID="pnlEventoConfirmado" runat="server">
                                 <asp:Label ID="lblConfirmado" runat="server" Text="Confirmado" ForeColor="#3C9144" Font-Bold="True" Font-Size="X-Large"></asp:Label>
                                 <asp:Label ID="lblImagenConfirmado" runat="server" ForeColor="#3c9144">
                                 <svg xmlns="http://www.w3.org/2000/svg" width="25" height="25" fill="currentColor" class="bi bi-check-circle" viewBox="0 0 16 16">
                                    <path d="M8 15A7 7 0 1 1 8 1a7 7 0 0 1 0 14zm0 1A8 8 0 1 0 8 0a8 8 0 0 0 0 16z" />
                                    <path d="M10.97 4.97a.235.235 0 0 0-.02.022L7.477 9.417 5.384 7.323a.75.75 0 0 0-1.06 1.06L6.97 11.03a.75.75 0 0 0 1.079-.02l3.992-4.99a.75.75 0 0 0-1.071-1.05z" />
                                 </svg>
                              </asp:Label>
                              </asp:Panel>
                              <asp:Panel ID="pnlEventoEventoCerrado" Visible="false" runat="server" Style="margin-bottom: 10px;">
                                 <asp:Label class="badge badge-pill badge-secondary" ID="lblMensajeEventoCerrado" runat="server" Text="Cerrado" Font-Size="Large"></asp:Label>
                                 <br />
                                 <br />
                                 <ajaxToolkit:Rating HorizontalAlign="Center" ID="ratingEvento" runat="server" ReadOnly="true" MaxRating="5" EmptyStarCssClass="fa fa-star empty" FilledStarCssClass="fa fa-star filled" StarCssClass="fa fa-star" WaitingStarCssClass="fa fa-star" CurrentRating="0" BehaviorID="RatingBehavior1" ValidateRequestMode="Enabled" />
                              </asp:Panel>        
                              <asp:Button ID="btnCalificarEvento" class="btn btn-warning" runat="server" Text="Calificar" OnClick="btnCalificarEvento_Click" />
                           </div>
                        </div>                       
                        <%-- Contratos --%>
                        <div class="row">
                           <div class="col-12" style="padding-left:0px; padding-right:0px; padding-top: 5px; padding-bottom: 0px;">
                              <asp:Label ID="lblContratos" runat="server" Text="Contratos" Font-Size="Large"></asp:Label>
                              <hr style="margin-top: 5px" />
                           </div>
                        </div>
                        <div class="row justify-content-center" style="padding-bottom: 15px">
                           <div class="col-12" style="padding-left: 0px; padding-right: 0px">
                              <div class="card-group rounded" style="background-color: #f5f3f0;">
                                 <asp:Repeater ID="rptPanelContratos" runat="server" OnItemDataBound="RepeaterPanelContratos_ItemDataBound" OnItemCommand="rptPanelContratos_ItemCommand">
                                    <ItemTemplate>
                                       <div class="card text-center" style="min-width:216px;">
                                          <div class="card-header text-center">
                                             <asp:Image ID="imgDeAcuerdo" runat="server" ImageUrl="~/Images/ic_deacuerdo.png" Visible="false" Height="20" Width="20" />
                                             <asp:Label ID="lblNumeroServicio" CssClass="numberCircleUnSelected" runat="server" ForeColor="White" Font-Size="Small"></asp:Label>
                                             <br />
                                             <asp:Label ID="lblTipoDeServicio" runat="server" Font-Size="X-Small" ForeColor="#360EAD"></asp:Label>
                                          </div>
                                          <div class="card-body">
                                             <asp:Panel ID="pnlEventoConfirmado" runat="server" Style="margin-bottom: 0px;">
                                                <button type="button" class="btn btn-success" style="font-size: medium; margin-right: 2px; margin-left: 2px; margin-top: 1px; margin-bottom: 0px; width: 160px;">
                                                   Confirmado
                                                   <svg xmlns="http://www.w3.org/2000/svg" width="25" height="25" fill="currentColor" class="bi bi-check-circle" viewBox="0 0 16 16">
                                                      <path d="M8 15A7 7 0 1 1 8 1a7 7 0 0 1 0 14zm0 1A8 8 0 1 0 8 0a8 8 0 0 0 0 16z" />
                                                      <path d="M10.97 4.97a.235.235 0 0 0-.02.022L7.477 9.417 5.384 7.323a.75.75 0 0 0-1.06 1.06L6.97 11.03a.75.75 0 0 0 1.079-.02l3.992-4.99a.75.75 0 0 0-1.071-1.05z" />
                                                   </svg>
                                                </button>
                                             </asp:Panel>
                                             <asp:Panel ID="pnlEventoRechazado" Visible="false" runat="server" Style="margin-bottom: 10px;">
                                                <asp:Label class="badge badge-pill badge-danger" ID="lbEstado" runat="server" Text="Rechazado" Font-Size="Large"></asp:Label>
                                                <br />
                                             </asp:Panel>
                                             <asp:Panel ID="pnlEventoContratoCerrado" Visible="false" runat="server" Style="margin-bottom: 10px;">
                                                <div class="container align-content-center">
                                                   <div class="row justify-content-md-center"">
                                                      <div class="col-12">
                                                         <asp:Label class="badge badge-pill badge-secondary" ID="lblMensajeCerrado" runat="server" Text="Cerrado" Font-Size="Large"></asp:Label>
                                                      </div>
                                                   </div>
                                                   <div class="row justify-content-md-center" style="text-align: center; margin: 14px 0px 0px 12px">
                                                      <div class="col-auto justify-content-md-center">
                                                         <ajaxToolkit:Rating HorizontalAlign="Center" ID="rating" ReadOnly="true" runat="server" MaxRating="5" EmptyStarCssClass="fa fa-star empty" FilledStarCssClass="fa fa-star filled" StarCssClass="fa fa-star" WaitingStarCssClass="fa fa-star" CurrentRating="0" BehaviorID="RatingBehavior1" ValidateRequestMode="Enabled" />
                                                      </div>
                                                   </div>
                                                </div>
                                             </asp:Panel>
                                             <asp:Button class="btn btn-secondary" CommandName="btnCambiarProveedor" CommandArgument='<%# DataBinder.Eval(Container.DataItem, "ID") %>' ID="btnCambiarProveedor" runat="server" Text="Cambiar proveedor" Width="173px" Style="margin-bottom: 25px;" />
                                             <asp:Button class="btn btn-warning" CommandName="btnCalificarContrato" CommandArgument='<%# DataBinder.Eval(Container.DataItem, "ID") %>' ID="btnCalificarContrato" runat="server" Text="Calificar" Width="173px" Style="margin-bottom: 25px;" />
                                             <br />
                                             <asp:Panel ID="pnlAprobarContrato" Visible="false" runat="server">
                                                <asp:Button class="btn btn-primary" CommandName="btnAprobarContrato" CommandArgument='<%# DataBinder.Eval(Container.DataItem, "ID") %>' ID="btnAprobarContrato" runat="server" Text="Aprobar" Width="158px" Style="margin-bottom: 25px;" />
                                                <br />
                                             </asp:Panel>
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
                        <%-- Comentarios --%>
                        <div class="row">
                           <div class="col-12" style="padding-left:0px; padding-right:0px; padding-top: 5px; padding-bottom: 0px;">
                              <asp:Label ID="lblComentarios" runat="server" Text="Comentarios" Font-Size="Large"></asp:Label>
                              <hr style="margin-top: 5px" />
                           </div>
                        </div>
                        <div class="row justify-content-center">
                           <div class="col-12" style="padding-left: 0px; padding-right: 0px">
                              <div class="card-group rounded" style="background-color: #FFFFFF;">
                                 <asp:TextBox class="input-group" ID="txtComentario" runat="server" TextMode="MultiLine" Height="250" ReadOnly="True" BackColor="#e3e8e5"></asp:TextBox>
                              </div>
                           </div>
                        </div>
                        <div class="row justify-content-center">
                           <div class="col-12" style="padding-left: 0px; padding-right: 0px">
                              <div class="card-group rounded" style="background-color: #FFFFFF;">
                                 <asp:TextBox class="input-group" ID="txtComentarioNuevo" runat="server" TextMode="MultiLine" Height="150"></asp:TextBox>
                                 <asp:RequiredFieldValidator ForeColor="Red" ID="rfvComentarioNuevo" runat="server" ErrorMessage="* Completá este campo." ControlToValidate="txtComentarioNuevo" ValidationGroup="ComentarioNuevo"></asp:RequiredFieldValidator>
                              </div>
                           </div>
                        </div>
                        <div class="row justify-content-end" style="padding-left: 0px; margin-top:20px; margin-bottom:20px;">
                           <div class="col-auto" style="padding-right: 0px">
                              <asp:Button ID="btnAgregarComentarioNuevo" class="btn btn-primary" runat="server" Text="Agregar Comentario" ValidationGroup="ComentarioNuevo" OnClick="btnAgregarComentarioNuevo_Click" />
                           </div>
                        </div>                                                              
                     </div>
                  </div>               
               </div>
            </div>            
         </div>
      </div>
 
   </asp:Content>
