using System;
using System.Collections.Generic;
using System.Text;
using BE;
using DAL;
using SEGURIDAD;
using System.Configuration;

namespace BLL_TECNICA
{
    public class BackUpRestore_TEC
    {
        //private string folder;
        private string fullpath;
        private string mensaje;
                     
        public BackUpRestore_TEC()
        {

        }

        private static BackUpRestore_TEC _instance = new BackUpRestore_TEC();
        public static BackUpRestore_TEC GetInstancia()
        {
            return _instance;
        }

        public string RealizarBackUp(Usuario pUsuario)
        {
            BackUp backUp_SEG = new BackUp();
            try
            {
                backUp_SEG.Fecha = DateTime.Now;
                backUp_SEG.Path = "C:\\Users\\User\\Desktop\\BackUp 2021-01-04\\UAI\\TFI\\Anavi\\SW";
                fullpath = backUp_SEG.Path + "\\" + "Anavi" + DateTime.Now.ToString("_MMddyyyy_HHmmss") + ".bak";

                BackUpRestore_DAL.GetInstancia().RealizarBackUp(fullpath);
                mensaje = "BackUp realizado con éxito";
              
            }
            catch (Exception ex)
            {               

                mensaje = ex.Message;
            }
            return mensaje;
        }

        public List<BackUp> ListarBackUps()
        {
            return BackUpRestore_DAL.GetInstancia().ListarBackUp();
        }

        public void RealizarRestore(string archivo)
        {
            string serverPath = "C:\\Users\\User\\Desktop\\BackUp 2021-01-04\\UAI\\TFI\\Anavi\\SW";
            string fullPath = serverPath + "\\" + archivo;
            BackUpRestore_DAL.GetInstancia().RealizarRestore(fullPath);
        }
    }
}
