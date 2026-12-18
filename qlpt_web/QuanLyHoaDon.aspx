<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="QuanLyHoaDon.aspx.cs" Inherits="qlpt_web.QuanLyHoaDon" %>
<!DOCTYPE html>
<html>
<head runat="server">
    <title>Chốt Điện Nước & Lập Hóa Đơn</title>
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
                    <a href="QuanLyHopDong.aspx" class="btn btn-outline-light btn-sm rounded-pill px-3">
                        <i class="bi bi-file-earmark-text me-1"></i> Hợp đồng & Ở ghép
                    </a>
                    <a href="QuanLyHoaDon.aspx" class="btn btn-warning btn-sm fw-semibold rounded-pill px-3">
                        <i class="bi bi-lightning-charge-fill me-1"></i> Điện nước & Hóa đơn
                    </a>
                    <a href="Default.aspx" class="btn btn-light btn-sm rounded-pill px-3">
                        <i class="bi bi-house me-1"></i> Trang chủ
                    </a>
                </div>
            </div>
        </nav>

        <div class="container pb-5">
            <div class="mb-3">
                <h4 class="fw-bold mb-0">Chốt Chỉ Số Điện Nước & Xuất Hóa Đơn</h4>
                <small class="text-muted">Hệ thống tự động gợi ý chỉ số cũ từ kỳ trước và tính tổng tiền phòng + điện + nước + dịch vụ</small>
            </div>

            <asp:Label ID="lblThongBao" runat="server" CssClass="d-block fw-bold text-danger mb-3" />

            <asp:Panel ID="pnlChotSo" runat="server" DefaultButton="btnLapHoaDon" CssClass="card border-0 shadow-sm rounded-4 p-4 mb-4">
                <h6 class="fw-bold text-primary border-bottom pb-2 mb-3">
                    <i class="bi bi-calculator-fill me-1"></i> Nhập chỉ số công tơ tháng này
                </h6>
                <div class="row g-3">
                    <div class="col-md-2">
                        <label class="form-label small fw-semibold">Mã Hợp đồng</label>
                        <asp:DropDownList ID="ddlHopDong" runat="server" CssClass="form-select form-select-sm" AutoPostBack="true" OnSelectedIndexChanged="ddlHopDong_SelectedIndexChanged" />
                    </div>
                    <div class="col-md-1">
                        <label class="form-label small fw-semibold">Tháng</label>
                        <asp:TextBox ID="txtThang" runat="server" CssClass="form-control form-control-sm" Text="1" />
                    </div>
                    <div class="col-md-1">
                        <label class="form-label small fw-semibold">Năm</label>
                        <asp:TextBox ID="txtNam" runat="server" CssClass="form-control form-control-sm" Text="2027" />
                    </div>
                    <div class="col-md-2">
                        <label class="form-label small fw-semibold"><i class="bi bi-lightning text-warning"></i> Điện cũ</label>
                        <asp:TextBox ID="txtDienCu" runat="server" CssClass="form-control form-control-sm bg-light" />
                    </div>
                    <div class="col-md-2">
                        <label class="form-label small fw-semibold"><i class="bi bi-lightning-fill text-warning"></i> Điện mới</label>
                        <asp:TextBox ID="txtDienMoi" runat="server" CssClass="form-control form-control-sm" placeholder="Nhập số mới..." />
                    </div>
                    <div class="col-md-2">
                        <label class="form-label small fw-semibold"><i class="bi bi-droplet text-info"></i> Nước cũ</label>
                        <asp:TextBox ID="txtNuocCu" runat="server" CssClass="form-control form-control-sm bg-light" />
                    </div>
                    <div class="col-md-2">
                        <label class="form-label small fw-semibold"><i class="bi bi-droplet-fill text-info"></i> Nước mới</label>
                        <asp:TextBox ID="txtNuocMoi" runat="server" CssClass="form-control form-control-sm" placeholder="Nhập số mới..." />
                    </div>
                    <div class="col-12 text-end pt-2">
                        <asp:Button ID="btnLapHoaDon" runat="server" Text="Chốt chỉ số & Xuất hóa đơn tự động" CssClass="btn btn-success btn-sm fw-semibold px-4 py-2 rounded-3" OnClick="btnLapHoaDon_Click" />
                    </div>
                </div>
            </asp:Panel>

            <div class="card border-0 shadow-sm rounded-4 overflow-hidden">
                <asp:GridView ID="gvHoaDon" runat="server" AutoGenerateColumns="False" CssClass="table table-hover table-modern align-middle mb-0 bg-white">
                    <Columns>
                        <asp:BoundField DataField="Mahoadon" HeaderText="Mã HĐơn" />
                        <asp:BoundField DataField="Mahopdong" HeaderText="Mã HĐ" />
                        <asp:BoundField DataField="Thang" HeaderText="Tháng" />
                        <asp:BoundField DataField="Nam" HeaderText="Năm" />
                        <asp:BoundField DataField="Tiendien" HeaderText="Tiền điện" DataFormatString="{0:N0}" />
                        <asp:BoundField DataField="Tiennuoc" HeaderText="Tiền nước" DataFormatString="{0:N0}" />
                        <asp:BoundField DataField="Tongtien" HeaderText="Tổng cộng (VNĐ)" DataFormatString="{0:N0}" />
                        <asp:TemplateField HeaderText="Trạng thái">
                            <ItemTemplate>
                                <span class='<%# Eval("Trangthai").ToString() == "Đã thanh toán" ? "badge rounded-pill bg-success" : "badge rounded-pill bg-warning text-dark" %>'>
                                    <%# Eval("Trangthai") %>
                                </span>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </div>
        </div>
    </form>
</body>
</html>