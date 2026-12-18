using qlpt_dal;
using qlpt_dto;
using System;
using System.Collections.Generic;

namespace qlpt_bl
{
    public class XuLyHoaDon
    {
        private TruyCapDuLieu dl = TruyCapDuLieu.khoiTao();
        private XuLyPhongTro xlPhong = new XuLyPhongTro();
        private XuLyHopDong xlHopDong = new XuLyHopDong();

        public List<CHoaDon> hienthi()
        {
            return dl.DanhSachHoaDon;
        }

        public List<CGiaoDich> layLichSuGiaoDich()
        {
            return dl.DanhSachGiaoDich;
        }

        public CHoaDon timHoaDon(int maHoaDon)
        {
            foreach (CHoaDon h in dl.DanhSachHoaDon)
            {
                if (h.Mahoadon == maHoaDon)
                {
                    return h;
                }
            }
            return null;
        }

        public List<CHoaDon> layHoaDonTheoKhach(int maKhach)
        {
            List<int> dsMaHd = new List<int>();
            foreach (CChiTietHopDong ct in dl.DanhSachChiTietHopDong)
            {
                if (ct.Makhach == maKhach && ct.Trangthai == "Đang ở")
                {
                    if (!dsMaHd.Contains(ct.Mahopdong))
                    {
                        dsMaHd.Add(ct.Mahopdong);
                    }
                }
            }

            List<CHoaDon> ketQua = new List<CHoaDon>();
            foreach (CHoaDon h in dl.DanhSachHoaDon)
            {
                if (dsMaHd.Contains(h.Mahopdong))
                {
                    ketQua.Add(h);
                }
            }
            return ketQua;
        }

        public CChiSoDienNuoc layChiSoGanNhat(int maHd)
        {
            CChiSoDienNuoc ganNhat = null;
            int mocThoiGianMax = -1;

            foreach (CChiSoDienNuoc cs in dl.DanhSachChiSo)
            {
                if (cs.Mahopdong == maHd)
                {
                    int mocThoiGian = cs.Nam * 12 + cs.Thang;
                    if (ganNhat == null || mocThoiGian > mocThoiGianMax || (mocThoiGian == mocThoiGianMax && cs.Machiso > ganNhat.Machiso))
                    {
                        ganNhat = cs;
                        mocThoiGianMax = mocThoiGian;
                    }
                }
            }
            return ganNhat;
        }

        public string lapHoaDonTuDong(CChiSoDienNuoc cs)
        {
            if (cs == null)
            {
                return "Dữ liệu chỉ số điện nước không hợp lệ!";
            }
            if (cs.Thang < 1 || cs.Thang > 12 || cs.Nam < 2000)
            {
                return "Tháng hoặc năm lập hóa đơn không hợp lệ!";
            }
            if (cs.ChisoDienCu < 0 || cs.ChisoNuocCu < 0)
            {
                return "Chỉ số điện/nước cũ không được nhỏ hơn 0!";
            }
            if (cs.ChisoDienMoi < cs.ChisoDienCu || cs.ChisoNuocMoi < cs.ChisoNuocCu)
            {
                return "Chỉ số điện/nước mới phải lớn hơn hoặc bằng chỉ số cũ!";
            }

            CHopDong hd = xlHopDong.timHopDong(cs.Mahopdong);
            if (hd == null || hd.Trangthai != "Đang có hiệu lực")
            {
                return "Hợp đồng không tồn tại hoặc đã hết hiệu lực!";
            }

            foreach (CHoaDon hCu in dl.DanhSachHoaDon)
            {
                if (hCu.Mahopdong == cs.Mahopdong && hCu.Thang == cs.Thang && hCu.Nam == cs.Nam)
                {
                    return "Hợp đồng này đã được lập hóa đơn cho tháng " + cs.Thang + "/" + cs.Nam + " rồi!";
                }
            }

            CChiSoDienNuoc kyTruoc = layChiSoGanNhat(cs.Mahopdong);
            if (kyTruoc != null)
            {
                if (cs.ChisoDienCu < kyTruoc.ChisoDienMoi || cs.ChisoNuocCu < kyTruoc.ChisoNuocMoi)
                {
                    return "Chỉ số cũ không được nhỏ hơn chỉ số chốt kỳ trước (Điện: " + kyTruoc.ChisoDienMoi + ", Nước: " + kyTruoc.ChisoNuocMoi + ")!";
                }
            }

            CPhongTro phong = xlPhong.tim(hd.Maphong);
            if (phong == null)
            {
                return "Không tìm thấy thông tin phòng trọ của hợp đồng này!";
            }

            int maxCs = 0;
            foreach (CChiSoDienNuoc item in dl.DanhSachChiSo)
            {
                if (item.Machiso > maxCs)
                {
                    maxCs = item.Machiso;
                }
            }
            cs.Machiso = maxCs + 1;

            double tienDien = (cs.ChisoDienMoi - cs.ChisoDienCu) * phong.Giadien;
            double tienNuoc = (cs.ChisoNuocMoi - cs.ChisoNuocCu) * phong.Gianuoc;

            int maxHd = 0;
            foreach (CHoaDon item in dl.DanhSachHoaDon)
            {
                if (item.Mahoadon > maxHd)
                {
                    maxHd = item.Mahoadon;
                }
            }

            CHoaDon hdon = new CHoaDon();
            hdon.Mahoadon = maxHd + 1;
            hdon.Mahopdong = hd.Mahopdong;
            hdon.Machiso = cs.Machiso;
            hdon.Thang = cs.Thang;
            hdon.Nam = cs.Nam;
            hdon.Tienphong = hd.Giathuechot;
            hdon.Tiendien = tienDien;
            hdon.Tiennuoc = tienNuoc;
            hdon.Tiendichvu = phong.Phidichvu;
            hdon.Tongtien = hd.Giathuechot + tienDien + tienNuoc + phong.Phidichvu;
            hdon.Trangthai = "Chưa thanh toán";

            dl.DanhSachChiSo.Add(cs);
            dl.DanhSachHoaDon.Add(hdon);
            dl.ghiDuLieu();
            return "OK";
        }

