<%@ Page Title="" Language="C#" MasterPageFile="~/PrincipalProveedor.Master" AutoEventWireup="true" CodeBehind="MisContratosProveedor.aspx.cs" Inherits="ANAVI.MisContratosProveedor" UICulture="es" Culture="es-AR" EnableEventValidation="false" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    
   <script src="https://kit.fontawesome.com/e9be0fd633.js"></script>
   <meta name="viewport" content="width=device-width, initial-scale=1" />
   <script src="Scripts/jquery-3.3.1.min.js"></script>
   <link href="CSS/StyleSheet1.css" rel="stylesheet" />
   <%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>

</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    
   <%--Barras--%>
   <style>

      * {
         box-sizing: border-box;
      }

      .fa {
         font-size: 25px;
      }

      .checked {
         color: orange;
      }

      /* Three column layout */
      .side {
         float: left;
         width: 15%;
         margin-top: 10px;
      }

      .middle {
         margin-top: 20px;
         float: left;
         width: 70%;
      }

      /* Place text to the right */
      .right {
         text-align: left;
         align-content: center;
         padding-left: 12px;
      }

      /* Clear floats after the columns */
      /*.row:after {
            content: "";
            display: table;
            clear: both;
        }*/

        /* The bar container */
       .bar-container {
          width: 100%;
          background-color: #f1f1f1;
          text-align: center;
          align-content: end;
          color: white;
       }

       /* Individual bars */
       .bar-5 {
          width: 55%;
          height: 6px;
          background-color: #2196F3;
       }

       .bar-4 {
          width: 33%;
          height: 6px;
          background-color: #2196F3;
       }

       .bar-3 {
          width: 11%;
          height: 6px;
          background-color: #2196F3;
       }

       .bar-2 {
          width: 0%;
          height: 6px;
          background-color: #2196F3;
       }

       .bar-1 {
          width: 0%;
          height: 6px;
          background-color: #2196F3;
       }

       /* Responsive layout - make the columns stack on top of each other instead of next to each other */
       @media (max-width: 180px) {
            .side, .middle {
                width: 100%;
            }

            .right {
                display: none;
            }
        }
  
    </style>

   <%--Estrellas--%>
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

   <asp:ScriptManager ID="ScriptManager1" runat="server">
   </asp:ScriptManager>

   <div class="container-fluid" style="background-color: #f5f3f0; height: auto; width: auto">
      <div class="row justify-content-md-center" style="padding-top: 0px; padding-bottom: 22px">
         <div class="col col-lg-11" style="clip: rect(22px, auto, auto, auto)">
            <%-- Mi cuenta --%>
            <div class="container-fluid" style="background-color: #f5f3f0; padding: 0px">
               <div class="row" style="margin:0px; padding:0px">
                  <div class="col align-baseline" style="padding: 10px 0px 10px 0px">
                     <asp:Label ID="lblMisContratos" runat="server" Font-Size="X-Large" Text="Mis contratos"></asp:Label>
                  </div>
               </div>
            </div>
            <%-- Card --%>
            <div class="card" style="width: 100%; padding-top: 22px; padding-bottom: 22px; padding-left: 0px; padding-right: 0px; margin-bottom: 25px;">
               <div class="container-fluid">
                  <div class="row justify-content-center" style="padding-bottom: 8px;">
                     <div class="col-12">
                        <div class="container">
                           <div class="row">
                              <div class="col-12" style="padding-left:0px; padding-right:0px; padding-top: 0px; padding-bottom: 0px;">
                                 <asp:Label ID="lblContratos" runat="server" Font-Size="Large" Text="Contratos" ></asp:Label>
                                 <hr style="margin-top: 5px" />
                              </div>
                           </div>
                           <div class="row">
                              <div class="col-12" style="background-color:#f5f3f0; height: 400px; overflow: auto; padding: 0px">
                                 <asp:UpdatePanel ID="UpdatePanelMisContratos" runat="server">
                                    <ContentTemplate>                                       
                                       <asp:GridView ID="gvMisContratos" runat="server" BorderWidth="0px" CellPadding="4"  Style="overflow:scroll" AutoGenerateColumns="False" OnRowDataBound="gvMisContratos_RowDataBound" OnSelectedIndexChanged="gvMisContratos_SelectedIndexChanged" GridLines="Horizontal" BorderColor="#F5F3F0" DataKeyNames="ID" ShowHeaderWhenEmpty="true" >
                                                   <HeaderStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" HorizontalAlign="Left"></HeaderStyle>
                                                   <FooterStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White"></FooterStyle>                                                    
                                                   <PagerStyle BackColor="#2461BF" ForeColor="White" HorizontalAlign="Left" ></PagerStyle>
                                                   <RowStyle BackColor="#f5f3f0" HorizontalAlign="Left" />
                                                   <AlternatingRowStyle BackColor="#ffffff" HorizontalAlign="Left" />
                                                   <Columns>
                                                      <%--Estado--%>
                                                      <asp:BoundField DataField="Estado" HeaderText="Estado" HeaderStyle-Wrap="False" ItemStyle-Wrap="False" ItemStyle-Width="20px" HeaderStyle-Width="20px" ControlStyle-Width="20px" FooterStyle-Wrap="False">
                                                         <HeaderStyle Width="30px"></HeaderStyle>
                                                      </asp:BoundField>
                                                      <%--Fecha de Creación--%>
                                                      <asp:BoundField DataField="Evento.FechaDeCreacion" HeaderText="Fecha de Creación" HeaderStyle-Wrap="False" ItemStyle-Wrap="False" DataFormatString="{0:dd/MM/yyyy}" >
                                                         <HeaderStyle Width="60px"></HeaderStyle>
                                                      </asp:BoundField>
                                                      <%--Contacto--%>
                                                      <asp:TemplateField HeaderText="Contacto" HeaderStyle-Width="220px" HeaderStyle-Wrap="False" ItemStyle-Wrap="False">
                                                         <ItemTemplate>
                                                            <asp:Label ID="LastNameLabel"
                                                               Text='<%#DataBinder.Eval(Container.DataItem, "Evento.Organizador.Nombre")%>'
                                                               runat="server" />
                                                            <asp:Label ID="FirstNameLabel"
                                                               Text='<%#DataBinder.Eval(Container.DataItem, "Evento.Organizador.Apellido")%>'
                                                               runat="server" />
                                                         </ItemTemplate>
                                                      </asp:TemplateField>
                                                      <%--Fecha del Evento--%>
                                                      <asp:TemplateField HeaderText="Fecha del Evento" HeaderStyle-Wrap="False" ItemStyle-Wrap="False" >
                                                         <ItemTemplate>
                                                            <%#DataBinder.Eval(Container.DataItem, "Evento.FechaDelEvento","{0:dd/MM/yyyy}")%>
                                                         </ItemTemplate>
                                                      </asp:TemplateField>
                                                      <%--Cantidad de Asistentes--%>
                                                      <asp:TemplateField HeaderText="Cant. de Asistentes" HeaderStyle-Wrap="False" ItemStyle-Wrap="False" >
                                                         <ItemTemplate>
                                                            <%#DataBinder.Eval(Container.DataItem, "Evento.CantidadDeAsistentes","{0:n0}")%>
                                                         </ItemTemplate>
                                                      </asp:TemplateField>
                                                      <%--Servicio--%>
                                                      <asp:TemplateField HeaderText="Servicio" HeaderStyle-Width="220px"  HeaderStyle-Wrap="False" ItemStyle-Wrap="False" >
                                                         <ItemTemplate>
                                                            <%#DataBinder.Eval(Container.DataItem, "Servicio.Nombre")%>
                                                         </ItemTemplate>
                                                      </asp:TemplateField>
                                                      <%--Importe Mínimo--%>
                                                      <asp:TemplateField HeaderText="Importe Mínimo"  HeaderStyle-Wrap="False" ItemStyle-Wrap="False" >
                                                         <ItemTemplate>
                                                            <%#DataBinder.Eval(Container.DataItem, "Servicio.PrecioMinimo", "{0:C2}")%>
                                                         </ItemTemplate>
                                                      </asp:TemplateField>
                                                      <%--Importe Total--%>
                                                      <asp:BoundField DataField="Importe" DataFormatString="{0:C2}" HeaderText="Importe Total" HeaderStyle-Wrap="False" ItemStyle-Wrap="False">
                                                      </asp:BoundField>
                                                    </Columns>
                                                </asp:GridView>
                                    </ContentTemplate>
                                 </asp:UpdatePanel>
                              </div>
                           </div>
                        </div>
                     </div>
                  </div>
                  <div class="row justify-content-center">
                     <div class="col-12">
                        <div class="container">
                           <div class="row">
                              <div class="col-12" style="padding-left:0px; padding-right:0px; padding-top: 0px; padding-bottom: 0px;">
                                 <asp:Label ID="lblDetalle" runat="server" Font-Size="Large" Text="Detalle" ></asp:Label>
                                 <hr style="margin-top: 5px" />
                              </div>
                           </div>
                           <div class="row">
                              <div class="col-12">
                                 <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                                    <ContentTemplate>
                                       <div class="row justify-content-left">
                                          <div class="col-12"  style="padding-bottom: 7px">
                                             <asp:Label class="badge badge-pill badge-warning" ID="lblEstado" runat="server" Text="Estado" Font-Size="Large"></asp:Label>
                                          </div>
                                       </div>
                                       <div class="row justify-content-left" style="padding-bottom: 7px">
                                                   <div class="col-12 col-md-4">
                                                      <asp:Label ID="lblContactoTitulo" runat="server" Text="Contacto:" Font-Bold="True"></asp:Label>
                                                        <br />
                                                      <asp:Label ID="lblContactoContenido" runat="server" Text="Nombre Contacto"></asp:Label>
                                                   </div>
                                                   <div class="col-12 col-md-4">
                                                      <asp:Label ID="lblTelefonoTitulo" runat="server" Text="Teléfono:" Font-Bold="True"></asp:Label>
                                                      <br />
                                                      <asp:Label ID="lblTelefonoContenido" runat="server" Text="11-5555-5555"></asp:Label>
                                                   </div>
                                                   <div class="col-12 col-md-4">
                                                      <asp:Label ID="lblMailtitulo" runat="server" Text="Mail:" Font-Bold="True"></asp:Label>
                                                      <br />
                                                      <asp:Label ID="lblMailContenido" runat="server" Text="mail@mail.com"></asp:Label>
                                                   </div>
                                                </div>                                                
                                       <div class="row justify-content-left" style="padding-bottom: 7px">
                                                   <%--Fecha de Creacion--%>
                                                   <div class="col-12 col-md-6 col-lg-2">
                                                      <asp:Image ID="imgFechaDeCreacion" runat="server" ImageUrl="~/Images/ic_calendar.ico" Height="22" Width="22" />
                                                      <asp:Label ID="lblTituloFechaDeCreacion" runat="server" Text="Fecha de Creación:" Font-Bold="True"></asp:Label>
                                                      <br />
                                                      <asp:Label ID="lblContenidoFechaDeCreacion" runat="server" Text=""></asp:Label>
                                                   </div>
                                                   <%--Fecha del Evento--%>
                                                   <div class="col-12 col-md-6 col-lg-2">
                                                      <asp:Image ID="imgFechaDelEvento" runat="server" ImageUrl="~/Images/ic_calendar.ico" Height="22" Width="22" />
                                                      <asp:Label ID="lblFechaDelEvento" runat="server" Text="Fecha del Evento:" Font-Bold="True"></asp:Label>
                                                      <br />
                                                      <asp:Label ID="lblContenidoFechaDelEvento" runat="server" Text=""></asp:Label>
                                                   </div>
                                                   <%--Cantidad de Asistentes--%>
                                                   <div class="col-12 col-md-6 col-lg-2">
                                                      <asp:Image ID="imgCantidadDeAsistentes" runat="server" ImageUrl="~/Images/Asistentes.jpg" Height="31" Width="31" />
                                                      <asp:Label ID="lblTituloCantidadDeAsistentes" runat="server" Text="Asistentes:" Font-Bold="True"></asp:Label>
                                                      <br />
                                                      <asp:Label ID="lblContenidoCantidadDeAsistentes" runat="server" Text=""></asp:Label>
                                                   </div>
                                                   <%--Servicio--%>
                                                   <div class="col-12 col-md-6 col-lg-2">
                                                      <asp:Image ID="imgServicio" runat="server" ImageUrl="~/Images/Servicio.JPG" Height="29" Width="29" />
                                                      <asp:Label ID="lblTituloContenidoServicio" runat="server" Text="Servicio:" Font-Bold="True"></asp:Label>
                                                      <br />
                                                      <asp:Label ID="lblContenidoServicio" runat="server" Text=""></asp:Label>
                                                   </div>
                                                   <%--Importe Total--%>
                                                   <div class="col-12 col-md-6 col-lg-2">
                                                      <asp:Image ID="imgPrecio" runat="server" ImageUrl="~/Images/Monedas.jpg" Height="26" Width="26" />
                                                      <asp:Label ID="lblTituloImporteTotal" runat="server" Text="Importe Total:" Font-Bold="True"></asp:Label>
                                                      <asp:Panel ID="PanelImporteSoloLectura" runat="server" Visible="true">
                                                         <asp:Label ID="lblContenidoImporteTotal" runat="server" Text=""></asp:Label>
                                                      </asp:Panel>
                                                      <asp:Panel ID="PanelImporteEditando" runat="server" Visible="false">
                                                         <div class="input-group mb-3">
                                                            <div class="input-group-prepend">
                                                               <span class="input-group-text">$</span>
                                                            </div>
                                                            <asp:TextBox ID="tbImporte" class="form-control" runat="server"></asp:TextBox>
                                                            <div class="input-group-append">
                                                                  <span class="input-group-text">.00</span>
                                                               </div>
                                                         </div>
                                                      </asp:Panel>
                                                   </div>
                                                   <%--Boton Modificar y botones de edición--%>
                                                   <div class="col-12 col-md-6 col-lg-2 vertical-center" style="padding-top: 25px">
                                                      <asp:Panel ID="PanelImporteEditandoBotones" runat="server" Visible="false">
                                                         <div style="text-align: start; vertical-align: bottom; position: relative;">
                                                            <button type="button" class="btn btn-secondary" onclick="<%=btnHiddenCancel.ClientID %>.click()" style="margin: 2px 2px 2px 2px; font-size: small">
                                                               <svg xmlns="http://www.w3.org/2000/svg" width="16" height="16" fill="currentColor" class="bi bi-x-circle" viewBox="0 0 16 16">
                                                                  <path d="M8 15A7 7 0 1 1 8 1a7 7 0 0 1 0 14zm0 1A8 8 0 1 0 8 0a8 8 0 0 0 0 16z" />
                                                                  <path d="M4.646 4.646a.5.5 0 0 1 .708 0L8 7.293l2.646-2.647a.5.5 0 0 1 .708.708L8.707 8l2.647 2.646a.5.5 0 0 1-.708.708L8 8.707l-2.646 2.647a.5.5 0 0 1-.708-.708L7.293 8 4.646 5.354a.5.5 0 0 1 0-.708z" />
                                                               </svg>
                                                            </button>
                                                            <button type="button" class="btn btn-success" onclick="<%=btnHiddenConfirm.ClientID %>.click()" style="font-size: small; margin-right: 2px; margin-left: 2px; margin-top: 1px; margin-bottom: 1px;">
                                                               <svg xmlns="http://www.w3.org/2000/svg" width="16" height="16" fill="currentColor" class="bi bi-check-circle" viewBox="0 0 16 16">
                                                                  <path d="M8 15A7 7 0 1 1 8 1a7 7 0 0 1 0 14zm0 1A8 8 0 1 0 8 0a8 8 0 0 0 0 16z" />
                                                                  <path d="M10.97 4.97a.235.235 0 0 0-.02.022L7.477 9.417 5.384 7.323a.75.75 0 0 0-1.06 1.06L6.97 11.03a.75.75 0 0 0 1.079-.02l3.992-4.99a.75.75 0 0 0-1.071-1.05z" />
                                                               </svg>
                                                            </button>
                                                         </div>
                                                         <asp:Button runat="server" Style="display: none;" ID="btnHiddenCancel" OnClick="btnHiddenCancel_Click"></asp:Button>
                                                         <asp:Button runat="server" Style="display: none;" ID="btnHiddenConfirm" OnClick="btnHiddenConfirm_Click"></asp:Button>
                                                      </asp:Panel>
                                                   <asp:Button ID="btnModificarPrecio" class="btn btn-primary" runat="server" ValidationGroup="NoValidar" Text="Modificar Precio" OnClick="btnModificarPrecio_Click" />
                                                    </div>
                                                </div>        
                                       <div class="row justify-content-end">                 
                                                   <div class="col-12 col-sm-6 col-md-4 col-lg-2" style="padding:2px">
                                                      <asp:Button ID="btnAprobarContrato" class="btn btn-primary" runat="server" ValidationGroup="NoValidar" Text="Aprobar Contrato" Width=100% OnClick="btnAprobarContrato_Click" />
                                                   </div>
                                                   <div class="col-12 col-sm-6 col-md-4 col-lg-2" style="padding:2px">
                                                      <asp:Button ID="btnCancelarContrato" class="btn btn-primary" runat="server" ValidationGroup="NoValidar" Text="Cancelar Contrato" Width=100% OnClick="btnCancelarContrato_Click" />
                                                   </div>
                                                </div>
                                    </ContentTemplate>
                                 </asp:UpdatePanel>
                              </div>
                           </div>
                           <div class="row">
                              <div class="col-12" style="padding-left:0px; padding-right:0px; padding-top: 0px; padding-bottom: 0px;">
                                 <asp:Label ID="lblComentariosEvento" runat="server" Font-Size="Large" Text="Comentarios" ></asp:Label>
                                 <hr style="margin-top: 5px" />
                              </div>
                           </div>
                           <div class="row">
                              <div class="col-12" style="padding-left:0px; padding-right:0px; padding-top: 0px; padding-bottom: 0px;">
                                 <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                                    <ContentTemplate>
                                       <div class="container-fluid" style="padding-left: 0px; padding-right: 0px;">
                                          <div class="row justify-content-center">
                                             <div class="col-12">
                                                <div class="card-group rounded" style="background-color: #FFFFFF;">
                                                   <asp:TextBox class="input-group" ID="tbComentariosContrato" runat="server" TextMode="MultiLine" Height="160" ReadOnly="True" BackColor="#e3e8e5"></asp:TextBox>
                                                </div>
                                             </div>
                                          </div>
                                       </div>
                                       <div class="container-fluid" style="padding-left: 0px; padding-right: 0px;">
                                          <div class="row justify-content-center">
                                             <div class="col-12">
                                                <div class="card-group rounded" style="background-color: #FFFFFF;">
                                                   <asp:TextBox class="input-group" ID="tbComentarioNuevoContrato" runat="server" TextMode="MultiLine" Height="90"></asp:TextBox>
                                                   <asp:RequiredFieldValidator ForeColor="Red" ID="RequiredFieldValidatorComentario" runat="server" ErrorMessage="* Completá este campo." ControlToValidate="tbComentarioNuevoContrato" ValidationGroup="ComentarionuevoContrato"></asp:RequiredFieldValidator>
                                                </div>
                                             </div>
                                          </div>
                                          <div class="row justify-content-end">
                                             <div class="col-12 col-sm-6 col-md-auto" style="padding-top: 8px;">
                                                <asp:Button ID="btnAgregarComentarioNuevoContrato" Width="100%" class="btn btn-primary" runat="server" Text="Agregar Comentario" OnClick="btnAgregarComentarioNuevoContrato_Click" ValidationGroup="ComentarionuevoContrato" />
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
         </div>
      </div>                  
   </div>

</asp:Content>