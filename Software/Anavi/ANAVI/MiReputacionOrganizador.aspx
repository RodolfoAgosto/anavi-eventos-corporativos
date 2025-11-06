<%@ Page Title="" Language="C#" MasterPageFile="~/Empleado.Master" AutoEventWireup="true" CodeBehind="MiReputacionOrganizador.aspx.cs" Inherits="ANAVI.MiReputacionOrganizador1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

    <script src="https://kit.fontawesome.com/e9be0fd633.js"></script>
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <script src="Scripts/jquery-3.3.1.min.js"></script>
    <link href="CSS/StyleSheet1.css" rel="stylesheet" />
    <%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>

</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="cph" runat="server">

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
       /* .row:after {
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

    <asp:ScriptManager ID="asm" runat="server" />

   <%--Contenido--%> 
   <div class="container" style="background-color: #f5f3f0; min-height:700px; margin-bottom:10px;">
      <%--Título Mi Reputación--%>
      <div class="row">                       
         <div class="col align-baseline" style="padding-top: 10px; padding-bottom: 10px;">
            <asp:Label ID="lblMiReputacion" runat="server" Font-Size="X-Large"  Text="Mi reputación"></asp:Label>
         </div>
      </div>
      <%--Card--%>
      <div class="row">
         <div class="col-12">
            <div class="card" style="width: 100%; padding-top: 22px; padding-bottom: 22px; padding-left: 17px; padding-right: 17px; margin-bottom: 25px;">
               <div class="container">
                  <div class="row">
                     <div class="col-12" style="padding-left:0px; padding-right:0px; padding-top: 0px; padding-bottom: 0px;">
                        <asp:Label ID="lblTitulo" runat="server" Font-Size="Large" Text="Opiniones sobre tu servicio" ></asp:Label>
                        <hr style="margin-top: 5px" />
                     </div>
                  </div>
                  <div class="row" style="padding-bottom: 22px">
                                    <div class="col-12" style="align-content: start">
                                       <div class="container-fluid" >
                                          <div class="row">
                                             <div class="col-12">
                                                <div class="container" style="padding-left: 0px; padding-right: 0px;">
                                                   <div class="row">
                                                      <div class="col-xl-6"">
                                                         <div class="container">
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
                                                            <div class="tab-pane fade show active" id="nav-home" role="tabpanel" aria-labelledby="nav-home-tab">
                                                               <asp:Repeater ID="RepeaterTodas" runat="server" OnItemDataBound="RepeaterTodas_ItemDataBound">
                                                                  <ItemTemplate>
                                                                     <div class="container-fluid" style="background-color: #ffffff;">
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
                                                               <asp:Panel ID="panelTodas" runat="server">
                                                                  <div class="container">
                                                                     <div class="row justify-content-center" style="margin-top: 40px; margin-bottom: 30px">
                                                                        <div class="col-12" style="text-align: center">
                                                                           <asp:Image ID="img3" Width="80px" Height="80px" ImageUrl="~/Images/estrella.jpg" runat="server" />
                                                                        </div>
                                                                     </div>
                                                                     <div class="row justify-content-center" style="margin-top: 10px; margin-bottom: 10px">
                                                                        <div class="col-12" style="text-align: center">
                                                                           <asp:Label ID="Label3" runat="server" Font-Bold="true" Text="¡Nada por acá!"></asp:Label>
                                                                        </div>
                                                                     </div>
                                                                     <div class="row justify-content-center" style="margin-top: 10px; margin-bottom: 60px">
                                                                        <div class="col-12" style="text-align: center">
                                                                           <asp:Label ID="Label4" runat="server" Text="¡Continuá! Todavía no tenés opiniones que mostrar."></asp:Label>
                                                                        </div>
                                                                     </div>
                                                                  </div>
                                                               </asp:Panel>
                                                            </div>
                                                            <div class="tab-pane fade" id="nav-profile" role="tabpanel" aria-labelledby="nav-profile-tab">
                                                               <asp:Repeater ID="RepeaterPositivas" runat="server" OnItemDataBound="RepeaterPositivas_ItemDataBound">
                                                                  <ItemTemplate>
                                                                     <div class="container-fluid" style="background-color: #ffffff;">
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
                                                               <asp:Panel ID="panelPositivas" runat="server">
                                                                  <div class="container">
                                                                     <div class="row justify-content-center" style="margin-top: 40px; margin-bottom: 30px">
                                                                        <div class="col-12" style="text-align: center">
                                                                           <asp:Image ID="Image2" Width="80px" Height="80px" ImageUrl="~/Images/estrella.jpg" runat="server" />
                                                                        </div>
                                                                     </div>
                                                                     <div class="row justify-content-center" style="margin-top: 10px; margin-bottom: 10px">
                                                                        <div class="col-12" style="text-align: center">
                                                                           <asp:Label ID="Label1" runat="server" Font-Bold="true" Text="¡Nada por acá!"></asp:Label>
                                                                        </div>
                                                                     </div>
                                                                     <div class="row justify-content-center" style="margin-top: 10px; margin-bottom: 60px">
                                                                        <div class="col-12" style="text-align: center">
                                                                           <asp:Label ID="Label2" runat="server" Text="¡Seguí esforzandote! Todavía no tenés opiniones que mostrar."></asp:Label>
                                                                        </div>
                                                                     </div>
                                                                  </div>
                                                               </asp:Panel>
                                                            </div>
                                                            <div class="tab-pane fade" id="nav-contact" role="tabpanel" aria-labelledby="nav-contact-tab">
                                                               <asp:Repeater ID="RepeaterNegativas" runat="server" OnItemDataBound="RepeaterNegativas_ItemDataBound">
                                                                  <ItemTemplate>
                                                                     <div class="container-fluid" style="background-color: #ffffff;">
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
                                                               <asp:Panel ID="panelNegativas" runat="server">
                                                                  <div class="container">
                                                                     <div class="row justify-content-center" style="margin-top: 40px; margin-bottom: 30px">
                                                                        <div class="col-12" style="text-align: center">
                                                                           <asp:Image ID="Image1" Width="80px" Height="80px" ImageUrl="~/Images/estrella.jpg" runat="server" />
                                                                        </div>
                                                                     </div>
                                                                     <div class="row justify-content-center" style="margin-top: 10px; margin-bottom: 10px">
                                                                        <div class="col-12" style="text-align: center">
                                                                           <asp:Label ID="lblTituloSinNegativos" runat="server" Font-Bold="true" Text="¡Nada por acá!"></asp:Label>
                                                                        </div>
                                                                     </div>
                                                                     <div class="row justify-content-center" style="margin-top: 10px; margin-bottom: 60px">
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
                     
       
</asp:Content>
