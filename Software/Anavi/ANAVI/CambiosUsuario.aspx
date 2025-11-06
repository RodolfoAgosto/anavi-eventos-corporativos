<%@ Page Title="" Language="C#" MasterPageFile="~/Empleado.Master" AutoEventWireup="true" CodeBehind="CambiosUsuario.aspx.cs" Inherits="ANAVI.CambiosUsuario" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="cph" runat="server">

        
   <%--Volver--%>
   <div class="container-fluid" style="background-color: #f5f3f0; height: auto; width: auto">
      <div class="row" style="padding: 10px 0px 0px 0px; align-content: start">
         <div class="col-12">
            <asp:LinkButton  ID="lblVolver" runat="server" OnClick="lbVolver_Click" ForeColor="#360ead" CausesValidation="False" Font-Bold="True" Font-Size="Small" Text="<< Volver a la página anterior" ></asp:LinkButton>
         </div>
      </div>
   </div>  
   <%--Contenido--%> 
   <div class="container" style="background-color: #f5f3f0">   
      <%--Título Historial de Cambios--%> 
      <div class="row">
         <div class="col align-baseline" style="padding-top: 10px; padding-bottom: 10px;">
            <asp:Label ID="lblHistorialDeCambios" runat="server" Font-Size="X-Large" Text="Historial de Cambios"></asp:Label>
         </div>
      </div>
      <%--Card--%>
      <div class="row">
         <div class="col-12">
            <div class="card" style="width: 100%; padding-top: 22px; padding-bottom: 22px; padding-left: 17px; padding-right: 17px; margin-bottom: 25px;">
               <div class="container">
                  <div class="row">
                     <div class="col-12" style="padding-left:0px; padding-top: 0px; padding-bottom: 10px;">
                        <asp:Label ID="lblResultados" runat="server" Text="Resultados" Font-Size="Large"></asp:Label>
                        <hr style="margin-top: 5px" />
                     </div>
                  </div>
                  <div class="row">
                     <div class="col-sm-12" style="background-color:#f5f3f0; height: 400px; overflow: auto; padding-left: 0px; padding-right: 0px;">
                        <asp:GridView ID="gvResultados" runat="server" BorderWidth="0px" CellPadding="4" Style="overflow:scroll" AutoGenerateColumns="False"  GridLines="Horizontal" BorderColor="#F5F3F0" >
                           <PagerStyle BackColor="#2461BF" ForeColor="White" HorizontalAlign="Left"></PagerStyle>                  
                           <HeaderStyle BackColor="#507CD1" Height="18px" Font-Bold="True" ForeColor="White" HorizontalAlign="Left"></HeaderStyle>
                           <RowStyle BackColor="#f5f3f0" HorizontalAlign="Left" />
                           <AlternatingRowStyle BackColor="#ffffff" HorizontalAlign="Left" />
                           <FooterStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White">
                           </FooterStyle>
                           <Columns>
                              <asp:BoundField DataField="ID_Bitacora" HeaderText="ID" ItemStyle-HorizontalAlign="Left" HtmlEncode="False" HeaderStyle-Wrap="False" ItemStyle-Wrap="False">          
                                 <HeaderStyle Width="155px"></HeaderStyle>
                              </asp:BoundField>
                              <asp:BoundField DataField="ID" HeaderText="ID Usuario" ItemStyle-HorizontalAlign="Left" HtmlEncode="False" HeaderStyle-Wrap="False" ItemStyle-Wrap="False">
                                 <HeaderStyle Width="155px"></HeaderStyle>                                      
                                 <ItemStyle HorizontalAlign="Left" />
                              </asp:BoundField>
                              <asp:BoundField DataField="NombreUsuario" HeaderText="Usuario" ItemStyle-HorizontalAlign="Left" HtmlEncode="False" HeaderStyle-Wrap="False" ItemStyle-Wrap="False" >
                                 <HeaderStyle Width="5px"></HeaderStyle>                                      
                                 <ItemStyle HorizontalAlign="Left" />
                              </asp:BoundField>
                              <asp:BoundField DataField="Password" HeaderText="Contraseña" ItemStyle-HorizontalAlign="Left" HtmlEncode="False" HeaderStyle-Wrap="False" ItemStyle-Wrap="False">
                                 <HeaderStyle Width="5px"></HeaderStyle>                                      
                                 <ItemStyle HorizontalAlign="Left" />
                              </asp:BoundField>
                              <asp:BoundField DataField="NuevaPassword" HeaderText="Nueva Contraseña" ItemStyle-HorizontalAlign="Left" HtmlEncode="False" HeaderStyle-Wrap="False" ItemStyle-Wrap="False">
                                 <HeaderStyle Width="5px"></HeaderStyle>                                      
                                 <ItemStyle HorizontalAlign="Left" />
                              </asp:BoundField>
                              <asp:BoundField DataField="Nombre" HeaderText="Nombre" ItemStyle-HorizontalAlign="Left"  HtmlEncode="False" HeaderStyle-Wrap="False" ItemStyle-Wrap="False">
                                 <HeaderStyle Width="5px"></HeaderStyle>                                      
                                 <ItemStyle HorizontalAlign="Left" />
                              </asp:BoundField>
                              <asp:BoundField DataField="Apellido" HeaderText="Apellido" ItemStyle-HorizontalAlign="Left" HtmlEncode="False" HeaderStyle-Wrap="False" ItemStyle-Wrap="False">
                                 <HeaderStyle Width="5px"></HeaderStyle>
                                 <ItemStyle HorizontalAlign="Left" />
                              </asp:BoundField>
                              <asp:BoundField DataField="Email" HeaderText="Email" ItemStyle-HorizontalAlign="Left" HeaderStyle-Width="155px" ItemStyle-Width="155px" HtmlEncode="False" HeaderStyle-Wrap="False" ItemStyle-Wrap="False" >                                 
                                 <HeaderStyle Width="155px"></HeaderStyle>
                                 <ItemStyle HorizontalAlign="Left" Width="155px" />
                              </asp:BoundField>
                              <asp:BoundField DataField="DNI" HeaderText="DNI" ItemStyle-HorizontalAlign="Left"  HeaderStyle-Wrap="False" ItemStyle-Wrap="False" HeaderStyle-Width="155px" ItemStyle-Width="155px" HtmlEncode="False">
                                 <HeaderStyle Width="155px"></HeaderStyle>
                                 <ItemStyle HorizontalAlign="Left" Width="155px" />
                              </asp:BoundField>
                              <asp:BoundField DataField="Sexo" HeaderText="Sexo" ItemStyle-HorizontalAlign="Left" HtmlEncode="False" HeaderStyle-Wrap="False" ItemStyle-Wrap="False" >
                                 <HeaderStyle Width="5px"></HeaderStyle>                                      
                                 <ItemStyle HorizontalAlign="Left" />
                              </asp:BoundField>
                              <asp:BoundField DataField="Telefono" HeaderText="Telefono" ItemStyle-HorizontalAlign="Left" HtmlEncode="False" HeaderStyle-Wrap="False" ItemStyle-Wrap="False" >
                                 <HeaderStyle Width="5px"></HeaderStyle>                                      
                                 <ItemStyle HorizontalAlign="Left" />
                              </asp:BoundField>
                              <asp:BoundField DataField="CUIT" HeaderText="CUIT" ItemStyle-HorizontalAlign="Left" HtmlEncode="False" HeaderStyle-Wrap="False" ItemStyle-Wrap="False" >
                                 <HeaderStyle Width="5px"></HeaderStyle>                                      
                                 <ItemStyle HorizontalAlign="Left" />
                              </asp:BoundField>
                              <asp:BoundField DataField="Domicilio" HeaderText="Domicilio" ItemStyle-HorizontalAlign="Left" HtmlEncode="False" HeaderStyle-Wrap="False" ItemStyle-Wrap="False" >
                                 <HeaderStyle Width="5px"></HeaderStyle>                                      
                                 <ItemStyle HorizontalAlign="Left" />
                              </asp:BoundField>
                              <asp:BoundField DataField="TipoUsuario" HeaderText="Tipo de Usuario" ItemStyle-HorizontalAlign="Left" HtmlEncode="False" HeaderStyle-Wrap="False" ItemStyle-Wrap="False" >
                                 <HeaderStyle Width="5px"></HeaderStyle>                                      
                                 <ItemStyle HorizontalAlign="Left" />
                              </asp:BoundField>
                              <asp:BoundField DataField="FechaAlta" DataFormatString="{0:dd/MM/yyyy}" HeaderText="Fecha de Alta" ItemStyle-HorizontalAlign="Left" HeaderStyle-Wrap="False" ItemStyle-Wrap="False" HeaderStyle-Width="155px" ItemStyle-Width="155px">
                                 <HeaderStyle Width="155px"></HeaderStyle>
                                 <ItemStyle HorizontalAlign="Left" Width="155px" />
                              </asp:BoundField>
                              <asp:BoundField DataField="IntentosPendientes" HeaderText="Intentos Pendientes" ItemStyle-HorizontalAlign="Left" HtmlEncode="False" HeaderStyle-Wrap="False" ItemStyle-Wrap="False" >
                                 <HeaderStyle Width="5px"></HeaderStyle>                                      
                                 <ItemStyle HorizontalAlign="Left" />
                              </asp:BoundField>
                              <asp:BoundField DataField="Bloqueado" HeaderText="Bloqueado" ItemStyle-HorizontalAlign="Left" HtmlEncode="False" HeaderStyle-Wrap="False" ItemStyle-Wrap="False" >
                                 <HeaderStyle Width="5px"></HeaderStyle>                                      
                                 <ItemStyle HorizontalAlign="Left" />
                              </asp:BoundField>                  
                              <asp:BoundField DataField="Habilitado" HeaderText="Habilitado" ItemStyle-HorizontalAlign="Left" HtmlEncode="False" HeaderStyle-Wrap="False" ItemStyle-Wrap="False" >
                                 <HeaderStyle Width="5px"></HeaderStyle>                                      
                                 <ItemStyle HorizontalAlign="Left" />
                              </asp:BoundField>                  
                              <asp:BoundField DataField="EmailCheck" HeaderText="Email Check" ItemStyle-HorizontalAlign="Left" HeaderStyle-Wrap="False" ItemStyle-Wrap="False" >
                                 <HeaderStyle Width="5px"></HeaderStyle>                                      
                                 <ItemStyle HorizontalAlign="Left" />
                              </asp:BoundField>
                              <asp:BoundField DataField="RazonSocial" HeaderText="Razón Social" ItemStyle-HorizontalAlign="Left" HeaderStyle-Wrap="False" ItemStyle-Wrap="False" >
                                 <HeaderStyle Width="5px"></HeaderStyle>                                      
                                 <ItemStyle HorizontalAlign="Left" />
                              </asp:BoundField>
                              <asp:BoundField DataField="UsuarioRegistrador" HeaderText="Registrador" ItemStyle-HorizontalAlign="Left" HeaderStyle-Wrap="False" ItemStyle-Wrap="False" >
                                 <HeaderStyle Width="5px"></HeaderStyle>                                      
                                 <ItemStyle HorizontalAlign="Left" />
                              </asp:BoundField>
                              <asp:BoundField DataField="FechaDeRegistro" HeaderText="Fecha de Registro" ItemStyle-HorizontalAlign="Left" HeaderStyle-Wrap="False" ItemStyle-Wrap="False" HeaderStyle-Width="155px" ItemStyle-Width="155px">
                                 <HeaderStyle Width="155px"></HeaderStyle>
                                 <ItemStyle HorizontalAlign="Left" Width="155px" />
                              </asp:BoundField>
                           </Columns>
                        </asp:GridView>
                     </div>
                  </div>                          
               </div>
            </div>
         </div>
      </div>
   </div>

</asp:Content>
