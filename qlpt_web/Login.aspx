<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="qlpt_web.Login" %>
<!DOCTYPE html>
<html>
<head runat="server">
    <title>Đăng nhập & Đăng ký — STU ROOMS</title>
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
                <a href="Default.aspx" class="btn btn-outline-light btn-sm rounded-pill px-3">
                    <i class="bi bi-arrow-left me-1"></i> Về trang chủ
                </a>
            </div>
        </nav>

        <div class="container py-3 pb-5">
            <asp:Label ID="lblThongBao" runat="server" CssClass="d-block fw-bold text-danger mb-3" />

            <div class="row g-4 align-items-stretch">
                <div class="col-md-5">
                    <asp:Panel ID="pnlDangNhap" runat="server" DefaultButton="btnDangNhap" CssClass="card border-0 shadow-sm rounded-4 p-4 h-100">
                        <div class="d-flex align-items-center gap-2 mb-3">
                            <span class="badge bg-primary p-2 rounded-3"><i class="bi bi-box-arrow-in-right fs-5"></i></span>
                            <div>
                                <h5 class="fw-bold mb-0">Đăng nhập hệ thống</h5>
                                <small class="text-muted">Dành cho Chủ trọ & Khách thuê</small>
                            </div>
                        </div>

                        <div class="mb-3">
                            <label class="form-label small fw-semibold">Email đăng nhập</label>
                            <div class="input-group">
                                <span class="input-group-text bg-light"><i class="bi bi-envelope text-primary"></i></span>
                                <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" placeholder="Nhập email đăng nhập..." />
                            </div>
                        </div>

                        <div class="mb-4">
                            <label class="form-label small fw-semibold">Mật khẩu</label>
                            <div class="input-group">
                                <span class="input-group-text bg-light"><i class="bi bi-lock text-primary"></i></span>
                                <asp:TextBox ID="txtMatKhau" runat="server" CssClass="form-control" TextMode="Password" placeholder="Nhập mật khẩu..." />
                            </div>
                        </div>

                        <asp:Button ID="btnDangNhap" runat="server" Text="Đăng nhập ngay" CssClass="btn btn-primary w-100 fw-semibold py-2 rounded-3" OnClick="btnDangNhap_Click" />
                    </asp:Panel>
                </div>

                <div class="col-md-7">
                    <asp:Panel ID="pnlDangKy" runat="server" DefaultButton="btnDangKy" CssClass="card border-0 shadow-sm rounded-4 p-4 h-100">
                        <div class="d-flex align-items-center gap-2 mb-3">
                            <span class="badge bg-success p-2 rounded-3"><i class="bi bi-person-plus-fill fs-5"></i></span>
                            <div>
                                <h5 class="fw-bold mb-0">Đăng ký tài khoản Khách thuê</h5>
                                <small class="text-muted">Tạo hồ sơ lưu trú & thanh toán hóa đơn trực tuyến</small>
                            </div>
                        </div>

                        <div class="row g-3">
                            <div class="col-md-6">
                                <label class="form-label small fw-semibold">Họ và tên</label>
                                <asp:TextBox ID="txtDkHoTen" runat="server" CssClass="form-control" placeholder="Nguyễn Văn A" />
                            </div>
                            <div class="col-md-6">
                                <label class="form-label small fw-semibold">Số CCCD (12 số)</label>
                                <asp:TextBox ID="txtDkCccd" runat="server" CssClass="form-control" placeholder="07920400xxxx" />
                            </div>
                            <div class="col-md-6">
                                <label class="form-label small fw-semibold">Số điện thoại</label>
                                <asp:TextBox ID="txtDkSdt" runat="server" CssClass="form-control" placeholder="09xxxxxxxx" />
                            </div>
                            <div class="col-md-6">
                                <label class="form-label small fw-semibold">Email</label>
                                <asp:TextBox ID="txtDkEmail" runat="server" CssClass="form-control" placeholder="email@gmail.com" />
                            </div>
                            <div class="col-md-12">
                                <label class="form-label small fw-semibold">Mật khẩu</label>
                                <asp:TextBox ID="txtDkMatKhau" runat="server" CssClass="form-control" TextMode="Password" placeholder="Nhập mật khẩu..." />
                            </div>
                        </div>

                        <asp:Button ID="btnDangKy" runat="server" Text="Đăng ký tài khoản mới" CssClass="btn btn-success fw-semibold px-4 py-2 rounded-3 mt-4" OnClick="btnDangKy_Click" />
                    </asp:Panel>
                </div>
            </div>
        </div>
    </form>
</body>
</html>