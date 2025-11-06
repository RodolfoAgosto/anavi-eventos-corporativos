<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Inicio.aspx.cs" Inherits="ANAVI.Inicio" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">

   <head runat="server">

        <title>ANAVI - Eventos Corporativos</title>

        <meta http-equiv="Content-Type" content="text/html; charset=utf-8 width=device-width, initial-scale=1, shrink-to-fit=no" />

        <link rel="stylesheet" href="Content/bootstrap.min.css" />
        <link href="Content/bootstrap.min.css" rel="stylesheet" />
        <link href="Content/sweetalert.css" rel="stylesheet" />
        <link rel="icon" href="Images/AnaviLogoM.png" />

        <script src="Scripts/jquery-3.3.1.min.js"></script>
        <script src="Scripts/popper.min.js"></script>
        <script src="Scripts/bootstrap.min.js"></script>
        <script src="Scripts/sweetalert.min.js" type="text/javascript"></script>

    </head>

   <body>

      <form id="frmPrincipal" runat="server">
         <div class="container-fluid">
            <%--Encabezado--%>
            <div class="row justify-content-between" style="padding-top:6px;">
               <div class="col-12 col-sm-auto justify-content-center">
                  <div class="row">
                     <%--Firma de Marca--%>
                     <div class="col justify-content-center">
                        <div class="row justify-content-center">
                           <div class="col-auto" style="padding-right: 0px;">
                              <asp:ImageButton Style="padding-right: 0px;" ID="ibtnLogoAnavi" runat="server" src="Images/AnaviLogoM.png" Height="40" Width="40" Text="Anavi Eventos" OnClick="ibtnLogoAnavi_Click" />
                           </div>
                           <div class="col-auto align-self-start" style="padding-left:4px;">
                              <asp:Label ID="lblLogo" Style="padding-left: 0px; margin-left: 0px;" runat="server" Text="Anavi Eventos" Font-Bold="True" Font-Size="XX-Large" Font-Names="Roboto" ForeColor="#360ead" ></asp:Label>
                           </div> 
                        </div>
                     </div>
                  </div>
               </div>
               <div class="col-12 col-sm-auto">
                  <div class="row">
                     <%--Iniciar Sesión--%>
                     <div class="col-12 col-sm-auto">
                        <div class="row justify-content-center">
                          <div class="col-auto align-self-center" style="padding-right: 0px;">
                             <asp:ImageButton Style="padding-right: 0px;" ID="ibtnIniciarSesion" runat="server" src="Images/IniciarSesion.png" Height="23" Width="23" OnClick="btnIniciarSesion_Click" />
                          </div>
                          <div class="col-auto align-self-center" style="padding-left: 0px; vertical-align: middle; text-align: center">
                             <asp:LinkButton ID="lbtnIniciarSesion" runat="server" Style="padding-left: 4px;" ForeColor="#666666" Text="Iniciar Sesión" PostBackUrl="LogIn.aspx" class="btn btn-link" />
                          </div> 
                       </div>
                     </div>
                     <%--Idioma--%>
                     <div class="col-12 col-sm-auto">
                        <div class="row justify-content-center">
                           <div class="col-auto align-self-center" style="padding-right: 0px; margin-bottom: 9px;">
                              <asp:Image Style="padding-right: 0px;" ID="imgIdioma" runat="server" src="Images/Idioma.png" Height="19" Width="19" Text="Anavi Eventos" Font-Bold="True" Font-Size="XX-Large" Font-Names="Mistral" ForeColor="#360ead" />
                           </div>
                           <div class="col-auto align-self-center" style="padding-left: 0px; text-align: start">
                              <asp:DropDownList ID="ddlIdioma" runat="server" class="btn btn-link" Style="padding-left: 0px;" ForeColor="#666666" AutoPostBack="True"></asp:DropDownList>
                           </div>  
                        </div>
                     </div>
                     <%--Ayuda--%>
                     <div class="col-12 col-sm-auto">
                        <div class="row justify-content-center">
                           <div class="col-auto align-self-center" style="padding-right: 0px;">
                              <asp:ImageButton Style="padding-right: 0px;" ID="ibtnyuda" runat="server" src="Images/Ayuda.png" Height="19" Width="19"  />
                           </div>
                           <div class="col-auto align-self-center" style="padding-left: 0px; vertical-align: middle; text-align: center">
                              <asp:LinkButton ID="lbtnAyuda" runat="server" Style="padding-left: 4px;" ForeColor="#666666" Text="Ayuda" class="btn btn-link" />
                           </div> 
                        </div>
                      </div>
                  </div>
               </div>               
            </div>            
            <%--Carrusel--%>
            <div class="row">
               <div id="carouselCaptions" class="carousel slide" data-ride="carousel" style="width: 100%; height: 100%;">
                  <ol class="carousel-indicators">
                     <li data-target="#carouselCaptions" data-slide-to="0" class="active"></li>
                     <li data-target="#carouselCaptions" data-slide-to="1"></li>
                     <li data-target="#carouselCaptions" data-slide-to="2"></li>
                  </ol>
                  <div class="carousel-inner">
                     <div class="carousel-item active">
                        <img src="Images/Inicio-Imagen1.jpg" class="d-block w-100" style="height: 530px;" alt="..." />
                        <div class="carousel-caption d-none d-md-block">
                           <div style="background-color: black; opacity: 0.4">
                              <asp:Label ID="lblAdaptabilidad" runat="server" Font-Size="Larger" Font-Bold="true" Text="Adaptabilidad"></asp:Label>
                              <br />
                              <asp:Label ID="lblDescripcionAdaptabilidad" runat="server" Font-Size="Medium" Text="Seleccioná los servicios que mejor se adapten a los requerimientos de tu organización."></asp:Label>
                           </div>
                        </div>
                     </div>
                     <div class="carousel-item">
                        <img src="Images/Inicio-Imagen2.jpg" class="d-block w-100" style="height: 530px;" alt="..." />
                        <div class="carousel-caption d-none d-md-block">
                           <div style="background-color: black; opacity: 0.4">
                              <asp:Label ID="lblVariedad" runat="server" Font-Size="Larger" Font-Bold="true" Text="Variedad"></asp:Label>
                              <br />
                              <asp:Label ID="lblDescripcionVariedad" runat="server" Font-Size="Medium" Text="Compará diferentes alternativas entre cientos de proveedores calificados."></asp:Label>
                           </div>
                        </div>
                     </div>
                     <div class="carousel-item">
                        <img src="Images/Inicio-Imagen3.jpg" class="d-block w-100" style="height: 530px;" alt="..." />
                        <div class="carousel-caption d-none d-md-block">
                           <div style="background-color: black; opacity: 0.4">
                              <asp:Label ID="lblTrazabilidad" runat="server" Font-Size="Larger" Font-Bold="true" Text="Trazabilidad"></asp:Label>
                              <br />
                           <asp:Label ID="lblDescripcionTrazabilidad" runat="server" Font-Size="Medium" Text="Podés ver el avance de tu evento y realizar un seguimiento en línea."></asp:Label>
                        </div>
                        </div>
                     </div>
                  </div>
                  <button class="carousel-control-prev" type="button" data-target="#carouselCaptions" data-slide="prev">
                     <span class="carousel-control-prev-icon" aria-hidden="true"></span>
                     <span class="sr-only">Previous</span>
                  </button>
                  <button class="carousel-control-next" type="button" data-target="#carouselCaptions" data-slide="next">
                     <span class="carousel-control-next-icon" aria-hidden="true"></span>
                     <span class="sr-only">Next</span>
                  </button>
               </div>
            </div>
            <%--Reputación--%>
            <div class="row align-content-center justify-content-around" style="padding-top:25px; padding-bottom:25px; min-height: 145px;">
               <div class="col-12 col-sm-6 col-xl-auto justify-content-center align-items-center" style="padding-right: 0px; padding-top:13px; padding-bottom:13px;">
                  <div class="row align-content-center;" style="text-align:center; padding-left:25px; padding-right:25px;">
                     <asp:Image ID="imgClientesRegistrados" runat="server" Style="padding-right: 4px;" src="Images/Clientes.png" Height="35" Width="35" />
                     <asp:Label ID="lblClientesRegistrados" Height="31px" runat="server" Text="Más de 1.000 clientes registrados" Font-Bold="True" CssClass="align-content-center"></asp:Label>
                  </div>
               </div>
               <div class="col-12 col-sm-6 col-xl-auto" style="padding-right: 0px; padding-top:13px; padding-bottom:13px;">
                  <div class="row align-content-center;" style="text-align:center; padding-left:25px; padding-right:25px;">
                     <asp:Image ID="imgOpinionesDeClientes" runat="server" Style="padding-right: 4px;" src="Images/Opiniones.png" Height="35" Width="35" />
                     <asp:Label ID="lblOpinionesDeClientes" runat="server" Text="Más de 8.000 opiniones de clientes" Font-Bold="true"></asp:Label>
                  </div>
               </div>
               <div class="col-12 col-sm-6 col-xl-auto" style="padding-right: 0px; padding-top:13px; padding-bottom:13px;">
                  <div class="row align-content-center;" style="text-align:center; padding-left:25px; padding-right:25px;">
                     <asp:Image ID="imgProveedores" runat="server" Style="padding-right: 4px;"  src="Images/Proveedores.png" Height="35" Width="35" />
                     <asp:Label ID="lblProveedores" runat="server" Text="Más de 600 proveedores" Font-Bold="true"></asp:Label>
                  </div>
               </div>
               <div class="col-12 col-sm-6 col-xl-auto" style="padding-right: 0px; padding-top:13px; padding-bottom:13px;">
                  <div class="row align-content-center;" style="text-align:center; padding-left:25px; padding-right:25px;">
                     <asp:Image ID="imgEventosRealizados" runat="server" Style="padding-right: 4px;"  src="Images/Eventos.png" Height="35" Width="35" />
                     <asp:Label ID="lblEventosRealizados" runat="server" Text="Más de 200 eventos realizados cada año" Font-Bold="true"></asp:Label>
                  </div>
               </div>
            </div>
            <%--Resúmen del servicio--%>
            <div class="row align-content-center" style="background-color: #f5f3f0;">
               <div class="col">
                  <div class="container-fluid" style="background-color: #f5f3f0; height: auto; width: auto">
                     <div class="row" style="padding-top: 22px">
                        <div class="col">
                           <asp:Label ID="lblTituloResumen" runat="server" Font-Size="X-Large" Text="Solicita en Anavi todo para tu evento" Font-Bold="False"></asp:Label>
                        </div>
                     </div>
                     <div class="row justify-content-center" style="padding-top: 7px; padding-bottom: 32px">
                        <div class="col-12 col-md align-content-center">
                           <div class="card" style="height: 100%; margin-top:15px;">
                              <img src="Images/ComoContratar.jpg" class="card-img-top" alt="..." style="height: 280px" />
                              <div class="card-body">
                                 <asp:Label ID="lblResumen1Titulo" class="card-title" runat="server" Font-Size="Larger" Font-Bold="true" Text="¿Cómo contratar en Anavi?"></asp:Label>
                                 <br />
                                 <br />
                                 <asp:Label ID="lblResumen1Contenido" class="card-text" runat="server" Text="En Anavi podés contratar todo para tus eventos muy fácilmente. Primero, ingresá la información de tu evento en el buscador. Compará entre cientos de opciones y elegí la que más te guste desde el botón Comprar. ¡Aprovechá los servicios de Anavi! Por último, tocá nuevamente en Comprar y ¡listo!"></asp:Label>
                              </div>
                           </div>
                        </div>
                        <div class="col-12 col-md align-content-center">
                           <div class="card" style="height: 100%; margin-top:15px;">
                              <img src="Images/ComoCancelar.jpg" class="card-img-top" alt="..." style="height: 280px" />
                              <div class="card-body">
                                 <asp:Label ID="lblResumen2Titulo" class="card-title" runat="server" Font-Size="Larger" Font-Bold="true" Text="¿Se puede modificar o cancelar una compra?"></asp:Label>
                                 <br />
                                 <br />
                                 <asp:Label ID="lblResumen2Contenido" class="card-text" runat="server" Text="En Anavi podés gestionar el cambio o la cancelación de una reserva, aunque tené en cuenta que algunos proveedores o tarifas no lo permiten o cobran un costo adicional por hacerlo. Recordá revisar las políticas de cambio y cancelación de tu reserva en Mi Cuenta."></asp:Label>
                              </div>
                           </div>
                        </div>
                        <div class="col-12 col-md align-content-center">
                           <div class="card" style="height: 100%; margin-top:15px;">
                              <img src="Images/PorQueElegir.jpg" class="card-img-top" alt="..." style="height: 280px" />
                              <div class="card-body">
                                 <asp:Label ID="lblResumen3Titulo" class="card-title" runat="server" Font-Size="Larger" Font-Bold="true" Text="¿Por qué elegir Anavi para tu evento?"></asp:Label>
                                 <br />
                                 <br />
                                 <asp:Label ID="lblResumen3Contenido" class="card-text" runat="server" Text="Anavi es una de las agencias de eventos con más trayectoria de la Argentina, reconocida y recomendada por miles de organizaciones de todo el país. Aprovechá nuestras ofertas de eventos y organizá tu evento de manera sencilla. Contratá tu evento en Anavi Eventos desde la web, la app o por teléfono: 0810.810.9999. ¿Tenés dudas o necesitás ayuda? Podés llamarnos en todo momento al centro de Anavi atención al cliente y contá con la confianza de saber que estamos con vos."></asp:Label>
                              </div>
                           </div>
                        </div>
                     </div>
                  </div>
               </div>
            </div>
            <%--Pie de página--%>
            <div class="row align-content-center" >
                   <div class="col">
                      <div class="container-fluid" style="height: auto; width: auto">
                         <div class="row align-content-center" style="padding-top:25px; padding-bottom:25px">
                            <div class="col text-center">
                               <asp:Image Style="padding-right: 0px;" ID="imgAtencionAlCliente" runat="server" src="Images/AtencionAlCliente.png" Height="21" Width="21" Text="Anavi Eventos" Font-Bold="True" Font-Size="XX-Large" Font-Names="Mistral" ForeColor="#360ead" />
                               <asp:Label ID="lblAtencionAlCliente" runat="server" Text="Atención al cliente: " ForeColor="#666666"></asp:Label>
                               <asp:Label ID="lblTelefonoDeContacto" runat="server" Text="0810.810.9999" ForeColor="#666666" Font-Bold="true"></asp:Label>
                            </div>
                            <div class="col text-center">
                               <asp:Label ID="lblHorarios" runat="server" Text="Lunes a viernes de 10 a 20hs." ForeColor="#666666"></asp:Label>
                            </div>
                            <div class="col text-center">
                               <asp:Label ID="lblHorarios2" runat="server" Text="Sábados de 9 a 15hs." ForeColor="#666666"></asp:Label>
                            </div>
                         </div>
                         <div class="row align-content-center" style="padding-top:25px; padding-bottom:25px">
                            <div class="col text-center">
                               <asp:ImageButton ID="ibtnInstagram" runat="server" Style="margin-right: 12px;" src="Images/Instagram.png" Height="25" Width="27" PostBackUrl="https://www.instagram.com/" />
                               <asp:ImageButton ID="ibtnFacebook" runat="server" Style="margin-right: 12px;" src="Images/Facebook.png" Height="25" Width="27" PostBackUrl="https://www.facebook.com/" />
                               <asp:ImageButton ID="ibtnTwitter" runat="server" Style="margin-right: 12px;" src="Images/Twitter.png" Height="24" Width="26" PostBackUrl="https://twitter.com/"/>
                               <asp:ImageButton ID="ibtnYoutube" runat="server" Style="margin-right: 12px;" src="Images/Youtube.png" Height="26" Width="28" PostBackUrl="https://www.youtube.com/"/>                               
                            </div>
                         </div>
                         <hr />
                         <div class="row justify-content-center"" style="padding-top:25px; padding-bottom:25px">
                            <div class="col-5 text-center">
                               <asp:HyperLink ID="lnkDefensaDelConsumidor" runat="server" NavigateUrl="https://www.argentina.gob.ar/produccion/defensadelconsumidor/formulario" ForeColor="#666666" Text="2022, Anavi.com.ar SA . Todos los derechos reservados. Legajo EVT 14362 - Disp. 0599/2000. Dirección Nacional de Defensa del Consumidor - Defensa de las y los Consumidores. Para reclamos ingrese aquí - Dirección General de Defensa y Protección al Consumidor - Información sobre derecho de arrepentimiento" Font-Size="Small"></asp:HyperLink>
                            </div>
                            <div class="col-5 text-center">
                               <asp:Label ID="lblDerechosDelTitular" runat="server" ForeColor="#666666" Text="El titular de los datos personales tiene la facultad de ejercer el derecho de acceso a los mismos en forma gratuita a intervalos no inferiores a seis meses, salvo que se acredite un interés legítimo al efecto conforme lo establecido en el artículo 14, inciso 3 de la Ley Nº 25.326. La AGENCIA DE ACCESO A LA INFORMACIÓN PÚBLICA, Organo de Control de la Ley Nº 25.326, tiene la atribución de atender las denuncias y reclamos que se interpongan con relación al incumplimiento de las normas sobre protección de datos personales. De acuerdo a la ley 24.240, se encuentra a su disposición un ejemplar del modelo de contrato que propone la empresa a suscribir al momento de la contratación." Font-Size="Small"></asp:Label>
                            </div>
                         </div>
                      </div>
                   </div>
                </div>     
            <div class="row align-content-center" style="background-color: #f5f3f0; height:40px;">
                   <div class="col">
                      <div class="container-fluid" style="background-color: #f5f3f0; height: auto; width: auto">
                      </div>
                   </div>
                </div>
         </div>
      </form>

   </body>

</html>
