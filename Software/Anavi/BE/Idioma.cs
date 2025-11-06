using System;
using System.Collections.Generic;
using System.Text;

namespace BE
{
    public class Idioma: ICloneable     
    {
        public int ID { get; set; }

        public string Nombre { get; set; }

        public List<Traduccion> ListaTraducciones { get; set; }

        public Idioma()
        {
        }

        public Idioma(int pID, string pNombre) : this()
        {
            this.ID = pID;
            this.Nombre = pNombre;
        }

        public Object Clone()
        {
            Idioma idiomaClone = new Idioma();
            idiomaClone.ID = ID;
            idiomaClone.Nombre = Nombre;
            if (ListaTraducciones  !=  null)
            {
                List<Traduccion> ListaTraduccionesClone = new List<Traduccion>();
                foreach (Traduccion item in ListaTraducciones)
                {
                    Traduccion traduccion = item;
                    Traduccion traduccionClone = (Traduccion)traduccion.Clone();
                    ListaTraduccionesClone.Add(traduccionClone);
                }
                idiomaClone.ListaTraducciones = ListaTraduccionesClone;
            }
            
            return idiomaClone;
        }
    }

}
