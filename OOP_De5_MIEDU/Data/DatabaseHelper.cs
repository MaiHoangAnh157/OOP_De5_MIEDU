using System.Data.SQLite;
using System.IO;

namespace OOP_De5_MIEDU.Data
{
    public static class DatabaseHelper
    {
        private static readonly string ThuMucDatabase = @"C:\OOP_ST4\OOP_Đề5";
        private static readonly string TepDatabase = Path.Combine(ThuMucDatabase, "OOP_Đề5.db");

        public static string DuongDanDatabase
        {
            get { return TepDatabase; }
        }

        public static string ConnectionString
        {
            get
            {
                return "Data Source=" + TepDatabase + ";Version=3;Foreign Keys=True;";
            }
        }

        public static SQLiteConnection GetConnection()
        {
            if (!Directory.Exists(ThuMucDatabase))
            {
                Directory.CreateDirectory(ThuMucDatabase);
            }

            SQLiteConnection conn = new SQLiteConnection(ConnectionString);
            conn.Open();

            using (SQLiteCommand cmd = new SQLiteCommand("PRAGMA foreign_keys = ON;", conn))
            {
                cmd.ExecuteNonQuery();
            }

            return conn;
        }
    }
}