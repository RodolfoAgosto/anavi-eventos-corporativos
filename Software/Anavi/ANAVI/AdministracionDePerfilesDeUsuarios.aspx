<%@ Page Title="" Language="C#" MasterPageFile="~/Empleado.Master" AutoEventWireup="true" CodeBehind="AdministracionDePerfilesDeUsuarios.aspx.cs" Inherits="ANAVI.AdministracionDePerfilesDeUsuarios" EnableEventValidation="false" Debug="true" %>

<asp:Content ID="cph" ContentPlaceHolderID="head" runat="server">
    
    <script src="https://polyfill.io/v3/polyfill.min.js?features=default"></script>
    <script src="https://ajax.googleapis.com/ajax/libs/jquery/3.6.0/jquery.min.js"></script>
    <script src="https://unpkg.com/sweetalert/dist/sweetalert.min.js"></script>
    <script src="https://maps.googleapis.com/maps/api/js?key=AIzaSyC7rTLIjMNLdPvZoY1jFNMmS5F2ahZpbeE&callback=initAutocomplete&libraries=places&v=weekly"  defer></script>

    <script type="text/javascript">

       function validarDatosbtnCrearUsuario() {
          contextoActual = <%=hfContexto.ClientID%>.value;
          if (contextoActual == "CrearUsuario") {
             <%=txtUsuario.ClientID%>.removeAttribute("required");
             <%=txtUsuario.ClientID%>.value = "";
             <%=txtNombre.ClientID%>.removeAttribute("required");
             <%=txtNombre.ClientID%>.value = "";
             <%=txtApellido.ClientID%>.removeAttribute("required");
             <%=txtApellido.ClientID%>.value = "";
             <%=txtEmail.ClientID%>.removeAttribute("required");
             <%=txtEmail.ClientID%>.value="";
             <%=txtDNI.ClientID%>.removeAttribute("required");
             <%=txtDNI.ClientID%>.value = "";
             <%=txtCUIT.ClientID%>.removeAttribute("required");
             <%=txtCUIT.ClientID%>.value = "";
             <%=txtTelefono.ClientID%>.removeAttribute("required");
             <%=txtTelefono.ClientID%>.value = "";
             <%=txtDomicilio.ClientID%>.value = "";
             return true;
          }
          if (contextoActual == "NuevaBusqueda") {
             <%=txtUsuario.ClientID%>.removeAttribute("required");
             <%=txtNombre.ClientID%>.removeAttribute("required");
             <%=txtApellido.ClientID%>.removeAttribute("required");
             <%=txtEmail.ClientID%>.removeAttribute("required");
             <%=txtEmail.ClientID%>.removeAttribute("type");
             <%=txtDNI.ClientID%>.removeAttribute("required");
             <%=txtCUIT.ClientID%>.removeAttribute("required");
             <%=txtTelefono.ClientID%>.removeAttribute("required");
             return true;
          }
       }

    </script>
     
    <script>

       function Cancelar() {
          swal('Cancelado', 'El usuario no ha sido eliminado :)', 'error');
          return false;
       }

       function CancelarPerfil() {
          swal('Cancelado', 'El perfil no ha sido dado de alta :(', 'error');
          return false;
       }

       function EliminarPerfil() {
          swal('Cancelado', 'El perfil no ha sido eliminado :(', 'error');
          return false;
       }

    </script>

    <script>

       function validarCUIT(e) {
          var val = <%=txtCUIT.ClientID%>.value;
          var key = window.event ? e.keyCode : e.which;
          txtCUITlength =  <%=txtCUIT.ClientID%>.length;
          txtCUIT = <%=txtCUIT.ClientID%>.value;
          Omitir = false;
          if ((txtCUIT.length == 2 && (key == 8 || key == 37)) || (txtCUIT.length == 11 && (key == 8 || key == 37))){
             Omitir = true;
          }
          if (! Omitir) {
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

              const map = new google.maps.Map(document.getElementById('map'), {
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

</asp:Content>

<asp:Content ID="cphAdministracionDePerfilesDeUsuario" ContentPlaceHolderID="cph" runat="server">

   <div class="container" style="background-color: #f5f3f0">   
      <%--Título Gestión de Permisos--%> 
      <div class="row">
         <div class="col align-baseline" style="padding-top: 10px; padding-bottom: 10px;">
            <asp:Label ID="lblGestionDePermisos" runat="server" Font-Size="X-Large" Text="Gestión de Permisos"></asp:Label>
         </div>
      </div>
      <%--Card--%>
      <div class="row">
         <div class="col-12">
            <div class="card" style="width: 100%; padding-top: 22px; padding-bottom: 22px; padding-left: 17px; padding-right: 17px; margin-bottom: 25px;">
               <!-- Nav tabs -->
               <div id="Tabs" role="tabpanel">
                  <ul class="nav nav-tabs" role="tablist">
                     <li class="nav-item">
                        <a class="nav-link active" data-toggle="tab" href="#Usuarios">
                           <asp:Label ID="lblUsuariosNavItem" runat="server" Text="Usuarios"></asp:Label>
                        </a>
                     </li>
                     <li class="nav-item">
                        <a class="nav-link" data-toggle="tab" href="#Perfiles">
                           <asp:Label ID="lblPerfilesNavItem" runat="server" Text="Perfiles"></asp:Label>
                        </a>
                     </li>
                  </ul>
                  <!-- Tab panes -->
                  <asp:HiddenField ID="TabName" runat="server" />
                  <div class="tab-content">
                     <%--********** Panel Usuarios **********--%>                       
                     <div id="Usuarios" class="container tab-pane active" style="font-size: small">
                        <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                           <ContentTemplate>
                              <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
                              <%--Datos Personales--%>
                              <asp:HiddenField ID="hfContexto" runat="server" />
                              <div class="container">
                                 <div class="row">
                                    <div class="col-md-6 col-12" style="padding: 2px 5px 2px 2px;">
                                       <div class="container-fluid">                       
                                          <div class="row">
                                             <div class="col-12" style="padding-left:0px; padding-right:0px; padding-top: 15px; padding-bottom: 0px;">
                                                <asp:Label ID="lblDatosPersonales" runat="server" Text="Datos Personales" Font-Size="Large"></asp:Label>
                                                <hr style="margin-top: 5px; margin-bottom: 10px" />
                                             </div>
                                          </div>                                 
                                          <div class="row">
                                             <div class="col-12 col-md-4" style="padding: 2px;">
                                                <asp:Label ID="lblUsuario" runat="server" for="usuario" style="padding: 1px;" Text="Usuario:"></asp:Label>
                                                <asp:TextBox ID="txtUsuario" class="form-control" Type="text" placeholder="Ingresá el usuario" Style="padding: 1px; margin: 1px;" runat="server" MaxLength="10"></asp:TextBox>
                                             </div>
                                             <div class="col-12 col-md-4" style="padding: 2px;">
                                                <asp:Label ID="lblNombre" runat="server" for="nombre" style="padding: 1px;" Text="Nombre:"></asp:Label>
                                                <asp:TextBox ID="txtNombre" class="form-control input-group-sm" Type="text" placeholder="Ingresá el nombre" Style="padding: 1px; margin: 1px;" runat="server"></asp:TextBox>
                                             </div>
                                             <div class="col-12 col-md-4" style="padding: 2px;">
                                                <asp:Label ID="lblApellido" runat="server" for="apellido" style="padding: 1px;" Text="Apellido:"></asp:Label>
                                                <asp:TextBox ID="txtApellido" class="form-control input-sm" Type="text" placeholder="Ingresá el apellido" Style="padding: 1px; margin: 1px;" runat="server"></asp:TextBox>
                                             </div>
                                          </div>
                                          <div class="row">
                                             <div class="col-md-8" style="padding: 2px;">
                                                <asp:Label ID="lblEmail" runat="server" for="usuario" style="padding: 1px;" Text="Email:"></asp:Label>
                                                <asp:TextBox ID="txtEmail" class="form-control input-sm" Type="email" placeholder="Ingresá el Email" Style="padding: 1px; margin: 1px;" runat="server"></asp:TextBox>
                                             </div>
                                             <div class="col-md-4" style="padding: 4px;">
                                                <asp:Label ID="lblTipoDeUsuario" runat="server" for="TipoUsuario" style="padding: 1px;" Text="Tipo de Usuario:"></asp:Label>
                                                <asp:DropDownList ID="ddlTipoUsuario" runat="server" CssClass="btn btn-secondary dropdown-toggle" Width="100%">
                                                   <asp:ListItem>Empleado</asp:ListItem>
                                                   <asp:ListItem>Cliente</asp:ListItem>
                                                   <asp:ListItem>Proveedor</asp:ListItem>
                                                </asp:DropDownList>
                                             </div>
                                          </div>
                                          <div class="row">
                                             <div class="col-12 col-md-4" style="padding: 2px;">
                                                <asp:Label ID="lblDNI" runat="server" for="dni" style="padding: 1px;" Text="DNI:"></asp:Label>
                                                <asp:TextBox ID="txtDNI" class="form-control input-sm" Type="text" placeholder="Ingresá el DNI" Style="padding: 1px; margin: 1px;" runat="server" onKeyDown="if((this.value.length==9 && event.keyCode!=8 && event.keyCode!=9 && event.keyCode!=39 && event.keyCode!=37 && event.keyCode!=46) || (event.keyCode!=48 && event.keyCode!=49 && event.keyCode!=9 && event.keyCode!=50 && event.keyCode!=51 && event.keyCode!=52 && event.keyCode!=53 && event.keyCode!=54 && event.keyCode!=55 && event.keyCode!=56 && event.keyCode!=57 && event.keyCode!=8 && event.keyCode!=46 && event.keyCode!=37 && event.keyCode!=39 && event.keyCode!=96 && event.keyCode!=97 && event.keyCode!=98 && event.keyCode!=99 && event.keyCode!=100 && event.keyCode!=101 && event.keyCode!=102 && event.keyCode!=103 && event.keyCode!=104 && event.keyCode!=105)) return false;"></asp:TextBox>
                                             </div>
                                             <div class="col-12 col-md-4" style="padding: 2px;">
                                                <asp:Label ID="lblCUIT" runat="server" for="dni" style="padding: 1px;" Text="CUIT:"></asp:Label>
                                                <asp:TextBox ID="txtCUIT" class="form-control input-sm" placeholder="Ingresá el CUIT" onkeydown="if((this.value.length>=13 && event.keyCode!=8 && event.keyCode!=39 && event.keyCode!=37 && event.keyCode!=46 && event.keyCode!=9) || (event.keyCode!=48 && event.keyCode!=9 && event.keyCode!=49 && event.keyCode!=50 && event.keyCode!=51 && event.keyCode!=52 && event.keyCode!=53 && event.keyCode!=54 && event.keyCode!=55 && event.keyCode!=56 && event.keyCode!=57 && event.keyCode!=8 && event.keyCode!=46 && event.keyCode!=37 && event.keyCode!=39 && event.keyCode!=96 && event.keyCode!=97 && event.keyCode!=98 && event.keyCode!=99 && event.keyCode!=100 && event.keyCode!=101 && event.keyCode!=102 && event.keyCode!=103 && event.keyCode!=104 && event.keyCode!=105)) return false; return validarCUIT(event)" Style="padding: 1px; margin: 1px;" runat="server"></asp:TextBox>
                                             </div>
                                             <div class="col-12 col-md-4" style="padding: 4px;">
                                                <asp:Label ID="lblGenero" runat="server" for="Genero" style="padding: 1px;" Text="Género:"></asp:Label>
                                                <asp:DropDownList ID="ddlTipoSexo" runat="server" CssClass="btn btn-secondary dropdown-toggle" Width="100%">
                                                   <asp:ListItem>Femenino</asp:ListItem>
                                                   <asp:ListItem>Masculino</asp:ListItem>
                                                   <asp:ListItem>Otro</asp:ListItem>
                                                </asp:DropDownList>
                                             </div>
                                          </div>
                                          <div class="row">
                                             <div class="col-md-4" style="padding: 2px;">
                                                <asp:Label ID="lblTelefono" runat="server" for="telefono" style="padding: 1px;" Text="Teléfono:"></asp:Label>
                                                <asp:TextBox ID="txtTelefono" class="form-control input-sm" placeholder="Ingresá el teléfono" Style="padding: 1px; margin: 1px;" runat="server"></asp:TextBox>
                                             </div>
                                             <div class="col-md-8" style="padding: 2px;">
                                                <asp:Label ID="lblDomicilio" runat="server" for="domicilio" style="padding: 1px;" Text="Domicilio:"></asp:Label>
                                                <asp:TextBox ID="txtDomicilio" runat="server" class="form-control input-group-sm" Type="text" placeholder="Ingresá el domicilio" Style="padding: 1px; margin: 1px;"></asp:TextBox>
                                                <div id="map"></div>
                                             </div>
                                          </div>
                                          <div class="row">
                                             <div class="col-sm-3" style="padding: 1px;">
                                                <asp:Button ID="btnModificar" runat="server" Text="Modificar" type="button" class="btn btn-primary btn-sm" Style="margin: 1px; width: 100%;" UseSubmitBehavior="False" OnClick="btnModificarUsuario" />
                                             </div>
                                             <div class="col-sm-3" style="padding: 1px;">
                                                <asp:Button ID="btnEliminar" runat="server" Text="Eliminar" type="button" class="btn btn-primary btn-sm" Style="margin: 1px; width: 100%;" data-toggle="modal" data-target="#ModalEliminarUsuario" OnClientClick="return false;" />
                                             </div>
                                             <div class="col-sm-3" style="padding: 1px;">
                                                <asp:Button ID="btnCrearUsuario" runat="server" Text="Crear Usuario" type="button" class="btn btn-primary btn-sm" Style="margin: 1px; width: 100%;" OnClick="btnCrearUsuario_Click" OnClientClick="validarDatosbtnCrearUsuario()" />
                                             </div>
                                             <div class="col-sm-3" style="padding: 1px;">
                                                <asp:Button ID="btnBuscarUsuario" runat="server" Text="Buscar" class="btn btn-primary btn-sm" Style="margin: 1px; width: 100%;" OnClick="btnBuscarGuardarUsuario" />
                                             </div>
                                          </div>
                                          <asp:Panel ID="pnlNoBloqueado" Width="100%" runat="server">
                                             <div class="row">
                                                <div class="col-12" style="padding: 1px;">
                                                   <asp:Button ID="btnHistorial" runat="server" Text="Historial de Cambios" class="btn btn-primary btn-sm" Style="margin: 1px; width: 100%;" OnClick="btnHistorial_Click" />
                                                </div>
                                             </div>
                                          </asp:Panel>
                                          <asp:Panel ID="pnlBloqueado" Width="100%" runat="server">
                                             <div class="row">
                                                <div class="col-sm-6 col-12" style="padding: 1px;">
                                                   <asp:Button ID="btnHistorialBloqueado" runat="server" Text="Historial de Cambios" class="btn btn-primary btn-sm" Style="margin: 1px; width: 100%;" OnClick="btnHistorialBloqueado_Click" />
                                                </div>
                                                <div class="col-sm-6 col-12" style="padding: 1px;">
                                                   <asp:Button ID="btnDesbloquear" runat="server" Text="Desbloquear" class="btn btn-primary btn-sm" Style="margin: 1px; width: 100%;" OnClick="btnDesbloquear_Click" />
                                                </div>
                                             </div>
                                          </asp:Panel>
                                       </div>
                                    </div>
                                    <div class="col-md-6 col-12" style="padding: 2px 2px 2px 5px;">
                                       <div class="container-fluid">
                                          <div class="row">
                                             <div class="col-12" style="padding-left:0px; padding-right:0px; padding-top: 15px; padding-bottom: 0px;">
                                                <asp:Label ID="lblPermisos" runat="server" Text="Permisos" Font-Size="Large"></asp:Label>
                                                <hr style="margin-top: 5px; margin-bottom: 10px" />
                                             </div>
                                          </div>
                                          <div class="row">
                                             <div class="col-5" style="padding: 1px;">
                                                <div class="container-fluid">
                                                   <div class="row">
                                                      <div class="col-12" style="padding:0px;">
                                                         <asp:Label ID="lblAsignados" runat="server" Text="Asignados" Font-Size="Medium" ></asp:Label>
                                                      </div>
                                                   </div>
                                                   <div class="row">
                                                      <div class="col-12" style="background-color:#f5f3f0; padding: 0px; height: 298px; overflow: auto;">
                                                         <asp:GridView ID="GvPermisosAsignadosUsuario" runat="server"  BorderWidth="0px" CellPadding="4" Style="overflow:scroll" AutoGenerateColumns="False" OnRowDataBound="gvPermisosAsignadoUsuario_RowDataBound" OnSelectedIndexChanged="gvPermisosAsignadoUsuario_SelectedIndexChanged" GridLines="Horizontal" BorderColor="#F5F3F0">
                                                            <PagerStyle BackColor="#2461BF" ForeColor="White" HorizontalAlign="Left"></PagerStyle>
                                                            <HeaderStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" HorizontalAlign="Left" ></HeaderStyle>
                                                            <RowStyle BackColor="#f5f3f0" HorizontalAlign="Left" />
                                                            <AlternatingRowStyle BackColor="#ffffff" HorizontalAlign="Left" />
                                                            <Columns>
                                                               <asp:BoundField DataField="Codigo" HeaderText="Cod." HeaderStyle-Wrap="False" ItemStyle-Wrap="False">
                                                                  <HeaderStyle Width="80px"></HeaderStyle>
                                                               </asp:BoundField>
                                                               <asp:BoundField DataField="Nombre" HeaderText="Nombre" HeaderStyle-Wrap="False" ItemStyle-Wrap="False">
                                                                  <HeaderStyle Width="220px"></HeaderStyle>
                                                               </asp:BoundField>
                                                               <asp:CommandField ShowSelectButton="True" Visible="False" />
                                                            </Columns>
                                                         </asp:GridView>
                                                      </div>
                                                   </div>                                              
                                                </div>
                                             </div>
                                             <div class="col-2 align-self-center" style="padding: 2px; margin: 0px; text-align: center;">
                                                <asp:Button ID="btnAsignarPermisoUsuario" runat="server" style="margin-bottom: 10px;" Text="<<" Height="80" class="btn btn-secondary" UseSubmitBehavior="False" OnClick="btnAsignarUsuario_Click" />
                                                <asp:Button ID="btnDesasignarPermisoUsuario" runat="server" style="margin-top: 10px;" Text=">>" Height="80" class="btn btn-secondary" UseSubmitBehavior="False" OnClick="btnDesasignarUsuario_Click" />
                                             </div>
                                             <div class="col-5" style="padding: 1px;">
                                                <div class="container-fluid">
                                                   <div class="row">
                                                      <div class="col-12" style="padding:0px;">
                                                         <asp:Label ID="lblDisponibles" runat="server" Text="Disponibles" Font-Size="Medium"></asp:Label>
                                                      </div>
                                                   </div>
                                                   <div class="row">
                                                      <div class="col-12"style="background-color:#f5f3f0; padding: 0px; height: 298px; overflow: auto;">
                                                         <asp:GridView ID="gvPermisosDisponiblesUsuario" runat="server" BorderWidth="0px" CellPadding="4" Style="overflow:scroll" AutoGenerateColumns="False" OnRowDataBound="gvPermisosDisponiblesUsuario_RowDataBound" OnSelectedIndexChanged="gvPermisosDisponiblesUsuario_SelectedIndexChanged" GridLines="Horizontal" BorderColor="#F5F3F0">
                                                            <PagerStyle BackColor="#2461BF" ForeColor="White" HorizontalAlign="Left"></PagerStyle>
                                                            <HeaderStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" HorizontalAlign="Left"></HeaderStyle>
                                                            <RowStyle BackColor="#f5f3f0" HorizontalAlign="Left" />
                                                            <AlternatingRowStyle BackColor="#ffffff" HorizontalAlign="Left" />
                                                            <Columns>
                                                               <asp:BoundField DataField="Codigo" HeaderText="Cod." HeaderStyle-Wrap="False" ItemStyle-Wrap="False">
                                                                  <HeaderStyle Width="80px"></HeaderStyle>
                                                               </asp:BoundField>
                                                               <asp:BoundField DataField="Nombre" HeaderText="Nombre" HeaderStyle-Wrap="False" ItemStyle-Wrap="False">
                                                                  <HeaderStyle Width="220px"></HeaderStyle>
                                                               </asp:BoundField>
                                                               <asp:CommandField ShowSelectButton="True" Visible="False" />
                                                            </Columns>
                                                         </asp:GridView>
                                                      </div>
                                                   </div>
                                                </div>
                                             </div>
                                          </div>
                                       </div>
                                    </div>
                                 </div>                                        
                              </div>                  
                              <%--Resultados--%>
                              <div class="container">
                                 <div class="row">
                                    <div class="col-12" style="padding-left:0px; padding-top: 0px; padding-bottom: 10px;">
                                       <asp:Label ID="lblResultados" runat="server" Text="Resultados" Font-Size="Large"></asp:Label>
                                       <hr style="margin-top: 5px" />
                                    </div>
                                 </div>
                                 <div class="row">
                                    <div class="col-sm-12" style="background-color:#f5f3f0; height: 400px; overflow: auto; padding-left: 0px; padding-right: 0px;">
                                       <asp:GridView ID="gvResultados" runat="server" BorderWidth="0px" CellPadding="4" Style="overflow:scroll" AutoGenerateColumns="False" Height="100px" OnRowDataBound="gvResultados_RowDataBound" OnSelectedIndexChanged="gvResultados_SelectedIndexChanged" GridLines="Horizontal" BorderColor="#F5F3F0" >
                                          <PagerStyle BackColor="#2461BF" ForeColor="White" HorizontalAlign="Left"></PagerStyle>                  
                                          <HeaderStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" HorizontalAlign="Left"></HeaderStyle>
                                          <RowStyle BackColor="#f5f3f0" HorizontalAlign="Left" />
                                          <AlternatingRowStyle BackColor="#ffffff" HorizontalAlign="Left" />
                                          <FooterStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White"></FooterStyle>
                                          <Columns>
                                             <asp:BoundField DataField="NombreUsuario" HeaderText="Usuario" ItemStyle-HorizontalAlign="Left" HtmlEncode="False">          
                                                <HeaderStyle Width="155px"></HeaderStyle>
                                             </asp:BoundField>
                                             <asp:BoundField DataField="Nombre" HeaderText="Nombre" ItemStyle-HorizontalAlign="Left" HtmlEncode="False">
                                                <HeaderStyle Width="5px"></HeaderStyle>                                      
                                                <ItemStyle HorizontalAlign="Left" />
                                             </asp:BoundField>
                                             <asp:BoundField DataField="Apellido" HeaderText="Apellido" ItemStyle-HorizontalAlign="Left" HtmlEncode="False" >
                                                <HeaderStyle Width="5px"></HeaderStyle>                                      
                                                <ItemStyle HorizontalAlign="Left" />
                                             </asp:BoundField>
                                             <asp:BoundField DataField="Email" HeaderText="Email" ItemStyle-HorizontalAlign="Left" HtmlEncode="False">
                                                <HeaderStyle Width="5px"></HeaderStyle>                                      
                                                <ItemStyle HorizontalAlign="Left" />
                                             </asp:BoundField>
                                             <asp:BoundField DataField="DNI" HeaderText="DNI" ItemStyle-HorizontalAlign="Left" HtmlEncode="False">
                                                <HeaderStyle Width="5px"></HeaderStyle>                                      
                                                <ItemStyle HorizontalAlign="Left" />
                                             </asp:BoundField>
                                             <asp:BoundField DataField="Sexo" HeaderText="Sexo" ItemStyle-HorizontalAlign="Left"  HtmlEncode="False">
                                                <HeaderStyle Width="5px"></HeaderStyle>                                      
                                                <ItemStyle HorizontalAlign="Left" />
                                             </asp:BoundField>
                                             <asp:BoundField DataField="Telefono" HeaderText="Telefono" ItemStyle-HorizontalAlign="Left" HtmlEncode="False">
                                                <HeaderStyle Width="5px"></HeaderStyle>
                                                <ItemStyle HorizontalAlign="Left" />
                                             </asp:BoundField>
                                             <asp:BoundField DataField="CUIT" HeaderText="CUIT" ItemStyle-HorizontalAlign="Left" HeaderStyle-Wrap="False" ItemStyle-Wrap="False" HeaderStyle-Width="155px" ItemStyle-Width="155px" HtmlEncode="False">                                 
                                                <HeaderStyle Width="155px"></HeaderStyle>
                                                <ItemStyle HorizontalAlign="Left" Width="155px" />
                                             </asp:BoundField>
                                             <asp:BoundField DataField="Domicilio" HeaderText="Domicilio" ItemStyle-HorizontalAlign="Left"  HeaderStyle-Wrap="False" ItemStyle-Wrap="False" HeaderStyle-Width="155px" ItemStyle-Width="155px" HtmlEncode="False">
                                                <HeaderStyle Width="155px"></HeaderStyle>
                                                <ItemStyle HorizontalAlign="Left" Width="155px" />
                                             </asp:BoundField>
                                             <asp:BoundField DataField="TipoUsuario" HeaderText="Tipo" ItemStyle-HorizontalAlign="Left" HtmlEncode="False" >
                                                <HeaderStyle Width="5px"></HeaderStyle>                                      
                                                <ItemStyle HorizontalAlign="Left" />
                                             </asp:BoundField>
                                             <asp:BoundField DataField="FechaAlta" DataFormatString="{0:dd/MM/yyyy}" HeaderText="Fecha de Alta" ItemStyle-HorizontalAlign="Left" HeaderStyle-Wrap="False" ItemStyle-Wrap="False" HeaderStyle-Width="155px" ItemStyle-Width="155px">
                                                <HeaderStyle Width="155px"></HeaderStyle>
                                                <ItemStyle HorizontalAlign="Left" Width="155px" />
                                             </asp:BoundField>
                                             <asp:BoundField DataField="Habilitado" HeaderText="Habilitado" ItemStyle-HorizontalAlign="Left" >
                                                <HeaderStyle Width="5px"></HeaderStyle>                                      
                                                <ItemStyle HorizontalAlign="Left" />
                                             </asp:BoundField>
                                             <asp:CommandField ShowSelectButton="True" Visible="False" />
                                          </Columns>
                                       </asp:GridView>
                                       <br />
                                    </div>
                                 </div>                          
                              </div>
                           </ContentTemplate>
                        </asp:UpdatePanel>
                     </div> 
                     <%--********** Panel Perfiles **********--%>
                     <div id="Perfiles" class="container tab-pane fade">
                        <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                           <ContentTemplate>
                              <div class="container-fluid">
                                 <div class="row">
                                    <div class="col-12 col-sm-6 col-md-4 col-lg-3" style="padding-left:0px; padding-right:5px; padding-top: 15px; padding-bottom: 10px;">
                                       <asp:Label ID="lblPerfiles" runat="server" Text="Perfiles" Font-Size="Large" ></asp:Label>
                                       <asp:DropDownList ID="ddlFamilias" runat="server" CssClass="btn btn-secondary dropdown-toggle" Style="width: 100%;" OnSelectedIndexChanged="ddlFamilias_SelectedIndexChanged" AutoPostBack="True">
                                       </asp:DropDownList>
                                    </div>                             
                                    <div class="col-12 col-sm-6 col-md-4 col-lg-3 align-self-end" style="padding-left:0px; padding-right:5px; padding-bottom: 6px;">
                                       <button id="btnCrearPerfil" type="button" class="btn btn-primary" style="margin-bottom: 4px; margin-top:15px; width: 100%;" data-toggle="modal" data-target="#ModalCrearPerfil">Crear Perfil</button>
                                    </div>
                                 </div>
                                 <div class="row">
                                    <div class="col-5" style="padding: 1px;">
                                       <div class="container-fluid">
                                          <div class="row">
                                             <div class="col-12" style="padding:0px;">
                                                <asp:Label ID="lblPermisosAsignado" runat="server" Text="Permisos Asignados"></asp:Label>
                                                <hr style="margin-top: 5px" />
                                             </div>
                                          </div>
                                          <div class="row">
                                             <div class="col-12" style="background-color:#f5f3f0; padding: 0px; height: 358px; overflow: auto;">
                                                <asp:GridView ID="gvPermisosAsignado" runat="server" BorderWidth="0px" CellPadding="4" Style="overflow:scroll" AutoGenerateColumns="False" OnRowDataBound="GvPermisosAsignado_RowDataBound" OnSelectedIndexChanged="GvPermisosAsignado_SelectedIndexChanged" GridLines="Horizontal" BorderColor="#F5F3F0">
                                                   <PagerStyle BackColor="#2461BF" ForeColor="White" HorizontalAlign="Left"></PagerStyle>
                                                   <HeaderStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" HorizontalAlign="Left"></HeaderStyle>
                                                   <RowStyle BackColor="#f5f3f0" HorizontalAlign="Left" />
                                                   <AlternatingRowStyle BackColor="#ffffff" HorizontalAlign="Left" />
                                                   <Columns>
                                                      <asp:BoundField DataField="Codigo" HeaderText="Código" HeaderStyle-Wrap="False" ItemStyle-Wrap="False">
                                                         <HeaderStyle Width="37px"></HeaderStyle>
                                                      </asp:BoundField>
                                                      <asp:BoundField DataField="Nombre" HeaderText="Nombre" HeaderStyle-Wrap="False" ItemStyle-Wrap="False">
                                                         <HeaderStyle Width="302px"></HeaderStyle>
                                                      </asp:BoundField>
                                                      <asp:BoundField DataField="EsPerfil" HeaderText="Es Perfil" HeaderStyle-Wrap="False" ItemStyle-Wrap="False">
                                                         <HeaderStyle Width="39px"></HeaderStyle>
                                                      </asp:BoundField>
                                                      <asp:CommandField ShowSelectButton="True" Visible="False" />
                                                   </Columns>
                                                </asp:GridView>
                                             </div>
                                          </div>
                                       </div>
                                    </div>
                                    <div class="col-2 align-self-center" style="padding: 2px; margin: 0px; text-align: center;">
                                       <div class="container-fluid">
                                          <div class="row">
                                             <div class="col-12">
                                                <asp:Button ID="btnAsignar" runat="server" style="margin-bottom: 10px;" Text="<<" Height="80" class="btn btn-secondary" UseSubmitBehavior="False" OnClick="BtnAsignar_Click" />
                                             </div>
                                          </div>
                                          <div class="row">
                                             <div class="col-12">
                                                <asp:Button ID="btnDesasignar" runat="server" style="margin-top: 10px;" Text=">>" Height="80" class="btn btn-secondary" UseSubmitBehavior="False" OnClick="btnDesasignar_Click" />
                                             </div>
                                          </div>
                                       </div>    
                                    </div>
                                    <div class="col-5" style="padding: 1px;">
                                       <div class="container-fluid">
                                          <div class="row">
                                             <div class="col-12" style="padding:0px;">
                                                <asp:Label ID="lblPermisosDisponibles" runat="server" Text="Permisos Disponibles"></asp:Label>
                                                <hr style="margin-top: 5px" />
                                             </div>
                                          </div>
                                          <div class="row">
                                             <div class="col-12" style="background-color:#f5f3f0; padding: 0px; height: 358px; overflow: auto;">
                                                <asp:GridView ID="gvPermisosDisponibles" runat="server" BorderWidth="0px" CellPadding="4" Style="overflow:scroll" AutoGenerateColumns="False" OnRowDataBound="GvPermisosDisponibles_RowDataBound" OnSelectedIndexChanged="GvPermisosDisponibles_SelectedIndexChanged" GridLines="Horizontal" BorderColor="#F5F3F0">
                                                   <PagerStyle BackColor="#2461BF" ForeColor="White" HorizontalAlign="Left"></PagerStyle>
                                                   <HeaderStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" HorizontalAlign="Left"></HeaderStyle>
                                                   <RowStyle BackColor="#f5f3f0" HorizontalAlign="Left" />
                                                   <AlternatingRowStyle BackColor="#ffffff" HorizontalAlign="Left" />                                 
                                                   <Columns>
                                                      <asp:BoundField DataField="Codigo" HeaderText="Código" HeaderStyle-Wrap="False" ItemStyle-Wrap="False">
                                                         <HeaderStyle Width="37px"></HeaderStyle>
                                                      </asp:BoundField>
                                                      <asp:BoundField DataField="Nombre" HeaderText="Nombre" HeaderStyle-Wrap="False" ItemStyle-Wrap="False">
                                                         <HeaderStyle Width="302px"></HeaderStyle>
                                                      </asp:BoundField>
                                                      <asp:BoundField DataField="EsPerfil" HeaderText="Es Perfil" HeaderStyle-Wrap="False" ItemStyle-Wrap="False">
                                                         <HeaderStyle Width="39px"></HeaderStyle>
                                                      </asp:BoundField>
                                                      <asp:CommandField ShowSelectButton="True" Visible="False" />
                                                   </Columns>
                                                </asp:GridView>                                         
                                             </div>
                                          </div>
                                       </div>
                                    </div>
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

   <%-- ******** Modals ******--%>

   <!-- Modal Eliminar Usuario-->
   <div class="modal fade align-items-center" id="ModalEliminarUsuario" tabindex="-1" role="dialog">
      <div class="modal-dialog align-items-center" style="align-content:center; text-align:center; align-self:center" role="document">
         <div class="modal-content">
            <div class="modal-header" style="vertical-align: middle; text-align: center">
               <asp:Label ID="lblModalEliminarHead" runat="server" Font-Bold="true" Font-Size="X-Large" Text="¿Estás seguro?" class="modal-title" style="vertical-align: middle; text-align: center"></asp:Label>
            </div>
            <div class="modal-body" style="vertical-align: middle; text-align: center">
               <asp:Label ID="lblModalEliminarBody" runat="server" Font-Size="Large" Text="Presiona OK para eliminar el usuario del sistema..."></asp:Label>
            </div>
            <div class="modal-footer">
               <asp:Button ID="btnModalEliminarUsuarioCancelar" runat="server" data-dismiss="modal" Text="Cancelar" OnClientClick="return Cancelar();" class="btn" UseSubmitBehavior="False" />
               <asp:Button ID="btnModalEliminarUsuarioOK" runat="server" Text="OK" OnClientClick="" class="btn btn-danger" OnClick="btnEliminar_Click" UseSubmitBehavior="True" />
            </div>
         </div>
         <!-- /.modal-content -->
      </div>
      <!-- /.modal-dialog -->
   </div>
   <!-- /.modal -->

   <!-- Modal Crear Perfil-->
   <div class="modal fade" id="ModalCrearPerfil" tabindex="-1" role="dialog">
      <div class="modal-dialog" role="document">
         <div class="modal-content">
            <div class="modal-header" style="vertical-align: middle; text-align: center">
               <asp:Label ID="lblModalCrearPerfilTitulo" runat="server" Font-Bold="true" Font-Size="X-Large" Text="Ingrese los datos del perfil a crear." class="modal-title" style="vertical-align: middle; text-align: center"></asp:Label>
            </div>
            <div class="modal-body">
               <asp:Label ID="lblModalCrearPerfilCodigo" runat="server" Text="Código:"></asp:Label>
               <asp:TextBox ID="txtModalCrearPerfilCodigo" runat="server" class="form-control input-sm"></asp:TextBox>
               <asp:Label ID="lblModalCrearPerfilNombre" runat="server" Text="Nombre:"></asp:Label>
               <asp:TextBox ID="txtModarlCrearPerfilNombre" runat="server" class="form-control input-sm"></asp:TextBox>
            </div>
            <div class="modal-footer">
               <asp:Button ID="btnCancelarPerfil" runat="server" data-dismiss="modal" Text="Cancelar" OnClientClick="return CancelarPerfil();" class="btn" UseSubmitBehavior="False" />
               <asp:Button ID="btnAceptarBajaPerfil" runat="server" Text="OK" OnClientClick="" class="btn btn-primary" OnClick="CrearPerfil" UseSubmitBehavior="False" />
            </div>
         </div>
         <!-- /.modal-content -->
      </div>
      <!-- /.modal-dialog -->
   </div>
   <!-- /.modal -->

   <!-- Modal Eliminar Perfil-->
   <div class="modal fade" id="ModalEliminarPerfil" tabindex="-1" role="dialog">
      <div class="modal-dialog" role="document">
         <div class="modal-content">
            <div class="modal-header" style="vertical-align: middle; text-align: center">
               <asp:Label ID="Label1" runat="server" Font-Bold="true" Font-Size="X-Large" Text="Esta a punto de eliminar el perfil." class="modal-title" style="vertical-align: middle; text-align: center"></asp:Label>
            </div>
            <div class="modal-footer">
               <asp:Button ID="btnModalEliminarPerfilCancelar" runat="server" data-dismiss="modal" Text="Cancelar" OnClientClick="return EliminarPerfil();" class="btn" UseSubmitBehavior="False" />
               <asp:Button ID="btnModalEliminarPerfilOK" runat="server" Text="OK" OnClientClick="" class="btn btn-primary" OnClick="EliminarPerfil" UseSubmitBehavior="False" />
            </div>
         </div>
         <!-- /.modal-content -->
      </div>
      <!-- /.modal-dialog -->
    </div>
   <!-- /.modal -->

   <%-- ****** End Modals ******--%>

   <asp:HiddenField ID="HiddenFieldLat" runat="server" />
   <asp:HiddenField ID="HiddenFieldLog" runat="server" />

    

</asp:Content>
