using System;
using System.Web;

namespace IdealWeightApp
{
    public partial class _Default : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            HttpCookie cookie = new HttpCookie("UserInfo");
            cookie["Name"] = txtName.Text;
            cookie["Height"] = txtHeight.Text;
            cookie["Gender"] = rblGender.SelectedValue;
            Response.Cookies.Add(cookie);

            if (rblGender.SelectedValue == "Male")
                Response.Redirect("Male.aspx");
            else
                Response.Redirect("Female.aspx");
        }
    }
}