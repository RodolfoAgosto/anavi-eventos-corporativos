<%@ Page Title="" Language="C#" MasterPageFile="~/PrincipalProveedor.Master" AutoEventWireup="true" CodeBehind="MisServiciosProveedor.aspx.cs" Inherits="ANAVI.Servicios" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">


    <%--<style type="text/css">
        .auto-style1 {
            position: relative;
            width: 100%;
            -ms-flex: 0 0 100%;
            flex: 0 0 100%;
            max-width: 100%;
            left: 0px;
            top: 0px;
            height: 156px;
            padding-left: 15px;
            padding-right: 15px;
        }
    </style>
    <script src="https://kit.fontawesome.com/e9be0fd633.js"></script>
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <script src="Scripts/jquery-3.3.1.min.js"></script>
    <link href="CSS/StyleSheet1.css" rel="stylesheet" />
    <%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>--%>

    <script src="https://kit.fontawesome.com/e9be0fd633.js"></script>
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <script src="Scripts/jquery-3.3.1.min.js"></script>
    <link href="CSS/StyleSheet1.css" rel="stylesheet" />
    <%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>

</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <script type="text/javascript">

        function validarDatosbtnActualizarServicio() {
           contextoActual = <%=hfContexto.ClientID%>.value;
           if (contextoActual == "Create") {
              <%=txtNombre.ClientID%>.removeAttribute("required");
              <%=txtNombre.ClientID%>.value = "";
              <%=txtDescripcion.ClientID%>.removeAttribute("required");
              <%=txtDescripcion.ClientID%>.value = "";
              <%=txtPrecio.ClientID%>.removeAttribute("required");
              <%=txtPrecio.ClientID%>.value = "";
              <%=txtCapacidad.ClientID%>.removeAttribute("required");
              <%=txtCapacidad.ClientID%>.value = "";
              return true;
           }
        }

    </script>


   <script type="application/javascript">

         $('input[type="file"]').change(function (e) {
             var fileName = e.target.files[0].name;
             $('.custom-file-label').html(fileName);
         });

     </script>

   <%--Barras --%>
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
            width: 0%;
            height: 6px;
            background-color: #2196F3;
        }

        .bar-4 {
            width: 0%;
            height: 6px;
            background-color: #2196F3;
        }

        .bar-3 {
            width: 0%;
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

   <%--Estrellas --%>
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

   <script src="https://polyfill.io/v3/polyfill.min.js?features=default"></script>
           
   <div class="container-fluid" style="background-color: #f5f3f0; height: auto; width: auto">
       <div class="row justify-content-md-center" style="padding-top: 0px; padding-bottom: 22px">
         <div class="col col-lg-11" style="clip: rect(22px, auto, auto, auto)">
            <%-- Mi cuenta --%>
            <div class="container-fluid" style="background-color: #f5f3f0; padding: 0px">
               <div class="row" style="margin:0px; padding:0px">
                  <div class="col align-baseline" style="padding: 10px 0px 10px 0px">
                     <asp:Label ID="lblMisServicios" runat="server" Font-Size="X-Large" Text="Mis servicios"></asp:Label>
                  </div>
               </div>
            </div>
            <%-- Card --%>
            <asp:HiddenField ID="hfContexto" runat="server" />
            <div class="card" style="width: 100%; padding-top: 22px; padding-bottom: 22px; padding-left: 0px; padding-right: 0px; margin-bottom: 25px;">
               <div class="container-fluid" style="background-color: #ffffff">                   
                  <div class="row justify-content-md-center" style="padding-left: 0px; padding-right: 0px">
                     <div class="col-12">
                        <div class="container-fluid">
                           <div class="row justify-content-md-center" style="height: auto; width: auto">
                              <div class="col-12">
                                 <div class="container-fluid">
                                    <div class="row">
                                       <div class="col-12 col-sm-4 col-md-3 col-lg-2" style="padding: 1px;">
                                          <asp:Button ID="btnCrearServicio" runat="server" type="button" class="btn btn-primary btn-sm" Style="margin: 1px; width: 100%;" Text="Crear Servicio" OnClick="btnCrearServicio_Click" />
                                       </div>
                                       <div class="col-12 col-sm-4 col-md-3 col-lg-2" style="padding: 1px;">
                                          <asp:Button ID="btnActualizar" runat="server" type="button" class="btn btn-primary btn-sm" Style="margin: 1px; width: 100%;" Text="Actualizar" OnClick="btnActualizar_Click" OnClientClick="validarDatosbtnActualizarServicio()" />
                                       </div>
                                    </div>
                                    <div class="row justify-content-md-center" style=" align-content:center;">
                                       <div class="col-12 justify-content-md-center" style="padding: 1px;" >
                                          <asp:Panel ID="pnlSinServiciosIngresados" Visible="false" runat="server">
                                             <div class="alert alert-danger alert-dismissiblealert fade show" role="alert" style="margin-top:15px; text-align:center;">
                                                <asp:Label ID="lblSinServicios" runat="server" Style="margin: 1px; width: 100%; text-align:center;" Text=""></asp:Label>
                                                <button type="button" class="close" data-dismiss="alert" aria-label="Close">
                                                   <span aria-hidden="true">&times;</span>
                                                </button>
                                             </div>                                             
                                          </asp:Panel>
                                       </div>
                                    </div>
                                    <div class="row">
                                       <div class="col-12 col-sm-8 col-md-6 col-lg-4" style="padding: 1px;" >
                                          <asp:Label ID="lblServicio" runat="server" Style="width: 100%;" Text="Servicio"></asp:Label>
                                          <asp:DropDownList ID="ddlServicio" runat="server" Style="margin: 1px; width: 100%;" CssClass="btn btn-secondary dropdown-toggle" Width="100%" AutoPostBack="True" OnSelectedIndexChanged="ddlServicio_SelectedIndexChanged"></asp:DropDownList>
                                       </div>
                                    </div>
                                    <%--Detalle servicio--%>
                                    <div class="row">
                                       <div class="col-12" style="padding: 1px;">
                                          <div class="container-fluid">
                                             <div class="row">
                                                <div class="col-12" style="padding-left:0px; padding-right:0px; padding-top: 0px; padding-bottom: 0px;">
                                                   <asp:Label ID="lblDetalle" runat="server" Font-Size="Large" Text="Detalle" ></asp:Label>
                                                   <hr style="margin-top: 5px" />
                                                </div>
                                             </div>
                                             <div class="row">
                                                <div class="col-12 col-lg-6" style="padding: 0px 6px 0px 0px">
                                                   <div class="container-fluid">
                                                      <div class="row">
                                                         <div class="col-12" style="padding: 0px;">
                                                            <asp:Label ID="lblNombre" runat="server" placeholder="ss" Text="Nombre:"></asp:Label>
                                                            <br />
                                                            <asp:TextBox ID="txtNombre" runat="server" class="form-control"></asp:TextBox>
                                                         </div>
                                                      </div>
                                                      <div class="row align-items-end">
                                                         <div class="col-12 col-sm-6" style="padding: 0px;" >
                                                            <asp:Label ID="lbTipo" runat="server" Text="Tipo de Servicio"></asp:Label>
                                                            <br />
                                                            <asp:DropDownList ID="ddlTipo" runat="server" style="margin-top: 1px;" CssClass="btn btn-secondary dropdown-toggle" Width="100%" >
                                                               <asp:ListItem Value="0">Sistema de Sonido</asp:ListItem>
                                                               <asp:ListItem Value="1">Traslados</asp:ListItem>
                                                               <asp:ListItem Value="2">Deco</asp:ListItem>
                                                               <asp:ListItem Value="3">Fotografia y Video</asp:ListItem>
                                                               <asp:ListItem Value="4">Animaci&#243;n</asp:ListItem>
                                                               <asp:ListItem Value="5">Espacio</asp:ListItem>
                                                               <asp:ListItem Value="6">Catering</asp:ListItem>
                                                            </asp:DropDownList>
                                                         </div>
                                                         <div class="col-12 col-sm-6" style="padding: 0px; align-content:center; padding-left:12px">
                                                            <asp:CheckBox ID="cbxHabilitado" runat="server" data-toggle="tooltip" data-placement="top" title="Al deshabilitar un servicio no será visible por los usuarios." />
                                                            <asp:Label ID="lblHabilitado" runat="server" Text="Habilitado"></asp:Label>
                                                         </div>
                                                      </div>
                                                      <div class="row">
                                                         <div class="col-12" style="padding: 0px;">
                                                            <asp:Label ID="lblDescripcion" runat="server" Text="Descripción:"></asp:Label>
                                                            <br />
                                                            <asp:TextBox ID="txtDescripcion" runat="server" class="form-control" TextMode="MultiLine" Height="100"></asp:TextBox>
                                                         </div>
                                                      </div>
                                                      <div class="row">
                                                         <div class="col-12 col-sm-6" style="padding: 0px;">
                                                            <asp:Label ID="lblPrecio" runat="server" Text="Precio:"></asp:Label>
                                                            <br />
                                                            <div class="input-group mb-3" style="padding-right: 5px;">
                                                               <div class="input-group-prepend">
                                                                  <span class="input-group-text">$</span>
                                                               </div>
                                                               <asp:TextBox ID="txtPrecio" runat="server" class="form-control" TextMode="Number" min="1" max="999999" onKeyDown="if(this.value.length==8 && event.keyCode!=8) return false;"></asp:TextBox>
                                                               <div class="input-group-append">
                                                                  <span class="input-group-text">.00</span>
                                                               </div>
                                                            </div>
                                                         </div>
                                                         <div class="col-12 col-sm-6" style="padding: 0px;">
                                                            <asp:Label ID="lblCapacidad" runat="server" Text="Capacidad:"></asp:Label>
                                                            <br />
                                                            <asp:TextBox ID="txtCapacidad" runat="server" class="form-control" TextMode="Number" min="1" max="999999999" onKeyDown="if(this.value.length==5 && event.keyCode!=8) return false;"></asp:TextBox>
                                                         </div>
                                                      </div>
                                                   </div>
                                                </div>
                                                <div class="col-12 col-lg-6" style="padding: 0px;">
                                                   <div class="container-fluid">
                                                      <div class="row">
                                                         <div class="col-12" style="padding: 0px;">
                                                            <div class="container-fluid">
                                                               <div class="row">
                                                                  <div class="col-12" style="padding: 0px;">
                                                                     <asp:Label ID="lblGaleria" runat="server" Text="Galeria"></asp:Label>
                                                                     <br />
                                                                     <asp:Panel ID="SearchPanel" runat="server" ScrollBars="Vertical" Width="100%" Height="300px" BorderStyle="Solid" BorderWidth="1">
                                                                        <asp:GridView ID="GridViewGaleria" runat="server" HorizontalAlign="Center" AutoGenerateColumns="False" GridLines="None" ShowHeader="False" OnRowDeleting="GridViewGaleria_RowDeleting" Height="100%" Width="100%">
                                                                           <Columns>
                                                                                 <asp:BoundField DataField="ID" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle" />
                                                                                 <asp:TemplateField>
                                                                                    <ItemTemplate>
                                                                                       <asp:Image ID="img" runat="server" ImageUrl='<%#"data:image/jpg;base64," + Convert.ToBase64String((byte[])Eval("ImagenOriginal")) %>' ImageAlign="Middle" />
                                                                                       <%--<asp:Image ID="Image1" ImageUrl="<%DataBinder.Eval("ImagenOrignal")%>" runat="server" />--%>
                                                                                    </ItemTemplate>
                                                                                 </asp:TemplateField>
                                                                                 <asp:CommandField ShowDeleteButton="True" UpdateImageUrl="Images/ic_delete.png" SelectImageUrl="Images/ic_delete.png" DeleteImageUrl="Images/ic_delete.png" DeleteText="" ButtonType="Image" CancelImageUrl="~/Images/ic_delete.png" EditImageUrl="~/Images/ic_delete.png"></asp:CommandField>
                                                                           </Columns>
                                                                        </asp:GridView>
                                                                     </asp:Panel>
                                                                  </div>
                                                               </div>
                                                               <br />  
                                                               <div class="row">
                                                                  <div class="col-12" style="padding: 0px 0px 6px 0px">
                                                                     <div class="input-group">                                                                   
                                                                        <div class="custom-file">
                                                                           <asp:FileUpload ID="fuImagenes" accept=".jpg" runat="server" onchange="archivoSeleccionado()" style="display: none;" />      
                                                                           <asp:Button runat="server" type="file" CssClass="custom-file-input" id="inputGroupFile04" aria-describedby="btnAdjuntarFoto" />
                                                                           <asp:Label class="custom-file-label" data-browse="..." for="inputGroupFile04" ID="lblMensajeCustomFileLabel" runat="server" Text="Seleccione un archivo." Visible="True"></asp:Label>
                                                                        </div>                  
                                                                        <div class="input-group-append">
                                                                           <asp:Button class="btn btn-primary" type="button" ID="btnAdjuntarFoto" runat="server" Text="Subir" OnClick="btnAdjuntarFoto_Click" />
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
                                             <asp:HiddenField ID="HiddenFieldLat" runat="server" />
                                             <asp:HiddenField ID="HiddenFieldLog" runat="server" />                                          
                                             <div class="row justify-content-center" style="padding-bottom: 30px;">
                                                <div class="col-12" style="align-content: start; padding: 0px">
                                                   <div class="container-fluid" >
                                                      <div class="row">
                                                         <div class="col-12" style="padding-left:0px; padding-right:0px; padding-top: 10px; padding-bottom: 0px;">
                                                            <asp:Label ID="lblTituloOpiniones" runat="server" Font-Size="Large" Text="Opiniones sobre tu servicio" ></asp:Label>
                                                            <hr style="margin-top: 5px" />
                                                         </div>
                                                      </div> 
                                                      <div class="row">
                                                         <div class="col-12">
                                                            <div class="container" style="padding-left: 0px; padding-right: 0px;">
                                                               <div class="row">
                                                                  <div class="col-xl-6">
                                                                     <div class="container" style="padding-right: 0px;">
                                                                        <div class="row justify-content-end" style="padding-right: 10px;">
                                                                           <div class="col-md-3" style="margin-right: 11px;">
                                                                              <asp:Label ID="lblPuntajePromedio" runat="server" Text="0.0" Font-Size="52px" Font-Names="Calibri"></asp:Label>
                                                                           </div>
                                                                        </div>
                                                                        <div class="row justify-content-end" style="padding-right: 10px;">
                                                                           <div class="col-sm-5" style="text-align: right; padding-right: 0px;">
                                                                              <ajaxToolkit:Rating HorizontalAlign="Right" ID="rating" runat="server" MaxRating="5" EmptyStarCssClass="fa fa-star empty" FilledStarCssClass="fa fa-star filled" StarCssClass="fa fa-star" WaitingStarCssClass="fa fa-star" CurrentRating="0" BehaviorID="RatingBehavior1" ValidateRequestMode="Enabled" ReadOnly="True" CssClass="align-right" />
                                                                           </div>
                                                                        </div>
                                                                        <div class="row justify-content-end" style="padding-right: 10px;">
                                                                           <div class="col-12" style="text-align: right; margin-right: 11px;">
                                                                              <asp:Label ID="lblPromedio" runat="server" Font-Size="Small" Text="Aún no has recibido calificaciones."></asp:Label>
                                                                           </div>
                                                                        </div>
                                                                     </div>
                                                                  </div>
                                                                  <div class="col-xl-6">
                                                                     <div class="row">
                                                                        <div class="side">
                                                                           <asp:Label ID="lbl5Estrellas" runat="server" Text="5 estrellas" Font-Size="Small"></asp:Label>
                                                                        </div>
                                                                        <div class="middle" style="align-content: center;">
                                                                           <div class="bar-container align-bottom">
                                                                              <div runat="server" id="barra5Estrellas" class="bar-5"></div>
                                                                           </div>
                                                                        </div>
                                                                        <div class="side right">
                                                                           <asp:Label ID="lblTotal5Estrellas" runat="server" Text="0" Font-Size="Small"></asp:Label>
                                                                        </div>
                                                                        <div class="side">
                                                                           <asp:Label ID="lbl4Estrellas" runat="server" Text="4 estrellas" Font-Size="Small"></asp:Label>
                                                                        </div>
                                                                        <div class="middle">
                                                                           <div class="bar-container">
                                                                              <div runat="server" id="barra4Estrellas" class="bar-4"></div>
                                                                           </div>
                                                                        </div>
                                                                        <div class="side right">
                                                                           <asp:Label ID="lblTotal4Estrellas" runat="server" Text="0" Font-Size="Small"></asp:Label>
                                                                        </div>
                                                                        <div class="side">
                                                                           <asp:Label ID="lbl3Estrellas" runat="server" Text="3 estrellas" Font-Size="Small"></asp:Label>
                                                                        </div>
                                                                        <div class="middle">
                                                                           <div class="bar-container">
                                                                              <div runat="server" id="barra3Estrellas" class="bar-3"></div>
                                                                           </div>
                                                                        </div>
                                                                        <div class="side right">
                                                                           <asp:Label ID="lblTotal3Estrellas" runat="server" Text="0" Font-Size="Small"></asp:Label>
                                                                        </div>
                                                                        <div class="side">
                                                                           <asp:Label ID="lbl2Estrellas" runat="server" Text="2 estrellas" Font-Size="Small"></asp:Label>
                                                                        </div>
                                                                        <div class="middle">
                                                                           <div class="bar-container">
                                                                              <div runat="server" id="barra2Estrellas" class="bar-2"></div>
                                                                           </div>
                                                                        </div>
                                                                        <div class="side right">
                                                                           <asp:Label ID="lblTotal2Estrellas" runat="server" Text="0" Font-Size="Small"></asp:Label>
                                                                        </div>
                                                                        <div class="side">
                                                                           <asp:Label ID="lbl1Estrella" runat="server" Text="1 estrella" Font-Size="Small"></asp:Label>
                                                                        </div>
                                                                        <div class="middle">
                                                                           <div class="bar-container">
                                                                              <div runat="server" id="barra1Estrella" class="bar-1"></div>
                                                                           </div>
                                                                        </div>
                                                                        <div class="side right">
                                                                           <asp:Label ID="lblTotal1Estrella" runat="server" Text="0" Font-Size="Small"></asp:Label>
                                                                        </div>
                                                                     </div>
                                                                  </div>
                                                               </div>
                                                               <div class="row" style="margin-top: 30px;">
                                                                  <div class="col-12">
                                                                     <nav>
                                                                        <div class="nav nav-tabs" id="nav-tab" role="tablist">
                                                                           <a class="nav-link active col-4 text-center" id="nav-home-tab" data-toggle="tab" href="#nav-home" role="tab" aria-controls="nav-home" aria-selected="true">Todas</a>
                                                                           <a class="nav-link col-4 text-center" id="nav-profile-tab" data-toggle="tab" href="#nav-profile" role="tab" aria-controls="nav-profile" aria-selected="false">Positivas</a>
                                                                           <a class="nav-link col-4 text-center" id="nav-contact-tab" data-toggle="tab" href="#nav-contact" role="tab" aria-controls="nav-contact" aria-selected="false">Negativas</a>
                                                                        </div>
                                                                     </nav>
                                                                     <div class="tab-content" id="nav-tabContent">
                                                                        <div class="tab-pane fade show active" id="nav-home" role="tabpanel" aria-labelledby="nav-home-tab" style="min-height:330px">
                                                                           <asp:Panel ID="pnlListadoOpiniones" runat="server">    
                                                                              <asp:Repeater ID="rptTodas" runat="server" OnItemDataBound="rptTodas_ItemDataBound">
                                                                                 <ItemTemplate>
                                                                                    <div class="container-fluid" style="background-color: white;">
                                                                                       <div class="row justify-content-center">
                                                                                          <div class="col-12" style="padding-top: 14px; padding-bottom: 14px">
                                                                                             <ajaxToolkit:Rating HorizontalAlign="Right" ID="rating" runat="server" MaxRating="5" EmptyStarCssClass="fa fa-star empty" FilledStarCssClass="fa fa-star filled" StarCssClass="fa fa-star" WaitingStarCssClass="fa fa-star" CurrentRating="4" BehaviorID="RatingBehavior1" ValidateRequestMode="Enabled" ReadOnly="True" CssClass="align-right" />
                                                                                             <br />
                                                                                             <asp:Label runat="server" ID="lblDescripcionPuntaje" Font-Bold="true" Text="Excelente"></asp:Label>
                                                                                             <br />
                                                                                             <asp:Label runat="server" ID="lblComentarios"></asp:Label>
                                                                                           </div>
                                                                                       </div>
                                                                                    </div>
                                                                                 </ItemTemplate>
                                                                              </asp:Repeater>
                                                                           </asp:Panel>
                                                                           <asp:Panel ID="pnlSinOpiniones" runat="server">
                                                                              <div class="container">
                                                                                 <div class="row justify-content-center" style="margin-top: 40px; margin-bottom: 30px">
                                                                                    <div class="col-12" style="text-align: center">
                                                                                       <asp:Image ID="Image3" Width="80px" Height="80px" ImageUrl="~/Images/estrella.jpg" runat="server" />
                                                                                    </div>
                                                                                 </div>
                                                                                 <div class="row justify-content-center" style="margin-top: 10px; margin-bottom: 10px">
                                                                                    <div class="col-12" style="text-align: center">
                                                                                       <asp:Label ID="lbl3" runat="server" Font-Bold="true" Text="¡Nada por acá!"></asp:Label>
                                                                                    </div>
                                                                                 </div>
                                                                                 <div class="row justify-content-center" style="margin-top: 10px; margin-bottom: 20px">
                                                                                    <div class="col-12" style="text-align: center">
                                                                                       <asp:Label ID="lbl4" runat="server" Text="¡Continuá! Todavía no tenés opiniones que mostrar."></asp:Label>
                                                                                    </div>
                                                                                 </div>
                                                                              </div>
                                                                           </asp:Panel>
                                                                        </div>
                                                                        <div class="tab-pane fade" id="nav-profile" role="tabpanel" aria-labelledby="nav-profile-tab" style="min-height:330px">
                                                                           <asp:Panel ID="pnlListadoCalificacionesPositivas" runat="server">                                                     
                                                                              <asp:Repeater ID="rptPositivas" runat="server" OnItemDataBound="rptPositivas_ItemDataBound">
                                                                                 <ItemTemplate>
                                                                                    <div class="container-fluid" style="background-color: white;">
                                                                                       <div class="row justify-content-center">
                                                                                          <div class="col-12" style="padding-top: 14px; padding-bottom: 14px">
                                                                                             <ajaxToolkit:Rating HorizontalAlign="Right" ID="rating" runat="server" MaxRating="5" EmptyStarCssClass="fa fa-star empty" FilledStarCssClass="fa fa-star filled" StarCssClass="fa fa-star" WaitingStarCssClass="fa fa-star" CurrentRating="4" BehaviorID="RatingBehavior1" ValidateRequestMode="Enabled" ReadOnly="True" CssClass="align-right" />
                                                                                             <br />
                                                                                             <asp:Label runat="server" ID="lblDescripcionPuntaje" Font-Bold="true" Text="Excelente"></asp:Label>
                                                                                             <br />
                                                                                             <asp:Label runat="server" ID="lblComentarios"></asp:Label>
                                                                                          </div>
                                                                                       </div>
                                                                                    </div>
                                                                                 </ItemTemplate>
                                                                              </asp:Repeater>
                                                                           </asp:Panel>
                                                                           <asp:Panel ID="pnlSinCalificacionesPositivas" runat="server">
                                                                                                      <div class="container">
                                                                                                         <div class="row justify-content-center" style="margin-top: 40px; margin-bottom: 30px">
                                                                                                            <div class="col-12" style="text-align: center">
                                                                                                               <asp:Image ID="Image2" Width="80px" Height="80px" ImageUrl="~/Images/estrella.jpg" runat="server" />
                                                                                                            </div>
                                                                                                         </div>
                                                                                                         <div class="row justify-content-center" style="margin-top: 10px; margin-bottom: 10px">
                                                                                                            <div class="col-12" style="text-align: center">
                                                                                                               <asp:Label ID="lbl2" runat="server" Font-Bold="true" Text="¡Nada por acá!"></asp:Label>
                                                                                                            </div>
                                                                                                         </div>
                                                                                                         <div class="row justify-content-center" style="margin-top: 10px; margin-bottom: 20px">
                                                                                                            <div class="col-12" style="text-align: center">
                                                                                                               <asp:Label ID="lbl5" runat="server" Text="¡Seguí esforzandote! Todavía no tenés opiniones que mostrar."></asp:Label>
                                                                                                            </div>
                                                                                                         </div>
                                                                                                      </div>
                                                                                                   </asp:Panel>
                                                                        </div>
                                                                        <div class="tab-pane fade" id="nav-contact" role="tabpanel" aria-labelledby="nav-contact-tab" style="min-height:330px">
                                                                           <asp:Panel ID="pnlListadoCalificacionesNegativas" runat="server">    
                                                                              <asp:Repeater ID="rptNegativas" runat="server" OnItemDataBound="rptNegativas_ItemDataBound">
                                                                                 <ItemTemplate>
                                                                                    <div class="container-fluid" style="background-color: white;">
                                                                                       <div class="row justify-content-center">
                                                                                          <div class="col-12" style="padding-top: 14px; padding-bottom: 14px">
                                                                                             <ajaxToolkit:Rating HorizontalAlign="Right" ID="rating" runat="server" MaxRating="5" EmptyStarCssClass="fa fa-star empty" FilledStarCssClass="fa fa-star filled" StarCssClass="fa fa-star" WaitingStarCssClass="fa fa-star" CurrentRating="4" BehaviorID="RatingBehavior1" ValidateRequestMode="Enabled" ReadOnly="True" CssClass="align-right" />
                                                                                             <br />
                                                                                             <asp:Label runat="server" ID="lblDescripcionPuntaje" Font-Bold="true" Text="Excelente"></asp:Label>
                                                                                             <br />
                                                                                             <asp:Label runat="server" ID="lblComentarios"></asp:Label>
                                                                                          </div>
                                                                                       </div>
                                                                                    </div>
                                                                                 </ItemTemplate>
                                                                              </asp:Repeater>
                                                                           </asp:Panel>
                                                                           <asp:Panel ID="pnlSinCalificacionesNegativas" runat="server">
                                                                              <div class="container">
                                                                                 <div class="row justify-content-center" style="margin-top: 0px; padding-top:40px; margin-bottom: 30px">
                                                                                    <div class="col-12" style="text-align: center">
                                                                                       <asp:Image ID="Image1" Width="80px" Height="80px" ImageUrl="~/Images/estrella.jpg" runat="server" />
                                                                                    </div>
                                                                                 </div>
                                                                                 <div class="row justify-content-center" style="margin-top: 10px; margin-bottom: 10px">
                                                                                    <div class="col-12" style="text-align: center">
                                                                                       <asp:Label ID="lblTituloSinNegativos" runat="server" Font-Bold="true" Text="¡Nada por acá!"></asp:Label>
                                                                                    </div>
                                                                                 </div>
                                                                                 <div class="row justify-content-center" style="margin-top: 10px; margin-bottom: 20px">
                                                                                    <div class="col-12" style="text-align: center">
                                                                                       <asp:Label ID="lblDescripcionSinNegativos" runat="server" Text="¡Excelente! No tenés malas opiniones."></asp:Label>
                                                                                    </div>
                                                                                 </div>
                                                                               </div>
                                                                           </asp:Panel>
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
      </div>
   </div>
    
    <%--Bindin entre lblMensajeCustomFileLabel y FileUploadRestore--%>
   <script type="text/javascript">

      function archivoSeleccionado() {
            document.getElementById('<%=lblMensajeCustomFileLabel.ClientID%>').textContent = document.getElementById('<%=fuImagenes.ClientID%>').files[0].name;
      }

   </script>

</asp:Content>
