using System;

namespace IdealWeightApp
{
    public partial class Female : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            int height = int.Parse(Request.Cookies["UserInfo"]["Height"]);
            int weight = 0;

            if (height == 150) weight = 55;
            else if (height == 160) weight = 60;
            else if (height == 170) weight = 65;
            else if (height == 180) weight = 70;
            else if (height == 190) weight = 75;

            lblResult.Text = "Ideal Weight for Female: " + weight + " kg";
        }
    }
}
