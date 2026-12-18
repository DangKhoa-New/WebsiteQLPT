using qlpt_bl;
using qlpt_dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace qlpt_web
{
    public partial class Login : System.Web.UI.Page
    {
        private XuLyKhachThue xlKhach = new XuLyKhachThue();
        protected void btnDangNhap_Click(object sender, EventArgs e)
        {
            string role;
            object user;
            xlKhach.dangNhap(txtEmail.Text.Trim(), txtMatKhau.Text.Trim(), out role, out user);

            if (role == "ADMIN")
            {
                CAdmin ad = (CAdmin)user;
                Session["ROLE"] = "ADMIN";
                Session["USER_ID"] = ad.Maadmin;
                Session["USER_NAME"] = ad.Hoten;
                Response.Redirect("QuanLyPhong.aspx");
            }
            else if (role == "KHACH")
            {
                CKhachThue kt = (CKhachThue)user;
                Session["ROLE"] = "KHACH";
                Session["USER_ID"] = kt.Makhach;
                Session["USER_NAME"] = kt.Hoten;
                Response.Redirect("KhachThue.aspx");
            }
            else
            {
                lblThongBao.Text = "Sai email hoặc mật khẩu!";
            }
        }
        protected void btnDangKy_Click(object sender, EventArgs e)
        {
            CKhachThue kt = new CKhachThue();
            kt.Hoten = txtDkHoTen.Text.Trim();
            kt.Cccd = txtDkCccd.Text.Trim();
            kt.Sdt = txtDkSdt.Text.Trim();
            kt.Email = txtDkEmail.Text.Trim();
            kt.Matkhau = txtDkMatKhau.Text.Trim();

            string kq = xlKhach.dangKy(kt);
            if (kq == "OK")
            {
                lblThongBao.CssClass = "d-block fw-bold text-success mb-3";
                lblThongBao.Text = "Đăng ký thành công! Mời đăng nhập.";
            }
            else
            {
                lblThongBao.Text = kq;
            }
        }
    }
}