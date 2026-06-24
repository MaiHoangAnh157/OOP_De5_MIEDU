using System;
using System.Collections.Generic;
using System.Data.SQLite;
using OOP_De5_MIEDU.Data;
using OOP_De5_MIEDU.Models;

namespace OOP_De5_MIEDU.Repositories
{
    public class MonHocRepository
    {
        public List<MonHoc> LayDanhSach()
        {
            List<MonHoc> danhSach = new List<MonHoc>();

            using (SQLiteConnection conn = DatabaseHelper.GetConnection())
            {
                string sql = "SELECT * FROM MonHoc";

                using (SQLiteCommand cmd = new SQLiteCommand(sql, conn))
                using (SQLiteDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        MonHoc mh = new MonHoc();

                        mh.MaMon = reader["MaMon"].ToString();
                        mh.TenMon = reader["TenMon"].ToString();
                        mh.SoTinChi = Convert.ToInt32(reader["SoTinChi"]);
                        mh.Khoa = reader["Khoa"].ToString();

                        danhSach.Add(mh);
                    }
                }
            }

            return danhSach;
        }

        public bool Them(MonHoc mh)
        {
            using (SQLiteConnection conn = DatabaseHelper.GetConnection())
            {
                string sql = @"INSERT INTO MonHoc
                               (MaMon, TenMon, SoTinChi, Khoa)
                               VALUES
                               (@MaMon, @TenMon, @SoTinChi, @Khoa)";

                using (SQLiteCommand cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@MaMon", mh.MaMon);
                    cmd.Parameters.AddWithValue("@TenMon", mh.TenMon);
                    cmd.Parameters.AddWithValue("@SoTinChi", mh.SoTinChi);
                    cmd.Parameters.AddWithValue("@Khoa", mh.Khoa);

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public bool Sua(MonHoc mh)
        {
            using (SQLiteConnection conn = DatabaseHelper.GetConnection())
            {
                string sql = @"UPDATE MonHoc SET
                               TenMon = @TenMon,
                               SoTinChi = @SoTinChi,
                               Khoa = @Khoa
                               WHERE MaMon = @MaMon";

                using (SQLiteCommand cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@MaMon", mh.MaMon);
                    cmd.Parameters.AddWithValue("@TenMon", mh.TenMon);
                    cmd.Parameters.AddWithValue("@SoTinChi", mh.SoTinChi);
                    cmd.Parameters.AddWithValue("@Khoa", mh.Khoa);

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public bool Xoa(string maMon)
        {
            using (SQLiteConnection conn = DatabaseHelper.GetConnection())
            {
                string sql = "DELETE FROM MonHoc WHERE MaMon = @MaMon";

                using (SQLiteCommand cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@MaMon", maMon);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public bool KiemTraMaTonTai(string maMon)
        {
            using (SQLiteConnection conn = DatabaseHelper.GetConnection())
            {
                string sql = "SELECT COUNT(*) FROM MonHoc WHERE MaMon = @MaMon";

                using (SQLiteCommand cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@MaMon", maMon);
                    int soLuong = Convert.ToInt32(cmd.ExecuteScalar());
                    return soLuong > 0;
                }
            }
        }
    }
}