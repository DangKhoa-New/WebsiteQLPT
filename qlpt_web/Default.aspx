<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="qlpt_web.Default" %>
<!DOCTYPE html>
<html>
<head runat="server">
    <title>Hệ Thống Quản Lý & Cho Thuê Phòng Trọ</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/css/bootstrap.min.css" rel="stylesheet" />
    <link href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.3/font/bootstrap-icons.min.css" rel="stylesheet" />
    <link href="Content/site.css" rel="stylesheet" />
</head>
<body>
    <form id="form1" runat="server">
        <nav class="navbar navbar-dark navbar-custom px-4 py-3 mb-4">
            <div class="container">
                <a class="navbar-brand fw-bold d-flex align-items-center gap-2" href="Default.aspx">
                    <i class="bi bi-houses-fill fs-4 text-warning"></i>
                    <span>STU ROOMS — CHO THUÊ PHÒNG TRỌ</span>
                </a>
                <div class="d-flex align-items-center gap-2">
                    <asp:Label ID="lblUser" runat="server" CssClass="text-light small me-2" Text="Khách xem phòng" />
                    <a href="Login.aspx" class="btn btn-light btn-sm fw-semibold px-3 rounded-pill" id="lnkLogin" runat="server">
                        <i class="bi bi-person-circle me-1"></i> Đăng nhập / Đăng ký
                    </a>
                    <a href="QuanLyPhong.aspx" class="btn btn-warning btn-sm fw-semibold px-3 rounded-pill" id="lnkAdmin" runat="server" visible="false">
                        <i class="bi bi-speedometer2 me-1"></i> Trang Quản Trị
                    </a>
                    <a href="KhachThue.aspx" class="btn btn-info btn-sm text-white fw-semibold px-3 rounded-pill" id="lnkKhach" runat="server" visible="false">
                        <i class="bi bi-receipt me-1"></i> Hồ Sơ & Hóa Đơn
                    </a>
                    <asp:Button ID="btnDangXuat" runat="server" Text="Đăng xuất" CssClass="btn btn-outline-light btn-sm rounded-pill px-3" Visible="false" OnClick="btnDangXuat_Click" />
                </div>
            </div>
        </nav>

        <div class="container pb-5">
            <div class="hero-banner shadow-sm">
                <h3 class="fw-bold mb-1">Tìm phòng trọ tiện nghi, minh bạch điện nước</h3>
            </div>

            <asp:Panel ID="pnlTimKiem" runat="server" DefaultButton="btnTimKiem" CssClass="card search-box p-3 mb-4">
                <div class="row g-2 align-items-center">
                    <div class="col-md-3">
                        <div class="input-group input-group-sm">
                            <span class="input-group-text bg-white"><i class="bi bi-geo-alt text-primary"></i></span>
                            <asp:TextBox ID="txtTimDiaChi" runat="server" CssClass="form-control" placeholder="Tên phòng, đường, quận..." />
                        </div>
                    </div>
                    <div class="col-md-2">
                        <asp:TextBox ID="txtGiaMax" runat="server" CssClass="form-control form-control-sm" TextMode="Number" min="0" placeholder="Giá tối đa (VNĐ)" />
                    </div>
                    <div class="col-md-2">
                        <asp:TextBox ID="txtDienTichMin" runat="server" CssClass="form-control form-control-sm" TextMode="Number" min="0" placeholder="Diện tích từ (m²)" />
                    </div>
                    <div class="col-md-2">
                        <asp:TextBox ID="txtSoNguoiMin" runat="server" CssClass="form-control form-control-sm" TextMode="Number" min="1" placeholder="Sức chứa từ" />
                    </div>
                    <div class="col-md-2">
                        <asp:DropDownList ID="ddlTrangThai" runat="server" CssClass="form-select form-select-sm">
                            <asp:ListItem Value="">-- Tất cả trạng thái --</asp:ListItem>
                            <asp:ListItem Value="Trống">Phòng trống</asp:ListItem>
                            <asp:ListItem Value="Đã thuê">Đã thuê</asp:ListItem>
                        </asp:DropDownList>
                    </div>
                    <div class="col-md-1">
                        <asp:Button ID="btnTimKiem" runat="server" Text="Lọc" CssClass="btn btn-primary btn-sm w-100 fw-semibold" OnClick="btnTimKiem_Click" />
                    </div>
                </div>
            </asp:Panel>

            <asp:Panel ID="pnlChiTietPhong" runat="server" Visible="false" CssClass="card border-0 shadow mb-4 p-4 rounded-4">
                <div class="d-flex justify-content-between align-items-center border-bottom pb-2 mb-3">
                    <h5 class="text-primary fw-bold mb-0"><i class="bi bi-info-circle-fill me-2"></i><asp:Label ID="lblCtTenPhong" runat="server" /></h5>
                    <asp:Button ID="btnDongChiTiet" runat="server" Text="Đóng" CssClass="btn btn-sm btn-outline-secondary rounded-pill px-3" OnClick="btnDongChiTiet_Click" />
                </div>
                <div class="mb-3 d-flex flex-wrap gap-2">
                    <asp:Repeater ID="rptHinhAnhChiTiet" runat="server">
                        <ItemTemplate>
                            <img src='<%# Container.DataItem %>' class="rounded-3 shadow-sm" style="width:200px;height:130px;object-fit:cover" />
                        </ItemTemplate>
                    </asp:Repeater>
                </div>
                <div class="row g-2 small mb-2">
                    <div class="col-md-6"><i class="bi bi-geo-alt-fill text-danger me-1"></i><b>Địa chỉ:</b> <asp:Label ID="lblCtDiaChi" runat="server" /></div>
                    <div class="col-md-3"><i class="bi bi-aspect-ratio text-primary me-1"></i><b>Diện tích:</b> <asp:Label ID="lblCtDienTich" runat="server" /> m²</div>
                    <div class="col-md-3"><i class="bi bi-people-fill text-success me-1"></i><b>Tối đa:</b> <asp:Label ID="lblCtSoNguoi" runat="server" /> người</div>
                    <div class="col-md-6"><i class="bi bi-cash-coin text-warning me-1"></i><b>Giá thuê:</b> <span class="text-primary fw-bold"><asp:Label ID="lblCtGiaThue" runat="server" /> đ/tháng</span></div>
                    <div class="col-md-6"><i class="bi bi-lightning-charge-fill text-warning me-1"></i><b>Đơn giá:</b> <asp:Label ID="lblCtDonGia" runat="server" /></div>
                </div>
                <p class="bg-light p-2 rounded-3 small mb-2"><b>Mô tả tiện ích:</b> <asp:Label ID="lblCtMota" runat="server" /></p>
                <div class="alert alert-success py-2 mb-0 small fw-semibold">
                    <i class="bi bi-telephone-outbound-fill me-2"></i>Liên hệ xem phòng trực tiếp Chủ nhà: Nguyễn Đăng Khoa — SĐT/Zalo: 0909111222
                </div>
            </asp:Panel>

            <div class="row g-4">
                <asp:Repeater ID="rptPhong" runat="server" OnItemCommand="rptPhong_ItemCommand">
                    <ItemTemplate>
                        <div class="col-md-4">
                            <div class="card room-card h-100">
                                <div class="position-relative overflow-hidden">
                                    <img src='<%# Eval("Hinhanh") %>' class="card-img-top w-100" />
                                    <span class='<%# Eval("Trangthai").ToString() == "Trống" ? "badge rounded-pill bg-success position-absolute top-0 end-0 m-3 px-3 py-2 shadow-sm" : "badge rounded-pill bg-danger position-absolute top-0 end-0 m-3 px-3 py-2 shadow-sm" %>'>
                                        <%# Eval("Trangthai") %>
                                    </span>
                                </div>
                                <div class="card-body d-flex flex-column">
                                    <h5 class="card-title fw-bold mb-1"><%# Eval("Tenphong") %></h5>
                                    <p class="text-muted small mb-2"><i class="bi bi-geo-alt text-danger me-1"></i><%# Eval("Diachi") %></p>
                                    <div class="d-flex justify-content-between text-secondary small bg-light rounded-3 p-2 mb-3">
                                        <span><i class="bi bi-aspect-ratio me-1"></i><%# Eval("Dientich") %> m²</span>
                                        <span><i class="bi bi-people me-1"></i>Tối đa <%# Eval("Songuoitoida") %> người</span>
                                    </div>
                                    <div class="mt-auto d-flex justify-content-between align-items-center pt-2 border-top">
                                        <div>
                                            <span class="text-primary fw-bold fs-5"><%# string.Format("{0:N0}", Eval("Giathue")) %> đ</span>
                                            <small class="text-muted">/tháng</small>
                                        </div>
                                        <asp:Button ID="btnXemChiTiet" runat="server" Text="Chi tiết" CommandName="XemChiTiet" CommandArgument='<%# Eval("Maphong") %>' CssClass="btn btn-outline-primary btn-sm rounded-pill px-3 fw-semibold" />
                                    </div>
                                </div>
                            </div>
                        </div>
                    </ItemTemplate>
                </asp:Repeater>
            </div>
        </div>
    </form>
</body>
</html>