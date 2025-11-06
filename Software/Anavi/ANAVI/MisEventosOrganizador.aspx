<%@ Page Title="" UICulture="es" Culture="es-AR" EnableEventValidation="false" Language="C#" MasterPageFile="~/Empleado.Master" AutoEventWireup="true" CodeBehind="MisEventosOrganizador.aspx.cs" Inherits="ANAVI.MisEventosOrganizador"  %>
<%@ MasterType VirtualPath = "~/Empleado.Master" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="cph" runat="server">

   <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>

   <div class="container" style="background-color: #f5f3f0">
      <div class="row">
         <div class="col align-baseline" style="padding-top: 10px; padding-bottom: 10px;">
            <asp:Label ID="lblEventos" runat="server" Font-Size="X-Large" Text="Eventos"></asp:Label>
         </div>
      </div>
      <div class="row">
         <div class="col-12">
            <div class="card" style="width: 100%; padding-top: 22px; padding-bottom: 22px; padding-left: 17px; padding-right: 17px; margin-bottom: 25px;">
               <div class="container">                     
                  <%--Titulo Pendientes de asignación--%>
                  <div class="row">
                     <div class="col-12" style="padding-left:0px; padding-right:0px; padding-top: 0px; padding-bottom: 0px;">
                        <asp:Label ID="lblPendientesDeAsignacion" runat="server" Font-Size="Large" Text="Pendientes de Asignación"></asp:Label>
                        <hr style="margin-top: 5px" />
                     </div>
                  </div>
                  <%--Resutados eventos pendientes de asignación--%>
                  <div class="row">
                        <div class="col-12" style="background-color:#ffffff; height: 200px; overflow: auto; padding: 0px">
                        <asp:UpdatePanel ID="UpdatePanelEventosPendientes" runat="server">
                           <ContentTemplate> 
                              <asp:GridView ID="gvEventosPendientesDeAsignacion" runat="server" Width="100%"  BorderWidth="0px" CellPadding="3" Style="overflow:scroll" AutoGenerateColumns="False" Height="40" GridLines="Horizontal" BorderColor="#F5F3F0" DataKeyNames="ID" ShowHeaderWhenEmpty="True" OnRowDataBound="gvEventosPendientesDeAsignacion_RowDataBound" OnSelectedIndexChanged="gvEventosPendientesDeAsignacion_SelectedIndexChanged" >
                                 <PagerStyle BackColor="#2461BF" ForeColor="White" HorizontalAlign="Left" ></PagerStyle>                  
                                 <HeaderStyle HorizontalAlign="Left" BackColor="#507CD1" Font-Bold="True" ForeColor="White"></HeaderStyle>
                                 <RowStyle BackColor="#f5f3f0" HorizontalAlign="Left" />
                                 <AlternatingRowStyle BackColor="#ffffff" HorizontalAlign="Left" />
                                 <Columns>
                                    <%--Fecha de creación--%>
                                    <asp:BoundField DataField="FechaDeCreacion" DataFormatString="{0:dd/MM/yyyy}" HeaderText="Fecha de Creación"  HeaderStyle-Wrap="False" ItemStyle-Wrap="False">
                                       <HeaderStyle HorizontalAlign="Left" Width="155px"></HeaderStyle>
                                       <ItemStyle HorizontalAlign="Left" Width="155px" />
                                    </asp:BoundField>
                                    <%--Cliente--%>                                      
                                    <asp:TemplateField HeaderText="Cliente">
                                                <HeaderTemplate>
                                                   <asp:Panel runat="server" Style="margin-left: auto; margin-right: auto; text-align: left;">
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
                                                <ItemStyle HorizontalAlign="Left" Width="155px" />
                                             </asp:BoundField>
                                    <%--Cantidad de asistentes--%>
                                    <asp:BoundField DataField="CantidadDeAsistentes" DataFormatString="{0:N0}" HeaderText="Cant. de Asistentes"  HeaderStyle-Wrap="False" ItemStyle-Wrap="False">
                                                <HeaderStyle HorizontalAlign="Left" Width="155px" ></HeaderStyle>
                                                <ItemStyle HorizontalAlign="Left" Width="155px" />
                                             </asp:BoundField>
                                    <%--Presupuesto--%>
                                    <asp:BoundField DataField="Presupuesto" DataFormatString="{0:C2}" HeaderText="Presupuesto" HeaderStyle-Wrap="False" ItemStyle-Wrap="False">
                                                <HeaderStyle HorizontalAlign="Left" Width="155px" ></HeaderStyle>
                                                <ItemStyle HorizontalAlign="Left" Width="155px" />
                                             </asp:BoundField>
                                    <%--Importe total--%>
                                    <asp:BoundField DataField="ImporteTotal" DataFormatString="{0:C2}" HeaderText="Importe Total" HeaderStyle-Wrap="False" ItemStyle-Wrap="False">
                                                <HeaderStyle HorizontalAlign="Left" Width="155px" ></HeaderStyle>
                                                <ItemStyle HorizontalAlign="Left" Width="155px" />
                                             </asp:BoundField>
                                    <%--Asignarme--%>
                                    <asp:TemplateField ShowHeader="False" ItemStyle-ForeColor="White" HeaderStyle-BackColor="White" ItemStyle-BackColor="White" ControlStyle-BorderStyle="None" HeaderStyle-BorderStyle="None" ItemStyle-BorderStyle="None">
                                       <ItemTemplate>
                                          <asp:Button OnClick="btnAsignarme_Click" style="text-align:center; vertical-align: middle;" ID="btnAsignarme" class="btn btn-secondary btn-sm" runat="server" Text="Asignarme" />
                                       </ItemTemplate>
                                    </asp:TemplateField>
                                 </Columns>
                              </asp:GridView>
                           </ContentTemplate>
                        </asp:UpdatePanel>
                     </div>
                  </div>                               
                  <%--Título Mis eventos--%>
                  <div class="row">
                     <div class="col-12" style="padding-left:0px; padding-right:0px; padding-top: 22px; padding-bottom: 0px;">
                        <asp:Label ID="lblMisEventos" runat="server" Font-Size="Large" Text="Mis eventos"></asp:Label>
                        <hr style="margin-top: 5px" />
                     </div>
                  </div>  
                  <%--Resutados Mis eventos--%>
                  <div class="row">
                     <div class="col-sm-12" style="background-color:#f5f3f0; height: 250px; overflow: auto; padding-left: 0px; padding-right: 0px;">
                        <asp:UpdatePanel ID="UpdatePanelMisEventos" runat="server">
                           <ContentTemplate> 
                              <asp:GridView ID="gvMisEventos" runat="server" BorderWidth="0px" CellPadding="3" Style="overflow:scroll" AutoGenerateColumns="False" GridLines="Horizontal" BorderColor="#F5F3F0" DataKeyNames="ID" ShowHeaderWhenEmpty="True" OnRowDataBound="gvMisEventos_RowDataBound">
                                 <PagerStyle BackColor="#2461BF" ForeColor="White" HorizontalAlign="Left" ></PagerStyle>                  
                                 <HeaderStyle HorizontalAlign="Left" BackColor="#507CD1" Font-Bold="True" ForeColor="White"></HeaderStyle>
                                 <RowStyle BackColor="#f5f3f0" HorizontalAlign="Left" />
                                 <AlternatingRowStyle BackColor="#ffffff" HorizontalAlign="Left" />
                                 <Columns>
                                    <%--Fecha de creación--%>
                                    <asp:BoundField DataField="FechaDeCreacion" DataFormatString="{0:dd/MM/yyyy}" HeaderText="Fecha de Creación"  HeaderStyle-Wrap="False" ItemStyle-Wrap="False">
                                          <HeaderStyle HorizontalAlign="Left" Width="155px"></HeaderStyle>
                                          <ItemStyle HorizontalAlign="Left" Width="155px" />
                                       </asp:BoundField>
                                    <%--Cliente--%>
                                    <asp:TemplateField HeaderText="Cliente">
                                          <HeaderTemplate>
                                             <asp:Panel runat="server" Style="margin-left: auto; margin-right: auto; text-align: left;">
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
                                          <ItemStyle HorizontalAlign="Left" Width="155px" />
                                       </asp:BoundField>
                                    <%--Cantidad de asistentes--%>
                                    <asp:BoundField DataField="CantidadDeAsistentes" DataFormatString="{0:N0}" HeaderText="Cant. de Asistentes"  HeaderStyle-Wrap="False" ItemStyle-Wrap="False">
                                          <HeaderStyle HorizontalAlign="Left" Width="155px" ></HeaderStyle>
                                          <ItemStyle HorizontalAlign="Left" Width="155px" />
                                       </asp:BoundField>
                                    <%--Presupuesto--%>
                                    <asp:BoundField DataField="Presupuesto" DataFormatString="{0:C2}" HeaderText="Presupuesto" HeaderStyle-Wrap="False" ItemStyle-Wrap="False">
                                          <HeaderStyle HorizontalAlign="Left" Width="155px" ></HeaderStyle>
                                          <ItemStyle HorizontalAlign="Left" Width="155px" />
                                       </asp:BoundField>
                                    <%--Importe total--%>
                                    <asp:BoundField DataField="ImporteTotal" DataFormatString="{0:C2}" HeaderText="Importe Total" HeaderStyle-Wrap="False" ItemStyle-Wrap="False">
                                          <HeaderStyle HorizontalAlign="Left" Width="155px" ></HeaderStyle>
                                          <ItemStyle HorizontalAlign="Left" Width="155px" />
                                       </asp:BoundField>
                                    <%--Estado--%>
                                    <asp:BoundField DataField="Estado" HeaderText="Estado" HeaderStyle-Wrap="False" ItemStyle-Wrap="False">
                                          <HeaderStyle HorizontalAlign="Left" Width="155px" ></HeaderStyle>
                                          <ItemStyle HorizontalAlign="Left" Width="155px" />
                                       </asp:BoundField>
                                    <asp:TemplateField ShowHeader="False" HeaderStyle-BackColor="White" ItemStyle-BackColor="White" ControlStyle-BorderStyle="None" HeaderStyle-BorderStyle="None" ItemStyle-BorderStyle="None">
                                          <ItemTemplate>
                                            <asp:Button OnClick="btnVerDetalle_Click" ID="btnVerDetalle" class="btn btn-secondary btn-sm" runat="server" Text="Ver detalle" />
                                          </ItemTemplate>
                                       </asp:TemplateField>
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
