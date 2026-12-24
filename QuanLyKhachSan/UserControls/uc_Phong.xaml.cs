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
using System.Windows.Navigation;
using System.Windows.Shapes;
using GUI.View;
using BUS;
using DAL.DTO;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Windows.Threading;

namespace GUI.UserControls
{
    /// <summary>
    /// Interaction logic for uc_Phong.xaml
    /// </summary>
    public partial class uc_Phong : UserControl
    {
        #region Khai bao bien
        List<Phong_Custom> lsPhong;
        ObservableCollection<Phong_Custom> lsPhongDon;
        ObservableCollection<Phong_Custom> lsPhongDoi;
        ObservableCollection<Phong_Custom> lsPhongGiaDinh;
        ObservableCollection<Phong_Custom> lsTrong;
        DispatcherTimer timer = new DispatcherTimer();
        //false khi nhân viên tự chọn ngày giờ khác để xem
        bool theoGioHienTai;
        //true khi chương trình tự đặt ngày giờ, để không tải lại dữ liệu nhiều lần
        bool dangDatGio;
        #endregion

        private int maNV;

        public int MaNV { get => maNV; set => maNV = value; }

        private uc_Phong()
        {
            InitializeComponent();
            lsPhong = new List<Phong_Custom>();
            lsTrong = new ObservableCollection<Phong_Custom>();
            initEvent();
        }
        public uc_Phong(int maNV):this()
        {
            this.MaNV = maNV;
        }


        #region Method


        private List<Phong_Custom> filterPhongTheoLoai(string loai)
        {
            return lsPhong.Where(p => p.LoaiPhong.Equals(loai)).ToList();
        }

        private void refeshLoaiPhong()
        {
            lsPhongDon = new ObservableCollection<Phong_Custom>(filterPhongTheoLoai("Phòng đơn"));
            lsPhongDoi = new ObservableCollection<Phong_Custom>(filterPhongTheoLoai("Phòng đôi"));
            lsPhongGiaDinh = new ObservableCollection<Phong_Custom>(filterPhongTheoLoai("Phòng gia đình"));
            lvPhongDon.ItemsSource = lsPhongDon;
            lvPhongDoi.ItemsSource = lsPhongDoi;
            lvPhongGiaDinh.ItemsSource = lsPhongGiaDinh;
        }

        private void initEvent()
        {
            //Khởi tạo sự kiện cho listView
            lvPhongDon.PreviewMouseLeftButtonUp += LvPhongDon_PreviewMouseLeftButtonUp;
            lvPhongDoi.PreviewMouseLeftButtonUp += LvPhongDon_PreviewMouseLeftButtonUp;
            lvPhongGiaDinh.PreviewMouseLeftButtonUp += LvPhongDon_PreviewMouseLeftButtonUp;
            //Khởi tạo sự kiện click cho RadioButton
            rdPhongTrong.Click += rb_Click;
            rdPhongDaDat.Click += rb_Click;
            rdPhongDangThue.Click += rb_Click;
            rdPhongDon.Click += rb_Click;
            rdPhongDoi.Click += rb_Click;
            rdPhongGiaDinh.Click += rb_Click;
            rdDaDonDep.Click += rb_Click;
            rdChuaDonDep.Click += rb_Click;
            rdSuaChua.Click += rb_Click;
            rdTatCaPhong.Click += rb_Click;
            rdTatCaLoaiPhong.Click += rb_Click;
            rdTatCa.Click += rb_Click;
            //Tự cập nhật theo giờ hiện tại, dừng khi rời menu Phòng
            timer.Tick += timer_Tick;
            Unloaded += (s, e) => timer.Stop();

        }

        private bool PhongFilter(object obj)
        {
            Phong_Custom ph = obj as Phong_Custom;
            RadioButton radioTinhTrang = null;
            RadioButton radioDonDep = null;

            foreach (RadioButton i in spTrangThai.Children)
            {
                if (i.IsChecked.Value == true)
                {
                    radioTinhTrang = i;
                }
            }
            foreach (RadioButton j in spDonDep.Children)
            {
                if ( j.IsChecked.Value == true)
                {
                    radioDonDep = j;
                }
            }
            if (radioDonDep != null && radioTinhTrang != null)
            {
                if (radioDonDep.Content.ToString().Equals("Tất cả") && radioTinhTrang.Content.ToString().Equals("Tất cả phòng"))
                {
                    return true;
                }
                else if (radioTinhTrang.Content.ToString().Equals("Tất cả phòng"))
                {
                    return ph.DonDep.Equals(radioDonDep.Content.ToString());
                }
                else if (radioDonDep.Content.ToString().Equals("Tất cả"))
                {
                    return ph.TinhTrang.Equals(radioTinhTrang.Content.ToString());
                }
                else
                {
                    return ph.TinhTrang.Equals(radioTinhTrang.Content.ToString()) && ph.DonDep.Equals(radioDonDep.Content.ToString());
                }
            }
            else if (radioDonDep != null)
            {
                if (radioDonDep.Content.ToString().Equals("Tất cả"))
                    return true;
                else
                    return ph.DonDep.Equals(radioDonDep.Content.ToString());
            }
            else if (radioTinhTrang != null)
            {
                if (radioTinhTrang.Content.ToString().Equals("Tất cả phòng"))
                    return true;
                else
                    return ph.TinhTrang.Equals(radioTinhTrang.Content.ToString());
            }
            return true;
        }

