using System;
using System.Collections.Generic;
using System.Text;
using DAL;
using System.Data;
using BE;

namespace BLL_TECNICA
{
    public class GestorIntegridad_TEC
    {
        // Devuelve el DVV de una tabla dada incluyendo el nuevo DVH.
        public string CalcularDVV(string pNombreTabla, string pDVH)
        {
            GestorIntegridad_DAL vGestorIntregridadDAL = new GestorIntegridad_DAL();
            GestorCriptografia vGestorCriptografia = new GestorCriptografia();
            DataTable vDataTable;
            string vStringOriginal = "";
            string vDVV = "";
            vDataTable = vGestorIntregridadDAL.ListarDVH(pNombreTabla);
            foreach (DataRow fila in vDataTable.Rows)
            {
                vStringOriginal = vStringOriginal + Convert.ToString(fila.ItemArray[0]);
                vStringOriginal = vStringOriginal + pDVH;
                vDVV = vGestorCriptografia.Hash(vStringOriginal);
            }

            return vDVV;
        }

        // Verifica la integridad del sistema y lanza una excepcion si corresponde.
        public void VerificarIntegridad()
        {
            GestorIntegridad_DAL vGestorIntegridadDAL = new GestorIntegridad_DAL();            

            //Verifica la integridad de los Digitos Verificadores Horizontales 
            List<Usuario> vListaUsuario = new List<Usuario>();
            Usuario_TEC vUsuarioTEC = new Usuario_TEC();
            Usuario vUsuario = new Usuario();
            vListaUsuario = vUsuarioTEC.ConsultaVarios(ref vUsuario);            
            foreach (Usuario vUsuarioSEG in vListaUsuario)
            {
                string vResultado;
                vResultado = vUsuarioSEG.DigitoVH;
                vUsuarioTEC.CalcularDVH(vUsuarioSEG);
                if (vResultado != vUsuarioSEG.DigitoVH)
                { 
                    string mensajePersonalizado = "Registro corrompido. Tabla: Usuario";
                    if (vUsuarioSEG.ID !=0)
                    {
                        mensajePersonalizado += " ID: " + vUsuarioSEG.ID;
                    }
                    if (vUsuarioSEG.NombreUsuario != null && vUsuarioSEG.NombreUsuario != "")
                    {
                        mensajePersonalizado += " Usuario: " + vUsuarioSEG.NombreUsuario;
                    }
                    if (vUsuarioSEG.Nombre != null && vUsuarioSEG.Nombre != "")
                    {
                        mensajePersonalizado += " Nombre: " + vUsuarioSEG.Nombre;
                    }
                    if (vUsuarioSEG.Apellido != null && vUsuarioSEG.Apellido != "")
                    {
                        mensajePersonalizado += " Apellido: " + vUsuarioSEG.Apellido;
                    }

                    throw new CorruptedDatabaseException(mensajePersonalizado);
                }
            }

            // Verifica la integridad del Digito Verificador Vertical.
            bool vRespuestaIntegridadTabla = true;
            vRespuestaIntegridadTabla = vGestorIntegridadDAL.ValidarDVV("Usuario");
            if (!vRespuestaIntegridadTabla)
            {
                string mensajePersonalizado = "";
                mensajePersonalizado = "Tabla Usuario corrompida.";
                throw new CorruptedDatabaseException(mensajePersonalizado);
            }
        
        }    
    
        public void ForzarRestauracion()
        {
            GestorIntegridad_DAL vGestorIntegridadDAL = new GestorIntegridad_DAL();

            //Restaura los registros de la tabla Usuario (El DVH)         
            List<Usuario> vListaUsuario = new List<Usuario>();
            Usuario_TEC vUsuarioTEC = new Usuario_TEC();
            vUsuarioTEC.VerificarIntegridad = false;
            Usuario vUsuario = new Usuario();
            vListaUsuario = vUsuarioTEC.ConsultaVarios(ref vUsuario);
            foreach (Usuario usuario in vListaUsuario)
            {
                string vResultado;
                vResultado = usuario.DigitoVH;
                vUsuarioTEC.CalcularDVH(usuario);
                if (vResultado != usuario.DigitoVH)
                {
                    Usuario usuarioCorrompido = usuario;
                    vUsuarioTEC.Modificacion(ref usuarioCorrompido);
                }
            }

            //Restaura el DVV
            GestorIntegridad_DAL gestorIntegridad_DAL = new GestorIntegridad_DAL();
            gestorIntegridad_DAL.GuardarDVV("Usuario");
        }
    
    }
}
