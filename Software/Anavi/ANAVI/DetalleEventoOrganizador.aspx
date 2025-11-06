<%@ Page Title="" Language="C#" MasterPageFile="~/Empleado.Master" AutoEventWireup="true" CodeBehind="DetalleEventoOrganizador.aspx.cs" Inherits="ANAVI.DetalleEventoOrganizador" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
   <script src="https://kit.fontawesome.com/e9be0fd633.js"></script>
   <meta name="viewport" content="width=device-width, initial-scale=1" />
   <script src="Scripts/jquery-3.3.1.min.js"></script>
   <link href="CSS/StyleSheet1.css" rel="stylesheet" />
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="cph" runat="server">

   <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    
   <%--Volver--%>
   <div class="container-fluid" style="background-color: #f5f3f0; height: auto; width: auto">
      <div class="row" style="padding: 10px 0px 10px 0px; align-content: start">
         <div class="col-12">
            <asp:LinkButton  ID="lblVolver" runat="server" OnClick="lbVolver_Click" ForeColor="#360ead" CausesValidation="False" Font-Bold="True" Font-Size="Small" Text="<< Volver a la página anterior" ></asp:LinkButton>
         </div>
      </div>
   </div>  
   <%--Contenido--%> 
   <div class="container" style="background-color: #f5f3f0; min-height:700px; margin-bottom:10px;">
      <%--Título Eventos--%>
      <div class="row">                       
         <div class="col align-baseline" style="padding-top: 0px; padding-bottom: 10px;">
            <asp:Label ID="lblEventos" runat="server" Font-Size="X-Large" Text="Eventos"></asp:Label>
         </div>
      </div>
      <%--Card--%>
      <div class="row">
         <div class="col-12">
            <div class="card" style="width: 100%; padding-top: 22px; padding-bottom: 22px; padding-left: 17px; padding-right: 17px; margin-bottom: 25px;">
               <div class="card-body">
                  <%--Titulo evento--%>
                  <div class="row justify-content-center">
                                    <div class="col-auto align-self-center">
                                       <asp:Label ID="lblEvento" runat="server" Text="Evento" Font-Bold="False" Font-Size="XX-Large" ></asp:Label>
                                    </div>
                                 </div>
                  <%--Titulo Detalle--%>
                  <div class="row">
                                    <div class="col-12">
                                       <%-- Mensaje evento realizado --%>
                                       <asp:Panel ID="pnlFinalizarEvento" runat="server">
                                          <div class="alert alert-danger" style="text-align:center" role="alert">
                                             <asp:Label ID="lblMensajeFinalizar" runat="server" Text="El evento ya debería haberse realizado. ¡Podes finalizarlo desde acá!  "></asp:Label>
                                             <asp:Button Style="margin-left:15px;" ID="btnFinalizar" class="btn btn-outline-dark" runat="server" Text="Finalizar" OnClick="btnFinalizar_Click" />
                                          </div>
                                       </asp:Panel>
                                       <asp:Label ID="lblDetalleEvento" runat="server" Text="Detalle" Font-Size="X-Large"></asp:Label>
                                       <hr style="margin-top: 5px" />
                                    </div>
                                 </div>
                  <div class="row" style="padding: 0px 0px 0px 0px">
                                    <div class="col-12">
                                       <asp:UpdatePanel ID="UpdatePanelEventosPendientes" runat="server">
                                          <ContentTemplate>
                                             <div class="container-fluid" style="background-color: #ffffff">
                                                <div class="row justify-content-left" style="padding-bottom: 3px; padding-top: 5px;">
                                                   <%--Datos del Cliente--%>
                                                   <%--Nombre--%>
                                                   <div class="col-12 col-sm-6 col-md-4 col-xl-2">
                                                      <asp:Label ID="lblTituloCliente" runat="server" Text="Cliente:" Font-Bold="True"></asp:Label>
                                                      <br />
                                                      <asp:Label ID="lblContenidoCliente" runat="server" Text=""></asp:Label>
                                                   </div>
                                                   <%--Telefono--%>
                                                   <div class="col-12 col-sm-6 col-md-4 col-xl-2">
                                                      <asp:Label ID="lblTituloTelefono" runat="server" Text="Teléfono:" Font-Bold="True"></asp:Label>
                                                      <br />
                                                      <asp:Label ID="lblContenidoTelefono" runat="server" Text=""></asp:Label>
                                                   </div>
                                                   <%--Mail--%>
                                                   <div class="col-12 col-sm-6 col-md-4 col-xl-3">
                                                      <asp:Label ID="lblTituloMail" runat="server" Text="Mail:" Font-Bold="True"></asp:Label>
                                                      <br />
                                                      <asp:Label ID="lblContenidoMail" runat="server" Text=""></asp:Label>
                                                   </div>
                                                </div>
                                                <div class="row justify-content-center">
                                                   <%--Fecha de Creacion--%>
                                                   <div class="col-12 col-sm-6 col-md-4 col-xl-2">
                                                      <asp:Image ID="imgFechaDeCreacion" runat="server" ImageUrl="~/Images/ic_calendar.ico" Height="22" Width="22" />
                                                      <asp:Label ID="lblTituloFechaDeCreacion" runat="server" Text="Fecha de Creación:" Font-Bold="True"></asp:Label>
                                                      <br />
                                                      <asp:Label ID="lblContenidoFechaDeCreacion" runat="server" Text=""></asp:Label>
                                                   </div>
                                                   <%--Fecha del Evento--%>
                                                   <div class="col-12 col-sm-6 col-md-4 col-xl-2">
                                                      <asp:Image ID="imgFechaDelEvento" runat="server" ImageUrl="~/Images/ic_calendar.ico" Height="22" Width="22" />
                                                      <asp:Label ID="lblFechaDelEvento" runat="server" Text="Fecha del Evento:" Font-Bold="True"></asp:Label>
                                                      <br />
                                                      <asp:Label ID="lblContenidoFechaDelEvento" runat="server" Text=""></asp:Label>
                                                   </div>
                                                   <%--Estado--%>
                                                   <div class="col-12 col-sm-6 col-md-4 col-xl-2">
                                                      <asp:Image ID="imgEstado" runat="server" ImageUrl="~/Images/ico_estado.ico" Height="26" Width="26" />
                                                      <asp:Label ID="lblTituloEstado" runat="server" Text="Estado:" Font-Bold="True"></asp:Label>
                                                      <br />
                                                      <asp:Label ID="lblContenidoEstado" runat="server" Text=""></asp:Label>
                                                   </div>
                                                   <%--Cantidad de Asistentes--%>
                                                   <div class="col-12 col-sm-6 col-md-4 col-xl-2">
                                                      <asp:Image ID="imgCantidadDeAsistentes" runat="server" ImageUrl="~/Images/Asistentes.jpg" Height="26" Width="26" />
                                                      <asp:Label ID="lblTituloCantidadDeAsistentes" runat="server" Text="Asistentes:" Font-Bold="True"></asp:Label>
                                                      <br />
                                                      <asp:Label ID="lblContenidoCantidadDeAsistentes" runat="server" Text=""></asp:Label>
                                                   </div>
                                                   <%--Presupuesto--%>
                                                   <div class="col-12 col-sm-6 col-md-4 col-xl-2">
                                                      <asp:Image ID="imgPresupuesto" runat="server" ImageUrl="~/Images/ic_presupuesto.ico" Height="22" Width="22" />
                                                      <asp:Label ID="lblTituloContenidoPresupuesto" runat="server" Text="Presupuesto:" Font-Bold="True"></asp:Label>
                                                      <br />
                                                      <asp:Label ID="lblContenidoPresupuesto" runat="server" Text=""></asp:Label>
                                                   </div>
                                                   <%--Importe Total--%>
                                                   <div class="col-12 col-sm-6 col-md-4 col-xl-2">
                                                      <asp:Image ID="imgPrecio" runat="server" ImageUrl="~/Images/Monedas.jpg" Height="26" Width="26" />
                                                      <asp:Label ID="lblTituloImporteTotal" runat="server" Text="Importe Total:" Font-Bold="True"></asp:Label>
                                                      <br />
                                                      <asp:Label ID="lblContenidoImporteTotal" runat="server" Text=""></asp:Label>
                                                   </div>
                                                </div>
                                             </div>
                                          </ContentTemplate>
                                       </asp:UpdatePanel>   
                                    </div>
                                 </div>
                  <div class="row" style="padding-top: 15px; padding-bottom: 5px;">
                                    <div class="col-10">
                                       <asp:Label ID="lblComentariosEvento" runat="server" Text="Comentarios" Font-Size="X-Large"></asp:Label>
                                    </div>
                                 </div>
                  <hr style="margin-top: 5px" />
                  <div class="row" style="padding: 0px 0px 0px 0px" >
                                    <div class="col-12" style="padding: 0px 0px 15px 0px" >
                                       <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                                          <ContentTemplate>
                                             <div class="container-fluid" >
                                                <div class="row justify-content-center">
                                                   <div class="col-12">
                                                      <div class="card-group rounded" style="background-color: #FFFFFF; padding: 0px 0px 0px 0px" >
                                                         <asp:TextBox class="input-group" ID="txtComentariosEvento" runat="server" TextMode="MultiLine" Height="160" ReadOnly="True" BackColor="#e3e8e5"></asp:TextBox>
                                                      </div>
                                                   </div>
                                                </div>
                                                <div class="row justify-content-center" style="padding: 0px 0px 0px 0px">
                                                  <div class="col-12" >
                                                     <div class="card-group rounded" style="background-color: #FFFFFF; padding: 0px 0px 0px 0px" >
                                                        <asp:TextBox class="input-group" ID="txtComentarioNuevoEvento" runat="server" TextMode="MultiLine" Height="90"></asp:TextBox>
                                                        <asp:RequiredFieldValidator ForeColor="Red" ID="rfvComentarioNuevoEvento" runat="server" ErrorMessage="* Completá este campo." ControlToValidate="txtComentarioNuevoEvento" ValidationGroup="ComentarionuevoEvento"></asp:RequiredFieldValidator>
                                                     </div>
                                                  </div>
                                                </div>
                                                <div class="row justify-content-end">
                                                   <div class="col-12 col-sm-auto">
                                                      <asp:Button ID="btnAgregarComentarioNuevoEvento" class="btn btn-primary" runat="server" Width="100%" Text="Agregar Comentario" OnClick="btnAgregarComentarioNuevoEvento_Click" ValidationGroup="ComentarionuevoEvento" />
                                                   </div>
                                                </div>
                                             </div>
                                          </ContentTemplate>
                                       </asp:UpdatePanel>
                                    </div>
                                 </div>
                  <div class="row" style="padding: 0px 0px 20px 0px"> 
                                    <div class="col-12" style="padding: 0px 0px 0px 0px" >
                                       <div class="container-fluid">
                                          <asp:UpdatePanel ID="UpdatePanelContratos" runat="server">
                                             <ContentTemplate>
                                                <div class="row justify-content-center" style="padding-bottom: 30px">
                                                    <div class="col-auto">
                                                        <asp:Label ID="lblContratos" runat="server" Text="Contratos" Font-Size="XX-Large"></asp:Label>
                                                    </div>
                                                </div>
                                                <div class="row justify-content-center" style="margin-bottom: 30px;">
                                                    <div class="col-12">
                                                        <div class="card-group rounded" style="background-color: #f5f3f0;">
                                                            <asp:Repeater ID="rptPanelContratos" runat="server" OnItemDataBound="RepeaterPanelContratos_ItemDataBound" OnItemCommand="RepeaterPanelContratos_ItemCommand">
                                                                <ItemTemplate>
                                                                   <div class="card text-center" style="min-width:120px;">                                                                   
                                                                      <div class="card-header text-center" style="height: 118px">
                                                                         <asp:Label ID="lblNumeroServicio" CssClass="numberCircleUnSelected" runat="server" ForeColor="White" Font-Size="Small"></asp:Label>
                                                                         <br />
                                                                         <asp:Label ID="lblTipoDeServicio" runat="server" Font-Size="X-Small" ForeColor="#360EAD"></asp:Label>
                                                                         <br />
                                                                         <asp:Button ID="btnDetalleContrato" class="btn btn-secondary" runat="server" CommandName="btnDetalleContrato" CommandArgument='<%# DataBinder.Eval(Container.DataItem, "Servicio.Tipo") %>' Text="Ver detalle" />
                                                                      </div>
                                                                      <div class="card-body">
                                                                            <div class="row justify-content-left">
                                                                                <div class="col-12">
                                                                                    <asp:Label class="badge badge-pill badge-warning" ID="lblEstado" runat="server" Text="Estado" Font-Size="Large"></asp:Label>
                                                                                </div>
                                                                            </div>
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
                                                <%--Detalle del contrato--%>
                                                <div class="row justify-content-left">
                                                    <div class="col-auto">
                                                        <asp:Label ID="lblDetalleContrato" runat="server" Text="Detalle del contrato" Font-Size="X-Large"></asp:Label>
                                                    </div>
                                                </div>
                                                <hr style="margin-top: 5px" />
                                                <div class="row" style="margin-bottom: 30px">
                                                    <div class="col-12">
                                                        <div class="row justify-content-left" style="margin-bottom: 3px">
                                                            <div class="col-auto">
                                                                <asp:Label ID="lblProveedor" runat="server" Text="Proveedor" Font-Bold="true" Font-Underline="True"></asp:Label>
                                                            </div>
                                                        </div>
                                                        <div class="row">
                                                            <%--Razón Social--%>
                                                            <div class="col-12 col-sm-6 col-md-4 col-lg-auto">
                                                               <asp:Label ID="lblRazonSocialTitulo" runat="server" Text="Razón Social:" Font-Bold="True"></asp:Label>
                                                               <br />
                                                               <asp:Label ID="lblRazonSocial" runat="server" Text=""></asp:Label>
                                                            </div>
                                                            <%--Domicilio--%>
                                                            <div class="col-12 col-sm-6 col-md-4 col-lg-auto">
                                                               <asp:Label ID="lblDomicilioTitulo" runat="server" Text="Domicilio:" Font-Bold="True"></asp:Label>
                                                               <br />
                                                               <asp:Label ID="lblDomicilio" runat="server" Text=""></asp:Label>
                                                            </div>                                             
                                                        </div>
                                                        <div class="row justify-content-left" style="margin-bottom: 3px">
                                                            <div class="col-auto">
                                                                <asp:Label ID="lblContacto" runat="server" Text="Contacto" Font-Bold="true" Font-Underline="True"></asp:Label>
                                                            </div>
                                                        </div>
                                                        <div class="row">
                                                            <div class="col-12 col-sm-6 col-md-4 col-lg-3">
                                                                <asp:Label ID="lblNombreTitulo" runat="server" Text="Nombre:" Font-Bold="true"></asp:Label>
                                                                <br />
                                                                <asp:Label ID="lblNombreContenido" runat="server" Text="Nombre"></asp:Label>
                                                            </div>
                                                            <div class="col-12 col-sm-6 col-md-4 col-lg-3">
                                                                <asp:Label ID="lblApellidoTitulo" runat="server" Text="Apellido:" Font-Bold="true"></asp:Label>
                                                                <br />
                                                                <asp:Label ID="lblApellidoContenido" runat="server" Text="Apellido"></asp:Label>
                                                            </div>
                                                            <div class="col-12 col-sm-6 col-md-4 col-lg-3">
                                                                <asp:Label ID="lblTelefonoTitulo" runat="server" Text="Telefono:" Font-Bold="true"></asp:Label>
                                                                <br />
                                                                <asp:Label ID="lblTelefonoContenido" runat="server" Text="Telefono"></asp:Label>
                                                            </div>
                                                            <div class="col-12 col-sm-6 col-md-4 col-lg-3">
                                                                <asp:Label ID="lblMailTitulo" runat="server" Text="Mail:" Font-Bold="true"></asp:Label>
                                                                <br />
                                                                <asp:Label ID="lblMailContenido" runat="server" Text="Mail"></asp:Label>
                                                            </div>
                                                        </div>
                                                        <div class="row justify-content-left" style="margin-bottom: 3px">
                                                           <div class="col-auto">
                                                              <asp:Label ID="lblCondiciones" runat="server" Text="Condiciones" Font-Bold="true" Font-Underline="True"></asp:Label>
                                                           </div>
                                                        </div>                 
                                                        <div class="row justify-content-start">
                                                            <div class="col-12 col-sm-6 col-md-4 col-lg-3">
                                                                <asp:Image ID="imgPrecioMinimo" runat="server" ImageUrl="~/Images/PrecioMinimo.JPG" Height="20" Width="20" />
                                                                <asp:Label ID="lblPrecioMinimoTitulo" runat="server" Text="Precio Mínimo:" Font-Bold="true"></asp:Label>
                                                                <br />
                                                                <asp:Label ID="lblPrecioMinimoContenido" runat="server" Text="Precio Mínimo"></asp:Label>
                                                            </div>
                                                            <div class="col-12 col-sm-6 col-md-4 col-lg-3">
                                                                <asp:Image ID="imgAsistentes" runat="server" ImageUrl="~/Images/Asistentes.jpg" />
                                                                <asp:Label ID="lblAsistentesTitulo" runat="server" Text="Asistentes:" Font-Bold="true"></asp:Label>
                                                                <br />
                                                                <asp:Label ID="lblAsistentesContenido" runat="server" Text="Asistentes"></asp:Label>
                                                            </div>
                                                            <div class="col-12 col-sm-6 col-md-4 col-lg-3">
                                                                <asp:Image ID="imgPrecioFinal" runat="server" ImageUrl="~/Images/Monedas.jpg" />
                                                                <asp:Label ID="lblPrecioFinalTitulo" runat="server" Text="Precio Final:" Font-Bold="true"></asp:Label>
                                                                <br />
                                                                <asp:Label ID="lblPrecioFinalContenido" runat="server" Text="Precio Final"></asp:Label>
                                                            </div>
                                                        </div>
                                                    </div>
                                                </div>
                                                <%--Comentarios del contrato--%>
                                                <div class="row justify-content-left">
                                                   <div class="col-auto">
                                                      <asp:Label ID="lblComentariosContrato" runat="server" Text="Comentarios del contrato" Font-Size="X-Large"></asp:Label>
                                                   </div>
                                                </div>
                                                <hr style="margin-top: 5px;" />  
                                                <div class="row" style="margin-bottom: 0px">
                                                   <div class="col-12">
                                                      <div class="card-group rounded" style="background-color: #FFFFFF; padding: 0px 0px 0px 0px" >
                                                         <asp:TextBox class="input-group" ID="txtComentariosContrato" runat="server" TextMode="MultiLine" Height="160" ReadOnly="True" BackColor="#e3e8e5"></asp:TextBox>
                                                      </div>                                                      
                                                   </div>
                                                </div>                                                
                                                <div class="row">
                                                   <div class="col-12">                   
                                                      <div class="card-group rounded" style="background-color: #FFFFFF; padding: 0px 0px 0px 0px" >
                                                         <asp:TextBox class="input-group" ID="txtComentarioNuevoContrato" runat="server" TextMode="MultiLine" Height="90"></asp:TextBox>
                                                         <asp:RequiredFieldValidator ForeColor="Red" ID="rfvComentarioNuevoContrato" runat="server" ErrorMessage="* Completá este campo." ControlToValidate="txtComentarioNuevoContrato" ValidationGroup="ComentarionuevoContrato"></asp:RequiredFieldValidator>
                                                      </div>
                                                   </div>
                                                </div>
                                                <div class="row justify-content-end">
                                                   <div class="col-12 col-sm-auto">
                                                      <asp:Button ID="btnAgregarComentarioNuevoContrato" class="btn btn-primary" runat="server" Text="Agregar Comentario" OnClick="btnAgregarComentarioNuevoContrato_Click" ValidationGroup="ComentarionuevoContrato" Width="100%" />
                                                   </div>
                                                </div>                                        
                                            </ContentTemplate>
                                          </asp:UpdatePanel>
                                       </div>
                                    </div>
                                 </div> 
               </div>
            </div>
         </div>
      </div>      
   </div>

</asp:Content>
