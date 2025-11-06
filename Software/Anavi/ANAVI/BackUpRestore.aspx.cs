using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using BE;
using BLL_TECNICA;
using System.IO;

namespace ANAVI
{
    public partial class WebFormBackUp : System.Web.UI.Page
    {

        protected void Page_Load(object sender, EventArgs e)
        {
            //Validar Permisos
            Sesion vSesion = (Sesion)Session["Sesion"];
            if (vSesion == null)
            {
                Response.Redirect("Inicio.aspx");
            }
            else
            {
                if (vSesion.Usuario.TipoUsuario == "Cliente" || vSesion.Usuario.TipoUsuario == "Proveedor")
                {
                    switch (vSesion.Usuario.TipoUsuario)
                    {
                        case "Cliente":
                            Response.Redirect("~/PrincipalCliente.aspx");
                            break;
                        case "Proveedor":
                            Response.Redirect("~/MiCuentaProveedor.aspx");
                            break;
                    }
                }
                else
                {
                    bool validarAcceso = false;
                    Sesion_TEC sesion_TEC = new Sesion_TEC();
                    validarAcceso = sesion_TEC.Validar("Backup Restore", vSesion);
                    if (!validarAcceso)
                    {
                        Response.Redirect("Inicio.aspx");
                    }
                    else
                    {
                        if (IsPostBack)
                        {
                        }
                        else
                        {
                            CargarGrilla();
                        }
                        inputGroupFile04.Attributes.Add("onclick", "document.getElementById('" + FileUploadRestore.ClientID + "').click();return false;");
                    }
                }
            }        
        }

        protected void CargarGrilla()
        {
            List<BackUp> listaBackUp = new List<BackUp>();
            listaBackUp = BackUpRestore_TEC.GetInstancia().ListarBackUps();
            gvBackUp.DataSource = null;
            gvBackUp.DataSource = listaBackUp;
            gvBackUp.DataBind();
        }

        protected void btnAceptarCrearBackUp_Click(object sender, EventArgs e)
        {
            Usuario usuario = ((Sesion)Session["Sesion"]).Usuario;
            BackUpRestore_TEC backUpRestore_TEC = new BackUpRestore_TEC();
            backUpRestore_TEC.RealizarBackUp(usuario);
            CargarGrilla();
            ClientScript.RegisterStartupScript(this.GetType(), "GrandeRodo", "<script> swal('Operación exitosa!', 'El BackUp ha sido generado.', 'success');</script>");
        }

        protected void btnAceptarRestaurarBaseDeDatos_Click(object sender, EventArgs e)
        {

            BackUp vBackUp = new BackUp();

            if (FileUploadRestore.HasFile)
            {
                string fileName;
                fileName = FileUploadRestore.FileName;
                string fileExtension;
                fileExtension = Path.GetExtension(FileUploadRestore.FileName);
                string serverPath;
                serverPath = "C:/Users/User/Desktop/BackUp 2021-01-04/UAI/TFI/Anavi/SW";

                if (fileExtension == ".bak")
                {
                    bool fileNameExists = false;
                    FileInfo fi = new FileInfo(serverPath + "/" + fileName);
                    if (fi.Exists)
                    {
                        if (fi.Name == fileName)
                        {
                            fileNameExists = true;
                        }
                    }
                    if (fileNameExists)
                    {
                        string mensaje = "El archivo de BackUp " + fileName + " ya existe en el Servidor";
                        ClientScript.RegisterStartupScript(this.GetType(), "GrandeRodo", "<script> swal('No es posible realizar la operación!'," + mensaje + ", 'error')</script>");
                    }
                    else
                    {
                        //fileName = fileName.Replace(fileExtension, "_Local") + fileExtension;
                        bool nameFileExists = false;
                        FileInfo fileInfo = new FileInfo(serverPath + "/" + fileName);
                       if (fileInfo.Exists)
                       {
                            if (fileName == fileInfo.Name)
                            {
                                nameFileExists = true;
                            }
                       }
                        if (nameFileExists)
                        {
                            string mensaje = "El de BackUp " + fileName + " ya fue cargado en el Servidor";
                            ClientScript.RegisterStartupScript(this.GetType(), "GrandeRodo", "<script> swal('No es posible realizar la operación!'," + mensaje + ", 'error')</script>");
                        }
                        else
                        {
                            FileUploadRestore.PostedFile.SaveAs(serverPath + "/" + fileName);
                            string mensaje = "Archivo de BackUp " + fileName + " cargado en el Servidor correctamente";
                            vBackUp.Fecha = DateTime.Now;
                            vBackUp.Path = serverPath;
                            ///Usuario_SEG usuario_SEG = ((Sesion_SEG)Session["Sesion"]).UsuarioSEG;
                            ///Borrar
                            Usuario usuario_SEG = new Usuario();
                            usuario_SEG.NombreUsuario = "A021645";
                            ///BackUpRestore_TEC.GetInstancia().RealizarRestore(vBackUp);
                            ClientScript.RegisterStartupScript(this.GetType(), "GrandeRodo", "<script> swal('Operación exitosa!','" + mensaje + "', 'success')</script>");
                        }
                    }
                }
                else
                {
                    string mensaje = "Solo se admiten archivos con extensión .bak";
                    ClientScript.RegisterStartupScript(this.GetType(), "GrandeRodo", "<script> swal('No es posible realizar la operación!','" + mensaje + "', 'error')</script>");
                }
            }
            else
            {
                string mensaje = "Debe seleccionar un archivo";
                ClientScript.RegisterStartupScript(this.GetType(), "GrandeRodo", "<script> swal('No es posible realizar la operación!','" + mensaje + "', 'error')</script>");
            }
        }

