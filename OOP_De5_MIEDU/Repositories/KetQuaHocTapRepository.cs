using System;
using System.Data;
using System.Data.SQLite;
using OOP_De5_MIEDU.Data;
using OOP_De5_MIEDU.Models;

namespace OOP_De5_MIEDU.Repositories
{
    public class KetQuaHocTapRepository
    {
        public DataTable LayDanhSach()
        {
            using (SQLiteConnection conn = DatabaseHelper.GetConnection())
            {
                string sql = @"
                    SELECT 
                        kq.MaKetQua,
                        sv.MaSV,
                        sv.HoTen,
                        mh.MaMon,
                        mh.TenMon,
                        kq.HocKy,
                        kq.NamHoc,
                        kq.Diem,
                        CASE
                            WHEN kq.Diem >= 8 THEN 'Giỏi'
                            WHEN kq.Diem >= 6.5 THEN 'Khá'
                            WHEN kq.Diem >= 5 THEN 'Trung bình'
                            ELSE 'Yếu'
                        END AS XepLoai
                    FROM KetQuaHocTap kq
                    INNER JOIN SinhVien sv ON kq.MaSV = sv.MaSV
                    INNER JOIN MonHoc mh ON kq.MaMon = mh.MaMon";

                using (SQLiteCommand cmd = new SQLiteCommand(sql, conn))
                {
                    SQLiteDataAdapter da = new SQLiteDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    return dt;
                }
            }
        }

        public KetQuaHocTap LayTheoMa(string maKetQua)
        {
            using (SQLiteConnection conn = DatabaseHelper.GetConnection())
            {
                string sql = "SELECT * FROM KetQuaHocTap WHERE MaKetQua = @MaKetQua";

                using (SQLiteCommand cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@MaKetQua", maKetQua);

                    using (SQLiteDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            KetQuaHocTap kq = new KetQuaHocTap();

                            kq.MaKetQua = reader["MaKetQua"].ToString();
                            kq.MaSV = reader["MaSV"].ToString();
                            kq.MaMon = reader["MaMon"].ToString();
                            kq.HocKy = reader["HocKy"].ToString();
                            kq.NamHoc = Convert.ToInt32(reader["NamHoc"]);
                            kq.Diem = Convert.ToDouble(reader["Diem"]);

                            return kq;
                        }
                    }
                }
            }

            return null;
        }

        public bool Them(KetQuaHocTap kq)
        {
            using (SQLiteConnection conn = DatabaseHelper.GetConnection())
            {
                string sql = @"INSERT INTO KetQuaHocTap
                               (MaKetQua, MaSV, MaMon, HocKy, NamHoc, Diem)
                               VALUES
                               (@MaKetQua, @MaSV, @MaMon, @HocKy, @NamHoc, @Diem)";

                using (SQLiteCommand cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@MaKetQua", kq.MaKetQua);
                    cmd.Parameters.AddWithValue("@MaSV", kq.MaSV);
                    cmd.Parameters.AddWithValue("@MaMon", kq.MaMon);
                    cmd.Parameters.AddWithValue("@HocKy", kq.HocKy);
                    cmd.Parameters.AddWithValue("@NamHoc", kq.NamHoc);
                    cmd.Parameters.AddWithValue("@Diem", kq.Diem);

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public bool Sua(KetQuaHocTap kq)
        {
            using (SQLiteConnection conn = DatabaseHelper.GetConnection())
            {
                string sql = @"UPDATE KetQuaHocTap SET
                               MaSV = @MaSV,
                               MaMon = @MaMon,
                               HocKy = @HocKy,
                               NamHoc = @NamHoc,
                               Diem = @Diem
                               WHERE MaKetQua = @MaKetQua";

                using (SQLiteCommand cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@MaKetQua", kq.MaKetQua);
                    cmd.Parameters.AddWithValue("@MaSV", kq.MaSV);
                    cmd.Parameters.AddWithValue("@MaMon", kq.MaMon);
                    cmd.Parameters.AddWithValue("@HocKy", kq.HocKy);
                    cmd.Parameters.AddWithValue("@NamHoc", kq.NamHoc);
                    cmd.Parameters.AddWithValue("@Diem", kq.Diem);

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public bool Xoa(string maKetQua)
        {
            using (SQLiteConnection conn = DatabaseHelper.GetConnection())
            {
                string sql = "DELETE FROM KetQuaHocTap WHERE MaKetQua = @MaKetQua";

                using (SQLiteCommand cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@MaKetQua", maKetQua);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public bool KiemTraMaTonTai(string maKetQua)
        {
            using (SQLiteConnection conn = DatabaseHelper.GetConnection())
            {
                string sql = "SELECT COUNT(*) FROM KetQuaHocTap WHERE MaKetQua = @MaKetQua";

                using (SQLiteCommand cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@MaKetQua", maKetQua);
                    int soLuong = Convert.ToInt32(cmd.ExecuteScalar());
                    return soLuong > 0;
                }
            }
        }

        public DataTable LayChiTietMonDaHoc(string tuKhoa)
        {
            using (SQLiteConnection conn = DatabaseHelper.GetConnection())
            {
                string sql = @"
                    SELECT 
                        sv.MaSV,
                        sv.HoTen,
                        sv.Lop,
                        sv.Khoa,
                        sv.SoTinChiTichLuy,
                        mh.MaMon,
                        mh.TenMon,
                        mh.SoTinChi,
                        kq.HocKy,
                        kq.NamHoc,
                        kq.Diem,
                        CASE
                            WHEN kq.Diem >= 8 THEN 'Giỏi'
                            WHEN kq.Diem >= 6.5 THEN 'Khá'
                            WHEN kq.Diem >= 5 THEN 'Trung bình'
                            ELSE 'Yếu'
                        END AS XepLoai
                    FROM KetQuaHocTap kq
                    INNER JOIN SinhVien sv ON kq.MaSV = sv.MaSV
                    INNER JOIN MonHoc mh ON kq.MaMon = mh.MaMon
                    WHERE sv.MaSV LIKE @TuKhoa OR sv.HoTen LIKE @TuKhoa";

                using (SQLiteCommand cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@TuKhoa", "%" + tuKhoa + "%");

                    SQLiteDataAdapter da = new SQLiteDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    return dt;
                }
            }
        }
    }
}