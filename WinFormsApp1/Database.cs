using System;
using System.Data;
using System.IO;

namespace WinFormsApp1
{
    public class Database
    {
        string fileSV = "SinhVien.xml";
        string fileMH = "MonHoc.xml";
        string fileDiem = "Diem.xml";
        string fileKhoa = "Khoa.xml";
        string fileLop = "Lop.xml";

        public DataTable dtSinhVien = new DataTable("SinhVien");
        public DataTable dtMonHoc = new DataTable("MonHoc");
        public DataTable dtDiem = new DataTable("Diem");
        public DataTable dtKhoa = new DataTable("Khoa");
        public DataTable dtLop = new DataTable("Lop");

        public Database()
        {
            // Cấu hình bảng Sinh Viên
            if (dtSinhVien.Columns.Count == 0)
            {
                dtSinhVien.Columns.Add("MaSV"); dtSinhVien.Columns.Add("HoTen");
                dtSinhVien.Columns.Add("NgaySinh"); dtSinhVien.Columns.Add("GioiTinh");
                dtSinhVien.Columns.Add("DiaChi"); dtSinhVien.Columns.Add("TenLop");
            }
            if (File.Exists(fileSV)) dtSinhVien.ReadXml(fileSV);

            // Cấu hình bảng Môn Học
            if (dtMonHoc.Columns.Count == 0)
            {
                dtMonHoc.Columns.Add("MaMH"); dtMonHoc.Columns.Add("TenMH");
                dtMonHoc.Columns.Add("SoTinChi", typeof(int));
            }
            if (File.Exists(fileMH)) dtMonHoc.ReadXml(fileMH);

            // Cấu hình bảng Điểm
            if (dtDiem.Columns.Count == 0)
            {
                dtDiem.Columns.Add("MaSV"); dtDiem.Columns.Add("MaMH");
                dtDiem.Columns.Add("DiemSo", typeof(double));
            }
            if (File.Exists(fileDiem)) dtDiem.ReadXml(fileDiem);

            // Cấu hình bảng Khoa
            if (dtKhoa.Columns.Count == 0)
            {
                dtKhoa.Columns.Add("MaKhoa"); dtKhoa.Columns.Add("TenKhoa");
            }
            if (File.Exists(fileKhoa)) dtKhoa.ReadXml(fileKhoa);

            // Cấu hình bảng Lớp
            if (dtLop.Columns.Count == 0)
            {
                dtLop.Columns.Add("MaLop"); dtLop.Columns.Add("TenLop"); dtLop.Columns.Add("MaKhoa");
            }
            if (File.Exists(fileLop)) dtLop.ReadXml(fileLop);
        }

        public DataTable GetSinhVien() => dtSinhVien;
        public DataTable GetMonHoc() => dtMonHoc;
        public DataTable GetDiem() => dtDiem;
        public DataTable GetKhoa() => dtKhoa;
        public DataTable GetLop() => dtLop;

        public void SaveData()
        {
            dtSinhVien.WriteXml(fileSV, XmlWriteMode.WriteSchema);
            dtMonHoc.WriteXml(fileMH, XmlWriteMode.WriteSchema);
            dtDiem.WriteXml(fileDiem, XmlWriteMode.WriteSchema);
            dtKhoa.WriteXml(fileKhoa, XmlWriteMode.WriteSchema);
            dtLop.WriteXml(fileLop, XmlWriteMode.WriteSchema);
        }

        public void SaveDiem() => dtDiem.WriteXml(fileDiem, XmlWriteMode.WriteSchema);

        public int CountSV() => dtSinhVien.Rows.Count;
        public int CountMH() => dtMonHoc.Rows.Count;
        public int CountDiem() => dtDiem.Rows.Count;
        public int CountLop() => dtLop.Rows.Count;
    }
}