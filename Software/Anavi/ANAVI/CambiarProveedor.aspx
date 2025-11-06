<%@ Page Title="" Language="C#" MasterPageFile="~/PrincipalClienteM.Master" AutoEventWireup="true" CodeBehind="CambiarProveedor.aspx.cs" Inherits="ANAVI.CambiarProveedor" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script src="https://kit.fontawesome.com/e9be0fd633.js"></script>
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <script src="Scripts/jquery-3.3.1.min.js"></script>
    <link href="CSS/StyleSheet1.css" rel="stylesheet" />
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="cph" runat="server">
   
   <%--Volver--%>
   <div class="container-fluid" style="background-color: #f5f3f0; height: auto; width: auto">
      <div class="row" style="padding: 10px 0px 10px 0px; align-content: start">
         <div class="col-12">
            <asp:LinkButton ID="lblVolver" runat="server" OnClick="lbVolver_Click" ForeColor="#360ead" CausesValidation="False" Font-Bold="True" Font-Size="Small" Text="<< Volver a la página anterior"></asp:LinkButton>
         </div>
      </div>
   </div>
   <%-- Panel evento--%> 
   <div class="container-fluid" style="background-color: #d2d5f7; height: auto; width: auto">
      <br />
      <div class="container-fluid" >
         <div class="row justify-content-center">
            <div class="col-10">
               <div class="card-group rounded" style="background-color: #f5f3f0;" >
                  <asp:Repeater ID="RepeaterPanelEvento" runat="server" OnItemDataBound="RepeaterPanelEvento_ItemDataBound" >
                     <ItemTemplate>
                        <div class="card text-center">
                           <div class="card-header text-center">
                              <asp:Image ID="imgDeAcuerdo" runat="server" ImageUrl="~/Images/ic_deacuerdo.png" Visible= "false" Height="20" Width="20" />
                              <asp:Label ID="lblNumeroServicio" CssClass="numberCircleSelected" runat="server" ForeColor="White" Font-Size="Small"></asp:Label>
                              <br />
                              <asp:Label ID="lblTipoDeServicio" runat="server"  Font-Size="X-Small" ForeColor="#360EAD"></asp:Label>
                           </div>
                           <div class="card-body">
                              <asp:Panel ID="pnlSelected" runat="server">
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
   <div class="container-fluid" style="background-color: #f5f3f0; height: auto; width: auto; padding-top: 52px;">
       <asp:Repeater ID="RepeaterServicios" runat="server" OnItemDataBound="RepeaterServicios_ItemDataBound" OnItemCommand="RepeaterServicios_ItemCommand">
          <ItemTemplate>
             <div class="container-fluid" style="background-color: #f5f3f0;">
                <div class="row justify-content-center">
                   <div class="col-11 col-lg-10 col-xl-8">
                      <div class="card">
                         <div class="card-body">
                            <div class="row justify-content-center">
                               <div class="col-11 col-md-5">
                                  <div id="myCarousel<%# Container.ItemIndex %>" class="carousel slide" data-ride="carousel" data-interval="false">
                                     <!-- Wrapper for slides -->
                                     <div class="carousel-inner">
                                        <asp:Repeater ID="RepeaterImagenServicios" runat="server">
                                           <ItemTemplate>
                                              <div class="carousel-item <%# GetActiveClass(Container.ItemIndex) %>">
                                                 <asp:Image ID="Imagen" class="d-block w-100" runat="server" ImageUrl='<%#"data:image/jpg;base64," + Convert.ToBase64String((byte[])Eval("ImagenOriginal")) %>' Width="100%" Height="220px" />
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
                               <div class="col-11 col-md-7">
                                  <asp:Label ID="lblTitulo" runat="server" Text='<%# Eval("Nombre") %>' Font-Size="Larger" Font-Bold="True"> </asp:Label>
                                  <asp:Label ID="lblSugerido" runat="server" Text="Sugerido"   class="badge bg-warning text-dark"> </asp:Label>
                                  <br />
                                  <span class="fa fa-star" style="color: #FF9900"></span>
                                  <span class="fa fa-star" style="color: #FF9900"></span>
                                  <span class="fa fa-star" style="color: #FF9900"></span>
                                  <span class="fa fa-star" style="color: #FF9900"></span>
                                  <span class="fa fa-star" style="color: #CCCCCC"></span>
                                  <br />
                                  <asp:Label ID="lblDescripcion" runat="server" Text='<%# Eval("DescripcionBreve") %>' Height="20px"></asp:Label>
                                  <br />
                                  <br />
                                  <asp:Image ID="imgMonedas" runat="server" ImageUrl="~/Images/Monedas.jpg" />
                                  <asp:Label ID="lblPrecio" runat="server" Text="Precio: $"></asp:Label>
                                  <asp:Label ID="lblPrecioDetalle" runat="server" Text='<%# Eval("PrecioMinimo") %>'></asp:Label>
                                  <asp:Image ID="imgAsistentes" runat="server" ImageUrl="~/Images/Asistentes.jpg" />
                                  <asp:Label ID="lblCapacidad" runat="server" Text="Capacidad: "></asp:Label>
                                  <asp:Label ID="lblCapacidadDetalle" runat="server" Text='<%# Eval("CapacidadDeAsistentes") %>'></asp:Label>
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
   <div  style="margin-top: 20px;">
       <ul class="pagination justify-content-center" >
          <li class="page-item" ID="liFirst" runat="server">
             <asp:LinkButton class="page-link" ID="linkbFirst" runat="server" OnClick="lbFirst_Click">First</asp:LinkButton>
          </li>
          <li class="page-item" ID="liPrevious" runat="server">
             <asp:LinkButton class="page-link" ID="linkbPrevious" runat="server" OnClick="lbPrevious_Click">&laquo;</asp:LinkButton>
          </li> 
          <asp:Repeater ID="rPagination" runat="server" OnItemDataBound="rPagination_ItemDataBound" OnItemCommand="rPagination_ItemCommand">
             <ItemTemplate >
                <li class="page-item" ID="liPaging" runat="server">                  
                   <asp:LinkButton class="page-link" ID="lbPaging" runat="server" CommandArgument='<%# Eval("PageIndex") %>' CommandName="newPage" Text='<%# Eval("PageText") %> ' > </asp:LinkButton>
                </li>                  
             </ItemTemplate>
          </asp:Repeater>
          <li class="page-item" ID="liNext" runat="server">
             <asp:LinkButton class="page-link" ID="linkbNext" runat="server" OnClick="lbNext_Click">&raquo;</asp:LinkButton>
          </li>
          <li class="page-item" ID="liLast" runat="server">
             <asp:LinkButton class="page-link" ID="linkbLast" runat="server" OnClick="lbLast_Click">Last</asp:LinkButton>
          </li>
       </ul>
    </div>

</asp:Content>
