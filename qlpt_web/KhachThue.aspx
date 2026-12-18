<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="KhachThue.aspx.cs" Inherits="qlpt_web.KhachThue" %>
<!DOCTYPE html>
<html>
<head runat="server">
    <title>Khách Thuê — Hồ Sơ & Thanh Toán Trực Tuyến</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/css/bootstrap.min.css" rel="stylesheet" />
    <link href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.3/font/bootstrap-icons.min.css" rel="stylesheet" />
    <link href="Content/site.css" rel="stylesheet" />
</head>
<body>
    <form id="form1" runat="server">
        <nav class="navbar navbar-dark navbar-custom px-4 py-3 mb-4">
            <div class="container">
                <a class="navbar-brand fw-bold d-flex align-items-center gap-2" href="KhachThue.aspx">
                    <i class="bi bi-person-badge-fill fs-4 text-warning"></i>
                    <span>CỔNG THÔNG TIN KHÁCH THUÊ</span>
                </a>
                <a href="Default.aspx" class="btn btn-outline-light btn-sm rounded-pill px-3">
                    <i class="bi bi-houses me-1"></i> Xem danh sách phòng
                </a>
            </div>
        </nav>

        <div class="container pb-5">
            <asp:Label ID="lblThongBao" runat="server" CssClass="d-block fw-bold text-success mb-3" />

            <div class="card border-0 shadow-sm rounded-4 p-4 mb-4">
                <h6 class="fw-bold text-primary border-bottom pb-2 mb-3">
                    <i class="bi bi-person-lines-fill me-1"></i> 1. Cập nhật thông tin cá nhân
                </h6>
                <div class="row g-2">
                    <div class="col-md-3">
                        <label class="form-label small fw-semibold">Họ tên</label>
                        <asp:TextBox ID="txtHoTen" runat="server" CssClass="form-control form-control-sm" placeholder="Họ tên" />
                    </div>
                    <div class="col-md-3">
                        <label class="form-label small fw-semibold">Số điện thoại</label>
                        <asp:TextBox ID="txtSdt" runat="server" CssClass="form-control form-control-sm" placeholder="SĐT" />
                    </div>
                    <div class="col-md-3">
                        <label class="form-label small fw-semibold">Số CCCD</label>
                        <asp:TextBox ID="txtCccd" runat="server" CssClass="form-control form-control-sm" placeholder="CCCD" />
                    </div>
                    <div class="col-md-2">
                        <label class="form-label small fw-semibold">Mật khẩu mới</label>
                        <asp:TextBox ID="txtMatKhauMoi" runat="server" CssClass="form-control form-control-sm" TextMode="Password" placeholder="Để trống nếu giữ cũ" />
                    </div>
                    <div class="col-md-1 d-flex align-items-end">
                        <asp:Button ID="btnCapNhatHoSo" runat="server" Text="Lưu" CssClass="btn btn-primary btn-sm fw-semibold w-100" OnClick="btnCapNhatHoSo_Click" />
                    </div>
                </div>
            </div>

            <div class="card border-0 shadow-sm rounded-4 p-4 mb-4">
                <h6 class="fw-bold text-primary border-bottom pb-2 mb-3">
                    <i class="bi bi-receipt-cutoff me-1"></i> 2. Hóa đơn hàng tháng của phòng
                </h6>
                <div class="table-responsive rounded-3 overflow-hidden">
                    <asp:GridView ID="gvHoaDon" runat="server" AutoGenerateColumns="False" CssClass="table table-hover table-modern align-middle mb-0 bg-white" OnRowCommand="gvHoaDon_RowCommand">
                        <Columns>
                            <asp:BoundField DataField="Mahoadon" HeaderText="Mã HĐơn" />
                            <asp:BoundField DataField="Thang" HeaderText="Tháng" />
                            <asp:BoundField DataField="Nam" HeaderText="Năm" />
                            <asp:BoundField DataField="Tienphong" HeaderText="Tiền phòng" DataFormatString="{0:N0}" />
                            <asp:BoundField DataField="Tiendien" HeaderText="Tiền điện" DataFormatString="{0:N0}" />
                            <asp:BoundField DataField="Tiennuoc" HeaderText="Tiền nước" DataFormatString="{0:N0}" />
                            <asp:BoundField DataField="Tongtien" HeaderText="Tổng cộng" DataFormatString="{0:N0}" />
                            <asp:TemplateField HeaderText="Trạng thái">
                                <ItemTemplate>
                                    <span class='<%# Eval("Trangthai").ToString() == "Đã thanh toán" ? "badge rounded-pill bg-success" : "badge rounded-pill bg-warning text-dark" %>'>
                                        <%# Eval("Trangthai") %>
                                    </span>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Thanh toán trực tuyến">
                                <ItemTemplate>
                                    <asp:Button runat="server" Text="VietQR" CommandName="VietQR" CommandArgument='<%# Eval("Mahoadon") %>'
                                        Visible='<%# Eval("Trangthai").ToString() == "Chưa thanh toán" %>' CssClass="btn btn-success btn-sm rounded-pill px-3 me-1" />
                                    <asp:Button runat="server" Text="VNPay" CommandName="VNPay" CommandArgument='<%# Eval("Mahoadon") %>'
                                        Visible='<%# Eval("Trangthai").ToString() == "Chưa thanh toán" %>' CssClass="btn btn-primary btn-sm rounded-pill px-3" />
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </div>

                <asp:Panel ID="pnlQR" runat="server" Visible="false" CssClass="alert alert-success border-0 shadow-sm rounded-4 text-center mt-4 p-4">
                    <h6 class="fw-bold"><i class="bi bi-qr-code-scan me-2"></i>Quét mã thanh toán tự động</h6>
                    <p class="small mb-2">Mã giao dịch cổng: <b class="text-dark"><asp:Label ID="lblMaGd" runat="server" /></b></p>
                    <asp:Image ID="imgQR" runat="server" Width="200" CssClass="rounded-3 shadow-sm bg-white p-2 my-2" /><br />
                    <asp:Button ID="btnGiaLapIPN" runat="server" Text="Xác nhận đã thanh toán (Giả lập IPN Callback)" CssClass="btn btn-success btn-sm fw-semibold rounded-pill px-4 mt-2" OnClick="btnGiaLapIPN_Click" />
                </asp:Panel>
            </div>

            <div class="card border-0 shadow-sm rounded-4 p-4">
                <h6 class="fw-bold text-primary border-bottom pb-2 mb-3">
                    <i class="bi bi-clock-history me-1"></i> 3. Lịch sử giao dịch cổng thanh toán
                </h6>
                <div class="table-responsive rounded-3 overflow-hidden">
                    <asp:GridView ID="gvGiaoDich" runat="server" AutoGenerateColumns="False" CssClass="table table-sm table-hover table-modern align-middle mb-0 bg-white">
                        <Columns>
                            <asp:BoundField DataField="MagiaodichCong" HeaderText="Mã GD Cổng" />
                            <asp:BoundField DataField="Mahoadon" HeaderText="Hóa đơn" />
                            <asp:BoundField DataField="Phuongthuc" HeaderText="Cổng" />
                            <asp:BoundField DataField="Sotien" HeaderText="Số tiền" DataFormatString="{0:N0}" />
                            <asp:TemplateField HeaderText="Trạng thái">
                                <ItemTemplate>
                                    <span class='<%# Eval("Trangthai").ToString() == "Đã thanh toán" ? "badge rounded-pill bg-success" : "badge rounded-pill bg-secondary" %>'>
                                        <%# Eval("Trangthai") %>
                                    </span>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </div>
            </div>
        </div>
    </form>
</body>
</html>