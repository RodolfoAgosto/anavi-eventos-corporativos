using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ANAVI
{
    public partial class Prueba1 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            inputGroupFile04.Attributes.Add("onclick", "document.getElementById('" + FileUpload1.ClientID + "').click();return false;");
            inputGroupFile04.Attributes.Add("text", "ss");
            inputGroupFile04.Text = "ssss";
        }

    }
}