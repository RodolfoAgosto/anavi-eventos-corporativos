<%@ Page Title="" Language="C#" MasterPageFile="~/PrincipalProveedor.Master" AutoEventWireup="true" CodeBehind="MiCuentaProveedor.aspx.cs" Inherits="ANAVI.MiCuentaProveedor" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    
   <script src="https://polyfill.io/v3/polyfill.min.js?features=default"></script>

   <script src="https://maps.googleapis.com/maps/api/js?key=AIzaSyC7rTLIjMNLdPvZoY1jFNMmS5F2ahZpbeE&callback=initAutocomplete&libraries=places&v=weekly"  defer></script>

   <script>
       // This example adds a search box to a map, using the Google Place Autocomplete
       // feature. People can enter geographical searches. The search box will return a
       // pick list containing a mix of places and predicted search terms.
       // This example requires the Places library. Include the libraries=places
       // parameter when you first load the API. For example:
       // <script src="https://maps.googleapis.com/maps/api/js?key=YOUR_API_KEY&libraries=places">
       function initAutocomplete() {

           var latitud1 = document.getElementById('<%=HiddenFieldLat.ClientID%>').getAttribute('Value');
           var longitud1 = document.getElementById('<%=HiddenFieldLog.ClientID%>').getAttribute('Value');

           if (longitud1 == 0) {
               longitud1 = "-58.3826004";
           };

           if (latitud1 == 0) {
               latitud1 = "-34.6035865";
           };

           const map = new google.maps.Map(document.getElementById("map"), {
               center: { lat: + latitud1, lng: + longitud1 },
               zoom: 16,
               mapTypeId: "roadmap",
           });

           // Create the search box and link it to the UI element.
           const input = document.getElementById('<%=txtDomicilio.ClientID%>');
           const searchBox = new google.maps.places.SearchBox(input);
           //            map.controls[google.maps.ControlPosition.TOP_LEFT].push(input);
           // Bias the SearchBox results towards current map's viewport.
           map.addListener("bounds_changed", () => {
               searchBox.setBounds(map.getBounds());
           });

           let markers = [];
           // Listen for the event fired when the user selects a prediction and retrieve
           // more details for that place.
           searchBox.addListener("places_changed", () => {
               const places = searchBox.getPlaces();

               if (places.length == 0) {
                   return;
               }
               // Clear out the old markers.
               markers.forEach((marker) => {
                   marker.setMap(null);
               });
               markers = [];
               // For each place, get the icon, name and location.
               const bounds = new google.maps.LatLngBounds();
               places.forEach((place) => {
                   if (!place.geometry) {
                       console.log("Returned place contains no geometry");
                       return;
                   }
                   const icon = {
                       url: place.icon,
                       size: new google.maps.Size(71, 71),
                       origin: new google.maps.Point(0, 0),
                       anchor: new google.maps.Point(17, 34),
                       scaledSize: new google.maps.Size(25, 25),
                   };
                   // Create a marker for each place.
                   markers.push(
                       new google.maps.Marker({
                           map,
                           icon,
                           title: place.name,
                           position: place.geometry.location,
                       })
                   );

                   if (place.geometry.viewport) {
                       // Only geocodes have viewport.
                       bounds.union(place.geometry.viewport);
                   }
                   else {
                       bounds.extend(place.geometry.location);
                   }
                   document.getElementById('<%=HiddenFieldLat.ClientID%>').setAttribute('Value', place.geometry.location.lat());
                  document.getElementById('<%=HiddenFieldLog.ClientID%>').setAttribute('Value', place.geometry.location.lng());
              });
              map.fitBounds(bounds);
          });
       }

   </script>
      
   <script type="text/javascript">

       function validarPassword() {

           var submit = true;
           if (document.getElementById("<%=tbContraseñaAnterior.ClientID%>").value == "") {
               document.getElementById("<%=tbContraseñaAnterior.ClientID%>").placeholder = "Completa este campo.";
               submit = false;
           }
           if (document.getElementById("<%=tbNuevaPassword.ClientID%>").value == "") {
               document.getElementById("<%=tbNuevaPassword.ClientID%>").placeholder = "Completa este campo.";
               submit = false;
           }
           if (document.getElementById("<%=tbNuevaPassword2.ClientID%>").value == "") {
               document.getElementById("<%=tbNuevaPassword2.ClientID%>").placeholder = "Completa este campo.";
               submit = false;
           }

           if (submit) {
               document.getElementById("<%=btnCambiarPassword2.ClientID%>").click;
           }
           document.getElementById("<%=btnCambiarPassword2.ClientID%>").click();
       }

   </script>
    
   <script>

       function validarCUIT(e) {
           var val = <%=txtCUIT.ClientID%>.value;
          var key = window.event ? e.keyCode : e.which;
          txtCUITlength =  <%=txtCUIT.ClientID%>.length;
          txtCUIT = <%=txtCUIT.ClientID%>.value;
          Omitir = false;
          if ((txtCUIT.length == 2 && (key == 8 || key == 37)) || (txtCUIT.length == 11 && (key == 8 || key == 37))) {
              Omitir = true;
          }
          if (!Omitir) {
              txtCUITResult = "";
              //Borrar los -
              txtCUIT = txtCUIT.replace(/-/g, "");
              //Tomar los primeros dos caracteres
              txtCUITResult = txtCUIT.substr(0, 2);
              //Agregar el -
              if (txtCUIT.length > 1) {
                  txtCUITResult = txtCUITResult + "-";
              }
              //Tomar los 4-11
              txtCUITResult = txtCUITResult + txtCUIT.substr(2, 8);
              //Agregar el -
              if (txtCUIT.length >= 10) {
                  txtCUITResult = txtCUITResult + "-";
                  //Agregar el siguiente numero
                  txtCUITResult = txtCUITResult + txtCUIT.substr(10, 10);
              }
              //Seteo el resultado en el control
              <%=txtCUIT.ClientID%>.value = txtCUITResult;
           }
       }

   </script>

   <div class="container-fluid" style="background-color: #f5f3f0; height: auto; width: auto">
      <div class="row justify-content-md-center" style="padding-top: 0px; padding-bottom: 22px">
         <div class="col col-lg-11" style="clip: rect(22px, auto, auto, auto)">
            <%-- Mi cuenta --%>
            <div class="container-fluid" style="background-color: #f5f3f0; padding: 0px">
               <div class="row" style="margin:0px; padding:0px">
                  <div class="col align-baseline" style="padding: 10px 0px 10px 0px">
                     <asp:Label ID="lblMiCuenta" runat="server" Font-Size="X-Large" Text="Mi cuenta"></asp:Label>
                  </div>
               </div>
            </div>
            <%-- Card --%>
            <div class="card" style="width: 100%; padding-top: 22px; padding-bottom: 22px; padding-left: 0px; padding-right: 0px; margin-bottom: 25px;">
               <div class="container-fluid" style="background-color: #ffffff">                    
                  <div class="row justify-content-md-center"style="padding-left: 0px; padding-right: 0px">
                     <div class="col-12 col-md-6">
                        <div class="container-fluid">
                           <div class="row">
                              <div class="col-12 col-md-6 col-lg-4" style="padding: 1px;">
                                 <asp:Button ID="btnActualizarDatosPersonales" runat="server" type="button" class="btn btn-primary btn-sm" Style="margin: 1px; width: 100%; " Text="Actualizar" OnClick="btnActualizarDatosPersonales_Click"  />
                              </div>
                              <div class="col-12 col-md-6 col-lg-4" style="padding: 2px;">
                                 <asp:Button ID="btnCancelar" runat="server" type="button" class="btn btn-primary btn-sm" Style="margin: 1px; width: 100%;" Text="Cancelar" OnClick="btnCancelar_Click" />
                              </div>
                           </div>
                           <div class="row">
                              <div class="col-12 col-md-4" style="padding: 2px;">
                                 <asp:Label ID="lblNombreUsuario" style="padding: 1px;" runat="server" Text="Usuario:"></asp:Label>
                                 <asp:TextBox ID="txtNombreUsuario" runat="server" class="form-control input-group-sm" Type="text" placeholder="Ingresá el usuario" Style="padding: 1px; margin: 1px;" ></asp:TextBox>
                              </div>                    
                              <div class="col-12 col-md-4" style="padding: 2px;">
                                 <asp:Label ID="lblNombre" runat="server" for="nombre" style="padding: 1px;" Text="Nombre:"></asp:Label>
                                 <asp:TextBox ID="txtNombre" runat="server" class="form-control input-group-sm" Type="text" placeholder="Ingresá el nombre" Style="padding: 1px; margin: 1px;" ></asp:TextBox>
                              </div>
                              <div class="col-12 col-md-4" style="padding: 2px;">
                                 <asp:Label ID="lblApellido" runat="server" for="nombre" style="padding: 1px;" Text="Apellido:"></asp:Label>
                                 <asp:TextBox ID="txtApellido" runat="server" class="form-control input-group-sm" Type="text" placeholder="Ingresá el apellido" Style="padding: 1px; margin: 1px;" ></asp:TextBox>
                              </div>
                           </div>
                           <div class="row">
                              <div class="col-12 col-md-4" style="padding: 2px;">
                                 <asp:Label ID="lblTelefono" runat="server" style="padding: 1px;" Text="Teléfono:"></asp:Label>
                                 <asp:TextBox ID="txtTelefono" runat="server" class="form-control input-group-sm" Type="text" placeholder="Ingresá el teléfono" Style="padding: 1px; margin: 1px;" ></asp:TextBox>
                              </div>
                              <div class="col-12 col-md-4" style="padding: 2px;">
                                 <asp:Label ID="lblDNI" runat="server" style="padding: 1px;" Text="DNI:"></asp:Label>
                                 <asp:TextBox ID="txtDNI" runat="server" class="form-control input-group-sm" Type="text" placeholder="Ingresá el DNI" Style="padding: 1px; margin: 1px;" onKeyDown="if((this.value.length==9 && event.keyCode!=8 && event.keyCode!=9 && event.keyCode!=39 && event.keyCode!=37 && event.keyCode!=46) || (event.keyCode!=48 && event.keyCode!=49 && event.keyCode!=9 && event.keyCode!=50 && event.keyCode!=51 && event.keyCode!=52 && event.keyCode!=53 && event.keyCode!=54 && event.keyCode!=55 && event.keyCode!=56 && event.keyCode!=57 && event.keyCode!=8 && event.keyCode!=46 && event.keyCode!=37 && event.keyCode!=39 && event.keyCode!=96 && event.keyCode!=97 && event.keyCode!=98 && event.keyCode!=99 && event.keyCode!=100 && event.keyCode!=101 && event.keyCode!=102 && event.keyCode!=103 && event.keyCode!=104 && event.keyCode!=105)) return false;" ></asp:TextBox>
                              </div>
                              <div class="col-12 col-md-4" style="padding: 2px;">
                                    <asp:Label ID="lblSexo" runat="server" style="padding: 1px;" Text="Sexo"></asp:Label>
                                    <asp:DropDownList ID="ddlSexo" runat="server" style="margin-top: 1px;" CssClass="btn btn-secondary dropdown-toggle" Width="100%" >
                                    <asp:ListItem>Femenino</asp:ListItem>
                                    <asp:ListItem>Masculino</asp:ListItem>
                                    <asp:ListItem>Otro</asp:ListItem>
                                 </asp:DropDownList>
                                 </div>             
                           </div>
                           <div class="row">
                              <div class="col-12" style="padding: 2px;">
                                 <asp:Label ID="lblEmail" runat="server" style="padding: 1px;" Text="Email:"></asp:Label>
                                 <asp:TextBox ID="txtEmail" runat="server" class="form-control input-group-sm" Type="text" placeholder="Ingresá el Email" Style="padding: 1px; margin: 1px;" ></asp:TextBox>
                              </div>
                           </div>
                           <div class="row">
                              <div class="col-12" style="padding: 2px;">
                                 <asp:Label ID="lblRazonSocial" runat="server" style="padding: 1px;" Text="Razón Social:"></asp:Label>
                                 <asp:TextBox ID="txtRazonSocial" runat="server" class="form-control input-group-sm" Type="text" placeholder="Ingresá la Razón Social" Style="padding: 1px; margin: 1px;" ></asp:TextBox>
                              </div>
                           </div>
                           <div class="row">
                               <div class="col-12" style="padding: 2px;">
                                  <asp:Label ID="lblCUIT" runat="server" style="padding: 1px;" Text="CUIT:"></asp:Label>
                                  <asp:TextBox ID="txtCUIT" runat="server" class="form-control input-group-sm" Type="text" placeholder="Ingresá el CUIT" Style="padding: 1px; margin: 1px;" onkeydown="if((this.value.length>=13 && event.keyCode!=8 && event.keyCode!=39 && event.keyCode!=37 && event.keyCode!=46 && event.keyCode!=9) || (event.keyCode!=48 && event.keyCode!=9 && event.keyCode!=49 && event.keyCode!=50 && event.keyCode!=51 && event.keyCode!=52 && event.keyCode!=53 && event.keyCode!=54 && event.keyCode!=55 && event.keyCode!=56 && event.keyCode!=57 && event.keyCode!=8 && event.keyCode!=46 && event.keyCode!=37 && event.keyCode!=39 && event.keyCode!=96 && event.keyCode!=97 && event.keyCode!=98 && event.keyCode!=99 && event.keyCode!=100 && event.keyCode!=101 && event.keyCode!=102 && event.keyCode!=103 && event.keyCode!=104 && event.keyCode!=105)) return false; return validarCUIT(event)" ></asp:TextBox>
                               </div>
                           </div>
                           <div class="row">
                              <div class="col-12" style="padding: 2px;">
                                 <asp:Label ID="lblDomicilio" runat="server" style="padding: 1px;" Text="Domicilio:"></asp:Label>
                                 <asp:TextBox ID="txtDomicilio" runat="server" class="form-control input-group-sm" Type="text" placeholder="Ingresá el Domicilio" Style="padding: 1px; margin: 1px;" ></asp:TextBox>
                              </div>
                           </div>
                        </div>
                     </div>
                     <div class="col-12 col-md-5">
                        <div class="container-fluid">
                           <div class="row" style="padding-top: 2px; padding-bottom: 2px">
                              <div class="col-12" style="background-color: #DAE8F8; border-radius: 10px; text-align: center">
                                 <div class="container-fluid">
                                    <div class="row align-items-center">
                                       <div class="col-5 col-md-12 col-lg-5 align-self-center" text-align: center;">
                                                   <asp:Label ID="lblNombreUsuarioPerfil" runat="server" Text="NombreUsuario" Style="padding: 0px; text-align: center" CssClass="align-content-center"></asp:Label>
                                                   <br />
                                                   <asp:Label ID="lblContraseña" runat="server" Text="Contraseña"></asp:Label>
                                                   <br />
                                                   <asp:Label ID="lblContraseñaOculta" runat="server" Text="********"></asp:Label>
                                                   <br />
                                                   <asp:Button ID="btnEditarContraseña" runat="server" class="btn btn-outline-primary" Text="Editar" Visible="False" data-toggle="modal" data-target="#ModalCambiarPassword" OnClientClick="return false;"  UseSubmitBehavior="False" />
                                                </div>
                                       <div class="col-7 col-md-12 col-lg-7 align-self-center" style="margin-left: auto; margin-right: auto; padding-top: 9px; padding-bottom: 3px">
                                          <asp:FileUpload ID="fu" accept=".jpg" runat="server" onchange="archivoSeleccionado()" style="display: none;" />
                                          <asp:ImageButton ID="imgLogo" class="imgUpload rounded" ImageUrl="~/Images/ic_avatarUsuario.ico" Style="padding: 0px;" CssClass="align-content-center"  runat="server" Enabled="False" Height="135px" Width="150" />
                                          <br />
                                          <asp:Label ID="lblArchivoImagen" runat="server" Text="Hace clic sobre la imagen para actualizar." Visible="False"></asp:Label>
                                       </div>
                                    </div>
                                 </div>
                              </div>
                           </div>
                           <div class="row" style="padding-top: 2px; padding-bottom: 2px">
                              <div class="col-12" style="padding: 3px; text-align: center">
                                 <div id="map" style="max-width: 560px; width:100%; height: 270px; border-radius: 10px;">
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
   </div>          
     
   <script type="text/javascript">

        function archivoSeleccionado() {
            document.getElementById('<%=lblArchivoImagen.ClientID%>').textContent = document.getElementById('<%=fu.ClientID%>').value
       }

   </script>
   
   <asp:HiddenField ID="HiddenFieldLat" runat="server" />
   <asp:HiddenField ID="HiddenFieldLog" runat="server" />
   
   <!-- Modal Crear Perfil--> 
   <div class="modal fade" id="ModalCambiarPassword" tabindex="-1" role="dialog">
      <div class="modal-dialog" role="document">                                                                                                                                                
         <div class="modal-content">
            <div class="modal-header" style="vertical-align: middle; text-align: center">
               <h4 class="modal-title" style="vertical-align: middle; text-align: center">Cambiar contraseña.</h4>
            </div>
            <div class="modal-body">
               <asp:Label ID="lbContraseñaActual" runat="server" Text="Contraseña actual:"></asp:Label>
               <asp:TextBox ID="tbContraseñaAnterior" runat="server" class="form-control input-sm" TextMode="Password" CausesValidation="True" ValidateRequestMode="Enabled"></asp:TextBox>
               <asp:Label ID="lbNuevaPassword" runat="server" Text="Nueva contraseña:"></asp:Label>
               <asp:TextBox ID="tbNuevaPassword" runat="server" type="password" class="form-control input-sm" TextMode="Password" CausesValidation="True" MaxLength="12"></asp:TextBox>
               <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ControlToValidate="tbNuevaPassword" ErrorMessage="La contraseña debe ser de 8-12 caracteres con al menos un numero y una mayúscula" ForeColor="Red" ValidationExpression="((?=.*\d)(?=.*[a-z])(?=.*[A-Z]).{8,12})"></asp:RegularExpressionValidator>
               <br />
               <asp:Label ID="lbNuevaPassword2" runat="server"  Text="Volvé a ingresar tu contraseña:"></asp:Label>
               <asp:TextBox ID="tbNuevaPassword2" runat="server" MaxLength="12" class="form-control input-sm" TextMode="Password"></asp:TextBox>
               <asp:CompareValidator ID="CompareValidator1" runat="server" ErrorMessage="La constraseñas no coinciden." ForeColor="Red" ControlToValidate="tbNuevaPassword2" ControlToCompare="tbNuevaPassword"></asp:CompareValidator>
               <br />
            </div>
            <div class="modal-footer">
               <asp:Button ID="btnCancelarCambio" runat="server" data-dismiss="modal" Text="Cancelar" OnClientClick="return CancelarPerfil();" class="btn" UseSubmitBehavior="False" />
               <asp:Button ID="btnCambiarPassword" runat="server" Text="OK" OnClientClick="return validarPassword();" class="btn btn-primary"  UseSubmitBehavior="False" />
               <asp:Button ID="btnCambiarPassword2" hidden="true" runat="server" OnClick="btnCambiarPassword2_Click"/>
            </div>
         </div><!-- /.modal-content -->
      </div><!-- /.modal-dialog -->
   </div><!-- /.modal -->

</asp:Content>