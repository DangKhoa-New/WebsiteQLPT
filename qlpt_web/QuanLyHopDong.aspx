<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="QuanLyHopDong.aspx.cs" Inherits="qlpt_web.QuanLyHopDong" %>
<!DOCTYPE html>
<html>
<head runat="server">
    <title>Quản Lý Hợp Đồng & Ở Ghép</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/css/bootstrap.min.css" rel="stylesheet" />
    <link href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.3/font/bootstrap-icons.min.css" rel="stylesheet" />
    <link href="Content/site.css" rel="stylesheet" />
</head>
<body>
    <form id="form1" runat="server">
        <nav class="navbar navbar-dark navbar-custom px-4 py-3 mb-4">
            <div class="container">
                <a class="navbar-brand fw-bold d-flex align-items-center gap-2" href="QuanLyPhong.aspx">
                    <i class="bi bi-speedometer2 fs-4 text-warning"></i>
                    <span>QUẢN TRỊ HỆ THỐNG TRỌ</span>
                </a>
                <div class="d-flex flex-wrap gap-2">
                    <a href="QuanLyPhong.aspx" class="btn btn-outline-light btn-sm rounded-pill px-3">
                        <i class="bi bi-door-open me-1"></i> Phòng trọ
                    </a>
                    <a href="QuanLyHopDong.aspx" class="btn btn-warning btn-sm fw-semibold rounded-pill px-3">
                        <i class="bi bi-file-earmark-text-fill me-1"></i> Hợp đồng & Ở ghép
                    </a>
                    <a href="QuanLyHoaDon.aspx" class="btn btn-outline-light btn-sm rounded-pill px-3">
                        <i class="bi bi-lightning-charge me-1"></i> Điện nước & Hóa đơn
                    </a>
                    <a href="Default.aspx" class="btn btn-light btn-sm rounded-pill px-3">
                        <i class="bi bi-house me-1"></i> Trang chủ
                    </a>
                </div>
            </div>
        </nav>

        <div class="container pb-5">
            <div class="mb-3">
                <h4 class="fw-bold mb-0">Quản lý Hợp đồng & Thành viên lưu trú</h4>
                <small class="text-muted">Ký hợp đồng mới, thêm người ở ghép theo sức chứa phòng, chuyển phòng và thanh lý</small>
            </div>

            <asp:Label ID="lblThongBao" runat="server" CssClass="d-block fw-bold text-danger mb-3" />

            <div class="row g-4 mb-4">
                <div class="col-md-6">
                    <div class="card border-0 shadow-sm rounded-4 p-4 h-100">
                        <h6 class="fw-bold text-primary border-bottom pb-2 mb-3">
                            <i class="bi bi-file-earmark-plus-fill me-1"></i> 1. Ký hợp đồng mới (Phòng trống)
                        </h6>
                        <div class="row g-2">
                            <div class="col-6">
                                <label class="form-label small fw-semibold">Chọn phòng trống</label>
                                <asp:DropDownList ID="ddlPhongTrong" runat="server" CssClass="form-select form-select-sm" />
                            </div>
                            <div class="col-6">
                                <label class="form-label small fw-semibold">CCCD người đại diện</label>
                                <asp:TextBox ID="txtCccdDaiDien" runat="server" CssClass="form-control form-control-sm" placeholder="079204003333" />
                            </div>
                            <div class="col-4">
                                <label class="form-label small fw-semibold">Ngày bắt đầu</label>
                                <asp:TextBox ID="txtNgayBatDau" runat="server" CssClass="form-control form-control-sm" TextMode="Date" />
                            </div>
                            <div class="col-4">
                                <label class="form-label small fw-semibold">Ngày kết thúc</label>
                                <asp:TextBox ID="txtNgayKetThuc" runat="server" CssClass="form-control form-control-sm" TextMode="Date" />
                            </div>
                            <div class="col-4">
                                <label class="form-label small fw-semibold">Tiền cọc (VNĐ)</label>
                                <asp:TextBox ID="txtTienCoc" runat="server" CssClass="form-control form-control-sm" Text="2200000" />
                            </div>
                        </div>
                        <asp:Button ID="btnKyHopDong" runat="server" Text="Xác nhận ký hợp đồng" CssClass="btn btn-primary btn-sm fw-semibold px-3 rounded-3 mt-3" OnClick="btnKyHopDong_Click" />
                    </div>
                </div>

                <div class="col-md-6">
                    <div class="card border-0 shadow-sm rounded-4 p-4 h-100">
                        <h6 class="fw-bold text-success border-bottom pb-2 mb-3">
                            <i class="bi bi-people-fill me-1"></i> 2. Quản lý Ở ghép & Chuyển phòng
                        </h6>
                        <div class="mb-3">
                            <label class="form-label small fw-semibold">Chọn hợp đồng đang hiệu lực</label>
                            <asp:DropDownList ID="ddlHopDong" runat="server" CssClass="form-select form-select-sm" AutoPostBack="true" OnSelectedIndexChanged="ddlHopDong_SelectedIndexChanged" />
                        </div>
                        <label class="form-label small fw-semibold">Thêm người ở ghép vào hợp đồng trên</label>
                        <div class="input-group input-group-sm mb-3">
                            <asp:TextBox ID="txtCccdOGhep" runat="server" CssClass="form-control" placeholder="Nhập CCCD người ở ghép..." />
                            <asp:Button ID="btnThemOGhep" runat="server" Text="+ Thêm ở ghép" CssClass="btn btn-success fw-semibold" OnClick="btnThemOGhep_Click" />
                        </div>
                        <label class="form-label small fw-semibold">Điều chuyển sang phòng trống khác</label>
                        <div class="input-group input-group-sm">
                            <asp:DropDownList ID="ddlPhongChuyenDen" runat="server" CssClass="form-select" />
                            <asp:Button ID="btnChuyenPhong" runat="server" Text="Chuyển phòng" CssClass="btn btn-warning fw-semibold" OnClick="btnChuyenPhong_Click" />
                        </div>
                    </div>
                </div>
            </div>

            <div class="row g-4">
                <div class="col-md-6">
                    <h6 class="fw-bold mb-2"><i class="bi bi-folder-check text-primary me-1"></i> Danh sách Hợp đồng</h6>
                    <div class="card border-0 shadow-sm rounded-4 overflow-hidden">
                        <asp:GridView ID="gvHopDong" runat="server" AutoGenerateColumns="False" CssClass="table table-hover table-modern align-middle mb-0 bg-white" DataKeyNames="Mahopdong"
                            OnRowCommand="gvHopDong_RowCommand">
                            <Columns>
                                <asp:BoundField DataField="Mahopdong" HeaderText="Mã HĐ" />
                                <asp:BoundField DataField="Maphong" HeaderText="Mã Phòng" />
                                <asp:BoundField DataField="Giathuechot" HeaderText="Giá chốt" DataFormatString="{0:N0}" />
                                <asp:TemplateField HeaderText="Trạng thái">
                                    <ItemTemplate>
                                        <span class='<%# Eval("Trangthai").ToString() == "Đang có hiệu lực" ? "badge rounded-pill bg-success" : "badge rounded-pill bg-secondary" %>'>
                                            <%# Eval("Trangthai") %>
                                        </span>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Thao tác">
                                    <ItemTemplate>
                                        <asp:Button runat="server" Text="Thanh lý" CommandName="ThanhLy" CommandArgument='<%# Eval("Mahopdong") %>'
                                            Visible='<%# Eval("Trangthai").ToString() == "Đang có hiệu lực" %>' CssClass="btn btn-outline-danger btn-sm rounded-pill px-3" />
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </div>
                </div>

                <div class="col-md-6">
                    <h6 class="fw-bold mb-2"><i class="bi bi-person-lines-fill text-success me-1"></i> Thành viên thuộc hợp đồng đang chọn</h6>
                    <div class="card border-0 shadow-sm rounded-4 overflow-hidden">
                        <asp:GridView ID="gvThanhVien" runat="server" AutoGenerateColumns="False" CssClass="table table-hover table-modern align-middle mb-0 bg-white" OnRowCommand="gvThanhVien_RowCommand">
                            <Columns>
                                <asp:BoundField DataField="Makhach" HeaderText="Mã Khách" />
                                <asp:BoundField DataField="Vaitro" HeaderText="Vai trò" />
                                <asp:BoundField DataField="Ngayvao" HeaderText="Ngày vào" DataFormatString="{0:dd/MM/yyyy}" />
                                <asp:BoundField DataField="Trangthai" HeaderText="Trạng thái" />
                                <asp:TemplateField HeaderText="Rời phòng">
                                    <ItemTemplate>
                                        <asp:Button runat="server" Text="Rời phòng" CommandName="RoiPhong"
                                            CommandArgument='<%# Eval("Mahopdong") + "|" + Eval("Makhach") %>'
                                            Visible='<%# Eval("Vaitro").ToString() == "Ở ghép" && Eval("Trangthai").ToString() == "Đang ở" %>'
                                            CssClass="btn btn-outline-danger btn-sm rounded-pill px-3" />
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </div>
                </div>
            </div>
        </div>
    </form>
</body>
</html>