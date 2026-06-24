using System;
using System.Collections.Generic;
using System.Data.SQLite;
using OOP_De5_MIEDU.Data;
using OOP_De5_MIEDU.Models;

namespace OOP_De5_MIEDU.Repositories
{
    public class SinhVienRepository
    {
        public List<SinhVien> LayDanhSach()
        {
            List<SinhVien> danhSach = new List<SinhVien>();

            using (SQLiteConnection conn = DatabaseHelper.GetConnection())
            {
                string sql = "SELECT * FROM SinhVien";

                using (SQLiteCommand cmd = new SQLiteCommand(sql, conn))
                using (SQLiteDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        SinhVien sv = new SinhVien();

                        sv.MaSV = reader["MaSV"].ToString();
                        sv.HoTen = reader["HoTen"].ToString();

                        DateTime ngaySinh;
                        if (DateTime.TryParse(reader["NgaySinh"].ToString(), out ngaySinh))
                            sv.NgaySinh = ngaySinh;
                        else
                            sv.NgaySinh = DateTime.Now;

                        sv.GioiTinh = reader["GioiTinh"].ToString();
                        sv.Lop = reader["Lop"].ToString();
                        sv.Khoa = reader["Khoa"].ToString();
                        sv.SoTinChiTichLuy = Convert.ToInt32(reader["SoTinChiTichLuy"]);

                        danhSach.Add(sv);
                    }
                }
            }

            return danhSach;
        }

        public bool Them(SinhVien sv)
        {
            using (SQLiteConnection conn = DatabaseHelper.GetConnection())
            {
                string sql = @"INSERT INTO SinhVien
                               (MaSV, HoTen, NgaySinh, GioiTinh, Lop, Khoa, SoTinChiTichLuy)
                               VALUES
                               (@MaSV, @HoTen, @NgaySinh, @GioiTinh, @Lop, @Khoa, @SoTinChiTichLuy)";

                using (SQLiteCommand cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@MaSV", sv.MaSV);
                    cmd.Parameters.AddWithValue("@HoTen", sv.HoTen);
                    cmd.Parameters.AddWithValue("@NgaySinh", sv.NgaySinh.ToString("yyyy-MM-dd"));
                    cmd.Parameters.AddWithValue("@GioiTinh", sv.GioiTinh);
                    cmd.Parameters.AddWithValue("@Lop", sv.Lop);
                    cmd.Parameters.AddWithValue("@Khoa", sv.Khoa);
                    cmd.Parameters.AddWithValue("@SoTinChiTichLuy", sv.SoTinChiTichLuy);

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public bool Sua(SinhVien sv)
        {
            using (SQLiteConnection conn = DatabaseHelper.GetConnection())
            {
                string sql = @"UPDATE SinhVien SET
                               HoTen = @HoTen,
                               NgaySinh = @NgaySinh,
                               GioiTinh = @GioiTinh,
                               Lop = @Lop,
                               Khoa = @Khoa,
                               SoTinChiTichLuy = @SoTinChiTichLuy
                               WHERE MaSV = @MaSV";

                using (SQLiteCommand cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@MaSV", sv.MaSV);
                    cmd.Parameters.AddWithValue("@HoTen", sv.HoTen);
                    cmd.Parameters.AddWithValue("@NgaySinh", sv.NgaySinh.ToString("yyyy-MM-dd"));
                    cmd.Parameters.AddWithValue("@GioiTinh", sv.GioiTinh);
                    cmd.Parameters.AddWithValue("@Lop", sv.Lop);
                    cmd.Parameters.AddWithValue("@Khoa", sv.Khoa);
                    cmd.Parameters.AddWithValue("@SoTinChiTichLuy", sv.SoTinChiTichLuy);

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public bool Xoa(string maSV)
        {
            using (SQLiteConnection conn = DatabaseHelper.GetConnection())
            {
                string sql = "DELETE FROM SinhVien WHERE MaSV = @MaSV";

                using (SQLiteCommand cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@MaSV", maSV);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public bool KiemTraMaTonTai(string maSV)
        {
            using (SQLiteConnection conn = DatabaseHelper.GetConnection())
            {
                string sql = "SELECT COUNT(*) FROM SinhVien WHERE MaSV = @MaSV";

                using (SQLiteCommand cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@MaSV", maSV);
                    int soLuong = Convert.ToInt32(cmd.ExecuteScalar());
                    return soLuong > 0;
                }
            }
        }

        public List<SinhVien> TimKiem(string tuKhoa)
        {
            List<SinhVien> ketQua = new List<SinhVien>();

            using (SQLiteConnection conn = DatabaseHelper.GetConnection())
            {
                string sql = @"SELECT * FROM SinhVien
                               WHERE MaSV LIKE @TuKhoa OR HoTen LIKE @TuKhoa";

                using (SQLiteCommand cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@TuKhoa", "%" + tuKhoa + "%");

                    using (SQLiteDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            SinhVien sv = new SinhVien();

                            sv.MaSV = reader["MaSV"].ToString();
                            sv.HoTen = reader["HoTen"].ToString();

                            DateTime ngaySinh;
                            if (DateTime.TryParse(reader["NgaySinh"].ToString(), out ngaySinh))
                                sv.NgaySinh = ngaySinh;
                            else
                                sv.NgaySinh = DateTime.Now;

                            sv.GioiTinh = reader["GioiTinh"].ToString();
                            sv.Lop = reader["Lop"].ToString();
                            sv.Khoa = reader["Khoa"].ToString();
                            sv.SoTinChiTichLuy = Convert.ToInt32(reader["SoTinChiTichLuy"]);

                            ketQua.Add(sv);
                        }
                    }
                }
            }

            return ketQua;
        }

        public List<SinhVien> LocTheoKhoa(string khoa)
        {
            List<SinhVien> ketQua = new List<SinhVien>();

            using (SQLiteConnection conn = DatabaseHelper.GetConnection())
            {
                string sql = "SELECT * FROM SinhVien WHERE Khoa = @Khoa";

                using (SQLiteCommand cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Khoa", khoa);

                    using (SQLiteDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            SinhVien sv = new SinhVien();

                            sv.MaSV = reader["MaSV"].ToString();
                            sv.HoTen = reader["HoTen"].ToString();

                            DateTime ngaySinh;
                            if (DateTime.TryParse(reader["NgaySinh"].ToString(), out ngaySinh))
                                sv.NgaySinh = ngaySinh;
                            else
                                sv.NgaySinh = DateTime.Now;

                            sv.GioiTinh = reader["GioiTinh"].ToString();
                            sv.Lop = reader["Lop"].ToString();
                            sv.Khoa = reader["Khoa"].ToString();
                            sv.SoTinChiTichLuy = Convert.ToInt32(reader["SoTinChiTichLuy"]);

                            ketQua.Add(sv);
                        }
                    }
                }
            }

            return ketQua;
        }

        public List<string> LayDanhSachKhoa()
        {
            List<string> danhSach = new List<string>();

            using (SQLiteConnection conn = DatabaseHelper.GetConnection())
            {
                string sql = "SELECT DISTINCT Khoa FROM SinhVien WHERE Khoa IS NOT NULL AND Khoa <> ''";

                using (SQLiteCommand cmd = new SQLiteCommand(sql, conn))
                using (SQLiteDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        danhSach.Add(reader["Khoa"].ToString());
                    }
                }
            }

            return danhSach;
        }
    }
}