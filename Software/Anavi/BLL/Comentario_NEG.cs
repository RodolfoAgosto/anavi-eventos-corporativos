using System;
using System.Collections.Generic;
using System.Text;
using BE;
using DAL;

namespace BLL_NEGOCIO
{
    public class Comentario_NEG
    {
        private Comentario_DAL comentario_DAL = new Comentario_DAL();

        public void Alta(ref Comentario comentario, ref Contrato contrato)
        {
            comentario_DAL.Alta(ref comentario, ref contrato);
            comentario.EsNuevo = false;
        }

        public void Alta(ref Comentario comentario, ref Evento evento)
        {
            comentario_DAL.Alta(ref comentario, ref evento);
            comentario.EsNuevo = false;
        }

    }
}
