<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Bienvenida.aspx.cs" Inherits="ANAVI.Bienvenida" %>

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
         <%--Encabezado--%>
         <div class="container-fluid">
            <div class="row justify-content-between" style="padding-top:6px;">
               <div class="col-12 col-sm-auto justify-content-center">
                  <div class="row">
                     <%--Firma de Marca--%>
                     <div class="col justify-content-center">
                        <div class="row justify-content-center">
                           <div class="col-auto" style="padding-right: 0px;">
                              <asp:ImageButton Style="padding-right: 0px;" ID="ibtnLogoAnavi" runat="server" src="Images/AnaviLogoM.png" Height="33" Width="33" Text="Anavi Eventos" OnClick="ibtnLogoAnavi_Click" />
                           </div>
                           <div class="col-auto align-self-start" style="padding-left:4px;">
                              <asp:Label ID="lblLogo" Style="padding-left: 0px; margin-left: 0px;" runat="server" Text="Anavi Eventos" Font-Bold="True" Font-Size="XX-Large" Font-Names="Palace Script MT" ForeColor="#360ead" ></asp:Label>
                           </div> 
                        </div>
                     </div>
                  </div>
               </div>
               <div class="col-auto">
                  <div class="row">
                     <%--Iniciar Sesión--%>
                     <div class="col-12 col-sm-auto">
                        <div class="row justify-content-center">
                           <div class="col-auto align-self-center" style="padding-right: 0px;">
                              <asp:ImageButton Style="padding-right: 0px;" ID="ibtnIniciarSesion" runat="server" src="Images/IniciarSesion.png" Height="23" Width="23" OnClick="btnIniciarSesion_Click" />
                           </div>
                           <div class="col-auto align-self-center" style="padding-left: 0px; vertical-align: middle; text-align: center">
                              <asp:LinkButton ID="lbtn" runat="server" Style="padding-left: 4px;" ForeColor="#666666" Text="Iniciar Sesión" PostBackUrl="LogIn.aspx" class="btn btn-link" />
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
                              <asp:LinkButton ID="btnAyuda" runat="server" Style="padding-left: 4px;" ForeColor="#666666" Text="Ayuda" class="btn btn-link" />
                           </div> 
                        </div>
                     </div>
                  </div>
               </div>               
            </div>
         </div>
         <%--Contenido--%>
         <div class="container-fluid" style="background-color: #f5f3f0;">
            <div class="row justify-content-center" style="margin-left: 0px; margin-right: 0px">
               <div class="col-12 col-md-10">
                  <div class="container-fluid" style="padding-top: 48px; padding-bottom: 64px; background-color: #f5f3f0; height:auto; width: 100%">
                     <div class="card" style="width: 100%; padding-top: 22px; padding-bottom: 22px" >
                        <div class="row justify-content-center align-content-center align-self-center" style="padding-top: 22px; padding-bottom: 22px">
                           <div class="col-11 col-md-6 align-content-center align-middle">
                              <img class="card-img" src="Images/MensajeBienvenida.jpg" alt="Card image"/>
                              <div class="card-img-overlay align-content-center"></div>
                           </div>                        
                           <div class="col-11 col-md-6 align-content-center">
                              <div class="container-fluid">
                                 <div class="row">
                                    <div class="col-12">
                                       <asp:Label style="padding:12px;" for="labelInputEmail" ID="lblCrearCuenta" runat="server" Text="Te damos la bienvenida a Anavi Eventos." Font-Size="X-Large" Font-Bold="True" CssClass="align-content-center" Width="100%" ForeColor="#360ead"></asp:Label>
                                    </div>
                                 </div>
                                 <div class="row">
                                    <div class="col-12">
                                       <asp:Label style="padding:12px;" for="labelInputEmail" ID="lblCrearCuenta1" runat="server" Text="El primer ingreso lo tenes que hacer con la contraseña que te enviamos a tu casilla de correo." Font-Size="Large" CssClass="align-content-center" Width="100%" ForeColor="#360ead"></asp:Label><br />
                                    </div>
                                 </div>
                                 <div class="row justify-content-center">
                                    <div class="col-12 text-center">
                                       <asp:Label style="padding:12px;" for="labelInputEmail" ID="lblCrearCuenta2" runat="server" Text="¡Gracias por elegirnos!" Font-Size="X-Large" CssClass="align-content-center" Width="100%" ForeColor="#360ead"></asp:Label>
                                    </div>
                                 </div>
                                 <div class="row justify-content-center">
                                    <div class="col-12 col-sm-10 col-md-6">
                                       <asp:Button ID="btnInicio" runat="server" Text="Validar mail" OnClick="btnInicio_Click" class="btn btn-primary" Width="100%" />
                                    </div>
                                 </div>
                              </div>
                           </div>  
                        </div>
                     </div>
                  </div>
               </div>
            </div>     
         </div>
         <%--Pie de página--%>
         <div class="container-fluid">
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
