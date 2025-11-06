using System;
using System.Collections.Generic;
using System.Text;
using BE;
using DAL;

namespace BLL_TECNICA
{
    public class Bitacora_TEC
    {
        public List<Bitacora> ListarBitacoras(Bitacora pBitacora, DateTime pFechaHasta)
        {
            Bitacora_DAL vBitacoraDAL = new Bitacora_DAL();
            return vBitacoraDAL.ListarBitacoras(pBitacora, pFechaHasta);
        }

        public List<UsuarioBitacora> ListarCambios(ref Usuario usuario)
        {
            Bitacora_DAL vBitacoraDAL = new Bitacora_DAL();
            return vBitacoraDAL.ListarCambios(usuario);
        }

        public void RegistrarEnBitacora(Bitacora pBitacora)
        {
            Bitacora_DAL vBitacoraDAL = new Bitacora_DAL();
            vBitacoraDAL.Alta(ref pBitacora);
        }

        public void RegistrarEnBitacora(UsuarioBitacora usuarioBitacora)
        {
            Bitacora_DAL vBitacoraDAL = new Bitacora_DAL();
            vBitacoraDAL.Alta(ref usuarioBitacora);
        }

    }
}
