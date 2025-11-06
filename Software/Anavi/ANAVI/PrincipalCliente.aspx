<%@ Page Title="" Language="C#" MasterPageFile="~/PrincipalClienteM.Master" AutoEventWireup="true" CodeBehind="PrincipalCliente.aspx.cs" Inherits="ANAVI.PrincipalCliente" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

   <script type="text/javascript">

      function tbDistancia_TextChanged(val) {
         document.getElementById('lbInputDistancia').value=val; 
      }

    </script>
   <%--Valida que solo se ingresen digitos--%>
   <script type="text/javascript">

      function isNumberKey(evt) {
         var charCode = (evt.which) ? evt.which : evt.keyCode;
         if (charCode > 31 && (charCode < 48 || charCode > 57))
            return false;
         return true;
      }

   </script>
   <%--Valida la cantidad máxima de caracteres a ingresar--%>
   <script type="text/javascript">

      function maxLength(field, maxChars) {
         if (field.text.length > maxChars) {
            field.text = field.text.substring(0, maxChars);
            return false;
         }
      }

    </script>

</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="cph" runat="server">
  
   <%--Espacio libre superior--%>
   <div class="container-fluid" style="background-color: #f5f3f0; height: auto; width: auto"> 
      <div class="row" style="padding: 22px 0px 21px 0px; align-content:start">
         <div class="col-12">
            <asp:LinkButton ID="lbBarraSuperior" runat="server" ForeColor="#360ead"  CausesValidation="False" Font-Bold="True" Font-Size="Small" Text=""></asp:LinkButton>
         </div>
      </div>
   </div>
   <%--Espacio libre superior--%>
   <div class="container-fluid" style="background-color: #dcd5f6; height:auto; width: auto">
      <div class="row justify-content-md-center" style="padding-top: 22px; padding-bottom: 22px">
         <div class="col col-lg-10" style="clip: rect(22px, auto, auto, auto)">
		    <div class="card rounded h-100" style="width: auto; height:auto; background-color: #26056f;" >
               <div class="card-body">
                  <div class="container-fluid">
                     <div class="row">
                        <h4 class="card-title" style="color: #FFFFFF">Eventos corporativos adaptables.</h4>
                     </div>
                     <div class="row">
                        <p class="card-text" style="color: #FFFFFF">Encontrá opciones que cumplan con las necesidades de tu organización.</p>
                     </div>
                     <div class="row">                                
                        <div class="col-sm-auto">                                   
                           <asp:Label ID="lbFechaEvento" runat="server" style="color: #FFFFFF" Text="FECHA DEL EVENTO" Font-Size="X-Small" Font-Bold="True"></asp:Label>
                           <br />
                           <div class="input-group input-group-sm mb-3">
                              <asp:TextBox ID="tbFechaEvento" class="rounded form-control" runat="server" TextMode="Date"  ></asp:TextBox>
                           </div>
                        </div>
                        <div class="col-sm-auto">
                           <asp:Label ID="lbCantidadAsistentes" runat="server" style="color: #FFFFFF" Text="CANTIDAD DE ASISTENTES" Font-Size="X-Small" Font-Bold="True"></asp:Label>
                           <br />
                           <div class="input-group input-group-sm mb-3">
                              <asp:TextBox ID="tbCantidadAsistentes" runat="server" class="form-control" TextMode="Number" min="50" max="10000" onKeyDown="if(this.value.length==5 && event.keyCode!=8) return false;"></asp:TextBox>
                           </div>
                        </div>
                        <div class="col-sm-auto">
                           <asp:Label ID="lbPresupuesto" runat="server" style="color: #FFFFFF" Text="PRESUPUESTO" Font-Size="X-Small" Font-Bold="True"></asp:Label>
                           <br />
                           <div class="input-group input-group-sm mb-3">
                              <div class="input-group-prepend">
                                 <span class="input-group-text">$</span>
                              </div>
                              <asp:TextBox ID="tbPresupuesto" runat="server" class="form-control" TextMode="Number" min="1" max="9999999" onKeyDown="if(this.value.length==10 && event.keyCode!=8) return false;"></asp:TextBox>
                              <div class="input-group-append">
                                 <span class="input-group-text">.00</span>
                              </div>
                           </div>
                        </div>
                        <div class="col-sm-auto">
                           <asp:Label ID="lbDistancia" for="customRange" class="form-label" runat="server" style="color: #FFFFFF" Text="DISTANCIA (KM)" Font-Size="X-Small" Font-Bold="True"></asp:Label>
                           <br />
                           <asp:TextBox ID="tbDistancia" type="range" style="margin-top:7px" class="form-range" min="0" max="19" runat="server" oninput="this.nextElementSibling.value = this.value" ></asp:TextBox>
                           <output style="color: #FFFFFF; font-size:x-small; font-weight:bold">9</output>
                           <asp:Label ID="lbInputDistancia" for="customRange" class="form-label" runat="server" style="color: #FFFFFF" Text="" Font-Size="X-Small" Font-Bold="True"></asp:Label>
                        </div>
                     </div> 
                     <div class="row">
                        <div class="col-sm-auto">
                           <asp:CheckBox ID="cbSistemaSonido" type="checkbox" runat="server" Checked="True" />
                           <asp:Label ID="lbSistemaSonido" runat="server" Text="Sistema de sonido" style="color: #FFFFFF; padding-left: 4px;" Font-Size="Small" Font-Bold="True"></asp:Label>
                        </div>
                        <div class="col-sm-auto">
                           <asp:CheckBox ID="cbTraslados" type="checkbox" runat="server" Checked="True" />
                           <asp:Label ID="lbTraslados" runat="server" Text="Traslados" style="color: #FFFFFF; padding-left: 4px;" Font-Size="Small" Font-Bold="True"></asp:Label>
                        </div>
                        <div class="col-sm-auto">
                           <asp:CheckBox ID="cbDeco" type="checkbox" runat="server" Checked="True" />
                           <asp:Label ID="lbDeco" runat="server" Text="Deco" style="color: #FFFFFF; padding-left: 4px;" Font-Size="Small" Font-Bold="True"></asp:Label>
                        </div>
                        <div class="col-sm-auto">
                           <asp:CheckBox ID="cbFotografiaVideo" type="checkbox" runat="server" Checked="True" />
                           <asp:Label ID="lbFotografiaVideo" runat="server" Text="Fotografia y Video" style="color: #FFFFFF; padding-left: 4px;" Font-Size="Small" Font-Bold="True"></asp:Label>
                        </div>
                        <div class="col-sm-auto">
                           <asp:CheckBox ID="cbAnimacion" type="checkbox" runat="server" Checked="True" />
                           <asp:Label ID="lbAnimacion" runat="server" Text="Animación" style="color: #FFFFFF; padding-left: 4px;" Font-Size="Small" Font-Bold="True" ></asp:Label>
                        </div>
                        <div class="col-sm-auto">
                           <asp:CheckBox ID="cbEspacio" type="checkbox" runat="server" Checked="True" />
                           <asp:Label ID="lbEspacio" runat="server" Text="Espacio" style="color: #FFFFFF; padding-left: 4px;" Font-Size="Small" Font-Bold="True"></asp:Label>
                        </div>
                        <div class="col-sm-auto">
                           <asp:CheckBox ID="cbCatering" type="checkbox" runat="server" Checked="True" />
                           <asp:Label ID="lbCatering" runat="server" Text="Catering" style="color: #FFFFFF; padding-left: 4px;" Font-Size="Small" Font-Bold="True"></asp:Label>
                        </div>
                        <div class="col-sm-auto" style="margin-top:15px;">
                           <asp:Button class="rounded-pill btn btn-lg"  ID="btnBuscar" runat="server" Text="Buscar" BackColor="#f05f37"  ForeColor="White" BorderStyle="None" Font-Bold="True" Font-Size="Medium" OnClick="btnBuscar_Click" />
                        </div>
                     </div>
                  </div>
               </div> 
            </div>
         </div>
      </div>
   </div>

   <div class="container-fluid" style="background-color: #f5f3f0; height:auto; width: auto">

      <%--Reputación--%>
      <div class="row align-content-center justify-content-around" style="padding-top:25px; padding-bottom:25px; min-height: 145px; background-color: #FFFFFF;">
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

   </div>

</asp:Content>