        protected void btnRestaurar_Click(object sender, EventArgs e)
        {
            string path = Convert.ToString(hfPath.Value).Substring(57);
            BackUpRestore_TEC.GetInstancia().RealizarRestore(path);
            CargarGrilla();
            string mensaje = "La base de datos ha sido restaurada.";
            ClientScript.RegisterStartupScript(this.GetType(), "GrandeRodo", "<script> swal('Operación exitosa!','" + mensaje + "', 'success')</script>");
        }

        protected void btnSubirBackUp_Click(object sender, EventArgs e)
        {
            BackUp vBackUp = new BackUp();

            if (FileUploadRestore.HasFile)
            {
                string fileName;
                fileName = FileUploadRestore.FileName;
                string fileExtension;
                fileExtension = Path.GetExtension(FileUploadRestore.FileName);
                string serverPath;
                serverPath = "C:/Users/User/Desktop/BackUp 2021-01-04/UAI/TFI/Anavi/SW";

                if (fileExtension == ".bak")
                {
                    bool fileNameExists = false;
                    FileInfo fi = new FileInfo(serverPath + "/" + fileName);
                    if (fi.Exists)
                    {
                        if (fi.Name == fileName)
                        {
                            fileNameExists = true;
                        }
                    }
                    if (fileNameExists)
                    {
                        string mensaje = "El archivo de BackUp " + fileName + " ya existe en el Servidor";
                        ClientScript.RegisterStartupScript(this.GetType(), "GrandeRodo", "<script> swal('No es posible realizar la operación!','" + mensaje + "', 'error')</script>");
                    }
                    else
                    {
                        //fileName = fileName.Replace(fileExtension, "_Local") + fileExtension;
                        bool nameFileExists = false;
                        FileInfo fileInfo = new FileInfo(serverPath + "/" + fileName);
                        if (fileInfo.Exists)
                        {
                            if (fileName == fileInfo.Name)
                            {
                                nameFileExists = true;
                            }
                        }
                        if (nameFileExists)
                        {
                            string mensaje = "El de BackUp " + fileName + " ya fue cargado en el Servidor";
                            ClientScript.RegisterStartupScript(this.GetType(), "GrandeRodo", "<script> swal('No es posible realizar la operación!','" + mensaje + "', 'error')</script>");
                        }
                        else
                        {
                            FileUploadRestore.PostedFile.SaveAs(serverPath + "/" + fileName);
                            string mensaje = "Archivo de BackUp " + fileName + ". La restauración ha sido realizada correctamente";
                            vBackUp.Fecha = DateTime.Now;
                            vBackUp.Path = serverPath + "/" + fileName;
                            Sesion sesion = (Sesion)Session["Sesion"];
                            Usuario usuario = sesion.Usuario;
                            BackUpRestore_TEC.GetInstancia().RealizarRestore(fileName);
                            ClientScript.RegisterStartupScript(this.GetType(), "GrandeRodo", "<script> swal('Operación exitosa!','" + mensaje + "', 'success')</script>");
                            CargarGrilla();
                        }
                    }
                }
                else
                {
                    string mensaje = "Solo se admiten archivos con extensión .bak";
                    ClientScript.RegisterStartupScript(this.GetType(), "GrandeRodo", "<script> swal('No es posible realizar la operación!','" + mensaje + "', 'error')</script>");
                }
            }
            else
            {
                string mensaje = "Debe seleccionar un archivo";
                ClientScript.RegisterStartupScript(this.GetType(), "GrandeRodo", "<script> swal('No es posible realizar la operación!', '" + mensaje + "', 'error');</script>");
            }
        
        }

    }
}
