using System;
using System.Collections.Generic;
using System.Web.UI;
using System.Web.UI.WebControls;
using BE;
using BLL_NEGOCIO;
using BLL_TECNICA;

namespace ANAVI
{
    public partial class ClientesOrganizador : System.Web.UI.Page
    {
        Usuario usuario;
        Usuario_TEC usuario_TEC; 
        List<Usuario> usuarios;
        List<Evento> eventos;
        Evento_NEG evento_NEG = new Evento_NEG();

        protected void Page_Load(object sender, EventArgs e)
        {
            usuarios = new List<Usuario>();
            usuario_TEC = new Usuario_TEC();
            usuario = new Usuario();
        }

        protected void gvResultados_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            gvResultados.Columns[0].ItemStyle.Width = 250;
            gvResultados.Columns[0].ItemStyle.Wrap = false;
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                e.Row.Attributes["onclick"] = Page.ClientScript.GetPostBackClientHyperlink(gvResultados, "Select$" + e.Row.RowIndex);
            };

        }

        protected void gvResultados_SelectedIndexChanged(object sender, EventArgs e)
        {
            gvResultados.AlternatingRowStyle.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            gvResultados.RowStyle.BackColor = System.Drawing.Color.FromArgb(245, 243, 240);
            usuarios = (List<Usuario>)Session["ListaDeUsuarios"];
            gvResultados.DataSource = usuarios;
            gvResultados.ShowHeaderWhenEmpty = true;
            gvResultados.DataBind();

            foreach (GridViewRow row in gvResultados.Rows)
            {
                if (row.RowIndex == gvResultados.SelectedIndex)
                {                    
                    row.BackColor = System.Drawing.Color.FromArgb(240, 211, 199);
                    row.BorderColor = System.Drawing.Color.FromArgb(240, 211, 199);
                    row.ForeColor = System.Drawing.Color.FromArgb(0, 0, 0);
                    row.BorderStyle = BorderStyle.None;
                    row.Font.Bold = false;
                    txtUsuario.Text = row.Cells[0].Text;
                    txtNombre.Text = row.Cells[1].Text;
                    txtApellido.Text = row.Cells[2].Text;

                    //Asigna el valor del usuario a utilizar a la variables de sesión UsuarioSeleccionado.
                    foreach (Usuario i in usuarios)
                    {
                        if (i.Email == row.Cells[3].Text)
                        {
                            Session["UsuarioSeleccionado"] = (Usuario)i;
                            ActualizarGridViewEventos();
                        }
                    }
                }
            }
        }

        protected void btnBuscar_Click(object sender, EventArgs e)
        {
            Usuario usuario = new Usuario();
            Usuario_TEC usuario_TEC = new Usuario_TEC();

            if (txtUsuario.Text != "")
            {
                usuario.NombreUsuario = txtUsuario.Text;
            }
            if (txtNombre.Text != "")
            {
                usuario.Nombre = txtNombre.Text;
            }
            if (txtApellido.Text != "")
            {
                usuario.Apellido = txtApellido.Text;
            }
            usuario.TipoUsuario = "Cliente";
            ActualizarGvResultados(ref usuario);
        }

        private void ActualizarGvResultados(ref Usuario pUsuario)
        {
            if (usuarios != null)
            {
                usuarios.Clear();
                gvResultados.DataSource = null;
                usuarios = usuario_TEC.ConsultaVarios(ref pUsuario);
                Session["ListaDeUsuarios"] = usuarios;
                gvResultados.DataSource = usuarios;
                gvResultados.ShowHeaderWhenEmpty = true;
                gvResultados.DataBind();
            }
        }

        private void ActualizarGridViewEventos()
        {
            Usuario usuario1 = (Usuario)Session["UsuarioSeleccionado"];
            gvEventos.DataSource = null;
            eventos = evento_NEG.Listar(ref usuario1);
            Session["EventosOrganizador"] = eventos;
            gvEventos.DataSource = eventos;
            gvEventos.ShowHeaderWhenEmpty = true;
            gvEventos.DataBind();
        }


    }
}