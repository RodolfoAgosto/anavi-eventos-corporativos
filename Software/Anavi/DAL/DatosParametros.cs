using System;
using System.Collections.Generic;
using System.Data;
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


public class DatosParametros
{
    // Esta clase define la estructura necesaria para poder trabajar con los datos de un parámetro que un procedimiento_
    // almacenado requiere. Estos datos son: el nombre del parámetro, el tipo del parámetro y el valor que contiene.

    public DatosParametros(string v)
    {
    }

    public DatosParametros(string pNombre, SqlDbType pTipo, string pValor)
    {
        this.NombreParametro = pNombre;
        this.TipoParametro = pTipo;
        this.Valor = pValor;
    }

    public DatosParametros(string pNombre, SqlDbType pTipo, Byte[] pValor)
    {
        this.NombreParametro = pNombre;
        this.TipoParametro = pTipo;
        this.ValorByte = pValor;
    }

    private string _NombreParametro;
    public string NombreParametro
    {
        get
        {
            return _NombreParametro;
        }
        set
        {
            _NombreParametro = value;
        }
    }

    private SqlDbType _TipoParametro;
    public SqlDbType TipoParametro
    {
        get
        {
            return _TipoParametro;
        }
        set
        {
            _TipoParametro = value;
        }
    }

    private string _Valor;
    public string Valor
    {
        get
        {
            return _Valor;
        }
        set
        {
            _Valor = value;
        }
    }

    private Byte[] _ValorByte;
    public Byte[] ValorByte
    {
        get
        {
            return _ValorByte;
        }
        set
        {
            _ValorByte = value;
        }
    }

}

