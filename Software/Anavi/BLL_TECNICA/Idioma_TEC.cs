using BE;
using DAL;
using System;
using System.Collections.Generic;
using System.Text;

namespace BLL_TECNICA
{
    public class Idioma_TEC
    {
        private Idioma_DAL vIdiomaDAL;

        public Idioma_TEC()
        {
            vIdiomaDAL = new Idioma_DAL();
        }

        public void Alta(Idioma vIdioma)
        {
            vIdiomaDAL.Alta(ref vIdioma);
        }

        public List<Idioma> ListarIdiomas()
        {
            return vIdiomaDAL.ConsultaTodos();
        }

        public void Actualizar(Idioma pIdioma)
        {
            vIdiomaDAL.Actualizar(pIdioma);
        }
    }
}
