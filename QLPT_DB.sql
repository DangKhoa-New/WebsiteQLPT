-- phpMyAdmin SQL Dump
-- version 5.2.3
-- https://www.phpmyadmin.net/
--
-- Máy chủ: 127.0.0.1:3306
-- Thời gian đã tạo: Th12 18, 2026 lúc 01:43 PM
-- Phiên bản máy phục vụ: 8.4.7
-- Phiên bản PHP: 8.2.29

SET SQL_MODE = "NO_AUTO_VALUE_ON_ZERO";
START TRANSACTION;
SET time_zone = "+00:00";


/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!40101 SET NAMES utf8mb4 */;

--
-- Cơ sở dữ liệu: `qlpt_db`
--
CREATE DATABASE IF NOT EXISTS `qlpt_db` DEFAULT CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
USE `qlpt_db`;

-- --------------------------------------------------------

--
-- Cấu trúc bảng cho bảng `admin`
--

DROP TABLE IF EXISTS `admin`;
CREATE TABLE IF NOT EXISTS `admin` (
  `ma_admin` int NOT NULL AUTO_INCREMENT,
  `email` varchar(100) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
  `mat_khau` varchar(255) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
  `ho_ten` varchar(100) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
  `sdt` varchar(15) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `ngay_tao` datetime DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (`ma_admin`),
  UNIQUE KEY `email` (`email`)
) ENGINE=MyISAM AUTO_INCREMENT=2 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Đang đổ dữ liệu cho bảng `admin`
--

INSERT INTO `admin` (`ma_admin`, `email`, `mat_khau`, `ho_ten`, `sdt`, `ngay_tao`) VALUES
(1, 'admin@gmail.com', '123456', 'Nguyễn Đăng Khoa (Chủ trọ)', '0909111222', '2026-12-11 16:45:56');

-- --------------------------------------------------------

--
-- Cấu trúc bảng cho bảng `chi_so_dien_nuoc`
--

DROP TABLE IF EXISTS `chi_so_dien_nuoc`;
CREATE TABLE IF NOT EXISTS `chi_so_dien_nuoc` (
  `ma_chi_so` int NOT NULL AUTO_INCREMENT,
  `ma_hop_dong` int NOT NULL,
  `thang` int NOT NULL,
  `nam` int NOT NULL,
  `chiso_dien_cu` int NOT NULL,
  `chiso_dien_moi` int NOT NULL,
  `chiso_nuoc_cu` int NOT NULL,
  `chiso_nuoc_moi` int NOT NULL,
  `ngay_ghi` date NOT NULL,
  PRIMARY KEY (`ma_chi_so`),
  KEY `ma_hop_dong` (`ma_hop_dong`)
) ENGINE=MyISAM AUTO_INCREMENT=3 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Đang đổ dữ liệu cho bảng `chi_so_dien_nuoc`
--

INSERT INTO `chi_so_dien_nuoc` (`ma_chi_so`, `ma_hop_dong`, `thang`, `nam`, `chiso_dien_cu`, `chiso_dien_moi`, `chiso_nuoc_cu`, `chiso_nuoc_moi`, `ngay_ghi`) VALUES
(1, 1, 12, 2026, 100, 150, 20, 25, '2026-12-01'),
(2, 1, 1, 2027, 150, 180, 25, 30, '2026-12-11');

-- --------------------------------------------------------

--
-- Cấu trúc bảng cho bảng `chi_tiet_hop_dong`
--

DROP TABLE IF EXISTS `chi_tiet_hop_dong`;
CREATE TABLE IF NOT EXISTS `chi_tiet_hop_dong` (
  `ma_hop_dong` int NOT NULL,
  `ma_khach` int NOT NULL,
  `vai_tro` varchar(20) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
  `ngay_vao` date NOT NULL,
  `ngay_ra` date DEFAULT NULL,
  `trang_thai` varchar(30) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
  PRIMARY KEY (`ma_hop_dong`,`ma_khach`),
  KEY `ma_khach` (`ma_khach`)
) ENGINE=MyISAM DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Đang đổ dữ liệu cho bảng `chi_tiet_hop_dong`
--

INSERT INTO `chi_tiet_hop_dong` (`ma_hop_dong`, `ma_khach`, `vai_tro`, `ngay_vao`, `ngay_ra`, `trang_thai`) VALUES
(1, 1, 'Đại diện', '2026-10-01', NULL, 'Đang ở'),
(1, 2, 'Ở ghép', '2026-10-05', NULL, 'Đang ở');

-- --------------------------------------------------------

--
-- Cấu trúc bảng cho bảng `giao_dich_thanh_toan`
--

