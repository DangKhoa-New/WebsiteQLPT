<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="QuanLyPhong.aspx.cs" Inherits="qlpt_web.QuanLyPhong" %>
<!DOCTYPE html>
<html>
<head runat="server">
    <title>Quản Lý Phòng Trọ — Chủ Nhà</title>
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
                    <a href="QuanLyPhong.aspx" class="btn btn-warning btn-sm fw-semibold rounded-pill px-3">
                        <i class="bi bi-door-open-fill me-1"></i> Phòng trọ
                    </a>
                    <a href="QuanLyHopDong.aspx" class="btn btn-outline-light btn-sm rounded-pill px-3">
                        <i class="bi bi-file-earmark-text me-1"></i> Hợp đồng & Ở ghép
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
            <div class="d-flex justify-content-between align-items-center mb-3">
                <div>
                    <h4 class="fw-bold mb-0">Danh mục Phòng trọ & Đơn giá</h4>
                    <small class="text-muted">Thêm phòng mới, tải ảnh thực tế và cấu hình đơn giá điện, nước, dịch vụ</small>
                </div>
            </div>

            <asp:Label ID="lblThongBao" runat="server" CssClass="d-block fw-bold text-danger mb-3" />

            <div class="card border-0 shadow-sm rounded-4 p-4 mb-4">
                <h6 class="fw-bold text-primary border-bottom pb-2 mb-3">
                    <i class="bi bi-pencil-square me-1"></i> Thông tin chi tiết phòng trọ
                </h6>
                <div class="row g-3">
                    <div class="col-md-2">
                        <label class="form-label small fw-semibold">Mã phòng</label>
                        <asp:TextBox ID="txtMaPhong" runat="server" CssClass="form-control form-control-sm bg-light" ReadOnly="true" placeholder="Tự tăng" />
                    </div>
                    <div class="col-md-3">
                        <label class="form-label small fw-semibold">Tên phòng</label>
                        <asp:TextBox ID="txtTenPhong" runat="server" CssClass="form-control form-control-sm" placeholder="VD: Phòng 104 - Máy lạnh" />
                    </div>
                    <div class="col-md-4">
                        <label class="form-label small fw-semibold">Địa chỉ</label>
                        <asp:TextBox ID="txtDiaChi" runat="server" CssClass="form-control form-control-sm" Text="180 Cao Lỗ, Q.8" />
                    </div>
                    <div class="col-md-3">
                        <label class="form-label small fw-semibold">Ảnh phòng từ máy</label>
                        <asp:FileUpload ID="fuHinhAnh" runat="server" CssClass="form-control form-control-sm" accept="image/*" />
                        <asp:HiddenField ID="hfHinhAnhCu" runat="server" />
                    </div>

                    <div class="col-md-2">
                        <label class="form-label small fw-semibold">Giá thuê (đ/tháng)</label>
                        <asp:TextBox ID="txtGiaThue" runat="server" CssClass="form-control form-control-sm" Text="2500000" />
                    </div>
                    <div class="col-md-2">
                        <label class="form-label small fw-semibold">Diện tích (m²)</label>
                        <asp:TextBox ID="txtDienTich" runat="server" CssClass="form-control form-control-sm" Text="20" />
                    </div>
                    <div class="col-md-2">
                        <label class="form-label small fw-semibold">Số người tối đa</label>
                        <asp:TextBox ID="txtSoNguoi" runat="server" CssClass="form-control form-control-sm" Text="2" />
                    </div>
                    <div class="col-md-2">
                        <label class="form-label small fw-semibold">Giá điện (đ/kWh)</label>
                        <asp:TextBox ID="txtGiaDien" runat="server" CssClass="form-control form-control-sm" Text="3500" />
                    </div>
                    <div class="col-md-2">
                        <label class="form-label small fw-semibold">Giá nước (đ/m³)</label>
                        <asp:TextBox ID="txtGiaNuoc" runat="server" CssClass="form-control form-control-sm" Text="14000" />
                    </div>
                    <div class="col-md-2">
                        <label class="form-label small fw-semibold">Phí dịch vụ (đ)</label>
                        <asp:TextBox ID="txtPhiDv" runat="server" CssClass="form-control form-control-sm" Text="100000" />
                    </div>

                    <div class="col-md-8">
                        <label class="form-label small fw-semibold">Mô tả tiện ích</label>
                        <asp:TextBox ID="txtMoTa" runat="server" CssClass="form-control form-control-sm" placeholder="Gác lửng, wifi miễn phí, giờ giấc tự do..." />
                    </div>
                    <div class="col-md-4 d-flex align-items-end gap-2">
                        <asp:Button ID="btnThem" runat="server" Text="+ Thêm mới" CssClass="btn btn-success btn-sm fw-semibold px-3 rounded-3" OnClick="btnThem_Click" />
                        <asp:Button ID="btnSua" runat="server" Text="Cập nhật" CssClass="btn btn-warning btn-sm fw-semibold px-3 rounded-3" OnClick="btnSua_Click" />
                    </div>

                    <asp:Panel ID="pnlDanhSachAnh" runat="server" Visible="false" CssClass="col-12 mt-3 pt-3 border-top">
                        <label class="form-label small fw-semibold d-block mb-2">
                            <i class="bi bi-images text-primary me-1"></i> Danh sách ảnh hiện tại của phòng (Bấm Xóa ảnh để gỡ bỏ):
                        </label>
                        <div class="d-flex flex-wrap gap-3">
                            <asp:Repeater ID="rptAnhPhong" runat="server" OnItemCommand="rptAnhPhong_ItemCommand">
                                <ItemTemplate>
                                    <div class="border rounded-3 p-2 text-center bg-light" style="width: 150px;">
                                        <img src='<%# Container.DataItem %>' class="rounded-2 mb-2 w-100" style="height: 90px; object-fit: cover;" />
                                        <asp:Button runat="server" Text="Xóa ảnh" CommandName="XoaAnh" CommandArgument='<%# Container.DataItem %>'
                                            CssClass="btn btn-outline-danger btn-sm w-100 py-0"
                                            OnClientClick="return confirm('Bạn có chắc muốn xóa ảnh này khỏi phòng?');" />
                                    </div>
                                </ItemTemplate>
                            </asp:Repeater>
                        </div>
                    </asp:Panel>
                </div>
            </div>

            <div class="card border-0 shadow-sm rounded-4 overflow-hidden">
                <asp:GridView ID="gvPhong" runat="server" AutoGenerateColumns="False" CssClass="table table-hover table-modern align-middle mb-0 bg-white" DataKeyNames="Maphong"
                    OnSelectedIndexChanged="gvPhong_SelectedIndexChanged" OnRowDeleting="gvPhong_RowDeleting">
                    <Columns>
                        <asp:BoundField DataField="Maphong" HeaderText="Mã" />
                        <asp:BoundField DataField="Tenphong" HeaderText="Tên phòng" />
                        <asp:BoundField DataField="Diachi" HeaderText="Địa chỉ" />
                        <asp:BoundField DataField="Giathue" HeaderText="Giá thuê (VNĐ)" DataFormatString="{0:N0}" />
                        <asp:BoundField DataField="Songuoitoida" HeaderText="Tối đa" />
                        <asp:TemplateField HeaderText="Trạng thái">
                            <ItemTemplate>
                                <span class='<%# Eval("Trangthai").ToString() == "Trống" ? "badge rounded-pill bg-success" : "badge rounded-pill bg-danger" %>'>
                                    <%# Eval("Trangthai") %>
                                </span>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:CommandField ShowSelectButton="True" SelectText="Chọn sửa" ShowDeleteButton="True" DeleteText="Xóa" />
                    </Columns>
                </asp:GridView>
            </div>
        </div>
    </form>
</body>
</html>