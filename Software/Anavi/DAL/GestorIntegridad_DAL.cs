using System;
using System.Collections.Generic;
using BE;
using System.Data;

namespace DAL
{
    public class GestorIntegridad_DAL
    {
        // Devuelve todos los DVH de una tabla.
        public DataTable ListarDVH(string pNombreTabla)
        {
            List<DatosParametros> vListaParametros = new List<DatosParametros>();
            vListaParametros.Add(new DatosParametros("@NombreTabla", SqlDbType.VarChar, pNombreTabla));

            DataTable vDataTable;
            vDataTable = Comando.EjecucionRetornoDataTable("ListarDVH", vListaParametros);

            return vDataTable;
        }

        // Guarda el DVV de una tabla.
        public void GuardarDVV(string pNombreTabla)
        {
            try
            {
                string vDVV = "";
                DataTable vDTRegistrosDVH;
                GestorCriptografia vGestorCriptografia = new GestorCriptografia();
                // Lista en la DataTable los DVH de la tabla.
                vDTRegistrosDVH = ListarDVH(pNombreTabla);
                // Solo si tiene un registro la tabla de DVH. 
                if (vDTRegistrosDVH.Rows.Count > 0)
                {
                    foreach (DataRow vRow in vDTRegistrosDVH.Rows)
                    {
                        vDVV = vDVV + Convert.ToString(vRow.ItemArray[0]);
                        vDVV = vGestorCriptografia.Hash(vDVV);
                    }

                    List<DatosParametros> vListaParametros = new List<DatosParametros>();
                    vListaParametros.Add(new DatosParametros("@NombreTabla", SqlDbType.VarChar, pNombreTabla));
                    vListaParametros.Add(new DatosParametros("@DVV", SqlDbType.VarChar, vDVV));
                    Comando.Ejecucion("GuardarDVV", vListaParametros);
                }
            }
            catch (Exception)
            {
            }
        }

        // Devuelve el DVV de una tabla.
        public string ListarDVV(string pNombreTabla)
        {
            List<DatosParametros> vListaParametros = new List<DatosParametros>();
            vListaParametros.Add(new DatosParametros("@NombreTabla", SqlDbType.VarChar, pNombreTabla));

            DataTable vDataTable;
            vDataTable = Comando.EjecucionRetornoDataTable("ListarDVV", vListaParametros);

            return Convert.ToString(vDataTable.Rows[0].ItemArray[0]);
        }

        // Valida el DVV de una tabla dada.
        public bool ValidarDVV(string pNombreTabla)
        {
            GestorCriptografia vGestorCriptografia = new GestorCriptografia();
            DataTable vListaDVH;
            string vDVV;
            string vConcatenacion = "";
            vListaDVH = ListarDVH(pNombreTabla);
            vDVV = ListarDVV(pNombreTabla);
            if (vListaDVH.Rows.Count > 0)
            {
                foreach (DataRow vFila in vListaDVH.Rows)
                {
                    vConcatenacion = Convert.ToString(vConcatenacion + vFila.ItemArray[0]);
                    vConcatenacion = vGestorCriptografia.Hash(vConcatenacion);
                }
                if (vDVV == vConcatenacion)
                {
                    return true;
                }
                else
                {
                    return false;
                }                 
            }
            else
            {
                return true;
            }
        }
   
    }
}
