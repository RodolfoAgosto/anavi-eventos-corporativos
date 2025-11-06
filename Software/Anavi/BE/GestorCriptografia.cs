using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;


namespace BE
{
    public class GestorCriptografia
    {
        public static bool VerificarIgualdad(string pCadenaOriginal, string pCadenaCodificada)
        {
            GestorCriptografia vGC = new GestorCriptografia();
            pCadenaOriginal = vGC.Hash(pCadenaOriginal);
            if (pCadenaOriginal == pCadenaCodificada)
                return true;
            else
                return false;
        }

        public string Hash(string pValorOriginal)
        {
            UnicodeEncoding UE = new UnicodeEncoding();
            byte[] bHash;

            // Almacena la cadena ingresada en una matriz de bytes
            byte[] bCadena = UE.GetBytes(pValorOriginal);
            SHA1CryptoServiceProvider s1Service = new SHA1CryptoServiceProvider();

            // Crea el hash
            bHash = s1Service.ComputeHash(bCadena);

            // Retorna como una cadena codificada en base64
            string Resumen;
            Resumen = Convert.ToBase64String(bHash);

            return Resumen;
        }

    }

}
