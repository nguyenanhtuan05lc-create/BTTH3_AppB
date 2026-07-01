using Microsoft.Ajax.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace BTTH3_AppB
{
    public partial class _Default : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            string action = Request.QueryString["action"];

            // AppA hỏi AppB xem có phản hồi chưa
            if (action == "getFeedback")
            {
                string feedback = "";

                if (Application["Feedback"] != null)
                {
                    feedback = Application["Feedback"].ToString();
                }

                TraText(feedback);
                return;
            }

            string name = Request.QueryString["name"];
            string price = Request.QueryString["price"];

            // AppA gửi dữ liệu sang AppB
            if (!string.IsNullOrEmpty(name) && !string.IsNullOrEmpty(price))
            {
                Application["TenSanPham"] = name;
                Application["GiaSanPham"] = price;

                TraText("AppB nhận: " + name + " - " + price);
                return;
            }

            // Khi mở AppB bằng trình duyệt
            if (Application["TenSanPham"] != null && Application["GiaSanPham"] != null)
            {
                lblInfo.Text = "Dữ liệu nhận được từ AppA:";
                lblProduct.Text = "Sản phẩm: " + Application["TenSanPham"]
                                + " - Giá: " + Application["GiaSanPham"];
            }
            else
            {
                lblInfo.Text = "Chưa có dữ liệu từ AppA";
                lblProduct.Text = "";
            }

            if (Application["Feedback"] != null)
            {
                lblStatus.Text = "Phản hồi hiện tại: " + Application["Feedback"];
            }
        }
        protected void btnSendBack_Click(object sender, EventArgs e)
        {
            string feedback = txtFeedback.Text.Trim();

            if (string.IsNullOrEmpty(feedback))
            {
                lblStatus.Text = "Chưa nhập phản hồi!";
                lblStatus.ForeColor = System.Drawing.Color.Red;
                return;
            }

            // Lưu phản hồi để AppA tự lấy bằng Timer
            Application["Feedback"] = feedback;

            lblStatus.Text = "Đã gửi phản hồi về AppA: " + feedback;
            lblStatus.ForeColor = System.Drawing.Color.Green;

        }
        private void TraText(string text)
        {
            Response.Clear();
            Response.ContentType = "text/plain";
            Response.ContentEncoding = Encoding.UTF8;
            Response.Write(text);
            Response.End();
        }
    }
}