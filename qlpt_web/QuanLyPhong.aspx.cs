using System;
using System.IO;
using System.Web.UI.WebControls;
using qlpt_bl;
using qlpt_dto;

namespace qlpt_web
{
    public partial class QuanLyPhong : System.Web.UI.Page
    {
        private XuLyPhongTro xlPhong = new XuLyPhongTro();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["ROLE"] == null || Session["ROLE"].ToString() != "ADMIN" || Session["USER_ID"] == null)
            {
                Response.Redirect("Login.aspx");
                return;
            }
            if (!IsPostBack)
            {
                hienthi();
            }
        }

        private void hienthi()
        {
            gvPhong.DataSource = xlPhong.hienthi();
            gvPhong.DataBind();
        }

        private void xoaTrangForm()
        {
            txtMaPhong.Text = "";
            txtTenPhong.Text = "";
            txtDiaChi.Text = "";
            txtGiaThue.Text = "";
            txtDienTich.Text = "";
            txtSoNguoi.Text = "";
            txtGiaDien.Text = "";
            txtGiaNuoc.Text = "";
            txtPhiDv.Text = "";
            txtMoTa.Text = "";
            hfHinhAnhCu.Value = "";
            pnlDanhSachAnh.Visible = false;
            gvPhong.SelectedIndex = -1;
        }

        private string luuFileAnh()
        {
            if (fuHinhAnh.HasFile)
            {
                string duoiFile = Path.GetExtension(fuHinhAnh.FileName).ToLower();
                if (duoiFile != ".jpg" && duoiFile != ".jpeg" && duoiFile != ".png" && duoiFile != ".webp")
                {
                    return null;
                }

                string thuMucAnh = Server.MapPath("~/Images/");
                if (!Directory.Exists(thuMucAnh))
                {
                    Directory.CreateDirectory(thuMucAnh);
                }

                string tenFileMoi = DateTime.Now.ToString("yyyyMMddHHmmss") + "_" + Path.GetFileName(fuHinhAnh.FileName);
                string duongDanLuu = Path.Combine(thuMucAnh, tenFileMoi);
                fuHinhAnh.SaveAs(duongDanLuu);

                return "Images/" + tenFileMoi;
            }

            return hfHinhAnhCu.Value;
        }

        private bool thuLayTuForm(out CPhongTro pt, out string thongBaoLoi)
        {
            pt = null;
            thongBaoLoi = "";

            string tenPhong = txtTenPhong.Text.Trim();
            string diaChi = txtDiaChi.Text.Trim();
            if (string.IsNullOrEmpty(tenPhong) || string.IsNullOrEmpty(diaChi))
            {
                thongBaoLoi = "Vui lòng nhập đầy đủ tên phòng và địa chỉ!";
                return false;
            }

            double giaThue;
            float dienTich;
            int soNguoi;
            double giaDien;
            double giaNuoc;
            double phiDv;

            if (!double.TryParse(txtGiaThue.Text.Trim(), out giaThue) || giaThue < 0)
            {
                thongBaoLoi = "Giá thuê không hợp lệ! Vui lòng nhập số dương.";
                return false;
            }
            if (!float.TryParse(txtDienTich.Text.Trim(), out dienTich) || dienTich <= 0)
            {
                thongBaoLoi = "Diện tích không hợp lệ! Vui lòng nhập số lớn hơn 0.";
                return false;
            }
            if (!int.TryParse(txtSoNguoi.Text.Trim(), out soNguoi) || soNguoi <= 0)
            {
                thongBaoLoi = "Số người tối đa không hợp lệ! Vui lòng nhập số nguyên lớn hơn 0.";
                return false;
            }
            if (!double.TryParse(txtGiaDien.Text.Trim(), out giaDien) || giaDien < 0)
            {
                thongBaoLoi = "Giá điện không hợp lệ!";
                return false;
            }
            if (!double.TryParse(txtGiaNuoc.Text.Trim(), out giaNuoc) || giaNuoc < 0)
            {
                thongBaoLoi = "Giá nước không hợp lệ!";
                return false;
            }
            if (!double.TryParse(txtPhiDv.Text.Trim(), out phiDv) || phiDv < 0)
            {
                thongBaoLoi = "Phí dịch vụ không hợp lệ!";
                return false;
            }

            int maAdmin;
            if (Session["USER_ID"] == null || !int.TryParse(Session["USER_ID"].ToString(), out maAdmin))
            {
                thongBaoLoi = "Phiên đăng nhập đã hết hạn, vui lòng đăng nhập lại!";
                return false;
            }

            string hinhAnh = luuFileAnh();
            if (fuHinhAnh.HasFile && hinhAnh == null)
            {
                thongBaoLoi = "Chỉ chấp nhận file ảnh (.jpg, .jpeg, .png, .webp)!";
                return false;
            }

            pt = new CPhongTro();
            int maPhong;
            if (!string.IsNullOrEmpty(txtMaPhong.Text) && int.TryParse(txtMaPhong.Text, out maPhong))
            {
                pt.Maphong = maPhong;
            }
            pt.Maadmin = maAdmin;
            pt.Tenphong = tenPhong;
            pt.Diachi = diaChi;
            pt.Giathue = giaThue;
            pt.Dientich = dienTich;
            pt.Songuoitoida = soNguoi;
            pt.Giadien = giaDien;
            pt.Gianuoc = giaNuoc;
            pt.Phidichvu = phiDv;
            pt.Hinhanh = hinhAnh;
            pt.Mota = txtMoTa.Text.Trim();
            return true;
        }

        protected void btnThem_Click(object sender, EventArgs e)
        {
            txtMaPhong.Text = "";
            hfHinhAnhCu.Value = "";

            CPhongTro pt;
            string thongBaoLoi;
            if (!thuLayTuForm(out pt, out thongBaoLoi))
            {
                lblThongBao.CssClass = "d-block fw-bold text-danger mb-3";
                lblThongBao.Text = thongBaoLoi;
                return;
            }

            xlPhong.them(pt);
            xoaTrangForm();
            lblThongBao.CssClass = "d-block fw-bold text-success mb-3";
            lblThongBao.Text = "Thêm phòng thành công!";
            hienthi();
        }

        protected void btnSua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMaPhong.Text))
            {
                lblThongBao.CssClass = "d-block fw-bold text-danger mb-3";
                lblThongBao.Text = "Vui lòng chọn một phòng bên dưới trước khi cập nhật!";
                return;
            }

            CPhongTro pt;
            string thongBaoLoi;
            if (!thuLayTuForm(out pt, out thongBaoLoi))
            {
                lblThongBao.CssClass = "d-block fw-bold text-danger mb-3";
                lblThongBao.Text = thongBaoLoi;
                return;
            }

            if (xlPhong.sua(pt))
            {
                lblThongBao.CssClass = "d-block fw-bold text-success mb-3";
                lblThongBao.Text = "Cập nhật phòng thành công!";
                napDanhSachAnh(pt.Maphong);
                hienthi();
            }
            else
            {
                lblThongBao.CssClass = "d-block fw-bold text-danger mb-3";
                lblThongBao.Text = "Cập nhật phòng thất bại!";
            }
        }

        private void napDanhSachAnh(int maPhong)
        {
            CPhongTro p = xlPhong.tim(maPhong);
            if (p != null && p.DanhSachAnh != null && p.DanhSachAnh.Count > 0)
            {
                hfHinhAnhCu.Value = p.Hinhanh;
                rptAnhPhong.DataSource = p.DanhSachAnh;
                rptAnhPhong.DataBind();
                pnlDanhSachAnh.Visible = true;
            }
            else
            {
                hfHinhAnhCu.Value = "";
                pnlDanhSachAnh.Visible = false;
            }
        }

        protected void gvPhong_SelectedIndexChanged(object sender, EventArgs e)
        {
            int ma = Convert.ToInt32(gvPhong.SelectedDataKey.Value);
            CPhongTro p = xlPhong.tim(ma);
            if (p == null)
            {
                return;
            }
            txtMaPhong.Text = p.Maphong.ToString();
            txtTenPhong.Text = p.Tenphong;
            txtDiaChi.Text = p.Diachi;
            txtGiaThue.Text = p.Giathue.ToString();
            txtDienTich.Text = p.Dientich.ToString();
            txtSoNguoi.Text = p.Songuoitoida.ToString();
            txtGiaDien.Text = p.Giadien.ToString();
            txtGiaNuoc.Text = p.Gianuoc.ToString();
            txtPhiDv.Text = p.Phidichvu.ToString();
            hfHinhAnhCu.Value = p.Hinhanh;
            txtMoTa.Text = p.Mota;

            lblThongBao.Text = "";
            napDanhSachAnh(ma);
        }

        protected void rptAnhPhong_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "XoaAnh")
            {
                if (string.IsNullOrEmpty(txtMaPhong.Text))
                {
                    return;
                }

                int maPhong = int.Parse(txtMaPhong.Text);
                string duongDanAnh = e.CommandArgument.ToString();

                if (xlPhong.xoaAnhPhong(maPhong, duongDanAnh))
                {
                    if (duongDanAnh.StartsWith("Images/"))
                    {
                        try
                        {
                            string duongDanVatLy = Server.MapPath("~/" + duongDanAnh);
                            if (File.Exists(duongDanVatLy))
                            {
                                File.Delete(duongDanVatLy);
                            }
                        }
                        catch
                        {
                        }
                    }

                    lblThongBao.CssClass = "d-block fw-bold text-success mb-3";
                    lblThongBao.Text = "Đã xóa ảnh khỏi phòng!";
                    napDanhSachAnh(maPhong);
                    hienthi();
                }
            }
        }

        protected void gvPhong_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            int ma = Convert.ToInt32(gvPhong.DataKeys[e.RowIndex].Value);
            string kq = xlPhong.xoa(ma);
            if (kq == "OK")
            {
                lblThongBao.CssClass = "d-block fw-bold text-success mb-3";
                lblThongBao.Text = "Đã xóa phòng trống!";
                if (txtMaPhong.Text == ma.ToString())
                {
                    xoaTrangForm();
                }
            }
            else
            {
                lblThongBao.CssClass = "d-block fw-bold text-danger mb-3";
                lblThongBao.Text = kq;
            }
            hienthi();
        }
    }
}