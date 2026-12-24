using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL.DTO;
using DAL;
using DAL.Data;

namespace BUS
{
    public class PhongBUS
    {
        private static PhongBUS Instance;

        private PhongBUS()
        {

        }

        public static PhongBUS GetInstance()
        {
            if (Instance == null)
            {
                Instance = new PhongBUS();
            }
            return Instance;
        }
        

        public List<Phong_Custom> getDataPhongCustomTheoNgay(DateTime? ngayChon)
        {
            return PhongDAL.GetInstance().getDataPhongTheoNgay(ngayChon);
        }

        public List<PhongTrong> getPhongTrong(DateTime? ngayBD, DateTime? ngayKT)
        {
            return PhongDAL.GetInstance().getPhongTrong(ngayBD,ngayKT);
        }
        public decimal? tinhTienPhong(Phong_Custom phong)
        {
            decimal? tienPhong;
            tienPhong = PhongDAL.GetInstance().layGiaTienTheoMaPhong(phong);
            if(phong.IsDay== true)
            {
                return phong.SoNgayO * tienPhong;
            }
            else
            {
                return phong.SoGio * tienPhong;
            }
        }
        //Đếm số giờ, số ngày giống DateDiff trong PhongDAL.getDataPhongTheoNgay
        public int demSoGio(DateTime ngayBD, DateTime ngayKT)
        {
            return (int)(ngayKT.Date.AddHours(ngayKT.Hour) - ngayBD.Date.AddHours(ngayBD.Hour)).TotalHours;
        }

        public int demSoNgay(DateTime ngayBD, DateTime ngayKT)
        {
            return (ngayKT.Date - ngayBD.Date).Days + 1;
        }

        //Giờ trả mặc định: hiện tại nếu khách trả sớm, ngược lại giữ ngày dự kiến
        public DateTime ngayTraMacDinh(Phong_Custom phong)
        {
            DateTime now = boGiay(DateTime.Now);
            DateTime ngayDuKien = boGiay(phong.NgayDi.Value);
            return now > phong.NgayDen && now < ngayDuKien ? now : ngayDuKien;
        }
        public DateTime boGiay(DateTime dt)
        {
            return dt.Date.AddHours(dt.Hour).AddMinutes(dt.Minute);
        }
        //Khách trả sớm: tính theo thời gian ở thực tế, tối thiểu 1 giờ, tiền giờ không vượt quá giá 1 ngày
        public Phong_Custom tinhPhongTraSom(Phong_Custom phong, DateTime ngayTra, decimal giaGio, decimal giaNgay)
        {
            Phong_Custom phongTraSom = new Phong_Custom()
            {
                MaCTPT = phong.MaCTPT,
                MaPhong = phong.MaPhong,
                TenKH = phong.TenKH,
                SoNguoi = phong.SoNguoi,
                NgayDen = phong.NgayDen,
                NgayDi = ngayTra,
                SoGio = Math.Max(1, demSoGio(phong.NgayDen.Value, ngayTra)),
                SoNgayO = demSoNgay(phong.NgayDen.Value, ngayTra)
            };
            if (phongTraSom.IsDay == false && phongTraSom.SoGio * giaGio > giaNgay)
            {
                phongTraSom.IsDay = true;
                phongTraSom.SoNgayO = 1;
            }
            return phongTraSom;
        }

        public decimal layTienPhongTheoSoPhong(Phong_Custom phong)
        {
            return PhongDAL.GetInstance().layGiaTienTheoMaPhong(phong);
        }

        public bool suaTinhTrangDonDep(string maPhong, string text, out string error)
        {
            return PhongDAL.GetInstance().suaTinhTrangPhong(maPhong, text, out error);
        }

        public List<PhongDTO> getDataPhong()
        {
            return PhongDAL.GetInstance().getPhong();
        }

        public bool addDataPhong(PhongDTO phong)
        {
            return PhongDAL.GetInstance().addDataPhong(phong);
        }

        public bool capNhatDataPhong(PhongDTO phong)
        {
            return PhongDAL.GetInstance().capNhatPhong(phong);
        }

        public void xoaDataPhong(PhongDTO phong)
        {
            PhongDAL.GetInstance().xoaThongTinPhong(phong);
        }

        public decimal layTienPhongTheoSoPhong(string soPhong, bool isDay)
        {
            return PhongDAL.GetInstance().layGiaTienTheoMaPhong(soPhong,isDay);
        }
    }
}
