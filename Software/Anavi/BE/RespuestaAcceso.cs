using System;
using System.Collections.Generic;
using System.Text;

namespace BE
{
    public enum RespuestaAcceso
    {
        AccesoValido,
        AccesoValidoMail,
        Reintentar,
        UsuarioBloqueado,
        UsuarioInexistente,
        UsuarioDeshabilitado
    }

}