        public string khoiTaoThanhToan(int maHoaDon, string phuongThuc, out CGiaoDich gdMoi, out string qrUrl)
        {
            gdMoi = null;
            qrUrl = "";

            if (string.IsNullOrWhiteSpace(phuongThuc))
            {
                return "Vui lòng chọn phương thức thanh toán!";
            }

            CHoaDon hdon = timHoaDon(maHoaDon);
            if (hdon == null)
            {
                return "Không tìm thấy hóa đơn!";
            }
            if (hdon.Trangthai == "Đã thanh toán")
            {
                return "Hóa đơn này đã được thanh toán!";
            }
            if (hdon.Tongtien <= 0)
            {
                return "Số tiền hóa đơn không hợp lệ để thanh toán!";
            }

            long unixTime = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            string maGdCong = phuongThuc.Trim() + "_HD" + maHoaDon + "_" + unixTime;

            int maxGd = 0;
            foreach (CGiaoDich item in dl.DanhSachGiaoDich)
            {
                if (item.Magiaodich > maxGd)
                {
                    maxGd = item.Magiaodich;
                }
            }

            CGiaoDich gd = new CGiaoDich();
            gd.Magiaodich = maxGd + 1;
            gd.Mahoadon = maHoaDon;
            gd.Phuongthuc = phuongThuc.Trim();
            gd.MagiaodichCong = maGdCong;
            gd.Sotien = hdon.Tongtien;
            gd.Trangthai = "Chờ";

            dl.DanhSachGiaoDich.Add(gd);
            dl.ghiDuLieu();

            gdMoi = gd;
            long soTienNguyen = Convert.ToInt64(Math.Round(hdon.Tongtien));
            qrUrl = "https://img.vietqr.io/image/MB-0909111222-compact2.png?amount=" + soTienNguyen + "&addInfo=" + Uri.EscapeDataString(maGdCong);
            return "";
        }

        public bool xuLyCallbackIPN(string maGdCong)
        {
            if (string.IsNullOrWhiteSpace(maGdCong))
            {
                return false;
            }

            foreach (CGiaoDich gd in dl.DanhSachGiaoDich)
            {
                if (gd.MagiaodichCong == maGdCong)
                {
                    if (gd.Trangthai == "Đã thanh toán")
                    {
                        return true;
                    }

                    gd.Trangthai = "Đã thanh toán";
                    CHoaDon hdon = timHoaDon(gd.Mahoadon);
                    if (hdon != null)
                    {
                        hdon.Trangthai = "Đã thanh toán";
                    }
                    dl.ghiDuLieu();
                    return true;
                }
            }
            return false;
        }
    }
}