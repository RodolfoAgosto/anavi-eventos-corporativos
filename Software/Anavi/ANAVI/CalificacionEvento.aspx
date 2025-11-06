<%@ Page Title="" Language="C#" MasterPageFile="~/PrincipalClienteM.Master" AutoEventWireup="true" CodeBehind="CalificacionEvento.aspx.cs" Inherits="ANAVI.CalificacionEvento" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script src="https://kit.fontawesome.com/e9be0fd633.js"></script>
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <script src="Scripts/jquery-3.3.1.min.js"></script>
    <link href="CSS/StyleSheet1.css" rel="stylesheet" />
    <%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="cph" runat="server">
    
    <style type="text/css">
       
        .empty {
            color: #CCCCCC;
            width: 38px;
            height: 38px;
        }

        .filled {
            color: #FF9900;
            width: 38px;
            height: 38px;
        }

        .star {
            color: #4cff00;
            width: 38px;
            height: 38px;
        }

        .fa {
            font-size: 30px;
        }
    
        </style>

    <asp:ScriptManager ID="asm" runat="server" />

   <script type="text/javascript">
        function pageLoad() {
            //change its title
            var RatingID = "<%=rating.ClientID %>";
            for (i = 0; i < 6; i++) {
                switch (i) {
                    case 0: $get(RatingID + "_Star_" + (i + 1).toString()).title = "Malo"; break;
                    case 1: $get(RatingID + "_Star_" + (i + 1).toString()).title = "Regular"; break;
                    case 2: $get(RatingID + "_Star_" + (i + 1).toString()).title = "Bueno"; break;
                    case 3: $get(RatingID + "_Star_" + (i + 1).toString()).title = "Muy bueno"; break;
                    case 4: $get(RatingID + "_Star_" + (i + 1).toString()).title = "Excelente"; break;
                    default: break;
                }
            }
        }
    </script>

   <script>

        function countChars(obj) {
            var maxLength = 1500;
            var strLength = obj.value.length;
            var charRemain = (maxLength - strLength);

            if (charRemain < 0) {
                document.getElementById("<%=lblConteoCaracteresDetalle.ClientID%>").innerHTML = '1500/1500';
            }
            else {
                document.getElementById("<%=lblConteoCaracteresDetalle.ClientID%>").innerHTML = strLength + '/1500';
            }
        }

    </script>
    
   <%--Validar rating--%>
   <script type="text/javascript">

         function CustomValidator1_ClientValidate(source, args) {

             if ($find('RatingBehavior1').get_Rating() != null && $find('RatingBehavior1').get_Rating() != 0) // rating is not zero
             {
                 args.IsValid = true;
             }
             else {
                 args.IsValid = false;
             }
         }

    </script>

   <%--Volver--%>
   <div class="container-fluid" style="background-color: #f5f3f0; height: auto; width: auto">
      <div class="row" style="padding: 10px 0px 10px 0px; align-content: start">
         <div class="col-12">
            <asp:LinkButton ID="lblVolver" runat="server" OnClick="lbVolver_Click" ForeColor="#360ead" CausesValidation="False" Font-Bold="True" Font-Size="Small" Text="<< Volver a la página anterior" ></asp:LinkButton>
         </div>
      </div>
   </div>
   <%--Card--%>
   <div class="container-fluid" style="background-color: #f5f3f0; margin-bottom:10px;">
      <div class="row justify-content-center">
         <div class="col-12 col-sm-11 col-md-10 col-lg-7">
            <div class="container" style="background-color: #f5f3f0;">
               <div class="card" style="width: 100%; padding-top: 22px; padding-bottom: 22px; margin-bottom: 40px;">
                  <div class="card-body">
                     <%--¿Qué te pareció el servicio?--%>   
                     <div class="row justify-content-center align-content-center" style="margin-bottom: 30px;">
                        <div class="col-10 align-content-center"style="text-align:center">
                           <asp:Label ID="lblTitulo" runat="server" Text="¿Qué te pareció el servicio?" Font-Bold="True" Font-Size="X-Large" Style="margin-left: auto; margin-right: auto; text-align: center;"></asp:Label>
                        </div>
                     </div>   
                     <%--Descripcion del servicio y puntaje--%>  
                     <div class="row justify-content-center align-content-center">
                        <div class="col-md-6" style="text-align: center;">
                           <div style="text-align: center;">
                              <asp:Label ID="lblNombreOrganizador" runat="server" Text="Nombre del organizador" Font-Size="X-Large"></asp:Label> 
                           </div>
                        </div>
                        <div class="col-md-6">
                           <div class="container-fluid">
                              <div class="row justify-content-center" style="margin-top: 5px">
                                 <div class="col-auto col-md-10 col-lg-12 col-xl-9 align-self-center">
                                    <ajaxToolkit:Rating HorizontalAlign="Right" ID="rating" runat="server" MaxRating="5" EmptyStarCssClass="fa fa-star empty" FilledStarCssClass="fa fa-star filled" StarCssClass="fa fa-star" WaitingStarCssClass="fa fa-star" CurrentRating="0" BehaviorID="RatingBehavior1" ValidateRequestMode="Enabled" />
                                 </div>
                              </div> 
                              <div class="row justify-content-center">
                                 <div class="col-8 col-sm-7 col-md-9 col-lg-11 col-xl-9 align-self-center">
                                    <div class="container-fluid">
                                       <div class="row justify-content-between">
                                          <div class="col-auto justify-content-start">
                                             <asp:Label ID="lblMalo" runat="server" Text="Malo" Font-Size="Small" CssClass="d-inline-block" ForeColor="#CCCCCC"></asp:Label>
                                          </div>
                                          <div class="col-auto justify-content-end">
                                             <asp:Label ID="lblExcelente" runat="server" Text="Excelente" Font-Size="Small" CssClass="d-inline-block" ForeColor="#CCCCCC"></asp:Label>
                                          </div>
                                       </div>
                                    </div>
                                 </div>
                              </div>
                              <div class="row">    
                                 <div class="col-11 justify-content-start">                            
                                    <asp:CustomValidator id="CustomValidator2" runat="server" Display="Dynamic" ErrorMessage="* Completá este dato para enviarlo." ClientValidationFunction="CustomValidator1_ClientValidate" Font-Size="Small" ForeColor="Red" ></asp:CustomValidator>
                                 </div>
                              </div>  
                           </div>
                        </div>
                     </div>
                     <hr />
                     <%--Contale a otras personas tu experiencia con el servicio--%>
                     <div class="row justify-content-center align-content-center"  style="margin-bottom: 30px;">
                        <div class="col-10 align-content-center">
                           <div style="margin-left: auto; margin-right: auto; text-align: center;">
                              <asp:Label ID="lblTituloComentarios" runat="server" Text="Contale a otras personas tu experiencia con el servicio brindado por el organizador" Font-Bold="true"></asp:Label>
                           </div>
                        </div>
                     </div>     
                     <%--Comentarios--%>
                     <div class="row justify-content-center align-content-center">
                        <div class="col-12 col-md-10 align-content-center">
                           <div style="text-align: center;">  
                              <asp:TextBox Width="100%" Height="100%" ID="txtComentarios" runat="server" MaxLength="1500" Rows="8" TextMode="MultiLine" placeholder="Mi servicio me pareció..."></asp:TextBox>
                           </div>
                        </div>
                     </div>
                     <%--Escribí al menos 30 caracteres. 0/1500--%>
                     <div class="row justify-content-md-center align-content-center">
                        <div class="col-8 justify-content-start">
                           <asp:Label ID="lblCaracteresMinimosDetalle" runat="server" Text="Escribí al menos 30 caracteres." Font-Size="Small" CssClass="d-inline-block" ForeColor="#CCCCCC"></asp:Label>
                        </div>
                        <div class="col-2 justify-content-end">
                           <asp:Label ID="lblConteoCaracteresDetalle" runat="server" Text="0/1500" Font-Size="Small" CssClass="d-inline-block" ForeColor="#CCCCCC"></asp:Label>
                        </div>
                     </div>
                     <%--* Te falta completar el campo con tus comentarios.--%>                     
                     <div class="row justify-content-md-center align-content-center">    
                        <div class="col-10 justify-content-start">
                           <asp:RequiredFieldValidator ID="rfvComentarios" runat="server" ErrorMessage="* Te falta completar el campo con tus comentarios." ControlToValidate="txtComentarios" Font-Size="Small" ForeColor="Red" Display="Dynamic"></asp:RequiredFieldValidator> 
                        </div>
                     </div>     
                     <%--* Los comentarios deben tener al ménos 30 caracteres y no más de 1500.--%>
                     <div class="row justify-content-md-center align-content-center">    
                        <div class="col-10 justify-content-start">                            
                           <asp:RegularExpressionValidator ID="revtbComentarios" runat="server" ErrorMessage="* Los comentarios deben tener al ménos 30 caracteres y no más de 1500." ValidationExpression="^[a-zA-Z0-9\s]{30,1500}$" ControlToValidate="txtComentarios" Font-Size="Small" ForeColor="Red" Text="" Display="Dynamic"></asp:RegularExpressionValidator> 
                        </div>
                     </div>      
                     <%--ValidationSummary1--%>
                     <div class="row justify-content-md-center align-content-center">    
                        <div class="col-10 justify-content-start">                                                    
                           <asp:ValidationSummary ID="ValidationSummary1" runat="server" DisplayMode="List" ShowSummary="False" />
                        </div>
                     </div>
                     <%--Enviar--%>     
                     <div class="row  justify-content-end" style="margin-top: 10px;">
                        <div class="col-12 col-sm-4 col-md-3">
                           <asp:Button ID="btnEnviar" class="btn btn-primary" Width="100%" runat="server" Text="Enviar" OnClick="btnEnviar_Click" />
                        </div>
                     </div>
                  </div>
               </div>            
            </div>
         </div>
      </div>
   </div>

</asp:Content>
