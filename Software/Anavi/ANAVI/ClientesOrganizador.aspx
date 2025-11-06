<%@ Page Title="" Language="C#" MasterPageFile="~/Empleado.Master" AutoEventWireup="true" CodeBehind="ClientesOrganizador.aspx.cs" Inherits="ANAVI.ClientesOrganizador" EnableEventValidation="false"  %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="cph" runat="server">

   <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>    
   <div class="container" style="background-color: #f5f3f0">
      <div class="row">
         <div class="col align-baseline" style="padding-top: 10px; padding-bottom: 10px;">
            <asp:Label ID="lblClientes" runat="server" Font-Size="X-Large" Text="Clientes"></asp:Label>
         </div>
      </div>
      <div class="row">
         <div class="col-12">
            <div class="card" style="width: 100%; padding-top: 22px; padding-bottom: 22px; padding-left: 17px; padding-right: 17px; margin-bottom: 25px;">
               <div class="container">                      
                  <%--Criterios de búsqueda--%>
                  <div class="row align-items-end">
                     <div class="col-12 col-sm-6 col-md-3" style="padding: 3px;">
                        <asp:Label ID="lblUsuario" runat="server" for="usuario" style="padding: 1px;" Text="Usuario:"></asp:Label>
                        <asp:TextBox ID="txtUsuario" class="form-control" Type="text" placeholder="Ingresá el usuario" Style="padding: 1px; margin: 1px;" runat="server" MaxLength="10"></asp:TextBox>
                     </div>
                     <div class="col-12 col-sm-6 col-md-3" style="padding: 3px;">
                        <asp:Label ID="lblNombre" runat="server" for="nombre" style="padding: 1px;" Text="Nombre:"></asp:Label>
                        <asp:TextBox ID="txtNombre" class="form-control input-group-sm" Type="text" placeholder="Ingresá el nombre" Style="padding: 1px; margin: 1px;" runat="server"></asp:TextBox>
                     </div>
                     <div class="col-12 col-sm-6 col-md-3" style="padding: 3px;">
                        <asp:Label ID="lblApellido" runat="server" for="apellido" style="padding: 1px;" Text="Apellido:"></asp:Label>
                        <asp:TextBox ID="txtApellido" class="form-control input-sm" Type="text" placeholder="Ingresá el apellido" Style="padding: 1px; margin: 1px;" runat="server"></asp:TextBox>
                     </div>
                     <div class="col-12 col-sm-6 col-md-3" style="padding: 2px;margin-bottom: 2px;">
                        <asp:Button ID="btnBuscar" runat="server" Text="Buscar" class="btn btn-primary" Width="100%" OnClick="btnBuscar_Click"/>
                     </div>   
                  </div>
                  <%--Titulo Resultados--%>
                  <div class="row">
                     <div class="col-12" style="padding-left:0px; padding-right:0px; padding-top: 15px; padding-bottom: 0px;">
                        <asp:Label ID="lblResultados" runat="server" Text="Resultados" Font-Size="Large"></asp:Label>
                        <hr style="margin-top: 5px" />
                     </div>
                  </div>
                  <%--Resultados--%>
                  <div class="row">
                     <div class="col-sm-12" style="background-color:#f5f3f0; height: 200px; overflow: auto; padding-left: 0px; padding-right: 0px;">
                        <asp:UpdatePanel ID="UpdatePanelMisEventos" runat="server">
                           <ContentTemplate>                                        
                              <asp:GridView ID="gvResultados" runat="server" BorderWidth="0px" CellPadding="4" Style="overflow:scroll" AutoGenerateColumns="False" OnRowDataBound="gvResultados_RowDataBound" OnSelectedIndexChanged="gvResultados_SelectedIndexChanged" GridLines="Horizontal" BorderColor="#F5F3F0" >
                                 <PagerStyle BackColor="#2461BF" ForeColor="White" HorizontalAlign="Left"></PagerStyle>                  
                                 <HeaderStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" HorizontalAlign="Left"></HeaderStyle>
                                 <RowStyle BackColor="#f5f3f0" HorizontalAlign="Left" />
                                 <AlternatingRowStyle BackColor="#ffffff" HorizontalAlign="Left" />
                                 <FooterStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White"></FooterStyle>
                                 <Columns>
                                    <asp:BoundField DataField="NombreUsuario" HeaderText="Usuario" ItemStyle-HorizontalAlign="Left" >          
                                       <HeaderStyle Width="155px"></HeaderStyle>    
                                    </asp:BoundField>
                                    <asp:BoundField DataField="Nombre" HeaderText="Nombre" ItemStyle-HorizontalAlign="Left" >
                                       <HeaderStyle Width="5px"></HeaderStyle>                                      
                                       <ItemStyle HorizontalAlign="Left" />
                                    </asp:BoundField>
                                    <asp:BoundField DataField="Apellido" HeaderText="Apellido" ItemStyle-HorizontalAlign="Left" >
                                       <HeaderStyle Width="5px"></HeaderStyle>                                      
                                       <ItemStyle HorizontalAlign="Left" />
                                    </asp:BoundField>
                                    <asp:BoundField DataField="Email" HeaderText="Email" ItemStyle-HorizontalAlign="Left" >
                                       <HeaderStyle Width="5px"></HeaderStyle>                                      
                                       <ItemStyle HorizontalAlign="Left" />
                                    </asp:BoundField>
                                    <asp:BoundField DataField="DNI" HeaderText="DNI" ItemStyle-HorizontalAlign="Left" >
                                       <HeaderStyle Width="5px"></HeaderStyle>                                      
                                       <ItemStyle HorizontalAlign="Left" />
                                    </asp:BoundField>
                                    <asp:BoundField DataField="Sexo" HeaderText="Sexo" ItemStyle-HorizontalAlign="Left" >
                                       <HeaderStyle Width="5px"></HeaderStyle>                                      
                                       <ItemStyle HorizontalAlign="Left" />
                                    </asp:BoundField>
                                    <asp:BoundField DataField="Telefono" HeaderText="Telefono" ItemStyle-HorizontalAlign="Left" >
                                       <HeaderStyle Width="5px"></HeaderStyle>
                                       <ItemStyle HorizontalAlign="Left" />
                                    </asp:BoundField>
                                    <asp:BoundField DataField="CUIT" HeaderText="CUIT" ItemStyle-HorizontalAlign="Left" HeaderStyle-Wrap="False" ItemStyle-Wrap="False" HeaderStyle-Width="155px" ItemStyle-Width="155px" >                                 
                                       <HeaderStyle Width="155px"></HeaderStyle>
                                       <ItemStyle HorizontalAlign="Left" Width="155px" />
                                    </asp:BoundField>
                                    <asp:BoundField DataField="Domicilio" HeaderText="Domicilio" ItemStyle-HorizontalAlign="Left"  HeaderStyle-Wrap="False" ItemStyle-Wrap="False" HeaderStyle-Width="155px" ItemStyle-Width="155px">
                                       <HeaderStyle Width="155px"></HeaderStyle>
                                       <ItemStyle HorizontalAlign="Left" Width="155px" />
                                    </asp:BoundField>
                                    <asp:BoundField DataField="TipoUsuario" HeaderText="Tipo" ItemStyle-HorizontalAlign="Left" >
                                       <HeaderStyle Width="5px"></HeaderStyle>                                      
                                       <ItemStyle HorizontalAlign="Left" />
                                    </asp:BoundField>
                                    <asp:BoundField DataField="FechaAlta" HeaderText="Fecha de Alta" ItemStyle-HorizontalAlign="Left" HeaderStyle-Wrap="False" ItemStyle-Wrap="False" HeaderStyle-Width="155px" ItemStyle-Width="155px">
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
                           </ContentTemplate>
                        </asp:UpdatePanel>
                     </div>
                  </div>
                  <%--Titulo eventos--%>                  
                  <div class="row">
                     <div class="col-12" style="padding-left:0px; padding-right:0px; padding-top: 15px; padding-bottom: 0px;">
                        <asp:Label ID="lblEventos" runat="server" Text="Eventos" Font-Size="Large"></asp:Label>
                        <hr style="margin-top: 5px" />
                     </div>
                  </div>
                  <%--Resutados eventos--%>
                  <div class="row">
                     <div class="col-sm-12" style="background-color:#f5f3f0; height: 250px; overflow: auto; padding-left: 0px; padding-right: 0px;">
                        <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                           <ContentTemplate> 
                              <asp:GridView ID="gvEventos" runat="server" BorderWidth="0px" CellPadding="3" Style="overflow:scroll" AutoGenerateColumns="False" GridLines="Horizontal" BorderColor="#F5F3F0" DataKeyNames="ID" ShowHeaderWhenEmpty="True">
                                 <PagerStyle BackColor="#2461BF" ForeColor="White" HorizontalAlign="Left" ></PagerStyle>                  
                                 <HeaderStyle HorizontalAlign="Left" BackColor="#507CD1" Font-Bold="True" ForeColor="White"></HeaderStyle>
                                 <RowStyle BackColor="#f5f3f0" HorizontalAlign="Left" />
                                 <AlternatingRowStyle BackColor="#ffffff" HorizontalAlign="Left" />
                                 <Columns>
                                    <%--Fecha de creación--%>
                                    <asp:BoundField DataField="FechaDeCreacion" DataFormatString="{0:dd/MM/yyyy}" HeaderText="Fecha de Creación"  HeaderStyle-Wrap="False" ItemStyle-Wrap="False">
                                          <HeaderStyle HorizontalAlign="Left" Width="155px"></HeaderStyle>
                                          <ItemStyle HorizontalAlign="Left" Width="155px" CssClass="minWidth: 151px" />
                                    </asp:BoundField>
                                    <%--Cliente--%>
                                    <asp:TemplateField HeaderText="Cliente" >
                                          <HeaderTemplate>
                                             <asp:Panel runat="server" Style="margin-left: auto; margin-right: auto; min-width: 206px; text-align: left;">
                                             Cliente
                                             </asp:Panel>
                                          </HeaderTemplate>
                                          <ItemTemplate>
                                             <%#DataBinder.Eval(Container.DataItem, "Cliente.Nombre")%>
                                             <%#DataBinder.Eval(Container.DataItem, "Cliente.Apellido")%>
                                          </ItemTemplate>
                                          <HeaderStyle HorizontalAlign="left"></HeaderStyle>
                                          <ItemStyle HorizontalAlign="left" Width="240px"></ItemStyle>
                                       </asp:TemplateField>
                                    <%--Fecha del evento--%>
                                    <asp:BoundField DataField="FechaDelEvento" DataFormatString="{0:dd/MM/yyyy}" HeaderText="Fecha del Evento"  HeaderStyle-Wrap="False" ItemStyle-Wrap="False">
                                          <HeaderStyle HorizontalAlign="Left" Width="155px" ></HeaderStyle>
                                          <ItemStyle HorizontalAlign="Left" Width="155px" CssClass="minWidth: 148px" />
                                       </asp:BoundField>
                                    <%--Cantidad de asistentes--%>
                                    <asp:BoundField DataField="CantidadDeAsistentes" DataFormatString="{0:N0}" HeaderText="Cant. de Asistentes"  HeaderStyle-Wrap="False" ItemStyle-Wrap="False">
                                          <HeaderStyle HorizontalAlign="Left" Width="155px" ></HeaderStyle>
                                          <ItemStyle HorizontalAlign="Left" Width="155px" CssClass="minWidth: 153px" />
                                       </asp:BoundField>
                                    <%--Presupuesto--%>
                                    <asp:BoundField DataField="Presupuesto" DataFormatString="{0:C2}" HeaderText="Presupuesto" HeaderStyle-Wrap="False" ItemStyle-Wrap="False">
                                          <HeaderStyle HorizontalAlign="Left" Width="155px" ></HeaderStyle>
                                          <ItemStyle HorizontalAlign="Left" Width="155px" CssClass="minWidth: 141px" />
                                       </asp:BoundField>
                                    <%--Importe total--%>
                                    <asp:BoundField DataField="ImporteTotal" DataFormatString="{0:C2}" HeaderText="Importe Total" HeaderStyle-Wrap="False" ItemStyle-Wrap="False">
                                          <HeaderStyle HorizontalAlign="Left" Width="155px" ></HeaderStyle>
                                          <ItemStyle HorizontalAlign="Left" Width="155px" CssClass="minWidth: 141px" />
                                       </asp:BoundField>
                                    <%--Estado--%>
                                    <asp:BoundField DataField="Estado" HeaderText="Estado" HeaderStyle-Wrap="False" ItemStyle-Wrap="False">
                                          <HeaderStyle HorizontalAlign="Left" Width="155px" ></HeaderStyle>
                                          <ItemStyle HorizontalAlign="Left" Width="155px" CssClass="minWidth: 132px" />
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
      </div>
   </div>

</asp:Content>
