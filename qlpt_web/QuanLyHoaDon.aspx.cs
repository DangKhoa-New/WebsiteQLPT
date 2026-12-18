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
    public partial class QuanLyHoaDon : System.Web.UI.Page
    {
        private XuLyHoaDon xlHoaDon = new XuLyHoaDon();
        private XuLyHopDong xlHd = new XuLyHopDong();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["ROLE"] == null || Session["ROLE"].ToString() != "ADMIN")
            {
                Response.Redirect("Login.aspx");
                return;
            }
            if (!IsPostBack)
            {
                List<CHopDong> hdHieuLuc = new List<CHopDong>();
                foreach (CHopDong hd in xlHd.hienthi())
                {
                    if (hd.Trangthai == "Đang có hiệu lực")
                    {
                        hdHieuLuc.Add(hd);
                    }
                }

                ddlHopDong.DataSource = hdHieuLuc;
                ddlHopDong.DataTextField = "Mahopdong";
                ddlHopDong.DataValueField = "Mahopdong";
                ddlHopDong.DataBind();

                goiYChiSo();
                hienthi();
            }
        }
        private void goiYChiSo()
        {
            if (string.IsNullOrEmpty(ddlHopDong.SelectedValue))
            {
                return;
            }
            int maHd = int.Parse(ddlHopDong.SelectedValue);
            CChiSoDienNuoc cs = xlHoaDon.layChiSoGanNhat(maHd);
            if (cs != null)
            {
                txtDienCu.Text = cs.ChisoDienMoi.ToString();
                txtNuocCu.Text = cs.ChisoNuocMoi.ToString();
            }
            else
            {
                txtDienCu.Text = "0";
                txtNuocCu.Text = "0";
            }
        }

        protected void ddlHopDong_SelectedIndexChanged(object sender, EventArgs e)
        {
            goiYChiSo();
        }

        private void hienthi()
        {
            gvHoaDon.DataSource = xlHoaDon.hienthi();
            gvHoaDon.DataBind();
        }

        protected void btnLapHoaDon_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(ddlHopDong.SelectedValue))
            {
                lblThongBao.Text = "Hiện chưa có hợp đồng nào đang hiệu lực để chốt chỉ số!";
                return;
            }

            int thang, nam, dienCu, dienMoi, nuocCu, nuocMoi;

            if (!int.TryParse(txtThang.Text.Trim(), out thang) ||
                !int.TryParse(txtNam.Text.Trim(), out nam) ||
                !int.TryParse(txtDienCu.Text.Trim(), out dienCu) ||
                !int.TryParse(txtDienMoi.Text.Trim(), out dienMoi) ||
                !int.TryParse(txtNuocCu.Text.Trim(), out nuocCu) ||
                !int.TryParse(txtNuocMoi.Text.Trim(), out nuocMoi))
            {
                lblThongBao.CssClass = "d-block fw-bold text-danger mb-2";
                lblThongBao.Text = "Vui lòng nhập đầy đủ Tháng, Năm và các chỉ số Điện/Nước bằng số nguyên!";
                return;
            }

            CChiSoDienNuoc cs = new CChiSoDienNuoc();
            cs.Mahopdong = int.Parse(ddlHopDong.SelectedValue);
            cs.Thang = thang;
            cs.Nam = nam;
            cs.ChisoDienCu = dienCu;
            cs.ChisoDienMoi = dienMoi;
            cs.ChisoNuocCu = nuocCu;
            cs.ChisoNuocMoi = nuocMoi;

            string kq = xlHoaDon.lapHoaDonTuDong(cs);
            if (kq == "OK")
            {
                lblThongBao.CssClass = "d-block fw-bold text-success mb-2";
                lblThongBao.Text = "Đã lập hóa đơn tự động!";
                txtDienMoi.Text = "";
                txtNuocMoi.Text = "";
                goiYChiSo();
            }
            else
            {
                lblThongBao.CssClass = "d-block fw-bold text-danger mb-2";
                lblThongBao.Text = kq;
            }
            hienthi();
        }
    }
}