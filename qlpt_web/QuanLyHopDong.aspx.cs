using qlpt_bl;
using qlpt_dto;
using System;
using System.Collections.Generic;
using System.Web.UI.WebControls;

namespace qlpt_web
{
    public partial class QuanLyHopDong : System.Web.UI.Page
    {
        private XuLyHopDong xlHd = new XuLyHopDong();
        private XuLyPhongTro xlPhong = new XuLyPhongTro();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["ROLE"] == null || Session["ROLE"].ToString() != "ADMIN")
            {
                Response.Redirect("Login.aspx");
                return;
            }
            if (!IsPostBack)
            {
                txtNgayBatDau.Text = DateTime.Now.ToString("yyyy-MM-dd");
                napDuLieu();
            }
        }

        private void hienThongBao(string noiDung, bool thanhCong)
        {
            if (thanhCong)
            {
                lblThongBao.CssClass = "d-block fw-bold text-success mb-3";
            }
            else
            {
                lblThongBao.CssClass = "d-block fw-bold text-danger mb-3";
            }
            lblThongBao.Text = noiDung;
        }

        private void napDuLieu()
        {
            // Lưu lại hợp đồng đang chọn (nếu có) để không bị nhảy về dòng đầu sau khi thao tác
            string maHdDangChon = ddlHopDong.SelectedValue;

            List<CPhongTro> phongTrongs = new List<CPhongTro>();
            foreach (CPhongTro p in xlPhong.hienthi())
            {
                if (p.Trangthai == "Trống")
                {
                    phongTrongs.Add(p);
                }
            }

            ddlPhongTrong.DataSource = phongTrongs;
            ddlPhongTrong.DataTextField = "Tenphong";
            ddlPhongTrong.DataValueField = "Maphong";
            ddlPhongTrong.DataBind();

            ddlPhongChuyenDen.DataSource = phongTrongs;
            ddlPhongChuyenDen.DataTextField = "Tenphong";
            ddlPhongChuyenDen.DataValueField = "Maphong";
            ddlPhongChuyenDen.DataBind();

            List<CHopDong> danhSachTatCaHd = xlHd.hienthi();
            List<CHopDong> hdHieuLuc = new List<CHopDong>();
            foreach (CHopDong hd in danhSachTatCaHd)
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

            // Khôi phục lại đúng hợp đồng đang thao tác nếu nó vẫn còn hiệu lực
            if (!string.IsNullOrEmpty(maHdDangChon))
            {
                ListItem itemCu = ddlHopDong.Items.FindByValue(maHdDangChon);
                if (itemCu != null)
                {
                    ddlHopDong.SelectedValue = maHdDangChon;
                }
            }

            gvHopDong.DataSource = danhSachTatCaHd;
            gvHopDong.DataBind();
            napThanhVien();
        }

        private void napThanhVien()
        {
            int maHd;
            if (!string.IsNullOrEmpty(ddlHopDong.SelectedValue) && int.TryParse(ddlHopDong.SelectedValue, out maHd))
            {
                gvThanhVien.DataSource = xlHd.layThanhVien(maHd);
                gvThanhVien.DataBind();
            }
            else
            {
                // Xóa trắng bảng thành viên nếu không còn hợp đồng hiệu lực nào
                gvThanhVien.DataSource = null;
                gvThanhVien.DataBind();
            }
        }

        private bool thuLayHopDongTuForm(out CHopDong hd, out string cccdDaiDien, out string thongBaoLoi)
        {
            hd = null;
            cccdDaiDien = "";
            thongBaoLoi = "";

            int maPhong;
            if (string.IsNullOrEmpty(ddlPhongTrong.SelectedValue) || !int.TryParse(ddlPhongTrong.SelectedValue, out maPhong))
            {
                thongBaoLoi = "Hiện không có phòng trống để ký hợp đồng!";
                return false;
            }

            cccdDaiDien = txtCccdDaiDien.Text.Trim();
            if (string.IsNullOrEmpty(cccdDaiDien))
            {
                thongBaoLoi = "Vui lòng nhập số CCCD của người đại diện thuê phòng!";
                return false;
            }

            DateTime ngayBatDau;
            if (!DateTime.TryParse(txtNgayBatDau.Text.Trim(), out ngayBatDau))
            {
                thongBaoLoi = "Ngày bắt đầu hợp đồng không hợp lệ!";
                return false;
            }

            DateTime? ngayKetThuc = null;
            if (!string.IsNullOrWhiteSpace(txtNgayKetThuc.Text))
            {
                DateTime tempNgayKt;
                if (!DateTime.TryParse(txtNgayKetThuc.Text.Trim(), out tempNgayKt))
                {
                    thongBaoLoi = "Ngày kết thúc hợp đồng không hợp lệ!";
                    return false;
                }
                if (tempNgayKt < ngayBatDau)
                {
                    thongBaoLoi = "Ngày kết thúc không được nhỏ hơn ngày bắt đầu!";
                    return false;
                }
                ngayKetThuc = tempNgayKt;
            }

            double tienCoc = 0;
            if (!string.IsNullOrWhiteSpace(txtTienCoc.Text))
            {
                if (!double.TryParse(txtTienCoc.Text.Trim(), out tienCoc) || tienCoc < 0)
                {
                    thongBaoLoi = "Tiền cọc không hợp lệ! Vui lòng nhập số lớn hơn hoặc bằng 0.";
                    return false;
                }
            }

            hd = new CHopDong();
            hd.Maphong = maPhong;
            hd.Ngaybatdau = ngayBatDau;
            hd.Ngayketthuc = ngayKetThuc;
            hd.Tiencoc = tienCoc;
            return true;
        }

        protected void ddlHopDong_SelectedIndexChanged(object sender, EventArgs e)
        {
            lblThongBao.Text = "";
            napThanhVien();
        }

        protected void btnKyHopDong_Click(object sender, EventArgs e)
        {
            CHopDong hd;
            string cccdDaiDien;
            string thongBaoLoi;

            if (!thuLayHopDongTuForm(out hd, out cccdDaiDien, out thongBaoLoi))
            {
                hienThongBao(thongBaoLoi, false);
                return;
            }

            string kq = xlHd.taoHopDong(hd, cccdDaiDien);
            if (kq == "OK")
            {
                txtCccdDaiDien.Text = "";
                txtTienCoc.Text = "";
                txtNgayKetThuc.Text = "";
                hienThongBao("Ký hợp đồng thành công!", true);
                napDuLieu();
            }
            else
            {
                hienThongBao(kq, false);
            }
        }

        protected void btnThemOGhep_Click(object sender, EventArgs e)
        {
            int maHd;
            if (string.IsNullOrEmpty(ddlHopDong.SelectedValue) || !int.TryParse(ddlHopDong.SelectedValue, out maHd))
            {
                hienThongBao("Vui lòng chọn một hợp đồng đang hiệu lực!", false);
                return;
            }

            string cccdOGhep = txtCccdOGhep.Text.Trim();
            if (string.IsNullOrEmpty(cccdOGhep))
            {
                hienThongBao("Vui lòng nhập số CCCD của người ở ghép!", false);
                return;
            }

            string kq = xlHd.themThanhVienOGhep(maHd, cccdOGhep, DateTime.Now);
            if (kq == "OK")
            {
                txtCccdOGhep.Text = "";
                hienThongBao("Đã thêm thành viên ở ghép!", true);
                napDuLieu();
            }
            else
            {
                hienThongBao(kq, false);
            }
        }

        protected void btnChuyenPhong_Click(object sender, EventArgs e)
        {
            int maHd;
            if (string.IsNullOrEmpty(ddlHopDong.SelectedValue) || !int.TryParse(ddlHopDong.SelectedValue, out maHd))
            {
                hienThongBao("Vui lòng chọn hợp đồng cần chuyển phòng!", false);
                return;
            }

            int maPhongMoi;
            if (string.IsNullOrEmpty(ddlPhongChuyenDen.SelectedValue) || !int.TryParse(ddlPhongChuyenDen.SelectedValue, out maPhongMoi))
            {
                hienThongBao("Hiện không có phòng trống để chuyển đến!", false);
                return;
            }

            string kq = xlHd.chuyenPhong(maHd, maPhongMoi);
            if (kq == "OK")
            {
                hienThongBao("Chuyển phòng thành công!", true);
                napDuLieu();
            }
            else
            {
                hienThongBao(kq, false);
            }
        }

        protected void gvHopDong_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "ThanhLy")
            {
                int maHd;
                if (!int.TryParse(e.CommandArgument.ToString(), out maHd))
                {
                    return;
                }

                string kq = xlHd.thanhLyHopDong(maHd);
                if (kq == "OK")
                {
                    hienThongBao("Thanh lý hợp đồng thành công! Phòng đã trả về Trống.", true);
                    napDuLieu();
                }
                else
                {
                    hienThongBao(kq, false);
                }
            }
        }

        protected void gvThanhVien_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "RoiPhong")
            {
                string[] p = e.CommandArgument.ToString().Split('|');
                int maHd;
                int maKhach;
                if (p.Length < 2 || !int.TryParse(p[0], out maHd) || !int.TryParse(p[1], out maKhach))
                {
                    return;
                }

                string kq = xlHd.roiPhong(maHd, maKhach, DateTime.Now);
                if (kq == "OK")
                {
                    hienThongBao("Đã cập nhật thành viên rời phòng!", true);
                    napDuLieu();
                }
                else
                {
                    hienThongBao(kq, false);
                }
            }
        }
    }
}