using qlpt_dal;
using qlpt_dto;
using System;
using System.Collections.Generic;

namespace qlpt_bl
{
    public class XuLyKhachThue
    {
        private TruyCapDuLieu dl = TruyCapDuLieu.khoiTao();

        public List<CKhachThue> hienthi()
        {
            return dl.DanhSachKhachThue;
        }

        public CKhachThue timTheoMa(int ma)
        {
            foreach (CKhachThue kt in dl.DanhSachKhachThue)
            {
                if (kt.Makhach == ma)
                {
                    return kt;
                }
            }
            return null;
        }

        public CKhachThue timTheoCCCD(string cccd)
        {
            if (string.IsNullOrWhiteSpace(cccd))
            {
                return null;
            }

            string cccdChuan = cccd.Trim();
            foreach (CKhachThue kt in dl.DanhSachKhachThue)
            {
                if (!string.IsNullOrEmpty(kt.Cccd) && kt.Cccd.Trim() == cccdChuan)
                {
                    return kt;
                }
            }
            return null;
        }

        private bool laChuoiToanSo(string chuoi)
        {
            if (string.IsNullOrEmpty(chuoi))
            {
                return false;
            }
            for (int i = 0; i < chuoi.Length; i++)
            {
                if (!char.IsDigit(chuoi[i]))
                {
                    return false;
                }
            }
            return true;
        }

        public void dangNhap(string email, string matKhau, out string role, out object user)
        {
            role = "NONE";
            user = null;

            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrEmpty(matKhau))
            {
                return;
            }

            string emailChuan = email.Trim();

            foreach (CAdmin ad in dl.DanhSachAdmin)
            {
                if (!string.IsNullOrEmpty(ad.Email)
                    && string.Equals(ad.Email.Trim(), emailChuan, StringComparison.OrdinalIgnoreCase)
                    && ad.Matkhau == matKhau)
                {
                    role = "ADMIN";
                    user = ad;
                    return;
                }
            }

            foreach (CKhachThue kt in dl.DanhSachKhachThue)
            {
                if (!string.IsNullOrEmpty(kt.Email)
                    && string.Equals(kt.Email.Trim(), emailChuan, StringComparison.OrdinalIgnoreCase)
                    && kt.Matkhau == matKhau)
                {
                    role = "KHACH";
                    user = kt;
                    return;
                }
            }
        }

        public string dangKy(CKhachThue kt)
        {
            if (kt == null)
            {
                return "Dữ liệu đăng ký không hợp lệ!";
            }

            string hoTen = (kt.Hoten ?? "").Trim();
            string email = (kt.Email ?? "").Trim();
            string sdt = (kt.Sdt ?? "").Trim();
            string cccd = (kt.Cccd ?? "").Trim();
            string matKhau = kt.Matkhau ?? "";

            if (string.IsNullOrEmpty(hoTen) || string.IsNullOrEmpty(email) || string.IsNullOrEmpty(cccd) || string.IsNullOrEmpty(matKhau))
            {
                return "Vui lòng nhập đầy đủ họ tên, email, CCCD và mật khẩu!";
            }
            if (!email.Contains("@") || !email.Contains("."))
            {
                return "Địa chỉ email không hợp lệ!";
            }
            if (!laChuoiToanSo(cccd) || (cccd.Length != 9 && cccd.Length != 12))
            {
                return "Số CCCD/CMND phải gồm 9 hoặc 12 chữ số!";
            }
            if (!string.IsNullOrEmpty(sdt) && (!laChuoiToanSo(sdt) || sdt.Length < 9 || sdt.Length > 11))
            {
                return "Số điện thoại không hợp lệ!";
            }

            foreach (CAdmin ad in dl.DanhSachAdmin)
            {
                if (!string.IsNullOrEmpty(ad.Email) && string.Equals(ad.Email.Trim(), email, StringComparison.OrdinalIgnoreCase))
                {
                    return "Email này đã được sử dụng trong hệ thống!";
                }
            }

            int maxId = 0;
            foreach (CKhachThue cu in dl.DanhSachKhachThue)
            {
                if (!string.IsNullOrEmpty(cu.Email) && string.Equals(cu.Email.Trim(), email, StringComparison.OrdinalIgnoreCase))
                {
                    return "Email đã tồn tại trong hệ thống!";
                }
                if (!string.IsNullOrEmpty(cu.Cccd) && cu.Cccd.Trim() == cccd)
                {
                    return "Số CCCD đã tồn tại trong hệ thống!";
                }
                if (cu.Makhach > maxId)
                {
                    maxId = cu.Makhach;
                }
            }

            kt.Makhach = maxId + 1;
            kt.Hoten = hoTen;
            kt.Email = email;
            kt.Sdt = sdt;
            kt.Cccd = cccd;
            kt.Ngaytao = DateTime.Now;

            dl.DanhSachKhachThue.Add(kt);
            dl.ghiDuLieu();
            return "OK";
        }

        public string capNhatHoSo(int maKhach, string hoTen, string sdt, string cccd, string matKhauMoi)
        {
            CKhachThue kt = timTheoMa(maKhach);
            if (kt == null)
            {
                return "Không tìm thấy khách thuê!";
            }

            string hoTenChuan = (hoTen ?? "").Trim();
            string sdtChuan = (sdt ?? "").Trim();
            string cccdChuan = (cccd ?? "").Trim();

            if (string.IsNullOrEmpty(hoTenChuan) || string.IsNullOrEmpty(cccdChuan))
            {
                return "Họ tên và số CCCD không được để trống!";
            }
            if (!laChuoiToanSo(cccdChuan) || (cccdChuan.Length != 9 && cccdChuan.Length != 12))
            {
                return "Số CCCD/CMND phải gồm 9 hoặc 12 chữ số!";
            }
            if (!string.IsNullOrEmpty(sdtChuan) && (!laChuoiToanSo(sdtChuan) || sdtChuan.Length < 9 || sdtChuan.Length > 11))
            {
                return "Số điện thoại không hợp lệ!";
            }

            foreach (CKhachThue khac in dl.DanhSachKhachThue)
            {
                if (khac.Makhach != maKhach && !string.IsNullOrEmpty(khac.Cccd) && khac.Cccd.Trim() == cccdChuan)
                {
                    return "Số CCCD này đã thuộc về tài khoản khác!";
                }
            }

            kt.Hoten = hoTenChuan;
            kt.Sdt = sdtChuan;
            kt.Cccd = cccdChuan;
            if (!string.IsNullOrWhiteSpace(matKhauMoi))
            {
                kt.Matkhau = matKhauMoi;
            }

            dl.ghiDuLieu();
            return "OK";
        }
    }
}