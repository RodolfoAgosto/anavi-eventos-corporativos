<%@ Page Title="" Language="C#" MasterPageFile="~/Empleado.Master" AutoEventWireup="true" CodeBehind="Idioma.aspx.cs" Inherits="ANAVI.WebFormIdioma" EnableEventValidation="false" %>

<asp:Content ID="ContentHead" ContentPlaceHolderID="head" runat="server">

    <script type="text/javascript">

        function CancelarIdioma() {
            swal('Cancelado', 'El idioma no ha sido dado de alta :(', 'error');
            return false;
        }

    </script>

</asp:Content>

<asp:Content ID="ContentBody" ContentPlaceHolderID="cph" runat="server">
    
   <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager> 

   <div class="container" style="background-color: #f5f3f0">
      <div class="row">
         <div class="col align-baseline" style="padding-top: 10px; padding-bottom: 10px;">
            <asp:Label ID="lblIdiomas" runat="server" Font-Size="X-Large" Text="Idiomas"></asp:Label>
         </div>
      </div>
      <div class="row">
         <div class="col-12">
            <div class="card" style="width: 100%; padding-top: 22px; padding-bottom: 22px; padding-left: 17px; padding-right: 17px; margin-bottom: 25px;">
               <div class="container">
                  <div class="row">
                     <div class="col-12 col-sm-6 col-md-5 col-lg-4">
                        <asp:DropDownList ID="ddlIdiomas" runat="server" CssClass="btn btn-secondary dropdown-toggle" Width="100%" Style="margin: 4px;" OnSelectedIndexChanged="ddlIdiomas_SelectedIndexChanged" AutoPostBack="True"></asp:DropDownList>
                     </div>
                     <div class="col-12 col-sm-6 col-md-5 col-lg-3">                
                        <asp:Button ID="btnCrearIdioma" runat="server" Text="Nuevo Idioma" type="button" class="btn btn-primary" Style="margin: 4px; width: 100%;" data-toggle="modal" data-target="#ModalCrearIdioma" OnClientClick="return false;" />
                     </div>
                  </div>
                  <%--Titulo Traducciones--%>
                  <div class="row">
                     <div class="col-12" style="text-align: start">
                        <asp:Label ID="lblTraducciones" runat="server" Text="Traducciones" Font-Size="Large"></asp:Label>
                     </div>
                  </div>
                  <hr style="margin-top: 5px" />
                  <%--Listado de Traducciones--%>
                  <div class="row" style="padding-left:15px; padding-right:15px;">
                     <div class="col-12" style="background-color:#f5f3f0; height: 400px; padding: 0px; overflow: auto;">
                        <asp:UpdatePanel ID="up_gvBitacora" runat="server">
                           <ContentTemplate>                                  
                              <asp:GridView ID="gvTraducciones" runat="server" Style="overflow:scroll" AllowPaging="False" Width="100%" ShowHeaderWhenEmpty="True" BorderWidth="0px" CellPadding="4" ForeColor="#333333" GridLines="Horizontal" BorderColor="#F5F3F0" SelectedRowStyle-Wrap="True" AutoGenerateColumns="False"  DataKeyNames="Codigo" OnRowCancelingEdit="gvTraducciones_RowCancelingEdit" OnRowEditing="gvTraducciones_RowEditing" OnRowUpdating="gvTraducciones_RowUpdating">
                                 <PagerStyle BackColor="#2461BF" ForeColor="White" HorizontalAlign="Left"></PagerStyle>                  
                                 <HeaderStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" HorizontalAlign="Left"></HeaderStyle>
                                 <RowStyle BackColor="#f5f3f0" HorizontalAlign="Left" />
                                 <AlternatingRowStyle BackColor="#ffffff" HorizontalAlign="Left" />
                                 <FooterStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White"></FooterStyle>
                                 <EditRowStyle BackColor="#f0d3c7"></EditRowStyle>
                                 <SelectedRowStyle BackColor="#f0d3c7" BorderColor="#f0d3c7" ForeColor="#000000" BorderStyle="None" Font-Bold="False"></SelectedRowStyle>
                                 <Columns>
                                    <asp:TemplateField HeaderText="Código">
                                       <ItemTemplate>
                                          <asp:Label ID="lblColumnaCodigo" runat="server" Text='<% # Bind("Codigo") %>'></asp:Label>
                                       </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Descripción">
                                       <ItemTemplate>
                                          <asp:Label ID="lblColumnaDescripcion" runat="server" Text='<% # Bind("Descripcion") %>'></asp:Label>
                                       </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Propietario">
                                       <ItemTemplate>
                                          <asp:Label ID="lblColumnaPropietario" runat="server" Text='<% # Bind("Propietario") %>'></asp:Label>
                                       </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Mensaje Traducido">
                                       <ItemTemplate>
                                          <asp:Label ID="lblColumnaMensajeTraducido" runat="server" Text='<% # Bind("MensajeTraducido") %>'></asp:Label>
                                       </ItemTemplate>
                                       <EditItemTemplate>
                                          <asp:TextBox ID="txtColumnaMensajeTraducido" runat="server" Text='<% # Bind("MensajeTraducido") %>'></asp:TextBox>
                                       </EditItemTemplate>
                                    </asp:TemplateField>
                                    <asp:CommandField ButtonType="Link" ShowEditButton="True" />
                                 </Columns>
                              </asp:GridView>
                           </ContentTemplate>
                        </asp:UpdatePanel>
                     </div>
                  </div>
                  <%--Boton Guardas Cambios--%>
                  <div class="row justify-content-end" style="margin-top: 15px;">
                     <div class="col-12 col-sm-6 col-md-5 col-lg-3">
                        <asp:Button ID="btnGuardarCambios" runat="server" Text="Guardas Cambios" type="button" class="btn btn-primary btn-sm" Style="margin: 4px; width: 100%;" UseSubmitBehavior="False" OnClick="btnGuardarCambios_Click" />
                     </div>
                  </div>
               </div>
            </div>
         </div>
      </div>
   </div>

   <!-- Modal Crear Idioma-->
   <div class="modal fade" id="ModalCrearIdioma" tabindex="-1" role="dialog">
      <div class="modal-dialog" role="document">
         <div class="modal-content">
            <div class="modal-header" style="vertical-align: middle; text-align: center">
               <h4 class="modal-title" style="vertical-align: middle; text-align: center">Ingrese los datos del idioma a crear.</h4>
            </div>
            <div class="modal-body">
               <asp:Label ID="lbNombre" runat="server" Text="Nombre:"></asp:Label>
               <asp:TextBox ID="tbNombre" runat="server" class="form-control input-sm"></asp:TextBox>
            </div>
            <div class="modal-footer">
               <asp:Button ID="btnCancelarIdioma" runat="server" data-dismiss="modal" Text="Cancelar" OnClientClick="return CancelarIdioma();" class="btn" UseSubmitBehavior="False" />
               <asp:Button ID="btnAceptarCrearIdioma" runat="server" Text="OK" OnClientClick="" class="btn btn-primary" UseSubmitBehavior="False" OnClick="btnAceptarCrearIdioma_Click" />
            </div>
         </div>
         <!-- /.modal-content -->
      </div>
      <!-- /.modal-dialog -->
   </div>
   <!-- /.modal -->

</asp:Content>