DROP TABLE IF EXISTS `giao_dich_thanh_toan`;
CREATE TABLE IF NOT EXISTS `giao_dich_thanh_toan` (
  `ma_giao_dich` int NOT NULL AUTO_INCREMENT,
  `ma_hoa_don` int NOT NULL,
  `phuong_thuc` varchar(30) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
  `ma_giao_dich_cong` varchar(100) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
  `so_tien` decimal(12,0) NOT NULL,
  `thoi_gian` datetime NOT NULL,
  `trang_thai` varchar(30) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
  PRIMARY KEY (`ma_giao_dich`),
  KEY `ma_hoa_don` (`ma_hoa_don`)
) ENGINE=MyISAM AUTO_INCREMENT=5 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Đang đổ dữ liệu cho bảng `giao_dich_thanh_toan`
--

INSERT INTO `giao_dich_thanh_toan` (`ma_giao_dich`, `ma_hoa_don`, `phuong_thuc`, `ma_giao_dich_cong`, `so_tien`, `thoi_gian`, `trang_thai`) VALUES
(1, 1, 'VietQR', 'VietQR_HD1_1796986943', 2845000, '2026-12-11 18:02:23', 'Chờ'),
(2, 1, 'VNPay', 'VNPay_HD1_1796986952', 2845000, '2026-12-11 18:02:32', 'Chờ'),
(3, 1, 'VietQR', 'VietQR_HD1_1796986953', 2845000, '2026-12-11 18:02:33', 'Chờ'),
(4, 1, 'VNPay', 'VNPay_HD1_1796986960', 2845000, '2026-12-11 18:02:40', 'Đã thanh toán');

-- --------------------------------------------------------

--
-- Cấu trúc bảng cho bảng `hinh_anh_phong`
--

DROP TABLE IF EXISTS `hinh_anh_phong`;
CREATE TABLE IF NOT EXISTS `hinh_anh_phong` (
  `ma_hinh_anh` int NOT NULL AUTO_INCREMENT,
  `ma_phong` int NOT NULL,
  `duong_dan_anh` varchar(255) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
  `la_anh_dai_dien` tinyint DEFAULT '0',
  `ngay_tai_len` datetime DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (`ma_hinh_anh`),
  KEY `ma_phong` (`ma_phong`)
) ENGINE=MyISAM AUTO_INCREMENT=95 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Đang đổ dữ liệu cho bảng `hinh_anh_phong`
--

INSERT INTO `hinh_anh_phong` (`ma_hinh_anh`, `ma_phong`, `duong_dan_anh`, `la_anh_dai_dien`, `ngay_tai_len`) VALUES
(89, 1, 'https://placehold.co/400x220?text=Phong+101', 1, '2026-12-13 15:17:22'),
(90, 1, 'https://placehold.co/400x220?text=Gac+Lung+101', 0, '2026-12-13 15:17:22'),
(91, 2, 'https://placehold.co/400x220?text=Phong+102', 1, '2026-12-13 15:17:22'),
(92, 2, 'https://placehold.co/400x220?text=Ban+Cong+102', 0, '2026-12-13 15:17:22'),
(93, 3, 'https://placehold.co/400x220?text=Phong+103', 1, '2026-12-13 15:17:22'),
(94, 3, 'https://placehold.co/400x220?text=Bep+103', 0, '2026-12-13 15:17:22');

-- --------------------------------------------------------

--
-- Cấu trúc bảng cho bảng `hoa_don`
--

DROP TABLE IF EXISTS `hoa_don`;
CREATE TABLE IF NOT EXISTS `hoa_don` (
  `ma_hoa_don` int NOT NULL AUTO_INCREMENT,
  `ma_hop_dong` int NOT NULL,
  `ma_chi_so` int NOT NULL,
  `thang` int NOT NULL,
  `nam` int NOT NULL,
  `tien_phong` decimal(12,0) NOT NULL,
  `tien_dien` decimal(12,0) NOT NULL,
  `tien_nuoc` decimal(12,0) NOT NULL,
  `tien_dich_vu` decimal(12,0) NOT NULL,
  `tong_tien` decimal(12,0) NOT NULL,
  `trang_thai` varchar(30) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
  `ngay_lap` date NOT NULL,
  PRIMARY KEY (`ma_hoa_don`),
  KEY `ma_hop_dong` (`ma_hop_dong`),
  KEY `ma_chi_so` (`ma_chi_so`)
) ENGINE=MyISAM AUTO_INCREMENT=3 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Đang đổ dữ liệu cho bảng `hoa_don`
--

INSERT INTO `hoa_don` (`ma_hoa_don`, `ma_hop_dong`, `ma_chi_so`, `thang`, `nam`, `tien_phong`, `tien_dien`, `tien_nuoc`, `tien_dich_vu`, `tong_tien`, `trang_thai`, `ngay_lap`) VALUES
(1, 1, 1, 12, 2026, 2500000, 175000, 70000, 100000, 2845000, 'Đã thanh toán', '2026-12-01'),
(2, 1, 2, 1, 2027, 2500000, 105000, 70000, 100000, 2775000, 'Chưa thanh toán', '2026-12-11');

-- --------------------------------------------------------

--
-- Cấu trúc bảng cho bảng `hop_dong`
--

