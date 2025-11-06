using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BE;
using System.Data;

namespace DAL
{
    public class Informe_DAL
    {
        public List<ColumnaUsuario> ResumenPorOrganizador(DateTime fechaDesde,DateTime fechaHasta)
        {
                    List<DatosParametros> vListaParametros = new List<DatosParametros>
                {
                    new DatosParametros("@Eve_FechaDesde", SqlDbType.DateTime, Convert.ToString(fechaDesde)),
                    new DatosParametros("@Eve_FechaHasta", SqlDbType.DateTime, Convert.ToString(fechaHasta))
                };

                    DataTable vDataTable;
                    vDataTable = Comando.EjecucionRetornoDataTable("ResumenPorOrganizador", vListaParametros);
                    List<ColumnaUsuario> vListaColumna = new List<ColumnaUsuario>();

                    if (vDataTable.Rows.Count > 0)
                    {
                        foreach (DataRow row in vDataTable.Rows)
                        {
                            ColumnaUsuario vColumnaUsuario = new ColumnaUsuario();
                            vColumnaUsuario.NombreCompleto = Convert.ToString(row.ItemArray[0]);
                            vColumnaUsuario.NombreCompleto += " " + Convert.ToString(row.ItemArray[1]);
                            vColumnaUsuario.ImporteTotal = Convert.ToInt32(row.ItemArray[2]);
                            vListaColumna.Add(vColumnaUsuario);
                        }
                    }
                    return vListaColumna;

                }

    }

}