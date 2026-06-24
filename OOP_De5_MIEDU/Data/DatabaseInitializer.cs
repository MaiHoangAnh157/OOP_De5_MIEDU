using System;
using System.Data.SQLite;

namespace OOP_De5_MIEDU.Data
{
    public static class DatabaseInitializer
    {
        public static void KhoiTaoDatabase()
        {
            using (SQLiteConnection conn = DatabaseHelper.GetConnection())
            {
                string sqlSinhVien = @"
            CREATE TABLE IF NOT EXISTS SinhVien (
                MaSV TEXT PRIMARY KEY,
                HoTen TEXT NOT NULL,
                NgaySinh TEXT,
                GioiTinh TEXT,
                Lop TEXT,
                Khoa TEXT,
                SoTinChiTichLuy INTEGER
            );
        ";

                string sqlMonHoc = @"
            CREATE TABLE IF NOT EXISTS MonHoc (
                MaMon TEXT PRIMARY KEY,
                TenMon TEXT NOT NULL,
                SoTinChi INTEGER,
                Khoa TEXT
            );
        ";

                string sqlKetQuaHocTap = @"
            CREATE TABLE IF NOT EXISTS KetQuaHocTap (
                MaKetQua TEXT PRIMARY KEY,
                MaSV TEXT NOT NULL,
                MaMon TEXT NOT NULL,
                HocKy TEXT,
                NamHoc INTEGER,
                Diem REAL,

                FOREIGN KEY (MaSV) REFERENCES SinhVien(MaSV)
                ON DELETE CASCADE,

                FOREIGN KEY (MaMon) REFERENCES MonHoc(MaMon)
                ON DELETE CASCADE
            );
        ";

                ThucThiLenh(conn, sqlSinhVien);
                ThucThiLenh(conn, sqlMonHoc);
                ThucThiLenh(conn, sqlKetQuaHocTap);

                ThemDuLieuMau(conn);
            }
        }

        private static void ThucThiLenh(SQLiteConnection conn, string sql)
        {
            using (SQLiteCommand cmd = new SQLiteCommand(sql, conn))
            {
                cmd.ExecuteNonQuery();
            }
        }
        private static void ThemDuLieuMau(SQLiteConnection conn)
        {
            string sql = @"
                INSERT OR IGNORE INTO SinhVien
                (MaSV, HoTen, NgaySinh, GioiTinh, Lop, Khoa, SoTinChiTichLuy)
                VALUES
                ('SV01', 'Mai Hoàng Anh', '2004-05-12', 'Nam', 'CNTT01', 'Công nghệ thông tin', 90),
                ('SV02', 'Nguyễn Trí Vĩ', '2004-08-20', 'Nam', 'CNTT01', 'Công nghệ thông tin', 86),
                ('SV03', 'Trần Thu Hà', '2005-01-15', 'Nữ', 'KT01', 'Kế toán', 70),
                ('SV04', 'Đỗ Gia Bảo', '2004-11-01', 'Nam', 'CNTT02', 'Công nghệ thông tin', 120),
                ('SV05', 'Phạm Ngọc Lan', '2005-07-22', 'Nữ', 'NNA01', 'Ngôn ngữ Anh', 65);

                INSERT OR IGNORE INTO MonHoc
                (MaMon, TenMon, SoTinChi, Khoa)
                VALUES
                ('MH01', 'Lập trình C#', 3, 'Công nghệ thông tin'),
                ('MH02', 'Cơ sở dữ liệu', 3, 'Công nghệ thông tin'),
                ('MH03', 'Lập trình hướng đối tượng', 3, 'Công nghệ thông tin'),
                ('MH04', 'Kế toán tài chính', 3, 'Kế toán'),
                ('MH05', 'Tiếng Anh thương mại', 3, 'Ngôn ngữ Anh');

                INSERT OR IGNORE INTO KetQuaHocTap
                (MaKetQua, MaSV, MaMon, HocKy, NamHoc, Diem)
                VALUES
                ('KQ01', 'SV01', 'MH01', 'Học kỳ 1', 2025, 8.5),
                ('KQ02', 'SV01', 'MH02', 'Học kỳ 1', 2025, 7.8),
                ('KQ03', 'SV02', 'MH01', 'Học kỳ 1', 2025, 8.0),
                ('KQ04', 'SV04', 'MH03', 'Học kỳ 2', 2025, 9.0),
                ('KQ05', 'SV05', 'MH05', 'Học kỳ 1', 2025, 7.2);
            ";

            using (SQLiteCommand cmd = new SQLiteCommand(sql, conn))
            {
                cmd.ExecuteNonQuery();
            }
        }
    }
}