using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Optimization;
using System.Web.Routing;
using System.Web.Security;
using System.Web.SessionState;
using BLL_TECNICA;
using BE;

namespace ANAVI
{
    public class Global : HttpApplication
    {
        void Application_Start(object sender, EventArgs e)
        {
            // Código que se ejecuta al iniciar la aplicación
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);

            // Actualiza la lista de idiomas con sus respectivas traducciones
            Idioma_TEC idioma_TEC = new Idioma_TEC();
            List<Idioma> listaIdiomas;
            listaIdiomas = idioma_TEC.ListarIdiomas();
            Application["ListaDeIdiomas"] = listaIdiomas;
        }

        void Session_Start(object sender, EventArgs e)
        {
            // your code here, it will be executed upon session start
            List<Idioma> listaIdiomas = (List<Idioma>)Application["ListaDeIdiomas"];
            Idioma idioma = listaIdiomas.Find(item => item.Nombre == "Español");
            Session["IdiomaActual"] = idioma;
        }
    }
}