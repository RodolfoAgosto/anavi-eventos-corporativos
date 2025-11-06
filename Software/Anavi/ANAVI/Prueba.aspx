<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Prueba.aspx.cs" Inherits="ANAVI.Prueba1" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">

<head runat="server">

    <meta http-equiv="Content-Type" content="text/html; charset=utf-8 width=device-width, initial-scale=1, shrink-to-fit=no" />

    <link href="Content/bootstrap.min.css" rel="stylesheet" />
    <link href="Content/sweetalert.css" rel="stylesheet" />
  
    <title>Menu Hamburguesa</title>
    <script src="Scripts/sweetalert.min.js" type="text/javascript"></script>
       
</head>
<body>
     
   <form runat="server">
   <div class="col-7 col-md-12 col-lg-7 align-self-center" style="margin-left: auto; margin-right: auto;">
       <asp:FileUpload ID="fu" accept=".jpg" runat="server" onchange="archivoSeleccionado()" style="display: none;" />
       <asp:ImageButton ID="imgLogo" class="imgUpload rounded" ImageUrl="~/Images/ic_avatarUsuario.ico" Style="padding: 0px;" CssClass="align-content-center"  runat="server" Enabled="True" Height="135px" Width="150" />
       <br />
       <asp:Label ID="lblArchivoImagen" runat="server" Text="Hace clic sobre la imagen para actualizar." Visible="True"></asp:Label>
    </div>
    
   <div class="container-fluid">
       <div class="row justify-content-center">
           <div class="col-6">        
              <div class="input-group">
                 <div class="custom-file">
                    <asp:FileUpload ID="FileUpload1" runat="server" onchange="archivoSeleccionado1()" style="display: none;" />      
                    <asp:Button runat="server" type="file" CssClass="custom-file-input" id="inputGroupFile04" aria-describedby="inputGroupFileAddon04"/>
                    <asp:Label class="custom-file-label" data-browse="..." for="inputGroupFile04" ID="Label1" runat="server" Text="Hace clic sobre la imagen para actualizar." Visible="True">
                         
                    </asp:Label>
                 </div>                  
                 <div class="input-group-append">
                    <asp:Button class="btn btn-primary" type="button" id="inputGroupFileAddon04" runat="server" Text="Restaurar" />                     
                 </div>
              </div>
           </div>
       </div>
   </div>
   
   <script type="text/javascript">

          function archivoSeleccionado() {
              document.getElementById('<%=lblArchivoImagen.ClientID%>').textContent = document.getElementById('<%=fu.ClientID%>').value
          }

      </script>
   <script type="text/javascript">

        function archivoSeleccionado1() {
            document.getElementById('<%=Label1.ClientID%>').textContent = document.getElementById('<%=FileUpload1.ClientID%>').files[0].name;
        }

       
    </script>
       
        </form>
    <%--<script src="https://cdn.jsdelivr.net/npm/bootstrap@5.1.3/dist/js/bootstrap.bundle.min.js" integrity="sha384-ka7Sk0Gln4gmtz2MlQnikT1wXgYsOg+OMhuP+IlRH9sENBO0LRn5q+8nbTov4+1p" crossorigin="anonymous"></script>--%>
    <script src="Scripts/jquery-3.3.1.slim.min.js"></script>
    <script src="Scripts/umd/popper.min.js"></script>
    <script src="Scripts/bootstrap.min.js"></script>


</body>

</html>
