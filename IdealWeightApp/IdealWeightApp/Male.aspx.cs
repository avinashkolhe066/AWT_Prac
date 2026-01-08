using System;

namespace IdealWeightApp
{
    public partial class Male : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            int height = int.Parse(Request.Cookies["UserInfo"]["Height"]);
            int weight = 0;

            if (height == 150) weight = 60;
            else if (height == 160) weight = 65;
            else if (height == 170) weight = 70;
            else if (height == 180) weight = 75;
            else if (height == 190) weight = 80;

            lblResult.Text = "Ideal Weight for Male: " + weight + " kg";
        }
    }
}
