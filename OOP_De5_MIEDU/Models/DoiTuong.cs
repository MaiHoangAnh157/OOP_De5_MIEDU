using System;

namespace OOP_De5_MIEDU.Models
{
    public abstract class DoiTuong
    {
        private string ma;
        private string ten;

        public string Ma
        {
            get { return ma; }
            set { ma = value; }
        }

        public string Ten
        {
            get { return ten; }
            set { ten = value; }
        }

        public DoiTuong()
        {
        }

        public DoiTuong(string ma, string ten)
        {
            Ma = ma;
            Ten = ten;
        }

        public abstract string LayLoaiDoiTuong();

        public virtual string HienThiChiTiet()
        {
            return Ma + " - " + Ten;
        }
    }
}