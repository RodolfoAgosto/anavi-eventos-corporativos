<%@ Page Title="" Language="C#" MasterPageFile="~/Empleado.Master" AutoEventWireup="true" CodeBehind="BackUpRestore.aspx.cs" Inherits="ANAVI.WebFormBackUp" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

    <script type="text/javascript">

        function CancelarBackUp() {
            swal('Cancelado', 'El BackUp no se ha generado :(', 'error');
            return false;
        }

        function CancelarRestauracion() {
            swal('Cancelado', 'La Base de Datos no ha sido restaurada  :(', 'error');
            return false;
        }        

    </script>
    
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="cph" runat="server">
    
   <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager> 

   <script type="application/javascript">

      $('input[type="file"]').change(function (e) {
         var fileName = e.target.files[0].name;
         $('.custom-file-label').html(fileName);
      });

   </script>

   <div class="container" style="background-color: #f5f3f0">
      <div class="row">
         <div class="col align-baseline" style="padding-top: 10px; padding-bottom: 10px;">
            <asp:Label ID="lblBackUpRestore" runat="server" Font-Size="X-Large" Text="Backup - Restore"></asp:Label>
         </div>
      </div>
      <div class="row">
         <div class="col-12">
            <div class="card" style="width: 100%; padding-top: 22px; padding-bottom: 22px; padding-left: 17px; padding-right: 17px; margin-bottom: 25px;">
               <div class="container">
                  <div class="row">
                     <div class="col-12" style="text-align: start">
                        <asp:Label ID="lblGestionDeBackup" runat="server" Text="Gestión de Backup" Font-Size="Large"></asp:Label>
                     </div>
                  </div>
                  <hr style="margin-top: 5px" />
                  <div class="row justify-content-start" style="margin-bottom: 16px;">
                     <div class="col-12 col-sm-auto align-content-center align-self-center">
                        <asp:Label class="form-text d-inline text-muted" ID="lblMensajeBackup" runat="server" Text="Se realizará un nuevo Backup del estado actual de la Base de Datos."></asp:Label>
                     </div>
                  </div>
                  <div class="row justify-content-center">
                     <div class="col-12 col-sm-10 col-md-8 col-lg-6 align-content-center align-self-center">
                        <asp:Button ID="btnRealizarBackUp" runat="server" CssClass="btn btn-primary" Width="100%" Text="Realizar Backup" data-toggle="modal" data-target="#ModalGenerarBackUp" OnClientClick="return false;"/>
                     </div>
                  </div>
               </div>
            </div>            
         </div>
      </div>
      <div class="row">
         <div class="col-12">
            <div class="card" style="width: 100%; padding-top: 22px; padding-bottom: 22px; padding-left: 17px; padding-right: 17px; margin-bottom: 25px;">
               <div class="container">
                  <div class="row">
                     <div class="col-12" style="text-align: start">
                        <asp:Label ID="lblGestionDeRestore" runat="server" Text="Gestión de Restore" Font-Size="Large"></asp:Label>
                     </div>
                  </div>
                  <hr style="margin-top: 5px" />
                  <div class="row justify-content-start" style="margin-bottom: 16px;">
                     <div class="col-12 col-sm-auto align-content-center align-self-center">
                        <asp:Label class="form-text d-inline text-muted" ID="lblMensajeRestore" runat="server" Text="Seleccione un Backup local para que esté disponible en el servidor."></asp:Label>
                     </div>
                  </div>
                  <div class="row justify-content-center">
                     <div class="col-12 col-sm-10 col-md-8 col-lg-6 align-content-center align-self-center">
                        <div class="input-group">
                           <div class="custom-file">
                              <asp:FileUpload ID="FileUploadRestore" runat="server" onchange="archivoSeleccionado()" style="display: none;" />      
                              <asp:Button runat="server" type="file" CssClass="custom-file-input" id="inputGroupFile04" aria-describedby="btnSubirBackUp"/>
                              <asp:Label class="custom-file-label" data-browse="..." for="inputGroupFile04" ID="lblMensajeCustomFileLabel" runat="server" Text="Seleccione un archivo." Visible="True"></asp:Label>
                           </div>                  
                           <div class="input-group-append">
                              <asp:Button class="btn btn-primary" type="button" id="btnSubirBackUp" runat="server" Text="Subir" OnClick="btnSubirBackUp_Click" />                     
                           </div>
                        </div>          
                     </div>
                  </div>
               </div>
            </div>            
         </div>
      </div>    
      <div class="row">
         <div class="col-12">
            <div class="card" style="width: 100%; padding-top: 22px; padding-bottom: 22px; padding-left: 17px; padding-right: 17px; margin-bottom: 25px;">
               <div class="container">
                  <div class="row">
                     <div class="col-12" style="text-align: start">
                        <asp:Label ID="lblBackupsExistentes" runat="server" Text="Backups existentes" Font-Size="Large"></asp:Label>
                     </div>
                  </div>
                  <hr style="margin-top: 5px" />
                  <div class="row">
                     <div class="col-12 col-sm-auto align-content-center align-self-center">
                        <asp:Label class="form-text d-inline text-muted" ID="lblMensajeBackupsExistentes" runat="server" Text="Al hacer clic sobre la columna restore la base se actualizará segun el archivo de la fila asociada."></asp:Label>
                     </div>
                  </div>
                     <div class="row align-content-center">
                        <div class="col-12" style="text-align: center; align-content:center; height:900px; overflow:auto">
                           <asp:UpdatePanel ID="up_gvBackUp" runat="server">
                              <ContentTemplate>
                                 <asp:GridView ID="gvBackUp" GridLines="Horizontal" BorderColor="#F5F3F0"  BorderWidth="0px" CellPadding="4" Style="overflow:scroll" runat="server" AutoGenerateColumns="False" Width="100%" Height="100%">
                                    <PagerStyle BackColor="#2461BF" ForeColor="White" HorizontalAlign="Left"></PagerStyle>
                                    <HeaderStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" HorizontalAlign="Left"></HeaderStyle>
                                    <RowStyle BackColor="#f5f3f0" HorizontalAlign="Left" />
                                    <AlternatingRowStyle BackColor="#ffffff" HorizontalAlign="Left" />                               
                                       <Columns>
                                          <asp:BoundField DataField="Path" HeaderText="Path" SortExpression="Path" />
                                          <asp:BoundField DataField="Fecha" HeaderText="Fecha" SortExpression="Fecha" />
                                          <asp:TemplateField HeaderText="Restore" ShowHeader="False">
                                             <ItemTemplate>
                                                <asp:ImageButton data-target="#ModalRestaurarBaseDeDatos" data-toggle="modal" OnClientClick="pathSeleccionado(this);" ID="btnRestaurardo" runat="server" ImageUrl="~/Images/ic_restore.png"
                                                    CausesValidation="False"
                                                    CommandArgument='<%#Eval("Path")%>'
                                                    CommandName="Restore" Text='<%# Eval("Path") %>'></asp:ImageButton>
                                            </ItemTemplate>
                                            <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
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
   
   <!-- Modal Generar BackUp-->
   <div class="modal fade" id="ModalGenerarBackUp" tabindex="-1" role="dialog">
        <div class="modal-dialog" role="document">
            <div class="modal-content">
                <div class="modal-header" style="vertical-align: middle; text-align: center">
                    <h4 class="modal-title" style="vertical-align: middle; text-align: center">Confirme para generar el BackUp.</h4>
                </div>
                <div class="modal-footer">
                    <asp:Button ID="btnCancelarBackUp" runat="server" data-dismiss="modal" Text="Cancelar" OnClientClick="return CancelarBackUp();" class="btn" UseSubmitBehavior="False" />
                    <asp:Button ID="btnAceptarCrearBackUp" runat="server" Text="OK" OnClientClick="" class="btn btn-primary" UseSubmitBehavior="False" OnClick="btnAceptarCrearBackUp_Click" />
                </div>
            </div>
            <!-- /.modal-content -->
        </div>
        <!-- /.modal-dialog -->
    </div>
   <!-- /.modal -->

   <!-- Modal Restaurar Base de Datos-->
   <div class="modal fade" id="ModalRestaurarBaseDeDatos" tabindex="-1" role="dialog">
        <div class="modal-dialog" role="document">
            <div class="modal-content">
                <div class="modal-header" style="vertical-align: middle; text-align: center">
                    <h4 class="modal-title" style="vertical-align: middle; text-align: center">Confirme para Restaurar la Base de Datos.</h4>
                </div>
                <div class="modal-footer">
                    <asp:Button ID="btnCancelarRestauracion" runat="server" data-dismiss="modal" Text="Cancelar" OnClientClick="return CancelarRestauracion();" class="btn" UseSubmitBehavior="False" />
                    <asp:Button ID="btnRestaurar" runat="server" Text="OK" OnClientClick="" class="btn btn-primary" UseSubmitBehavior="False" OnClick="btnRestaurar_Click" />
                </div>
            </div>
            <!-- /.modal-content -->
        </div>
        <!-- /.modal-dialog -->
    </div>
   <!-- /.modal -->
    
   <%--Bindin entre lblMensajeCustomFileLabel y FileUploadRestore--%>
   <script type="text/javascript">

      function archivoSeleccionado() {
            document.getElementById('<%=lblMensajeCustomFileLabel.ClientID%>').textContent = document.getElementById('<%=FileUploadRestore.ClientID%>').files[0].name;
      }

   </script>

   <%--Bindin entre btnRestaurar y hfPath--%>
   <asp:HiddenField ID="hfPath" runat="server" />
   <script type="text/javascript">

       function pathSeleccionado(imgButton) {
           var path = imgButton.getAttribute("Text");
           <%=hfPath.ClientID%>.value = path;
       }

   </script>

</asp:Content>
