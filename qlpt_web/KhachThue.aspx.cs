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
    public partial class KhachThue : System.Web.UI.Page
    {
        private XuLyHoaDon xlHoaDon = new XuLyHoaDon();
        private XuLyKhachThue xlKhach = new XuLyKhachThue();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["ROLE"] == null || Session["ROLE"].ToString() != "KHACH")
            {
                Response.Redirect("Login.aspx");
                return;
            }
            if (!IsPostBack)
            {
                int maKhach = Convert.ToInt32(Session["USER_ID"]);
                CKhachThue kt = xlKhach.timTheoMa(maKhach);
                if (kt != null)
                {
                    txtHoTen.Text = kt.Hoten;
                    txtSdt.Text = kt.Sdt;
                    txtCccd.Text = kt.Cccd;
                }
                hienthi();
            }
        }
        private void hienthi()
        {
            int maKhach = Convert.ToInt32(Session["USER_ID"]);
            List<CHoaDon> dsHdKhach = xlHoaDon.layHoaDonTheoKhach(maKhach);
            gvHoaDon.DataSource = dsHdKhach;
            gvHoaDon.DataBind();

            List<int> dsMaHoaDon = new List<int>();
            foreach (CHoaDon h in dsHdKhach)
            {
                dsMaHoaDon.Add(h.Mahoadon);
            }

            List<CGiaoDich> dsGdKhach = new List<CGiaoDich>();
            foreach (CGiaoDich gd in xlHoaDon.layLichSuGiaoDich())
            {
                if (dsMaHoaDon.Contains(gd.Mahoadon))
                {
                    dsGdKhach.Add(gd);
                }
            }

            gvGiaoDich.DataSource = dsGdKhach;
            gvGiaoDich.DataBind();
        }

        protected void btnCapNhatHoSo_Click(object sender, EventArgs e)
        {
            int maKhach = Convert.ToInt32(Session["USER_ID"]);
            string kq = xlKhach.capNhatHoSo(maKhach, txtHoTen.Text.Trim(), txtSdt.Text.Trim(), txtCccd.Text.Trim(), txtMatKhauMoi.Text);
            if (kq == "OK")
            {
                Session["USER_NAME"] = txtHoTen.Text.Trim();
                lblThongBao.Text = "Cập nhật thông tin cá nhân thành công!";
            }
            else
            {
                lblThongBao.Text = kq;
            }
        }

        protected void gvHoaDon_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int maHoaDon;
            if (!int.TryParse(e.CommandArgument.ToString(), out maHoaDon))
            {
                return;
            }
            CGiaoDich gdMoi;
            string qrUrl;
            string loi = xlHoaDon.khoiTaoThanhToan(maHoaDon, e.CommandName, out gdMoi, out qrUrl);
            if (!string.IsNullOrEmpty(loi))
            {
                lblThongBao.Text = loi;
                return;
            }
            lblMaGd.Text = gdMoi.MagiaodichCong;
            imgQR.ImageUrl = qrUrl;
            pnlQR.Visible = true;
            hienthi();
        }

        protected void btnGiaLapIPN_Click(object sender, EventArgs e)
        {
            xlHoaDon.xuLyCallbackIPN(lblMaGd.Text);
            pnlQR.Visible = false;
            lblThongBao.Text = "IPN Callback: Đã tự động gạch nợ hóa đơn sang Đã thanh toán!";
            hienthi();
        }
    }
}