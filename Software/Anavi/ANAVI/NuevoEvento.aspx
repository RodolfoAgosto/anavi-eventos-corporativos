<%@ Page Title="" Language="C#" MasterPageFile="~/PrincipalClienteM.Master" AutoEventWireup="true" CodeBehind="NuevoEvento.aspx.cs" Inherits="ANAVI.NuevoEvento" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

    <script src="https://kit.fontawesome.com/e9be0fd633.js"></script>
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <script src="Scripts/jquery-3.3.1.min.js"></script>
    <link href="CSS/StyleSheet1.css" rel="stylesheet" />
    <%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>

</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="cph" runat="server">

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

    <div style="background-color: #f5f3f0;">

       <%--Volver--%>
       <div class="container-fluid" style="background-color: #f5f3f0; height: auto; width: auto">
          <div class="row" style="padding: 10px 0px 10px 0px; align-content: start">
             <div class="col-12">
                <asp:LinkButton ID="lblVolver" runat="server" PostBackUrl="~/PrincipalCliente.aspx" ForeColor="#360ead" CausesValidation="False" Font-Bold="True" Font-Size="Small" Text="<< Volver a la página anterior"></asp:LinkButton>
             </div>
          </div>
       </div>

        <%-- Panel evento--%>
        <div class="container-fluid" style="background-color: #d2d5f7; height: auto; width: auto">
           <br />
           <div class="container-fluid">
              <div class="row justify-content-center">
                 <div class="col-10">
                    <div class="card-group rounded" style="background-color: #f5f3f0;">
                       <asp:Repeater ID="rptPanelEvento" runat="server" OnItemDataBound="rptPanelEvento_ItemDataBound" OnItemCommand="rptPanelEvento_ItemCommand">
                          <ItemTemplate>
                             <div class="card text-center" style="min-width:100px;">
                                <div class="card-header text-center">
                                   <asp:Image ID="imgDeAcuerdo" runat="server" ImageUrl="~/Images/ic_deacuerdo.png" Visible="false" Height="20" Width="20" />
                                   <asp:Label ID="lblNumeroServicio" CssClass="numberCircleSelected" runat="server" ForeColor="White" Font-Size="Small"></asp:Label>
                                   <br />
                                   <asp:Label ID="lblTipoDeServicio" runat="server" Font-Size="X-Small" ForeColor="#360EAD"></asp:Label>
                                </div>
                                <div class="card-body">
                                   <asp:Panel ID="pnlSelected" runat="server">
                                      <asp:Button ID="btnCambiar" class="btn btn-outline-primary" runat="server" Text="Cambiar" CommandName="btnCambiar" CommandArgument='<%# DataBinder.Eval(Container.DataItem, "Servicio.Tipo") %>' />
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
                                   </asp:Panel>
                                   <asp:Panel ID="pnlUnselected" runat="server">
                                      <asp:Image ID="imgMonedas" runat="server" ImageUrl="~/Images/Monedas.jpg" />
                                      <asp:Label ID="lblPreciosSugeridos" runat="server" Font-Size="Small" Text="Precios sugeridos:"></asp:Label>
                                      <br />
                                      <asp:Label ID="lblPrecioMaximo" runat="server" Font-Size="Small"></asp:Label>
                                      <br />
                                      <asp:Label ID="lblPrecioMinimo" runat="server" Font-Size="Small"></asp:Label>
                                      </asp:Panel>
                                </div>
                             </div>
                          </ItemTemplate>
                       </asp:Repeater>
                    </div>
                 </div>
              </div>
           </div>
           <br />
        </div>

        <%-- Servicios--%>
        <asp:Panel runat="server" ID="pnlServicios" Visible="true">
           <div class="container-fluid" style="background-color: #f5f3f0; height: auto; width: auto">
              <br />
              <asp:Repeater ID="rptServicios" runat="server" OnItemDataBound="rptServicios_ItemDataBound" OnItemCommand="rptServicios_ItemCommand">
                 <ItemTemplate>
                    <div class="container-fluid" style="background-color: #f5f3f0;">
                       <div class="row justify-content-center">
                          <div class="col-md-8">
                             <div class="card">
                                <div class="card-body">
                                   <div class="row justify-content-center">
                                      <div class="col-sm-5">
                                         <div id="myCarousel<%# Container.ItemIndex %>" class="carousel slide" data-ride="carousel" data-interval="false">
                                            <!-- Wrapper for slides -->
                                            <div class="carousel-inner">
                                               <asp:Repeater ID="rptImagenServicios" runat="server">
                                                  <ItemTemplate>
                                                     <div class="carousel-item <%# GetActiveClass(Container.ItemIndex) %>">
                                                        <asp:Image ID="img" class="d-block w-100" runat="server" ImageUrl='<%#"data:image/jpg;base64," + Convert.ToBase64String((byte[])Eval("ImagenOriginal")) %>' Width="100%" Height="220px" />
                                                     </div>
                                                  </ItemTemplate>
                                               </asp:Repeater>
                                               <!-- Left and right controls -->
                                               <a class="carousel-control-prev" href="#myCarousel<%# Container.ItemIndex %>" role="button" data-slide="prev">
                                                  <span class="carousel-control-prev-icon" aria-hidden="true"></span>
                                                  <span class="sr-only">Previous</span>
                                               </a>
                                               <a class="carousel-control-next" href="#myCarousel<%# Container.ItemIndex %>" role="button" data-slide="next">
                                                  <span class="carousel-control-next-icon" aria-hidden="true"></span>
                                                  <span class="sr-only">Next</span>
                                               </a>
                                            </div>
                                         </div>
                                      </div>
                                      <div class="col-sm-7">
                                                    <asp:Button ID="lbTitulo" runat="server" CommandName="btnTituloServicio" CommandArgument='<%# DataBinder.Eval(Container.DataItem, "ID") %>' Text='<%# Eval("Nombre") %>' Font-Size="Larger" Font-Bold="True" BorderStyle="None" BackColor="White" />
                                                    <asp:Label ID="lbSugerido" runat="server" Text="Sugerido" class="badge bg-warning text-dark"> </asp:Label>
                                                    <br />
                                                    <ajaxToolkit:Rating HorizontalAlign="Center" ID="rating" runat="server" MaxRating="5" EmptyStarCssClass="fa fa-star empty" FilledStarCssClass="fa fa-star filled" StarCssClass="fa fa-star" WaitingStarCssClass="fa fa-star" CurrentRating="0" BehaviorID="RatingBehavior1" ValidateRequestMode="Enabled" ReadOnly="true" CommandName="btnTituloServicio" CommandArgument='<%# DataBinder.Eval(Container.DataItem, "ID") %>' AutoPostBack="True" />
                                                    <br />
                                                    <asp:Label ID="lbDescripcion" runat="server" Text='<%# Eval("DescripcionBreve") %>' Height="20px"></asp:Label>
                                                    <br />
                                                    <br />
                                                    <asp:Image ID="ImageMonedas" runat="server" ImageUrl="~/Images/Monedas.jpg" />
                                                    <asp:Label ID="lbPrecio" runat="server" Text="Precio: $"></asp:Label>
                                                    <asp:Label ID="lbPrecioDetalle" runat="server" Text='<%# Eval("PrecioMinimo") %>'></asp:Label>
                                                    <asp:Image ID="ImageAsistentes" runat="server" ImageUrl="~/Images/Asistentes.jpg" />
                                                    <asp:Label ID="lbCapacidad" runat="server" Text="Capacidad: "></asp:Label>
                                                    <asp:Label ID="lbCapacidadDetalle" runat="server" Text='<%# Eval("CapacidadDeAsistentes") %>'></asp:Label>
                                                    <br />
                                                    <div style="text-align: right; margin-right: 6px">
                                                        <asp:Button ID="btnSeleccionar" class="btn btn-primary" runat="server" CommandName="btnSeleccionar" CommandArgument='<%# DataBinder.Eval(Container.DataItem, "ID") %>' Text="Seleccionar" />
                                                    </div>
                                                </div>
                                   </div>
                                </div>
                             </div>
                          </div>
                       </div>
                    </div>
                    <br></br>
                 </ItemTemplate>
              </asp:Repeater>
           </div>
           <%-- Paginación--%>
           <div style="margin:auto">
              <ul class="pagination d-flex justify-content-center" style="padding-top: 0px; padding-bottom: 25px;">
                 <li class="page-item" id="liFirst" runat="server">
                    <asp:LinkButton class="page-link" ID="lbtnFirst" runat="server" OnClick="lbtnFirst_Click">First</asp:LinkButton>
                 </li>
                    <li class="page-item" id="liPrevious" runat="server">
                        <asp:LinkButton class="page-link" ID="lbtnPrevious" runat="server" OnClick="lbtnPrevious_Click">&laquo;</asp:LinkButton>
                    </li>
                    <asp:Repeater ID="rptPagination" runat="server" OnItemDataBound="rptPagination_ItemDataBound" OnItemCommand="rptPagination_ItemCommand">
                        <ItemTemplate>
                            <li class="page-item" id="liPaging" runat="server">
                                <asp:LinkButton class="page-link" ID="lbtnPaging" runat="server" CommandArgument='<%# Eval("PageIndex") %>' CommandName="newPage" Text='<%# Eval("PageText") %> '> </asp:LinkButton>
                            </li>
                        </ItemTemplate>
                    </asp:Repeater>
                    <li class="page-item" id="liNext" runat="server">
                        <asp:LinkButton class="page-link" ID="lbtnNext" runat="server" OnClick="lbtnNext_Click">&raquo;</asp:LinkButton>
                    </li>
                    <li class="page-item" id="liLast" runat="server">
                        <asp:LinkButton class="page-link" ID="lbtnbLast" runat="server" OnClick="lbtnLast_Click">Last</asp:LinkButton>
                    </li>
                </ul>
            </div>
        </asp:Panel>
        <asp:Panel ID="pnlDetalleServicioSeleccionado" runat="server" Visible="false">
            <div class="container-fluid" style="background-color: #f5f3f0; height: auto; width: auto">
                <div class="row" style="padding: 10px 0px 10px 0px; align-content: start">
                    <div class="col-12">
                        <asp:Button class="rounded-pill btn btn-lg" ID="btnVolverAlListado" runat="server" BorderStyle="None" BackColor="#360EAD" Font-Bold="True" Font-Size="Small" Text="<< Volver al listado" ForeColor="White" OnClick="btnVolverAlListado_Click" />
                    </div>
                </div>
                <div class="row justify-content-center" style="padding-bottom: 30px;">
                    <div class="col-10">
                        <div class="card">
                            <div class="card-body">
                                <div class="container-fluid" style="background-color: white; height: auto; width: auto">
                                    <div class="row">
                                        <div class="col-sm-7">
                                            <div id="myCarousel" class="carousel slide" data-ride="carousel" data-interval="false">
                                                <!-- Wrapper for slides -->
                                                <div class="carousel-inner">
                                                    <asp:Repeater ID="rptImagenServiciosPanelDetalleServicioSeleccionado" runat="server">
                                                        <ItemTemplate>
                                                            <div class="carousel-item <%# GetActiveClass(Container.ItemIndex) %>">
                                                                <asp:Image ID="Imagen" class="d-block w-100" runat="server" ImageUrl='<%#"data:image/jpg;base64," + Convert.ToBase64String((byte[])Eval("ImagenOriginal")) %>' />
                                                            </div>
                                                        </ItemTemplate>
                                                    </asp:Repeater>
                                                    <!-- Left and right controls -->
                                                    <a class="carousel-control-prev" href="#myCarousel" role="button" data-slide="prev">
                                                        <span class="carousel-control-prev-icon" aria-hidden="true"></span>
                                                        <span class="sr-only">Previous</span>
                                                    </a>
                                                    <a class="carousel-control-next" href="#myCarousel" role="button" data-slide="next">
                                                        <span class="carousel-control-next-icon" aria-hidden="true"></span>
                                                        <span class="sr-only">Next</span>
                                                    </a>
                                                </div>
                                            </div>
                                        </div>
                                        <div class="col-sm-5">
                                            <div class="container-fluid">
                                                <div class="row">
                                                    <div class="col-12" style="padding-top: 7px; padding-bottom: 7px;">
                                                        <asp:Label ID="lblNombreServicio" runat="server" Text="Nombre servicio" Font-Size="XX-Large" Font-Bold="True"></asp:Label>
                                                    </div>
                                                </div>
                                                <div class="row">
                                                    <div class="col-12" style="padding-top: 5px; padding-bottom: 4px;">
                                                        <asp:Image ID="imgMonedas" runat="server" ImageUrl="~/Images/Monedas.jpg" />
                                                        <asp:Label ID="lblPrecio" runat="server" Text="Precio: $"></asp:Label>
                                                        <asp:Label ID="lblPrecioDetalle" runat="server" Text="Precio Minimo"></asp:Label>
                                                    </div>
                                                </div>
                                                <div class="row">
                                                    <div class="col-12" style="padding-top: 4px; padding-bottom: 5px;">
                                                        <asp:Image ID="imgAsistentes" runat="server" ImageUrl="~/Images/Asistentes.jpg" />
                                                        <asp:Label ID="lblCapacidad" runat="server" Text="Capacidad: "></asp:Label>
                                                        <asp:Label ID="lblCapacidadDetalle" runat="server" Text="Capacidad de Asistentes"></asp:Label>
                                                    </div>
                                                </div>
                                                <div class="row">
                                                    <div class="col-12" style="padding-top: 7px; padding-bottom: 7px;">
                                                        <div style="text-align: right;">
                                                            <asp:Button ID="btnSeleccionar" class="btn btn-primary" runat="server" Text="Seleccionar" Width="100%" OnClick="btnSeleccionar_Click" />
                                                        </div>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="row" style="padding-top: 15px">
                                        <div class="col-12" style="align-content: start">
                                            <asp:Label ID="lblTituloDescripcionServicio" style="padding-bottom:0px" runat="server" Text="Descripción" Font-Size="X-Large" Font-Names="Calibri"></asp:Label>
                                            <hr  style="margin-top:2px"/>
                                            <asp:Label ID="lblDescripcionServicio" runat="server" Text="Descripción"></asp:Label>
                                        </div>
                                    </div>
                                    <div class="row" style="padding-bottom: 22px; padding-top: 15px">
                                        <div class="col-12" style="align-content: start">
                                            <div class="container-fluid" style="padding-left:0">
                                                <div class="row" style="padding-bottom:0px">
                                                    <div class="col-12" style="align-content: start">
                                                        <asp:Label ID="lblTituloOpiniones" runat="server" Text="Opiniones sobre tu servicio" Font-Size="X-Large" Font-Names="Calibri"></asp:Label>
                                                    </div>
                                                </div>
                                                <hr  style="margin-top:2px"/>
                                                <div class="row">
                                                    <div class="col-12">
                                                        <div class="container" style="padding-left: 0px; padding-right: 0px;">
                                                            <div class="row">
                                                                <div class="col-xl-6">
                                                                    <div class="container" style="padding-right: 0px;">
                                                                        <div class="row justify-content-center justify-content-xl-end" style="padding-right: 10px;">
                                                                           <div class="col-auto mr-0 md-mr-auto col-md-auto align-self-center text-xl-center" style="margin-right: 11px;">
                                                                              <asp:Label ID="lblPuntajePromedio" runat="server" Text="4.4" Font-Size="52px" Font-Names="Calibri"></asp:Label>
                                                                           </div>
                                                                        </div>
                                                                        <div class="row justify-content-center justify-content-xl-end" style="padding-right: 10px;">
                                                                           <div class="col-auto col-xl-auto align-self-center align-content-center text-center" style="text-align: right; padding-right: 0px;">
                                                                              <ajaxToolkit:Rating HorizontalAlign="Right" ID="rating" runat="server" MaxRating="5" EmptyStarCssClass="fa fa-star empty" FilledStarCssClass="fa fa-star filled" StarCssClass="fa fa-star" WaitingStarCssClass="fa fa-star" CurrentRating="4" BehaviorID="RatingBehavior1" ValidateRequestMode="Enabled" ReadOnly="True" CssClass="align-right" />
                                                                           </div>
                                                                        </div>
                                                                        <div class="row justify-content-center justify-content-xl-end" style="padding-right: 10px;">
                                                                           <div class="col-auto align-self-center align-content-center text-center" style="text-align: right; margin-right: 11px;">
                                                                              <asp:Label ID="lblPromedio" runat="server" Font-Size="Small" Text="Promedio entre 27 opiniones"></asp:Label>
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
                                                                            <asp:Label ID="lblTotal5Estrellas" runat="server" Text="15" Font-Size="Small"></asp:Label>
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
                                                                            <asp:Label ID="lblTotal4Estrellas" runat="server" Text="9" Font-Size="Small"></asp:Label>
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
                                                                            <asp:Label ID="lblTotal3Estrellas" runat="server" Text="3" Font-Size="Small"></asp:Label>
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
        </asp:Panel>

    </div>

</asp:Content>
