using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using DAL.DTO;
using DAL;
using BUS;
namespace GUI.View
{
    /// <summary>
    /// Interaction logic for ChiTietPhieuThue.xaml
    /// </summary>
    public partial class ChiTietPhieuThue : Window
    {
        List<CT_PhieuThue> lsCTPT;
        private CT_PhieuThue ctptDieuChinh;
        public ChiTietPhieuThue()
        {
            InitializeComponent();
        }
        public ChiTietPhieuThue(PhieuThue_Custom ptct):this()
        {
            txblTenKH.Text = ptct.TenKH;
            txblNgayLapHD.Text = ptct.NgayLapPhieu.ToString();
            txblTenNV.Text = ptct.TenNV;
            txblTieuDe.Text += ptct.MaPhieuThue.ToString();
            lsCTPT = new List<CT_PhieuThue>();
            lsCTPT = CT_PhieuThueBUS.GetInstance().getCTPhieuThueTheoMaPT(ptct.MaPhieuThue);
            lvCTPT.ItemsSource = lsCTPT;
        }

        private void click_DieuChinh(object sender, RoutedEventArgs e)
        {
            //Phiếu chỉ có 1 phòng thì không cần chọn
            CT_PhieuThue ct = lsCTPT.Count == 1 ? lsCTPT[0] : lvCTPT.SelectedItem as CT_PhieuThue;
            if (ct == null)
            {
                new DialogCustoms("Vui lòng chọn phòng cần điều chỉnh !", "Thông báo", DialogCustoms.OK).ShowDialog();
                return;
            }
            if (ct.TinhTrangThue != "Phòng đã đặt")
            {
                new DialogCustoms("Chỉ điều chỉnh được phòng ở trạng thái \"Phòng đã đặt\" !", "Thông báo", DialogCustoms.OK).ShowDialog();
                return;
            }
            ctptDieuChinh = ct;
            txblPhongDieuChinh.Text = ct.SoPhong;
            dtpNgayBD.SelectedDate = ct.NgayBD;
            tpGioBD.SelectedTime = ct.NgayBD;
            dtpNgayKT.SelectedDate = ct.NgayKT;
            tpGioKT.SelectedTime = ct.NgayKT;
            spDieuChinh.Visibility = Visibility.Visible;
            btnLuu.IsEnabled = true;
        }

        private void click_Luu(object sender, RoutedEventArgs e)
        {
            if (dtpNgayBD.SelectedDate == null || tpGioBD.SelectedTime == null || dtpNgayKT.SelectedDate == null || tpGioKT.SelectedTime == null)
            {
                new DialogCustoms("Nhập đầy đủ và đúng định dạng ngày giờ !", "Thông báo", DialogCustoms.OK).ShowDialog();
                return;
            }
            DateTime ngayBD = dtpNgayBD.SelectedDate.Value.Date + tpGioBD.SelectedTime.Value.TimeOfDay;
            DateTime ngayKT = dtpNgayKT.SelectedDate.Value.Date + tpGioKT.SelectedTime.Value.TimeOfDay;
            if (ngayKT <= ngayBD)
            {
                new DialogCustoms("Ngày kết thúc phải sau ngày bắt đầu !", "Thông báo", DialogCustoms.OK).ShowDialog();
                return;
            }
            string error;
            if (!CT_PhieuThueBUS.GetInstance().doiLichThue(ctptDieuChinh.MaCTPT, ngayBD, ngayKT, out error))
            {
                new DialogCustoms("Điều chỉnh thất bại !\n Lỗi: " + error, "Thông báo", DialogCustoms.OK).ShowDialog();
                return;
            }
            lsCTPT = CT_PhieuThueBUS.GetInstance().getCTPhieuThueTheoMaPT(ctptDieuChinh.MaPhieuThue.Value);
            lvCTPT.ItemsSource = lsCTPT;
            spDieuChinh.Visibility = Visibility.Hidden;
            btnLuu.IsEnabled = false;
            new DialogCustoms("Điều chỉnh ngày giờ thành công !", "Thông báo", DialogCustoms.OK).ShowDialog();
        }

        private void click_Thoat(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
