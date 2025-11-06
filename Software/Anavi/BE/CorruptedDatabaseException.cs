using System;
using System.Collections.Generic;
using System.Text;

namespace BE
{
    public class CorruptedDatabaseException: Exception
    {
        public CorruptedDatabaseException(string mensajePersonalizado)
        {
            this.MensajePersonalizado = mensajePersonalizado;
        }

        public string MensajePersonalizado { get; set; }

    }

}