        private void timKiemTheomaPhong()
        {
            CollectionView viewPhongDon = (CollectionView)CollectionViewSource.GetDefaultView(lvPhongDon.ItemsSource);
            viewPhongDon.Filter = filterTimKiem;
            CollectionView viewPhongDoi = (CollectionView)CollectionViewSource.GetDefaultView(lvPhongDoi.ItemsSource);
            viewPhongDoi.Filter = filterTimKiem;
            CollectionView viewPhongGiaDinh = (CollectionView)CollectionViewSource.GetDefaultView(lvPhongGiaDinh.ItemsSource);
            viewPhongGiaDinh.Filter = filterTimKiem;
            refreshListView();
        }

        private bool filterTimKiem(object obj)
        {
            if (String.IsNullOrEmpty(txbTimKiem.Text))
                return true;
            else
                return (obj as Phong_Custom).MaPhong.Contains(txbTimKiem.Text);
        }

        private void checkLoaiPhong(RadioButton rd)
        {
            if (rd.Content.Equals("Phòng đơn"))
            {
                lvPhongDon.ItemsSource = lsPhongDon;
                lvPhongDoi.ItemsSource = lsTrong;
                lvPhongGiaDinh.ItemsSource = lsTrong;
                refreshListView();
            }
            else if (rd.Content.Equals("Phòng đôi"))
            {
                lvPhongDoi.ItemsSource = lsPhongDoi;
                lvPhongDon.ItemsSource = lsTrong;
                lvPhongGiaDinh.ItemsSource = lsTrong;
                refreshListView();
            }
            else if (rd.Content.Equals("Phòng gia đình"))
            {
                lvPhongGiaDinh.ItemsSource = lsPhongGiaDinh;
                lvPhongDoi.ItemsSource = lsTrong;
                lvPhongDon.ItemsSource = lsTrong;
                refreshListView();
            }
            else if (rd.Content.Equals("Tất cả loại phòng"))
            {
                lvPhongGiaDinh.ItemsSource = lsPhongGiaDinh;
                lvPhongDoi.ItemsSource = lsPhongDoi;
                lvPhongDon.ItemsSource = lsPhongDon;
                refreshListView();
            }

        }

        private void refreshListView()
        {
            CollectionViewSource.GetDefaultView(lvPhongDon.ItemsSource).Refresh();
            CollectionViewSource.GetDefaultView(lvPhongDoi.ItemsSource).Refresh();
            CollectionViewSource.GetDefaultView(lvPhongGiaDinh.ItemsSource).Refresh();
        }
        private void datGioHienThi(DateTime gio)
        {
            dangDatGio = true;
            dtpChonNgay.Text = gio.ToShortDateString();
            tpGio.Text = gio.ToString("h:mm tt", CultureInfo.InvariantCulture);
            dangDatGio = false;
        }

        //Chạy lại vào đầu phút kế tiếp
        private void henGioCapNhat()
        {
            timer.Interval = TimeSpan.FromSeconds(60 - DateTime.Now.Second);
            timer.Start();
        }

        //Tải lại phòng theo giờ hiện tại nhưng giữ nguyên bộ lọc nhân viên đang chọn
        private void capNhatTheoGioHienTai()
        {
            DateTime now = DateTime.Now;
            lsPhong = PhongBUS.GetInstance().getDataPhongCustomTheoNgay(now);
            datGioHienThi(now);

            Predicate<object> locDon = CollectionViewSource.GetDefaultView(lsPhongDon).Filter;
            Predicate<object> locDoi = CollectionViewSource.GetDefaultView(lsPhongDoi).Filter;
            Predicate<object> locGiaDinh = CollectionViewSource.GetDefaultView(lsPhongGiaDinh).Filter;
            refeshLoaiPhong();
            CollectionViewSource.GetDefaultView(lsPhongDon).Filter = locDon;
            CollectionViewSource.GetDefaultView(lsPhongDoi).Filter = locDoi;
            CollectionViewSource.GetDefaultView(lsPhongGiaDinh).Filter = locGiaDinh;
            checkLoaiPhong(spLoaiPhong.Children.OfType<RadioButton>().First(rd => rd.IsChecked == true));
        }

