using MySql.Data.MySqlClient;
using qlpt_dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace qlpt_dal
{
    public class TruyCapDuLieu
    {
        private static TruyCapDuLieu instance = null;

        private static string chuoiKetNoi = "Server=localhost;Port=3306;Database=qlpt_db;Uid=root;Pwd=;CharSet=utf8mb4;";

        public List<CAdmin> DanhSachAdmin { get; set; } = new List<CAdmin>();
        public List<CKhachThue> DanhSachKhachThue { get; set; } = new List<CKhachThue>();
        public List<CPhongTro> DanhSachPhong { get; set; } = new List<CPhongTro>();
        public List<CHopDong> DanhSachHopDong { get; set; } = new List<CHopDong>();
        public List<CChiTietHopDong> DanhSachChiTietHopDong { get; set; } = new List<CChiTietHopDong>();
        public List<CChiSoDienNuoc> DanhSachChiSo { get; set; } = new List<CChiSoDienNuoc>();
        public List<CHoaDon> DanhSachHoaDon { get; set; } = new List<CHoaDon>();
        public List<CGiaoDich> DanhSachGiaoDich { get; set; } = new List<CGiaoDich>();

        private TruyCapDuLieu() { }

        public static TruyCapDuLieu khoiTao()
        {
            if (instance == null)
            {
                instance = new TruyCapDuLieu();
            }
            instance.docDuLieu();
            return instance;
        }

        public bool docDuLieu()
        {
            try
            {
                DanhSachAdmin.Clear();
                DanhSachKhachThue.Clear();
                DanhSachPhong.Clear();
                DanhSachHopDong.Clear();
                DanhSachChiTietHopDong.Clear();
                DanhSachChiSo.Clear();
                DanhSachHoaDon.Clear();
                DanhSachGiaoDich.Clear();

                using (MySqlConnection conn = new MySqlConnection(chuoiKetNoi))
                {
                    conn.Open();

                    using (MySqlCommand cmd = new MySqlCommand("SELECT * FROM admin", conn))
                    using (MySqlDataReader rd = cmd.ExecuteReader())
                    {
                        while (rd.Read())
                        {
                            CAdmin ad = new CAdmin();
                            ad.Maadmin = Convert.ToInt32(rd["ma_admin"]);
                            ad.Email = rd["email"].ToString();
                            ad.Matkhau = rd["mat_khau"].ToString();
                            ad.Hoten = rd["ho_ten"].ToString();
                            ad.Sdt = rd["sdt"].ToString();
                            ad.Ngaytao = Convert.ToDateTime(rd["ngay_tao"]);
                            DanhSachAdmin.Add(ad);
                        }
                    }

                    using (MySqlCommand cmd = new MySqlCommand("SELECT * FROM khach_thue", conn))
                    using (MySqlDataReader rd = cmd.ExecuteReader())
                    {
                        while (rd.Read())
                        {
                            CKhachThue kt = new CKhachThue();
                            kt.Makhach = Convert.ToInt32(rd["ma_khach"]);
                            kt.Email = rd["email"].ToString();
                            kt.Matkhau = rd["mat_khau"].ToString();
                            kt.Hoten = rd["ho_ten"].ToString();
                            kt.Cccd = rd["cccd"].ToString();
                            kt.Sdt = rd["sdt"].ToString();
                            kt.Ngaytao = Convert.ToDateTime(rd["ngay_tao"]);
                            DanhSachKhachThue.Add(kt);
                        }
                    }

                    using (MySqlCommand cmd = new MySqlCommand("SELECT * FROM phong_tro", conn))
                    using (MySqlDataReader rd = cmd.ExecuteReader())
                    {
                        while (rd.Read())
                        {
                            CPhongTro pt = new CPhongTro();
                            pt.Maphong = Convert.ToInt32(rd["ma_phong"]);
                            pt.Maadmin = Convert.ToInt32(rd["ma_admin"]);
                            pt.Tenphong = rd["ten_phong"].ToString();
                            pt.Diachi = rd["dia_chi"].ToString();
                            pt.Giathue = Convert.ToDouble(rd["gia_thue"]);
                            pt.Dientich = Convert.ToSingle(rd["dien_tich"]);
                            pt.Songuoitoida = Convert.ToInt32(rd["so_nguoi_toi_da"]);
                            pt.Giadien = Convert.ToDouble(rd["gia_dien"]);
                            pt.Gianuoc = Convert.ToDouble(rd["gia_nuoc"]);
                            pt.Phidichvu = Convert.ToDouble(rd["phi_dich_vu"]);
                            pt.Hinhanh = rd["hinh_anh"].ToString();
                            pt.Trangthai = rd["trang_thai"].ToString();
                            pt.Mota = rd["mo_ta"].ToString();
                            DanhSachPhong.Add(pt);
                        }
                    }

                    using (MySqlCommand cmd = new MySqlCommand("SELECT * FROM hinh_anh_phong", conn))
                    using (MySqlDataReader rd = cmd.ExecuteReader())
                    {
                        while (rd.Read())
                        {
                            int maPhong = Convert.ToInt32(rd["ma_phong"]);
                            string url = rd["duong_dan_anh"].ToString();
                            foreach (CPhongTro pt in DanhSachPhong)
                            {
                                if (pt.Maphong == maPhong)
                                {
                                    pt.DanhSachAnh.Add(url);
                                    break;
                                }
                            }
                        }
                    }

                    using (MySqlCommand cmd = new MySqlCommand("SELECT * FROM hop_dong", conn))
                    using (MySqlDataReader rd = cmd.ExecuteReader())
                    {
                        while (rd.Read())
                        {
                            CHopDong hd = new CHopDong();
                            hd.Mahopdong = Convert.ToInt32(rd["ma_hop_dong"]);
                            hd.Maphong = Convert.ToInt32(rd["ma_phong"]);
                            hd.Ngaybatdau = Convert.ToDateTime(rd["ngay_bat_dau"]);
                            if (rd["ngay_ket_thuc"] == DBNull.Value)
                            {
                                hd.Ngayketthuc = null;
                            }
                            else
                            {
                                hd.Ngayketthuc = Convert.ToDateTime(rd["ngay_ket_thuc"]);
                            }
                            hd.Tiencoc = Convert.ToDouble(rd["tien_coc"]);
                            hd.Giathuechot = Convert.ToDouble(rd["gia_thue_chot"]);
                            hd.Trangthai = rd["trang_thai"].ToString();
                            DanhSachHopDong.Add(hd);
                        }
                    }

                    using (MySqlCommand cmd = new MySqlCommand("SELECT * FROM chi_tiet_hop_dong", conn))
                    using (MySqlDataReader rd = cmd.ExecuteReader())
                    {
                        while (rd.Read())
                        {
                            CChiTietHopDong ct = new CChiTietHopDong();
                            ct.Mahopdong = Convert.ToInt32(rd["ma_hop_dong"]);
                            ct.Makhach = Convert.ToInt32(rd["ma_khach"]);
                            ct.Vaitro = rd["vai_tro"].ToString();
                            ct.Ngayvao = Convert.ToDateTime(rd["ngay_vao"]);
                            if (rd["ngay_ra"] == DBNull.Value)
                            {
                                ct.Ngayra = null;
                            }
                            else
                            {
                                ct.Ngayra = Convert.ToDateTime(rd["ngay_ra"]);
                            }
                            ct.Trangthai = rd["trang_thai"].ToString();
                            DanhSachChiTietHopDong.Add(ct);
                        }
                    }

                    using (MySqlCommand cmd = new MySqlCommand("SELECT * FROM chi_so_dien_nuoc", conn))
                    using (MySqlDataReader rd = cmd.ExecuteReader())
                    {
                        while (rd.Read())
                        {
                            CChiSoDienNuoc cs = new CChiSoDienNuoc();
                            cs.Machiso = Convert.ToInt32(rd["ma_chi_so"]);
                            cs.Mahopdong = Convert.ToInt32(rd["ma_hop_dong"]);
                            cs.Thang = Convert.ToInt32(rd["thang"]);
                            cs.Nam = Convert.ToInt32(rd["nam"]);
                            cs.ChisoDienCu = Convert.ToInt32(rd["chiso_dien_cu"]);
                            cs.ChisoDienMoi = Convert.ToInt32(rd["chiso_dien_moi"]);
                            cs.ChisoNuocCu = Convert.ToInt32(rd["chiso_nuoc_cu"]);
                            cs.ChisoNuocMoi = Convert.ToInt32(rd["chiso_nuoc_moi"]);
                            cs.Ngayghi = Convert.ToDateTime(rd["ngay_ghi"]);
                            DanhSachChiSo.Add(cs);
                        }
                    }

                    using (MySqlCommand cmd = new MySqlCommand("SELECT * FROM hoa_don", conn))
                    using (MySqlDataReader rd = cmd.ExecuteReader())
                    {
                        while (rd.Read())
                        {
                            CHoaDon h = new CHoaDon();
                            h.Mahoadon = Convert.ToInt32(rd["ma_hoa_don"]);
                            h.Mahopdong = Convert.ToInt32(rd["ma_hop_dong"]);
                            h.Machiso = Convert.ToInt32(rd["ma_chi_so"]);
                            h.Thang = Convert.ToInt32(rd["thang"]);
                            h.Nam = Convert.ToInt32(rd["nam"]);
                            h.Tienphong = Convert.ToDouble(rd["tien_phong"]);
                            h.Tiendien = Convert.ToDouble(rd["tien_dien"]);
                            h.Tiennuoc = Convert.ToDouble(rd["tien_nuoc"]);
                            h.Tiendichvu = Convert.ToDouble(rd["tien_dich_vu"]);
                            h.Tongtien = Convert.ToDouble(rd["tong_tien"]);
                            h.Trangthai = rd["trang_thai"].ToString();
                            h.Ngaylap = Convert.ToDateTime(rd["ngay_lap"]);
                            DanhSachHoaDon.Add(h);
                        }
                    }

                    using (MySqlCommand cmd = new MySqlCommand("SELECT * FROM giao_dich_thanh_toan", conn))
                    using (MySqlDataReader rd = cmd.ExecuteReader())
                    {
                        while (rd.Read())
                        {
                            CGiaoDich gd = new CGiaoDich();
                            gd.Magiaodich = Convert.ToInt32(rd["ma_giao_dich"]);
                            gd.Mahoadon = Convert.ToInt32(rd["ma_hoa_don"]);
                            gd.Phuongthuc = rd["phuong_thuc"].ToString();
                            gd.MagiaodichCong = rd["ma_giao_dich_cong"].ToString();
                            gd.Sotien = Convert.ToDouble(rd["so_tien"]);
                            gd.Thoigian = Convert.ToDateTime(rd["thoi_gian"]);
                            gd.Trangthai = rd["trang_thai"].ToString();
                            DanhSachGiaoDich.Add(gd);
                        }
                    }
                }
                return true;
            }
            catch
            {
                return false;
            }
        }

        public bool ghiDuLieu()
        {
            using (MySqlConnection conn = new MySqlConnection(chuoiKetNoi))
            {
                conn.Open();
                MySqlTransaction tran = conn.BeginTransaction();
                try
                {
                    new MySqlCommand("SET FOREIGN_KEY_CHECKS = 0;", conn, tran).ExecuteNonQuery();

                    new MySqlCommand("DELETE FROM giao_dich_thanh_toan;", conn, tran).ExecuteNonQuery();
                    new MySqlCommand("DELETE FROM hoa_don;", conn, tran).ExecuteNonQuery();
                    new MySqlCommand("DELETE FROM chi_so_dien_nuoc;", conn, tran).ExecuteNonQuery();
                    new MySqlCommand("DELETE FROM chi_tiet_hop_dong;", conn, tran).ExecuteNonQuery();
                    new MySqlCommand("DELETE FROM hop_dong;", conn, tran).ExecuteNonQuery();
                    new MySqlCommand("DELETE FROM hinh_anh_phong;", conn, tran).ExecuteNonQuery();
                    new MySqlCommand("DELETE FROM phong_tro;", conn, tran).ExecuteNonQuery();
                    new MySqlCommand("DELETE FROM khach_thue;", conn, tran).ExecuteNonQuery();
                    new MySqlCommand("DELETE FROM admin;", conn, tran).ExecuteNonQuery();

                    foreach (CAdmin ad in DanhSachAdmin)
                    {
                        MySqlCommand cmd = new MySqlCommand("INSERT INTO admin (ma_admin, email, mat_khau, ho_ten, sdt, ngay_tao) VALUES (@ma, @email, @mk, @ten, @sdt, @nt)", conn, tran);
                        cmd.Parameters.AddWithValue("@ma", ad.Maadmin);
                        cmd.Parameters.AddWithValue("@email", ad.Email);
                        cmd.Parameters.AddWithValue("@mk", ad.Matkhau);
                        cmd.Parameters.AddWithValue("@ten", ad.Hoten);
                        cmd.Parameters.AddWithValue("@sdt", ad.Sdt);
                        cmd.Parameters.AddWithValue("@nt", ad.Ngaytao.ToString("yyyy-MM-dd HH:mm:ss"));
                        cmd.ExecuteNonQuery();
                    }

                    foreach (CKhachThue kt in DanhSachKhachThue)
                    {
                        MySqlCommand cmd = new MySqlCommand("INSERT INTO khach_thue (ma_khach, email, mat_khau, ho_ten, cccd, sdt, ngay_tao) VALUES (@ma, @email, @mk, @ten, @cccd, @sdt, @nt)", conn, tran);
                        cmd.Parameters.AddWithValue("@ma", kt.Makhach);
                        cmd.Parameters.AddWithValue("@email", kt.Email);
                        cmd.Parameters.AddWithValue("@mk", kt.Matkhau);
                        cmd.Parameters.AddWithValue("@ten", kt.Hoten);
                        cmd.Parameters.AddWithValue("@cccd", kt.Cccd);
                        cmd.Parameters.AddWithValue("@sdt", kt.Sdt);
                        cmd.Parameters.AddWithValue("@nt", kt.Ngaytao.ToString("yyyy-MM-dd HH:mm:ss"));
                        cmd.ExecuteNonQuery();
                    }

                    foreach (CPhongTro pt in DanhSachPhong)
                    {
                        MySqlCommand cmd = new MySqlCommand("INSERT INTO phong_tro (ma_phong, ma_admin, ten_phong, dia_chi, gia_thue, dien_tich, so_nguoi_toi_da, gia_dien, gia_nuoc, phi_dich_vu, hinh_anh, trang_thai, mo_ta) VALUES (@ma, @maad, @ten, @dc, @gia, @dt, @sn, @gd, @gn, @pdv, @ha, @tt, @mt)", conn, tran);
                        cmd.Parameters.AddWithValue("@ma", pt.Maphong);
                        cmd.Parameters.AddWithValue("@maad", pt.Maadmin);
                        cmd.Parameters.AddWithValue("@ten", pt.Tenphong);
                        cmd.Parameters.AddWithValue("@dc", pt.Diachi);
                        cmd.Parameters.AddWithValue("@gia", pt.Giathue);
                        cmd.Parameters.AddWithValue("@dt", pt.Dientich);
                        cmd.Parameters.AddWithValue("@sn", pt.Songuoitoida);
                        cmd.Parameters.AddWithValue("@gd", pt.Giadien);
                        cmd.Parameters.AddWithValue("@gn", pt.Gianuoc);
                        cmd.Parameters.AddWithValue("@pdv", pt.Phidichvu);
                        cmd.Parameters.AddWithValue("@ha", pt.Hinhanh ?? "");
                        cmd.Parameters.AddWithValue("@tt", pt.Trangthai);
                        cmd.Parameters.AddWithValue("@mt", pt.Mota ?? "");
                        cmd.ExecuteNonQuery();

                        for (int i = 0; i < pt.DanhSachAnh.Count; i++)
                        {
                            MySqlCommand cmdAnh = new MySqlCommand("INSERT INTO hinh_anh_phong (ma_phong, duong_dan_anh, la_anh_dai_dien, ngay_tai_len) VALUES (@mp, @url, @dd, @ntl)", conn, tran);
                            cmdAnh.Parameters.AddWithValue("@mp", pt.Maphong);
                            cmdAnh.Parameters.AddWithValue("@url", pt.DanhSachAnh[i]);
                            cmdAnh.Parameters.AddWithValue("@dd", i == 0 ? 1 : 0);
                            cmdAnh.Parameters.AddWithValue("@ntl", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                            cmdAnh.ExecuteNonQuery();
                        }
                    }

                    foreach (CHopDong hd in DanhSachHopDong)
                    {
                        MySqlCommand cmd = new MySqlCommand("INSERT INTO hop_dong (ma_hop_dong, ma_phong, ngay_bat_dau, ngay_ket_thuc, tien_coc, gia_thue_chot, trang_thai) VALUES (@ma, @mp, @nbd, @nkt, @coc, @gia, @tt)", conn, tran);
                        cmd.Parameters.AddWithValue("@ma", hd.Mahopdong);
                        cmd.Parameters.AddWithValue("@mp", hd.Maphong);
                        cmd.Parameters.AddWithValue("@nbd", hd.Ngaybatdau.ToString("yyyy-MM-dd"));
                        if (hd.Ngayketthuc.HasValue)
                        {
                            cmd.Parameters.AddWithValue("@nkt", hd.Ngayketthuc.Value.ToString("yyyy-MM-dd"));
                        }
                        else
                        {
                            cmd.Parameters.AddWithValue("@nkt", DBNull.Value);
                        }
                        cmd.Parameters.AddWithValue("@coc", hd.Tiencoc);
                        cmd.Parameters.AddWithValue("@gia", hd.Giathuechot);
                        cmd.Parameters.AddWithValue("@tt", hd.Trangthai);
                        cmd.ExecuteNonQuery();
                    }

                    foreach (CChiTietHopDong ct in DanhSachChiTietHopDong)
                    {
                        MySqlCommand cmd = new MySqlCommand("INSERT INTO chi_tiet_hop_dong (ma_hop_dong, ma_khach, vai_tro, ngay_vao, ngay_ra, trang_thai) VALUES (@mhd, @mk, @vt, @nv, @nr, @tt)", conn, tran);
                        cmd.Parameters.AddWithValue("@mhd", ct.Mahopdong);
                        cmd.Parameters.AddWithValue("@mk", ct.Makhach);
                        cmd.Parameters.AddWithValue("@vt", ct.Vaitro);
                        cmd.Parameters.AddWithValue("@nv", ct.Ngayvao.ToString("yyyy-MM-dd"));
                        if (ct.Ngayra.HasValue)
                        {
                            cmd.Parameters.AddWithValue("@nr", ct.Ngayra.Value.ToString("yyyy-MM-dd"));
                        }
                        else
                        {
                            cmd.Parameters.AddWithValue("@nr", DBNull.Value);
                        }
                        cmd.Parameters.AddWithValue("@tt", ct.Trangthai);
                        cmd.ExecuteNonQuery();
                    }

                    foreach (CChiSoDienNuoc cs in DanhSachChiSo)
                    {
                        MySqlCommand cmd = new MySqlCommand("INSERT INTO chi_so_dien_nuoc (ma_chi_so, ma_hop_dong, thang, nam, chiso_dien_cu, chiso_dien_moi, chiso_nuoc_cu, chiso_nuoc_moi, ngay_ghi) VALUES (@ma, @mhd, @th, @nam, @dc, @dm, @nc, @nm, @ng)", conn, tran);
                        cmd.Parameters.AddWithValue("@ma", cs.Machiso);
                        cmd.Parameters.AddWithValue("@mhd", cs.Mahopdong);
                        cmd.Parameters.AddWithValue("@th", cs.Thang);
                        cmd.Parameters.AddWithValue("@nam", cs.Nam);
                        cmd.Parameters.AddWithValue("@dc", cs.ChisoDienCu);
                        cmd.Parameters.AddWithValue("@dm", cs.ChisoDienMoi);
                        cmd.Parameters.AddWithValue("@nc", cs.ChisoNuocCu);
                        cmd.Parameters.AddWithValue("@nm", cs.ChisoNuocMoi);
                        cmd.Parameters.AddWithValue("@ng", cs.Ngayghi.ToString("yyyy-MM-dd"));
                        cmd.ExecuteNonQuery();
                    }

                    foreach (CHoaDon h in DanhSachHoaDon)
                    {
                        MySqlCommand cmd = new MySqlCommand("INSERT INTO hoa_don (ma_hoa_don, ma_hop_dong, ma_chi_so, thang, nam, tien_phong, tien_dien, tien_nuoc, tien_dich_vu, tong_tien, trang_thai, ngay_lap) VALUES (@ma, @mhd, @mcs, @th, @nam, @tp, @td, @tn, @tdv, @tong, @tt, @nl)", conn, tran);
                        cmd.Parameters.AddWithValue("@ma", h.Mahoadon);
                        cmd.Parameters.AddWithValue("@mhd", h.Mahopdong);
                        cmd.Parameters.AddWithValue("@mcs", h.Machiso);
                        cmd.Parameters.AddWithValue("@th", h.Thang);
                        cmd.Parameters.AddWithValue("@nam", h.Nam);
                        cmd.Parameters.AddWithValue("@tp", h.Tienphong);
                        cmd.Parameters.AddWithValue("@td", h.Tiendien);
                        cmd.Parameters.AddWithValue("@tn", h.Tiennuoc);
                        cmd.Parameters.AddWithValue("@tdv", h.Tiendichvu);
                        cmd.Parameters.AddWithValue("@tong", h.Tongtien);
                        cmd.Parameters.AddWithValue("@tt", h.Trangthai);
                        cmd.Parameters.AddWithValue("@nl", h.Ngaylap.ToString("yyyy-MM-dd"));
                        cmd.ExecuteNonQuery();
                    }

                    foreach (CGiaoDich gd in DanhSachGiaoDich)
                    {
                        MySqlCommand cmd = new MySqlCommand("INSERT INTO giao_dich_thanh_toan (ma_giao_dich, ma_hoa_don, phuong_thuc, ma_giao_dich_cong, so_tien, thoi_gian, trang_thai) VALUES (@ma, @mhd, @pt, @mgdc, @st, @tg, @tt)", conn, tran);
                        cmd.Parameters.AddWithValue("@ma", gd.Magiaodich);
                        cmd.Parameters.AddWithValue("@mhd", gd.Mahoadon);
                        cmd.Parameters.AddWithValue("@pt", gd.Phuongthuc);
                        cmd.Parameters.AddWithValue("@mgdc", gd.MagiaodichCong);
                        cmd.Parameters.AddWithValue("@st", gd.Sotien);
                        cmd.Parameters.AddWithValue("@tg", gd.Thoigian.ToString("yyyy-MM-dd HH:mm:ss"));
                        cmd.Parameters.AddWithValue("@tt", gd.Trangthai);
                        cmd.ExecuteNonQuery();
                    }

                    new MySqlCommand("SET FOREIGN_KEY_CHECKS = 1;", conn, tran).ExecuteNonQuery();
                    tran.Commit();
                    return true;
                }
                catch
                {
                    tran.Rollback();
                    return false;
                }
            }
        }
    }
}
