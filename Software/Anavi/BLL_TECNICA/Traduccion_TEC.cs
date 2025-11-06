using BE;
using DAL;
using System;
using System.Collections.Generic;
using System.Text;

namespace BLL_TECNICA
{
    public class Traduccion_TEC
    {
        private Traduccion_DAL vTraduccionDAL;

        public Traduccion_TEC()
        {
            vTraduccionDAL = new Traduccion_DAL();
        }
        
        public List<Traduccion> ListarTraducciones(Idioma pIdioma)
        {
            return vTraduccionDAL.ListarTraducciones(pIdioma);
        }

        public List<Traduccion> ListarTraducciones(Idioma pIdioma, string pPropietario)
        {
            return vTraduccionDAL.ListarTraducciones(pIdioma, pPropietario);
        }

        public static string BusquedaPorCodigo(Traduccion pTraduccion)
        {
            return pTraduccion.Codigo;
        }

    }

}
