using System;
using System.Windows;
using DAL.DTO;
using BUS;

namespace GUI.View
{
    /// <summary>
    /// Interaction logic for XacNhanTraPhong.xaml
    /// </summary>
    public partial class XacNhanTraPhong : Window
    {
        private readonly Phong_Custom phong;
        private readonly DateTime ngayDuKien;
        private readonly decimal giaGio;
        private readonly decimal giaNgay;

        //Phòng với số giờ, số ngày dùng để tính tiền, null khi ngày giờ trả không hợp lệ
        public Phong_Custom PhongThanhToan { get; private set; }

        public XacNhanTraPhong(Phong_Custom phong)
        {
            InitializeComponent();
            this.phong = phong;
            ngayDuKien = PhongBUS.GetInstance().boGiay(phong.NgayDi.Value);
            giaGio = PhongBUS.GetInstance().layTienPhongTheoSoPhong(phong.MaPhong, false);
            giaNgay = PhongBUS.GetInstance().layTienPhongTheoSoPhong(phong.MaPhong, true);

            txblTieuDe.Text += phong.MaPhong;
            txblNgayDen.Text = phong.NgayDen.Value.ToString("dd/MM/yyyy HH:mm");
            txblNgayDuKien.Text = ngayDuKien.ToString("dd/MM/yyyy HH:mm");

            //Mặc định là hiện tại nếu khách trả sớm, ngược lại giữ ngày dự kiến
            DateTime ngayTra = PhongBUS.GetInstance().ngayTraMacDinh(phong);
            dtpNgayTra.SelectedDate = ngayTra;
            tpGioTra.SelectedTime = ngayTra;
            dtpNgayTra.SelectedDateChanged += (s, e) => capNhatTienPhong();
            tpGioTra.SelectedTimeChanged += (s, e) => capNhatTienPhong();
            capNhatTienPhong();
        }

        private void capNhatTienPhong()
        {
            PhongThanhToan = null;
            btnThanhToan.IsEnabled = false;
            if (dtpNgayTra.SelectedDate == null || tpGioTra.SelectedTime == null)
            {
                txblTienPhong.Text = "Nhập đúng ngày giờ trả";
                return;
            }
            DateTime ngayTra = PhongBUS.GetInstance().boGiay(dtpNgayTra.SelectedDate.Value.Date + tpGioTra.SelectedTime.Value.TimeOfDay);
            if (ngayTra > ngayDuKien)
            {
                txblTienPhong.Text = "Không được trả sau ngày dự kiến";
                return;
            }
            if (ngayTra == ngayDuKien)
            {
                PhongThanhToan = phong;
            }
            else if (ngayTra <= phong.NgayDen)
            {
                txblTienPhong.Text = "Ngày trả phải sau ngày đến";
                return;
            }
            else
            {
                PhongThanhToan = PhongBUS.GetInstance().tinhPhongTraSom(phong, ngayTra, giaGio, giaNgay);
            }
            bool isDay = PhongThanhToan.IsDay == true;
            int? soLuong = isDay ? PhongThanhToan.SoNgayO : PhongThanhToan.SoGio;
            decimal gia = isDay ? giaNgay : giaGio;
            txblTienPhong.Text = string.Format("{0} {1} x {2:N0} = {3:N0} VND", soLuong, isDay ? "ngày" : "giờ", gia, soLuong * gia);
            btnThanhToan.IsEnabled = true;
        }

        private void click_Huy(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void click_ThanhToan(object sender, RoutedEventArgs e)
        {
            if (PhongThanhToan != phong)
            {
                string error;
                if (!CT_PhieuThueBUS.GetInstance().capNhatNgayKT(phong.MaCTPT, PhongThanhToan.NgayDi.Value, out error))
                {
                    new DialogCustoms("Cập nhật ngày trả thất bại !\n Lỗi: " + error, "Thông báo", DialogCustoms.OK).ShowDialog();
                    return;
                }
            }
            this.DialogResult = true;
        }
    }
}
