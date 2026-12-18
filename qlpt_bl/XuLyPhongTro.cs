using qlpt_dal;
using qlpt_dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace qlpt_bl
{
    public class XuLyPhongTro
    {
        private TruyCapDuLieu dl = TruyCapDuLieu.khoiTao();

        public List<CPhongTro> hienthi()
        {
            return dl.DanhSachPhong;
        }

        public CPhongTro tim(int ma)
        {
            foreach (CPhongTro p in dl.DanhSachPhong)
            {
                if (p.Maphong == ma)
                {
                    return p;
                }
            }
            return null;
        }

        public List<CPhongTro> locPhong(string tuKhoa, double? giaMax, float? dienTichMin, int? soNguoiMin, string trangThai)
        {
            List<CPhongTro> ketQua = new List<CPhongTro>();
            string kw = "";
            if (tuKhoa != null)
            {
                kw = tuKhoa.ToLower();
            }

            foreach (CPhongTro p in dl.DanhSachPhong)
            {
                bool hopLe = true;

                if (!string.IsNullOrEmpty(kw))
                {
                    string dc = p.Diachi != null ? p.Diachi.ToLower() : "";
                    string tp = p.Tenphong != null ? p.Tenphong.ToLower() : "";
                    if (!dc.Contains(kw) && !tp.Contains(kw))
                    {
                        hopLe = false;
                    }
                }

                if (giaMax.HasValue && p.Giathue > giaMax.Value)
                {
                    hopLe = false;
                }

                if (dienTichMin.HasValue && p.Dientich < dienTichMin.Value)
                {
                    hopLe = false;
                }

                if (soNguoiMin.HasValue && p.Songuoitoida < soNguoiMin.Value)
                {
                    hopLe = false;
                }

                if (!string.IsNullOrEmpty(trangThai) && p.Trangthai != trangThai)
                {
                    hopLe = false;
                }

                if (hopLe)
                {
                    ketQua.Add(p);
                }
            }

            return ketQua;
        }

        public bool them(CPhongTro pt)
        {
            int maxId = 0;
            foreach (CPhongTro p in dl.DanhSachPhong)
            {
                if (p.Maphong > maxId)
                {
                    maxId = p.Maphong;
                }
            }
            pt.Maphong = maxId + 1;

            if (pt.Maadmin <= 0)
            {
                pt.Maadmin = 1;
            }
            if (string.IsNullOrEmpty(pt.Hinhanh))
            {
                pt.Hinhanh = "https://placehold.co/400x220?text=" + Uri.EscapeDataString(pt.Tenphong);
            }
            if (pt.DanhSachAnh.Count == 0)
            {
                pt.DanhSachAnh.Add(pt.Hinhanh);
            }
            dl.DanhSachPhong.Add(pt);
            dl.ghiDuLieu();
            return true;
        }

        public bool sua(CPhongTro pt)
        {
            CPhongTro cu = tim(pt.Maphong);
            if (cu == null)
            {
                return false;
            }
            cu.Tenphong = pt.Tenphong;
            cu.Diachi = pt.Diachi;
            cu.Giathue = pt.Giathue;
            cu.Dientich = pt.Dientich;
            cu.Songuoitoida = pt.Songuoitoida;
            cu.Giadien = pt.Giadien;
            cu.Gianuoc = pt.Gianuoc;
            cu.Phidichvu = pt.Phidichvu;
            cu.Mota = pt.Mota;

            if (!string.IsNullOrEmpty(pt.Hinhanh))
            {
                cu.Hinhanh = pt.Hinhanh;
                bool daCoAnh = false;
                foreach (string anh in cu.DanhSachAnh)
                {
                    if (anh == pt.Hinhanh)
                    {
                        daCoAnh = true;
                        break;
                    }
                }
                if (!daCoAnh)
                {
                    cu.DanhSachAnh.Add(pt.Hinhanh);
                }
            }

            dl.ghiDuLieu();
            return true;
        }

        public string xoa(int ma)
        {
            CPhongTro cu = tim(ma);
            if (cu == null)
            {
                return "Không tìm thấy phòng!";
            }
            if (cu.Trangthai == "Đã thuê")
            {
                return "Phòng đang ở trạng thái Đã thuê, không thể xóa!";
            }
            dl.DanhSachPhong.Remove(cu);
            dl.ghiDuLieu();
            return "OK";
        }

        public bool xoaAnhPhong(int maPhong, string duongDanAnh)
        {
            CPhongTro cu = tim(maPhong);
            if (cu == null || string.IsNullOrEmpty(duongDanAnh))
            {
                return false;
            }

            for (int i = cu.DanhSachAnh.Count - 1; i >= 0; i--)
            {
                if (cu.DanhSachAnh[i] == duongDanAnh)
                {
                    cu.DanhSachAnh.RemoveAt(i);
                }
            }

            if (cu.Hinhanh == duongDanAnh)
            {
                if (cu.DanhSachAnh.Count > 0)
                {
                    cu.Hinhanh = cu.DanhSachAnh[0];
                }
                else
                {
                    string anhMacDinh = "https://placehold.co/400x220?text=" + Uri.EscapeDataString(cu.Tenphong);
                    cu.Hinhanh = anhMacDinh;
                    cu.DanhSachAnh.Add(anhMacDinh);
                }
            }

            dl.ghiDuLieu();
            return true;
        }
    }
}
