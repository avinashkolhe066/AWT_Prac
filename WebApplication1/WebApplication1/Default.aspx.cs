using System;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebApplication1
{
    public partial class _Default : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void btnRed_Click(object sender, EventArgs e)
        {
            lblColor.CssClass = "label-red";
        }

        protected void btnGreen_Click(object sender, EventArgs e)
        {
            lblColor.CssClass = "label-green";
        }

        protected void btnBlue_Click(object sender, EventArgs e)
        {
            lblColor.CssClass = "label-blue";
        }
    }
}