using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Security;
using System.Text;
using System.Threading.Tasks;
using Microsoft.VisualBasic;
using DAL;
using BE;
using System.Data;
using BLL_TECNICA;

public class Usuario_TEC
{
    private DAL.Usuario_DAL vUsuarioDAL = new DAL.Usuario_DAL();

    public bool VerificarIntegridad { get; set; }

    public  Usuario_TEC()
    {
        this.VerificarIntegridad = true;
    }

    public void Alta(Usuario pUsuario, Usuario pUsuarioSesion)
    {
        GestorIntegridad_TEC vGestorIntegridad = new GestorIntegridad_TEC();
        vGestorIntegridad.VerificarIntegridad();

        //Alta del usuario
        vUsuarioDAL.Alta(ref pUsuario);
        
        //Bitacora de auditoria
        Bitacora vBitacora = new Bitacora
            {
                CodigoUsuario = pUsuarioSesion.NombreUsuario,
                CodigoBitacora = "0001",
                Informacion = "Se creó el usuario " + pUsuario.NombreUsuario + " - " + pUsuario.Nombre + " " + pUsuario.Apellido,
                TipoDeObjeto = "Usuario",
                IdentificadorDeObjeto = pUsuario.NombreUsuario
            };
        if (pUsuario.NombreUsuario == "")
            {
                vBitacora.Informacion = "Se creó el usuario " + pUsuario.Email;
                vBitacora.IdentificadorDeObjeto = pUsuario.Email;
            }

        //Bitacora de cambios
        UsuarioBitacora usuarioBitacora = new UsuarioBitacora(ref pUsuario, ref pUsuarioSesion);

        //Registro en bitacora
        RegistrarEnBitacora(vBitacora, usuarioBitacora);
    
    }   

    public void Baja(Usuario pUsuario, Usuario pUsuarioSesion)
    {
        GestorIntegridad_TEC vGestorIntegridad = new GestorIntegridad_TEC();
        vGestorIntegridad.VerificarIntegridad();

        //Baja del usuario
        vUsuarioDAL.Baja(ref pUsuario);
        vUsuarioDAL.Consulta(ref pUsuario);
        
        //Bitacora de auditoria
        Bitacora vBitacora = new Bitacora
            {
                CodigoUsuario = pUsuarioSesion.NombreUsuario,
                CodigoBitacora = "0002",
                Informacion = "Se eliminó el usuario " + pUsuario.NombreUsuario,
                TipoDeObjeto = "Usuario",
                IdentificadorDeObjeto = pUsuario.NombreUsuario
            };
        if (pUsuario.NombreUsuario == "")
            {
                vBitacora.Informacion = "Se eliminó el usuario " + pUsuario.Email;
                vBitacora.IdentificadorDeObjeto = pUsuario.Email;
            }
        if (pUsuario.Nombre != "")
            {
                vBitacora.Informacion += " - " + pUsuario.Nombre + " " + pUsuario.Apellido;
            }

        //Bitacora de cambios
        UsuarioBitacora usuarioBitacora = new UsuarioBitacora(ref pUsuario, ref pUsuarioSesion);

        //Registro
        RegistrarEnBitacora(vBitacora, usuarioBitacora);
    
    }

    public void Consulta(ref Usuario pObjeto)
    {
        vUsuarioDAL.Consulta(ref pObjeto);
    }

    public List<Usuario> ConsultaIncremental(ref Usuario pObjeto)
    {
        return vUsuarioDAL.ConsultaIncremental(ref pObjeto);
    }

    public List<Usuario> ConsultaRango(ref Usuario pObjeto1, ref Usuario pObjeto2)
    {
        return vUsuarioDAL.ConsultaRango(ref pObjeto1, ref pObjeto2);
    }

    public List<Usuario> ConsultaVarios(ref Usuario pObjeto)
    {
        return vUsuarioDAL.ConsultaVarios(ref pObjeto);
    }

    public void Modificacion(Usuario pUsuario, Usuario pUsuarioSesion)
    {
        if (VerificarIntegridad)
        {
            GestorIntegridad_TEC vGestorIntegridad = new GestorIntegridad_TEC();
            vGestorIntegridad.VerificarIntegridad();
        }
     
        //Modificacion del usuario
        vUsuarioDAL.Modificacion(ref pUsuario);

        //Bitacora de auditoria
        Bitacora vBitacora = new Bitacora
            {
                CodigoUsuario = pUsuarioSesion.NombreUsuario,
                CodigoBitacora = "0003",
                Informacion = "Se modificó el usuario " + pUsuario.NombreUsuario + " - " + pUsuario.Nombre + " " + pUsuario.Apellido,
                TipoDeObjeto = "Usuario",
                IdentificadorDeObjeto = pUsuario.NombreUsuario
            };
        if (pUsuario.NombreUsuario == "")
            {
                vBitacora.Informacion = "Se modificó el usuario " + pUsuario.Email;
                vBitacora.IdentificadorDeObjeto = pUsuario.Email;
            }

        //Historial de cambios
        UsuarioBitacora usuarioBitacora = new UsuarioBitacora(ref pUsuario, ref pUsuarioSesion);

        //Registrar en bitacora
        RegistrarEnBitacora(vBitacora, usuarioBitacora);
               
    }

    public void Modificacion(ref Usuario pUsuario)
    {
        if (VerificarIntegridad)
        {
            GestorIntegridad_TEC vGestorIntegridad = new GestorIntegridad_TEC();
            vGestorIntegridad.VerificarIntegridad();
        }

        //Modificacion del usuario
        vUsuarioDAL.Modificacion(ref pUsuario);

        //Bitacora de auditoria
        Bitacora vBitacora = new Bitacora
            {
                CodigoUsuario = pUsuario.NombreUsuario,
                CodigoBitacora = "0003",
                Informacion = "Se modificó el usuario " + pUsuario.NombreUsuario + " - " + pUsuario.Nombre + " " + pUsuario.Apellido,
                TipoDeObjeto = "Usuario",
                IdentificadorDeObjeto = pUsuario.NombreUsuario
            };
        if (pUsuario.NombreUsuario == "")
            {
                vBitacora.CodigoUsuario = pUsuario.Email;
                vBitacora.Informacion = "Se modificó el usuario " + pUsuario.Email;
                vBitacora.IdentificadorDeObjeto = pUsuario.Email;
            }

        //Bitacora de cambios
        UsuarioBitacora usuarioBitacora = new UsuarioBitacora(ref pUsuario, ref pUsuario);

        //Registro
        RegistrarEnBitacora(vBitacora, usuarioBitacora);
        
    }

    public void CalcularDVH(Usuario pUsuarioSEG)
    {
        Usuario_DAL vUsuarioDAL = new Usuario_DAL();
        vUsuarioDAL.CalcularDVH(ref pUsuarioSEG);
    }

    private void RegistrarEnBitacora(Bitacora bitacora, UsuarioBitacora usuarioBitacora)
    {
        Bitacora_TEC vBitacoraTEC = new Bitacora_TEC();
        vBitacoraTEC.RegistrarEnBitacora(bitacora);
        vBitacoraTEC.RegistrarEnBitacora(usuarioBitacora);
    }

    public DataTable ConsultaCambios(string pCodigo)
    {
        Usuario_DAL vUsuarioDAL = new Usuario_DAL();
        return vUsuarioDAL.ConsultarCambios(pCodigo);
    }

}

