<%@ Page Title="" Language="C#" MasterPageFile="~/Empleado.Master" AutoEventWireup="true" CodeBehind="Bitacora.aspx.cs" Inherits="ANAVI.WebFormBitacora" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

   <style>
      .radioLI input[type="radio"]
      {
         margin-right:3px;
      }
    </style>

</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="cph" runat="server">

   <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager> 

   <div class="container" style="background-color: #f5f3f0">
      <div class="row">
         <div class="col align-baseline" style="padding-top: 10px; padding-bottom: 10px;">
            <asp:Label ID="lblBitacora" runat="server" Font-Size="X-Large" Text="Bitácora"></asp:Label>
         </div>
      </div>
      <div class="row">
         <div class="col-12">
            <div class="card" style="width: 100%; padding-top: 22px; padding-bottom: 22px; padding-left: 17px; padding-right: 17px; margin-bottom: 25px;">
               <div class="container">                      
                  <%--Titulo Búsqueda avanzada--%>
                  <div class="row">
                     <div class="col-12" style="text-align: start">
                        <asp:Label ID="lblBusquedaAvanzada" runat="server" Text="Búsqueda avanzada" Font-Size="Large"></asp:Label>
                     </div>
                  </div>
                  <hr style="margin-top: 5px" />          
                  <%--Filtros de fechas--%> 
                  <div class="row justify-content-md-start">
                     <div class="col-12 col-sm-auto">                                   
                        <asp:Label ID="lblDesde" runat="server" Text="Fecha Desde:" Font-Size="Small"></asp:Label>
                        <br />
                        <div class="input-group input-group-sm mb-3">
                           <asp:TextBox ID="txtDesde" class="rounded form-control" runat="server" TextMode="Date"  ></asp:TextBox>
                        </div>
                     </div>
                     <div class="col-12 col-sm-auto">                                   
                        <asp:Label ID="lblHasta" runat="server" Text="Fecha Hasta:" Font-Size="Small"></asp:Label>
                        <br />
                        <div class="input-group input-group-sm mb-3">
                           <asp:TextBox ID="txtHasta" class="rounded form-control" runat="server" TextMode="Date"  ></asp:TextBox>
                        </div>
                     </div>  
                  </div>
                  <%--Tipo de evento--%> 
                  <div class="row justify-content-md-start">
                     <div class="col-12 col-sm-auto">  
                        <asp:Label ID="lblTipo" runat="server" Text="Tipo de Evento:" Font-Size="Small"></asp:Label>
                        <hr style="margin-top: 5px; margin-bottom: 4px;" />
                        <asp:RadioButtonList ID="rblTipo" CssClass="radioLI" runat="server" RepeatDirection="Horizontal" CellPadding="5" CellSpacing="1" >
                           <asp:ListItem>Actualizaci&#243;n</asp:ListItem>
                           <asp:ListItem>Evento</asp:ListItem>
                           <asp:ListItem>Excepci&#243;n</asp:ListItem>
                           <asp:ListItem Selected="True">Todos</asp:ListItem>
                        </asp:RadioButtonList>              
                     </div>
                  </div>
                  <%--Campos de busqueda--%> 
                  <div class="row justify-content-around">
                     <div class="col-12 col-sm-6 col-md-3">                          
                        <asp:Label ID="lblCodigoUsuario" runat="server" Text="Código de Usuario" Font-Size="Small"></asp:Label>
                        <br />
                        <div class="input-group input-group-sm mb-3">                             
                           <asp:TextBox ID="txtCodigoUsuario" runat="server" class="form-control"></asp:TextBox>
                        </div>                        
                     </div>
                     <div class="col-12 col-sm-6 col-md-3">                          
                        <asp:Label ID="lblCodigoBitacora" runat="server" Text="Código de Bitácora" Font-Size="Small"></asp:Label>
                        <br />
                        <div class="input-group input-group-sm mb-3">                             
                           <asp:TextBox ID="txtCodigoBitacora" runat="server" class="form-control"></asp:TextBox>
                        </div>                        
                     </div>
                     <div class="col-12 col-sm-6 col-md-3">                          
                        <asp:Label ID="lblTipoObjeto" runat="server" Text="Tipo de Objeto" Font-Size="Small"></asp:Label>
                        <br />
                        <div class="input-group input-group-sm mb-3">                             
                           <asp:TextBox ID="txtTipoObjeto" runat="server" class="form-control"></asp:TextBox>
                        </div>                        
                     </div>
                     <div class="col-12 col-sm-6 col-md-3">                          
                        <asp:Label ID="lblIdentificadorObjeto" runat="server" Text="Identificador" Font-Size="Small"></asp:Label>
                        <br />
                        <div class="input-group input-group-sm mb-3">                             
                           <asp:TextBox ID="txtIdentificadorObjeto" runat="server" class="form-control"></asp:TextBox>
                        </div>                        
                     </div>
                  </div>
                  <%--Botón de busqueda--%> 
                  <div class="row justify-content-end">
                     <div class="col-12 col-md-3">
                        <asp:Button ID="btnBuscar" runat="server" Text="Buscar" type="button" class="btn btn-primary" Style="margin: 4px 0px 4px 0px; width: 100%;" OnClick="btnBuscar_Click" />
                     </div>
                  </div>
                  <%--Titulo Resultados--%>                  
                  <div class="row">
                     <div class="col-12" style="text-align: start">
                        <asp:Label ID="lblResultados" runat="server" Text="Resultados" Font-Size="Large"></asp:Label>
                     </div>
                  </div>
                  <hr style="margin-top: 5px" />
                  <%--Grilla Resultados--%>
                  <div class="row" style="padding-left:15px; padding-right:15px;">
                     <div class="col-12" style="background-color:#f5f3f0; height: 320px; padding: 0px; overflow: auto;">
                        <asp:UpdatePanel ID="up_gvBitacora" runat="server">
                           <ContentTemplate>
                              <asp:GridView ID="gvBitacora" GridLines="Horizontal" BorderColor="#F5F3F0" BorderWidth="0px" CellPadding="4" Style="overflow:scroll" runat="server" AutoGenerateColumns="False" AllowPaging="False" Width="100%" ShowHeaderWhenEmpty="True">
                                 <PagerStyle BackColor="#2461BF" ForeColor="White" HorizontalAlign="Left"></PagerStyle>
                                 <HeaderStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" HorizontalAlign="Left"></HeaderStyle>
                                 <RowStyle BackColor="#f5f3f0" HorizontalAlign="Left" />
                                 <AlternatingRowStyle BackColor="#ffffff" HorizontalAlign="Left" />                               
                                 <Columns>
                                    <asp:BoundField DataField="ID" HeaderText="ID"/>
                                    <asp:BoundField DataField="CodigoUsuario" HeaderText="Código de Usuario"/>
                                    <asp:BoundField DataField="Fecha" HeaderText="Fecha"/>
                                    <asp:BoundField DataField="Tipo" HeaderText="Tipo"/>
                                    <asp:BoundField DataField="CodigoBitacora" HeaderText="Código"/>
                                    <asp:BoundField DataField="Detalle" HeaderText="Detalle"/>
                                    <asp:BoundField DataField="Informacion" HeaderText="Información"/>
                                    <asp:BoundField DataField="TipoDeObjeto" HeaderText="Tipo Objeto"/>
                                    <asp:BoundField DataField="IdentificadorDeObjeto" HeaderText="Identificador"/>
                                 </Columns>
                              </asp:GridView>
                           </ContentTemplate>
                        </asp:UpdatePanel>
                     </div>
                  </div>
               </div>
            </div>
         </div>
      </div>
   </div>
    
</asp:Content>
