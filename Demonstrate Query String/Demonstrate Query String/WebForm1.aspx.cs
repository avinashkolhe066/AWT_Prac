using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Demonstrate_Query_String
{
    public partial class WebForm1 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Display the Name from query string if present
            if (!IsPostBack && Request.QueryString["Name"] != null)
            {
                Label1.Text = Request.QueryString["Name"];
            }
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            // Redirect to same page with query string
            Response.Redirect("WebForm1.aspx?Name=Avinash");
        }
    }
}