        private void nhanVienDoiNgayGio()
        {
            if (dangDatGio)
            {
                return;
            }
            theoGioHienTai = false;
            capNhatLaiDuLieuListViewTheoNgayGio();
        }

        private void capNhatLaiDuLieuListViewTheoNgayGio()
        {
            DateTime dateTime = new DateTime();
            if (!DateTime.TryParse(dtpChonNgay.Text + " " + tpGio.Text, out dateTime))
            {
                new DialogCustoms("Nhập đúng định dạng ngày giờ !", "Thông báo", DialogCustoms.OK).ShowDialog();
                return;
            }
            if (dateTime == null)
            {
                new DialogCustoms("Chọn đúng định dạng tháng ngày năm!", "Ngày chọn", DialogCustoms.OK).ShowDialog();
            }
            else
            {
                lsPhong = PhongBUS.GetInstance().getDataPhongCustomTheoNgay(dateTime);
            }

            refeshLoaiPhong();
            rdTatCa.IsChecked = true;
            rdTatCaLoaiPhong.IsChecked = true;
            rdTatCaPhong.IsChecked = true;
        }

        #endregion

        #region Event
        // Sự kiện loade UC
        private void ucPhong_Loaded(object sender, RoutedEventArgs e)
        {
            theoGioHienTai = true;
            datGioHienThi(DateTime.Now);
            capNhatLaiDuLieuListViewTheoNgayGio();
            henGioCapNhat();
        }

        private void timer_Tick(object sender, EventArgs e)
        {
            henGioCapNhat();
            //Không cập nhật khi đang xem ngày giờ khác hoặc đang mở lịch, đồng hồ để chọn
            if (!theoGioHienTai || dtpChonNgay.IsDropDownOpen || tpGio.IsDropDownOpen)
            {
                return;
            }
            try
            {
                capNhatTheoGioHienTai();
            }
            catch (System.Data.Common.DbException) { } //Mất kết nối tạm thời: giữ dữ liệu cũ, phút sau thử lại
            catch (System.Data.DataException) { }
        }

        //Khi click vào radioButton
        private void rb_Click(object sender, RoutedEventArgs e)
        {

            if ( ( (sender as RadioButton).Parent as StackPanel ).Name.ToString().Equals("spLoaiPhong") ){
                checkLoaiPhong(sender as RadioButton);
            }
            else
            {
                CollectionView viewPhongDon = (CollectionView)CollectionViewSource.GetDefaultView(lvPhongDon.ItemsSource);
                CollectionView viewPhongDoi = (CollectionView)CollectionViewSource.GetDefaultView(lvPhongDoi.ItemsSource);
                CollectionView viewPhongGiaDinh = (CollectionView)CollectionViewSource.GetDefaultView(lvPhongGiaDinh.ItemsSource);
                viewPhongDon.Filter = PhongFilter;
                viewPhongDoi.Filter = PhongFilter;
                viewPhongGiaDinh.Filter = PhongFilter;
                refreshListView();
            }
            
        }

        //Khi click vào 1 item trong LV
        private void LvPhongDon_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            ListView lv = sender as ListView;
            Phong_Custom phong = lv.SelectedItem as Phong_Custom;
            if(phong != null)
            {
                ChiTietPhong ct = new ChiTietPhong(maNV);
                ct.truyenData(phong);
                if ( ct.ShowDialog() == true )
                {
                    capNhatLaiDuLieuListViewTheoNgayGio();
                }
                lv.UnselectAll();
            }
            
        }
        //Tìm kiếm theo mã phòng
        private void click_EnterSearch(object sender, RoutedEventArgs e)
        {
            timKiemTheomaPhong();
        }

        private void txbTimKiem_TextChanged(object sender, TextChangedEventArgs e)
        {
            timKiemTheomaPhong();
        }
        // Filter theo ngày tháng năm
        private void tpGio_SelectedTimeChanged(object sender, RoutedPropertyChangedEventArgs<DateTime?> e)
        {
            nhanVienDoiNgayGio();
        }
        
        private void selectedDateChang_DatePicker(object sender, SelectionChangedEventArgs e)
        {
            nhanVienDoiNgayGio();
        }

        #endregion

    }
}
