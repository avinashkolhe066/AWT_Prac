using System;
using System.Collections.Generic;
using System.IO;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Image_Slider_using_AJAX
{
    public partial class WebForm1 : System.Web.UI.Page
    {
        private List<string> Images
        {
            get
            {
                if (Session["Images"] == null)
                {
                    // Initialize with default images
                    Session["Images"] = new List<string> { "~/img1.jpg", "~/img2.jpg", "~/img3.jpg" };
                }
                return (List<string>)Session["Images"];
            }
            set { Session["Images"] = value; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Session["i"] = 0;
                Image1.ImageUrl = Images[0];
            }
        }

        protected void Timer1_Tick(object sender, EventArgs e)
        {
            int index = (int)(Session["i"] ?? 0);
            var images = Images;
            if (images.Count == 0)
            {
                Image1.ImageUrl = string.Empty;
                return;
            }
            Image1.ImageUrl = images[index];
            Session["i"] = (index + 1) % images.Count;
        }

        protected void BtnUpload_Click(object sender, EventArgs e)
        {
            if (FileUpload1.HasFile)
            {
                string ext = Path.GetExtension(FileUpload1.FileName).ToLower();
                if (ext == ".jpg" || ext == ".jpeg" || ext == ".png" || ext == ".gif")
                {
                    string fileName = Guid.NewGuid().ToString() + ext;
                    string savePath = Server.MapPath("~/" + fileName);
                    FileUpload1.SaveAs(savePath);
                    var images = Images;
                    images.Add("~/" + fileName);
                    Images = images;
                    LblMessage.Text = "Image uploaded successfully!";
                    LblMessage.ForeColor = System.Drawing.Color.Green;
                }
                else
                {
                    LblMessage.Text = "Only image files (.jpg, .jpeg, .png, .gif) are allowed.";
                    LblMessage.ForeColor = System.Drawing.Color.Red;
                }
            }
            else
            {
                LblMessage.Text = "Please select an image to upload.";
                LblMessage.ForeColor = System.Drawing.Color.Red;
            }
        }
    }
}}