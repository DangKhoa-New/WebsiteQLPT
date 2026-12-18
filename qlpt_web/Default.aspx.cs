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
    public partial class Default : System.Web.UI.Page
    {
        private XuLyPhongTro xlPhong = new XuLyPhongTro();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["ROLE"] != null)
            {
                lblUser.Text = "Xin chào, " + Session["USER_NAME"];
                lnkLogin.Visible = false;
                btnDangXuat.Visible = true;
                if (Session["ROLE"].ToString() == "ADMIN")
                {
                    lnkAdmin.Visible = true;
                }
                if (Session["ROLE"].ToString() == "KHACH")
                {
                    lnkKhach.Visible = true;
                }
            }

            if (!IsPostBack)
            {
                rptPhong.DataSource = xlPhong.hienthi();
                rptPhong.DataBind();
            }
        }

        protected void btnTimKiem_Click(object sender, EventArgs e)
        {
            double? giaMax = null;
            double tempGia;
            if (!string.IsNullOrWhiteSpace(txtGiaMax.Text) && double.TryParse(txtGiaMax.Text.Trim(), out tempGia) && tempGia > 0)
            {
                giaMax = tempGia;
            }
            else
            {
                txtGiaMax.Text = "";
            }

            float? dtMin = null;
            float tempDt;
            if (!string.IsNullOrWhiteSpace(txtDienTichMin.Text) && float.TryParse(txtDienTichMin.Text.Trim(), out tempDt) && tempDt > 0)
            {
                dtMin = tempDt;
            }
            else
            {
                txtDienTichMin.Text = "";
            }

            int? snMin = null;
            int tempSn;
            if (!string.IsNullOrWhiteSpace(txtSoNguoiMin.Text) && int.TryParse(txtSoNguoiMin.Text.Trim(), out tempSn) && tempSn > 0)
            {
                snMin = tempSn;
            }
            else
            {
                txtSoNguoiMin.Text = "";
            }

            rptPhong.DataSource = xlPhong.locPhong(txtTimDiaChi.Text.Trim(), giaMax, dtMin, snMin, ddlTrangThai.SelectedValue);
            rptPhong.DataBind();
        }

        protected void rptPhong_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "XemChiTiet")
            {
                int maPhong;
                if (!int.TryParse(e.CommandArgument.ToString(), out maPhong))
                {
                    return;
                }
                CPhongTro p = xlPhong.tim(maPhong);
                if (p == null)
                {
                    return;
                }
                lblCtTenPhong.Text = p.Tenphong;
                lblCtDiaChi.Text = p.Diachi;
                lblCtDienTich.Text = p.Dientich.ToString();
                lblCtSoNguoi.Text = p.Songuoitoida.ToString();
                lblCtGiaThue.Text = p.Giathue.ToString("N0");
                lblCtDonGia.Text = "Điện " + p.Giadien.ToString("N0") + "đ/kWh - Nước " + p.Gianuoc.ToString("N0") + "đ/m³ - Phí DV " + p.Phidichvu.ToString("N0") + "đ/tháng";
                lblCtMota.Text = p.Mota;
                rptHinhAnhChiTiet.DataSource = p.DanhSachAnh;
                rptHinhAnhChiTiet.DataBind();
                pnlChiTietPhong.Visible = true;
            }
        }

        protected void btnDongChiTiet_Click(object sender, EventArgs e)
        {
            pnlChiTietPhong.Visible = false;
        }

        protected void btnDangXuat_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Response.Redirect("Default.aspx");
        }
    }
}