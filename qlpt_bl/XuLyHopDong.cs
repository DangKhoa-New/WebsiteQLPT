using qlpt_dal;
using qlpt_dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace qlpt_bl
{
    public class XuLyHopDong
    {
        private TruyCapDuLieu dl = TruyCapDuLieu.khoiTao();
        private XuLyPhongTro xlPhong = new XuLyPhongTro();
        private XuLyKhachThue xlKhach = new XuLyKhachThue();

        public List<CHopDong> hienthi()
        {
            return dl.DanhSachHopDong;
        }

        public CHopDong timHopDong(int maHd)
        {
            foreach (CHopDong hd in dl.DanhSachHopDong)
            {
                if (hd.Mahopdong == maHd)
                {
                    return hd;
                }
            }
            return null;
        }

        public List<CChiTietHopDong> layThanhVien(int maHd)
        {
            List<CChiTietHopDong> ketQua = new List<CChiTietHopDong>();
            foreach (CChiTietHopDong ct in dl.DanhSachChiTietHopDong)
            {
                if (ct.Mahopdong == maHd)
                {
                    ketQua.Add(ct);
                }
            }
            return ketQua;
        }

        public int demNguoiDangO(int maHd)
        {
            int dem = 0;
            foreach (CChiTietHopDong ct in dl.DanhSachChiTietHopDong)
            {
                if (ct.Mahopdong == maHd && ct.Trangthai == "Đang ở")
                {
                    dem++;
                }
            }
            return dem;
        }

        public bool kiemTraDangThue(int maKhach)
        {
            foreach (CChiTietHopDong ct in dl.DanhSachChiTietHopDong)
            {
                if (ct.Makhach == maKhach && ct.Trangthai == "Đang ở")
                {
                    return true;
                }
            }
            return false;
        }

        public string taoHopDong(CHopDong hd, string cccdDaiDien)
        {
            if (hd.Ngayketthuc.HasValue && hd.Ngayketthuc.Value <= hd.Ngaybatdau)
            {
                return "Ngày kết thúc phải lớn hơn ngày bắt đầu!";
            }

            CPhongTro phong = xlPhong.tim(hd.Maphong);
            if (phong == null || phong.Trangthai != "Trống")
            {
                return "Phòng không tồn tại hoặc đang có hợp đồng hiệu lực!";
            }

            CKhachThue khach = xlKhach.timTheoCCCD(cccdDaiDien);
            if (khach == null)
            {
                return "Không tìm thấy khách thuê có số CCCD này!";
            }

            if (kiemTraDangThue(khach.Makhach))
            {
                return "Khách " + khach.Hoten + " đang lưu trú tại phòng khác!";
            }

            int maxId = 0;
            foreach (CHopDong cu in dl.DanhSachHopDong)
            {
                if (cu.Mahopdong > maxId)
                {
                    maxId = cu.Mahopdong;
                }
            }

            hd.Mahopdong = maxId + 1;
            hd.Giathuechot = phong.Giathue;
            hd.Trangthai = "Đang có hiệu lực";
            dl.DanhSachHopDong.Add(hd);

            CChiTietHopDong ct = new CChiTietHopDong();
            ct.Mahopdong = hd.Mahopdong;
            ct.Makhach = khach.Makhach;
            ct.Vaitro = "Đại diện";
            ct.Ngayvao = hd.Ngaybatdau;
            ct.Trangthai = "Đang ở";
            dl.DanhSachChiTietHopDong.Add(ct);

            phong.Trangthai = "Đã thuê";
            dl.ghiDuLieu();
            return "OK";
        }

        public string themThanhVienOGhep(int maHd, string cccd, DateTime ngayVao)
        {
            CHopDong hd = timHopDong(maHd);
            if (hd == null || hd.Trangthai != "Đang có hiệu lực")
            {
                return "Hợp đồng không còn hiệu lực!";
            }

            CKhachThue khach = xlKhach.timTheoCCCD(cccd);
            if (khach == null)
            {
                return "Không tìm thấy khách thuê có CCCD này!";
            }

            if (kiemTraDangThue(khach.Makhach))
            {
                return "Khách " + khach.Hoten + " đang ở phòng khác!";
            }

            CPhongTro phong = xlPhong.tim(hd.Maphong);
            if (demNguoiDangO(maHd) >= phong.Songuoitoida)
            {
                return "Phòng đã đủ số người tối đa (" + phong.Songuoitoida + " người)!";
            }

            CChiTietHopDong ctCu = null;
            foreach (CChiTietHopDong item in dl.DanhSachChiTietHopDong)
            {
                if (item.Mahopdong == maHd && item.Makhach == khach.Makhach)
                {
                    ctCu = item;
                    break;
                }
            }

            if (ctCu != null)
            {
                ctCu.Vaitro = "Ở ghép";
                ctCu.Ngayvao = ngayVao;
                ctCu.Ngayra = null;
                ctCu.Trangthai = "Đang ở";
            }
            else
            {
                CChiTietHopDong ct = new CChiTietHopDong();
                ct.Mahopdong = maHd;
                ct.Makhach = khach.Makhach;
                ct.Vaitro = "Ở ghép";
                ct.Ngayvao = ngayVao;
                ct.Trangthai = "Đang ở";
                dl.DanhSachChiTietHopDong.Add(ct);
            }

            dl.ghiDuLieu();
            return "OK";
        }

        public string roiPhong(int maHd, int maKhach, DateTime ngayRa)
        {
            foreach (CChiTietHopDong ct in dl.DanhSachChiTietHopDong)
            {
                if (ct.Mahopdong == maHd && ct.Makhach == maKhach && ct.Trangthai == "Đang ở")
                {
                    if (ct.Vaitro == "Đại diện")
                    {
                        return "Người đại diện không thể rời phòng lẻ; vui lòng thanh lý hoặc chuyển phòng!";
                    }
                    if (ngayRa.Date < ct.Ngayvao.Date)
                    {
                        return "Ngày rời đi phải lớn hơn hoặc bằng ngày vào ở!";
                    }
                    ct.Ngayra = ngayRa;
                    ct.Trangthai = "Đã rời đi";
                    dl.ghiDuLieu();
                    return "OK";
                }
            }
            return "Không tìm thấy thành viên đang ở!";
        }

        public string chuyenPhong(int maHd, int maPhongMoi)
        {
            CHopDong hd = timHopDong(maHd);
            if (hd == null || hd.Trangthai != "Đang có hiệu lực")
            {
                return "Hợp đồng không tồn tại!";
            }

            CPhongTro phongMoi = xlPhong.tim(maPhongMoi);
            if (phongMoi == null || phongMoi.Trangthai != "Trống")
            {
                return "Phòng chuyển đến phải ở trạng thái Trống!";
            }

            if (demNguoiDangO(maHd) > phongMoi.Songuoitoida)
            {
                return "Phòng " + phongMoi.Tenphong + " chỉ chứa tối đa " + phongMoi.Songuoitoida + " người!";
            }

            CPhongTro phongCu = xlPhong.tim(hd.Maphong);
            if (phongCu != null)
            {
                phongCu.Trangthai = "Trống";
            }
            phongMoi.Trangthai = "Đã thuê";

            hd.Maphong = maPhongMoi;
            hd.Giathuechot = phongMoi.Giathue;
            dl.ghiDuLieu();
            return "OK";
        }

        public string thanhLyHopDong(int maHd)
        {
            CHopDong hd = timHopDong(maHd);
            if (hd == null)
            {
                return "Không tìm thấy hợp đồng!";
            }

            foreach (CHoaDon h in dl.DanhSachHoaDon)
            {
                if (h.Mahopdong == maHd && h.Trangthai == "Chưa thanh toán")
                {
                    return "Không thể thanh lý khi hợp đồng vẫn còn hóa đơn chưa thanh toán!";
                }
            }

            hd.Trangthai = "Đã thanh lý";
            hd.Ngayketthuc = DateTime.Now;

            foreach (CChiTietHopDong ct in dl.DanhSachChiTietHopDong)
            {
                if (ct.Mahopdong == maHd && ct.Trangthai == "Đang ở")
                {
                    ct.Trangthai = "Đã rời đi";
                    ct.Ngayra = DateTime.Now;
                }
            }

            CPhongTro phong = xlPhong.tim(hd.Maphong);
            if (phong != null)
            {
                phong.Trangthai = "Trống";
            }

            dl.ghiDuLieu();
            return "OK";
        }
    }
}