DROP TABLE IF EXISTS `hop_dong`;
CREATE TABLE IF NOT EXISTS `hop_dong` (
  `ma_hop_dong` int NOT NULL AUTO_INCREMENT,
  `ma_phong` int NOT NULL,
  `ngay_bat_dau` date NOT NULL,
  `ngay_ket_thuc` date DEFAULT NULL,
  `tien_coc` decimal(12,0) NOT NULL,
  `gia_thue_chot` decimal(12,0) NOT NULL,
  `trang_thai` varchar(30) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
  PRIMARY KEY (`ma_hop_dong`),
  KEY `ma_phong` (`ma_phong`)
) ENGINE=MyISAM AUTO_INCREMENT=2 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Đang đổ dữ liệu cho bảng `hop_dong`
--

INSERT INTO `hop_dong` (`ma_hop_dong`, `ma_phong`, `ngay_bat_dau`, `ngay_ket_thuc`, `tien_coc`, `gia_thue_chot`, `trang_thai`) VALUES
(1, 1, '2026-10-01', '2027-10-01', 2500000, 2500000, 'Đang có hiệu lực');

-- --------------------------------------------------------

--
-- Cấu trúc bảng cho bảng `khach_thue`
--

DROP TABLE IF EXISTS `khach_thue`;
CREATE TABLE IF NOT EXISTS `khach_thue` (
  `ma_khach` int NOT NULL AUTO_INCREMENT,
  `email` varchar(100) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
  `mat_khau` varchar(255) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
  `ho_ten` varchar(100) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
  `cccd` varchar(20) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
  `sdt` varchar(15) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `ngay_tao` datetime DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (`ma_khach`),
  UNIQUE KEY `email` (`email`),
  UNIQUE KEY `cccd` (`cccd`)
) ENGINE=MyISAM AUTO_INCREMENT=5 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Đang đổ dữ liệu cho bảng `khach_thue`
--

INSERT INTO `khach_thue` (`ma_khach`, `email`, `mat_khau`, `ho_ten`, `cccd`, `sdt`, `ngay_tao`) VALUES
(1, 'an@gmail.com', '123', 'Nguyễn Văn Bịp', '0123456789', '0937731267', '2026-12-11 16:45:56'),
(2, 'binh@gmail.com', '123456', 'Trần Thị Bình', '079204002222', '0987654321', '2026-12-11 16:45:56'),
(3, 'cuong@gmail.com', '123456', 'Lê Minh Cường', '079204003333', '0933444555', '2026-12-11 16:45:56');

-- --------------------------------------------------------

--
-- Cấu trúc bảng cho bảng `phong_tro`
--

DROP TABLE IF EXISTS `phong_tro`;
CREATE TABLE IF NOT EXISTS `phong_tro` (
  `ma_phong` int NOT NULL AUTO_INCREMENT,
  `ma_admin` int NOT NULL,
  `ten_phong` varchar(50) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
  `dia_chi` varchar(255) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
  `gia_thue` decimal(12,0) NOT NULL,
  `dien_tich` float NOT NULL,
  `so_nguoi_toi_da` int NOT NULL,
  `gia_dien` decimal(10,0) NOT NULL,
  `gia_nuoc` decimal(10,0) NOT NULL,
  `phi_dich_vu` decimal(10,0) NOT NULL,
  `hinh_anh` varchar(255) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `trang_thai` varchar(30) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
  `mo_ta` text CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci,
  PRIMARY KEY (`ma_phong`),
  KEY `ma_admin` (`ma_admin`)
) ENGINE=MyISAM AUTO_INCREMENT=5 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Đang đổ dữ liệu cho bảng `phong_tro`
--

INSERT INTO `phong_tro` (`ma_phong`, `ma_admin`, `ten_phong`, `dia_chi`, `gia_thue`, `dien_tich`, `so_nguoi_toi_da`, `gia_dien`, `gia_nuoc`, `phi_dich_vu`, `hinh_anh`, `trang_thai`, `mo_ta`) VALUES
(1, 1, 'Phòng 101 - Gác lửng', '180 Cao Lỗ, P.4, Q.8, TP.HCM', 2500000, 22, 3, 3500, 14000, 100000, 'https://placehold.co/400x220?text=Phong+101', 'Đã thuê', 'Có gác lửng, máy lạnh, gần ĐH Công Nghệ Sài Gòn (STU)'),
(2, 1, 'Phòng 102 - Ban công', '180 Cao Lỗ, P.4, Q.8, TP.HCM', 2200000, 18, 2, 3500, 14000, 100000, 'https://placehold.co/400x220?text=Phong+102', 'Trống', 'Ban công thoáng mát, giờ giấc tự do'),
(3, 1, 'Phòng 103 - Sinh viên ở ghép', '215 Tạ Quang Bửu, P.4, Q.8, TP.HCM', 3000000, 28, 4, 3500, 15000, 120000, 'https://placehold.co/400x220?text=Phong+103', 'Trống', 'Phòng rộng rãi cho nhóm 3-4 sinh viên ở ghép');
COMMIT;

/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
