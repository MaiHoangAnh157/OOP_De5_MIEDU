using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using OOP_De5_MIEDU.Models;
using OOP_De5_MIEDU.Services;

namespace OOP_De5_MIEDU
{
    public partial class Form1 : Form
    {
        private SinhVienService sinhVienService = new SinhVienService();
        private MonHocService monHocService = new MonHocService();
        private KetQuaHocTapService ketQuaService = new KetQuaHocTapService();

        public Form1()
        {
            InitializeComponent();

            this.tabMain.SelectedIndexChanged += tabMain_SelectedIndexChanged;

            btnThemSV.Click += btnThemSV_Click;
            btnSuaSV.Click += btnSuaSV_Click;
            btnXoaSV.Click += btnXoaSV_Click;

            btnThemMon.Click += btnThemMon_Click;
            btnSuaMon.Click += btnSuaMon_Click;
            btnXoaMon.Click += btnXoaMon_Click;

            btnThemDiem.Click += btnThemDiem_Click;
            btnSuaDiem.Click += btnSuaDiem_Click;
            btnXoaDiem.Click += btnXoaDiem_Click;

            btnTimKiem.Click += btnTimKiem_Click;
            btnChiTietMonDaHoc.Click += btnChiTietMonDaHoc_Click;
            btnLoc.Click += btnLoc_Click;
            btnSinhVienNamThu3.Click += btnSinhVienNamThu3_Click;
            btnSapXepTen.Click += btnSapXepTen_Click;
            btnLamMoi.Click += btnLamMoi_Click;
            btnThoat.Click += btnThoat_Click;

            dgvDanhSach.CellClick += dgvKetQua_CellClick;
            dgvMonHoc.CellClick += dgvKetQua_CellClick;
            dgvPhanCong.CellClick += dgvKetQua_CellClick;
            dgvKetQua.CellClick += dgvKetQua_CellClick;
        }

        private void LamTrongBang()
        {
            dgvKetQua.DataSource = null;
            dgvKetQua.Columns.Clear();
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            KhoiTaoComboBox();
            CauHinhDataGridView();
            TaiComboBoxDuLieu();

            tabMain.SelectedIndex = 0;
            HienThiSinhVien();
        }

        private void KhoiTaoComboBox()
        {
            cboGioiTinh.Items.Clear();
            cboGioiTinh.Items.Add("Nam");
            cboGioiTinh.Items.Add("Nữ");

            cboKhoaSV.Items.Clear();
            cboKhoaSV.Items.Add("Công nghệ thông tin");
            cboKhoaSV.Items.Add("Kế toán");
            cboKhoaSV.Items.Add("Quản trị kinh doanh");
            cboKhoaSV.Items.Add("Ngôn ngữ Anh");

            cboKhoaMon.Items.Clear();
            cboKhoaMon.Items.Add("Công nghệ thông tin");
            cboKhoaMon.Items.Add("Kế toán");
            cboKhoaMon.Items.Add("Quản trị kinh doanh");
            cboKhoaMon.Items.Add("Ngôn ngữ Anh");

            cboHocKy.Items.Clear();
            cboHocKy.Items.Add("Học kỳ 1");
            cboHocKy.Items.Add("Học kỳ 2");
            cboHocKy.Items.Add("Học kỳ hè");

            numTinChiTichLuy.Minimum = 0;
            numTinChiTichLuy.Maximum = 300;

            numSoTinChi.Minimum = 0;
            numSoTinChi.Maximum = 10;

            numNamHoc.Minimum = 2000;
            numNamHoc.Maximum = 2100;
            numNamHoc.Value = DateTime.Now.Year;

            numDiem.Minimum = 0;
            numDiem.Maximum = 10;
            numDiem.DecimalPlaces = 1;
            numDiem.Increment = 0.5M;
        }

        private void CauHinhDataGridView()
        {
            CauHinhMotBang(dgvDanhSach);
            CauHinhMotBang(dgvMonHoc);
            CauHinhMotBang(dgvPhanCong);
            CauHinhMotBang(dgvKetQua);
        }

        private void CauHinhMotBang(DataGridView dgv)
        {
            dgv.AutoGenerateColumns = true;
            dgv.ReadOnly = true;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.MultiSelect = false;
            dgv.AllowUserToAddRows = false;
        }

        private void TaiComboBoxDuLieu()
        {
            cboSinhVien.DataSource = null;
            cboSinhVien.DataSource = sinhVienService.LayDanhSach();
            cboSinhVien.DisplayMember = "HoTen";
            cboSinhVien.ValueMember = "MaSV";
            cboSinhVien.SelectedIndex = -1;

            cboMonHoc.DataSource = null;
            cboMonHoc.DataSource = monHocService.LayDanhSach();
            cboMonHoc.DisplayMember = "TenMon";
            cboMonHoc.ValueMember = "MaMon";
            cboMonHoc.SelectedIndex = -1;

            cboLocKhoa.Items.Clear();
            foreach (string khoa in sinhVienService.LayDanhSachKhoa())
            {
                cboLocKhoa.Items.Add(khoa);
            }
            cboLocKhoa.SelectedIndex = -1;
        }

        private void GanDuLieu(DataGridView dgv, object duLieu)
        {
            dgv.DataSource = null;
            dgv.Columns.Clear();
            dgv.AutoGenerateColumns = true;
            dgv.DataSource = duLieu;
            dgv.Refresh();
        }

        private void HienThiSinhVien()
        {
            var ds = sinhVienService.LayDanhSach()
                .Select(sv => new
                {
                    MaSV = sv.MaSV,
                    HoTen = sv.HoTen,
                    NgaySinh = sv.NgaySinh.ToString("dd/MM/yyyy"),
                    GioiTinh = sv.GioiTinh,
                    Lop = sv.Lop,
                    Khoa = sv.Khoa,
                    TinChiTL = sv.SoTinChiTichLuy
                })
                .ToList();

            GanDuLieu(dgvDanhSach, ds);
        }

        private void HienThiMonHoc()
        {
            var ds = monHocService.LayDanhSach()
                .Select(mh => new
                {
                    MaMon = mh.MaMon,
                    TenMon = mh.TenMon,
                    SoTinChi = mh.SoTinChi,
                    Khoa = mh.Khoa
                })
                .ToList();

            GanDuLieu(dgvMonHoc, ds);
        }

        private void HienThiKetQuaHocTap()
        {
            GanDuLieu(dgvPhanCong, ketQuaService.LayDanhSach());
        }

      
        private SinhVien LaySinhVienTuForm()
        {
            return new SinhVien(
                txtMaSV.Text.Trim(),
                txtHoTen.Text.Trim(),
                dtpNgaySinh.Value,
                cboGioiTinh.Text,
                txtLop.Text.Trim(),
                cboKhoaSV.Text,
                Convert.ToInt32(numTinChiTichLuy.Value)
            );
        }

        private MonHoc LayMonHocTuForm()
        {
            return new MonHoc(
                txtMaMon.Text.Trim(),
                txtTenMon.Text.Trim(),
                Convert.ToInt32(numSoTinChi.Value),
                cboKhoaMon.Text
            );
        }

        private KetQuaHocTap LayKetQuaTuForm()
        {
            KetQuaHocTap kq = new KetQuaHocTap();

            kq.MaKetQua = txtMaKetQua.Text.Trim();

            if (cboSinhVien.SelectedValue != null)
                kq.MaSV = cboSinhVien.SelectedValue.ToString();
            else
                kq.MaSV = "";

            if (cboMonHoc.SelectedValue != null)
                kq.MaMon = cboMonHoc.SelectedValue.ToString();
            else
                kq.MaMon = "";

            kq.HocKy = cboHocKy.Text;
            kq.NamHoc = Convert.ToInt32(numNamHoc.Value);
            kq.Diem = Convert.ToDouble(numDiem.Value);

            return kq;
        }

        private void btnThemSV_Click(object sender, EventArgs e)
        {
            string kq = sinhVienService.Them(LaySinhVienTuForm());
            XuLyKetQua(kq, "Thêm sinh viên thành công!");

            TaiComboBoxDuLieu();
            tabMain.SelectedIndex = 0;
            HienThiSinhVien();
        }

        private void btnSuaSV_Click(object sender, EventArgs e)
        {
            string kq = sinhVienService.Sua(LaySinhVienTuForm());
            XuLyKetQua(kq, "Sửa sinh viên thành công!");

            TaiComboBoxDuLieu();
            tabMain.SelectedIndex = 0;
            HienThiSinhVien();
        }

        private void btnXoaSV_Click(object sender, EventArgs e)
        {
            string kq = sinhVienService.Xoa(txtMaSV.Text.Trim());
            XuLyKetQua(kq, "Xóa sinh viên thành công!");

            TaiComboBoxDuLieu();
            tabMain.SelectedIndex = 0;
            HienThiSinhVien();
        }

        private void btnThemMon_Click(object sender, EventArgs e)
        {
            string kq = monHocService.Them(LayMonHocTuForm());
            XuLyKetQua(kq, "Thêm môn học thành công!");

            TaiComboBoxDuLieu();
            tabMain.SelectedIndex = 1;
            HienThiMonHoc();
        }

        private void btnSuaMon_Click(object sender, EventArgs e)
        {
            string kq = monHocService.Sua(LayMonHocTuForm());
            XuLyKetQua(kq, "Sửa môn học thành công!");

            TaiComboBoxDuLieu();
            tabMain.SelectedIndex = 1;
            HienThiMonHoc();
        }

        private void btnXoaMon_Click(object sender, EventArgs e)
        {
            string kq = monHocService.Xoa(txtMaMon.Text.Trim());
            XuLyKetQua(kq, "Xóa môn học thành công!");

            TaiComboBoxDuLieu();
            tabMain.SelectedIndex = 1;
            HienThiMonHoc();
        }

        private void btnThemDiem_Click(object sender, EventArgs e)
        {
            string kq = ketQuaService.Them(LayKetQuaTuForm());
            XuLyKetQua(kq, "Thêm điểm thành công!");

            tabMain.SelectedIndex = 2;
            HienThiKetQuaHocTap();
        }

        private void btnSuaDiem_Click(object sender, EventArgs e)
        {
            string kq = ketQuaService.Sua(LayKetQuaTuForm());
            XuLyKetQua(kq, "Sửa điểm thành công!");

            tabMain.SelectedIndex = 2;
            HienThiKetQuaHocTap();
        }

        private void btnXoaDiem_Click(object sender, EventArgs e)
        {
            string kq = ketQuaService.Xoa(txtMaKetQua.Text.Trim());
            XuLyKetQua(kq, "Xóa điểm thành công!");

            tabMain.SelectedIndex = 2;
            HienThiKetQuaHocTap();
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            string tuKhoa = txtTuKhoa.Text.Trim();

            if (tuKhoa == "")
            {
                MessageBox.Show("Vui lòng nhập mã sinh viên hoặc họ tên!");
                return;
            }

            tabMain.SelectedIndex = 3;

            var ds = sinhVienService.TimKiem(tuKhoa)
                .Select(sv => new
                {
                    MaSV = sv.MaSV,
                    HoTen = sv.HoTen,
                    NgaySinh = sv.NgaySinh.ToString("dd/MM/yyyy"),
                    GioiTinh = sv.GioiTinh,
                    Lop = sv.Lop,
                    Khoa = sv.Khoa,
                    TinChiTL = sv.SoTinChiTichLuy
                })
                .ToList();

            GanDuLieu(dgvKetQua, ds);
        }

        private void btnChiTietMonDaHoc_Click(object sender, EventArgs e)
        {
            string tuKhoa = txtTuKhoa.Text.Trim();

            if (tuKhoa == "")
            {
                MessageBox.Show("Nhập mã sinh viên hoặc họ tên để xem chi tiết môn đã học!");
                return;
            }

            tabMain.SelectedIndex = 3;

            DataTable dt = ketQuaService.LayChiTietMonDaHoc(tuKhoa);
            GanDuLieu(dgvKetQua, dt);
        }

        private void btnLoc_Click(object sender, EventArgs e)
        {
            string khoa = cboLocKhoa.Text;

            if (khoa == "")
            {
                MessageBox.Show("Vui lòng chọn khoa cần lọc!");
                return;
            }

            tabMain.SelectedIndex = 3;

            var ds = sinhVienService.LocTheoKhoa(khoa)
                .Select(sv => new
                {
                    MaSV = sv.MaSV,
                    HoTen = sv.HoTen,
                    NgaySinh = sv.NgaySinh.ToString("dd/MM/yyyy"),
                    GioiTinh = sv.GioiTinh,
                    Lop = sv.Lop,
                    Khoa = sv.Khoa,
                    TinChiTL = sv.SoTinChiTichLuy
                })
                .ToList();

            GanDuLieu(dgvKetQua, ds);
        }

        private void btnSinhVienNamThu3_Click(object sender, EventArgs e)
        {
            tabMain.SelectedIndex = 3;

            var ds = sinhVienService.LaySinhVienNamThu3()
                .Select(sv => new
                {
                    MaSV = sv.MaSV,
                    HoTen = sv.HoTen,
                    NgaySinh = sv.NgaySinh.ToString("dd/MM/yyyy"),
                    GioiTinh = sv.GioiTinh,
                    Lop = sv.Lop,
                    Khoa = sv.Khoa,
                    TinChiTL = sv.SoTinChiTichLuy
                })
                .ToList();

            GanDuLieu(dgvKetQua, ds);
        }

        private void btnSapXepTen_Click(object sender, EventArgs e)
        {
            tabMain.SelectedIndex = 3;

            var ds = sinhVienService.SapXepTangDanTheoTen()
                .Select(sv => new
                {
                    MaSV = sv.MaSV,
                    HoTen = sv.HoTen,
                    NgaySinh = sv.NgaySinh.ToString("dd/MM/yyyy"),
                    GioiTinh = sv.GioiTinh,
                    Lop = sv.Lop,
                    Khoa = sv.Khoa,
                    TinChiTL = sv.SoTinChiTichLuy
                })
                .ToList();

            GanDuLieu(dgvKetQua, ds);
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LamMoiForm();
            TaiComboBoxDuLieu();

            tabMain.SelectedIndex = 0;
            HienThiSinhVien();
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void tabMain_SelectedIndexChanged(object sender, EventArgs e)
        {
            HienThiTheoTab();
        }

        private void HienThiTheoTab()
        {
            if (tabMain.SelectedIndex == 0)
            {
                HienThiSinhVien();
            }
            else if (tabMain.SelectedIndex == 1)
            {
                HienThiMonHoc();
            }
            else if (tabMain.SelectedIndex == 2)
            {
                HienThiKetQuaHocTap();
            }
            else if (tabMain.SelectedIndex == 3)
            {
                LamTrongBang();
            }
        }

        private void dgvKetQua_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridView dgv = sender as DataGridView;

            if (dgv == null)
                return;

            DataGridViewRow row = dgv.Rows[e.RowIndex];

            if (dgv.Columns.Contains("MaSV"))
                txtMaSV.Text = row.Cells["MaSV"].Value.ToString();

            if (dgv.Columns.Contains("HoTen"))
                txtHoTen.Text = row.Cells["HoTen"].Value.ToString();

            if (dgv.Columns.Contains("NgaySinh"))
            {
                DateTime ngaySinh;
                if (DateTime.TryParse(row.Cells["NgaySinh"].Value.ToString(), out ngaySinh))
                    dtpNgaySinh.Value = ngaySinh;
            }

            if (dgv.Columns.Contains("GioiTinh"))
                cboGioiTinh.Text = row.Cells["GioiTinh"].Value.ToString();

            if (dgv.Columns.Contains("Lop"))
                txtLop.Text = row.Cells["Lop"].Value.ToString();

            if (dgv.Columns.Contains("Khoa"))
            {
                cboKhoaSV.Text = row.Cells["Khoa"].Value.ToString();
                cboKhoaMon.Text = row.Cells["Khoa"].Value.ToString();
            }

            if (dgv.Columns.Contains("TinChiTL"))
                numTinChiTichLuy.Value = Convert.ToDecimal(row.Cells["TinChiTL"].Value);

            if (dgv.Columns.Contains("MaMon"))
                txtMaMon.Text = row.Cells["MaMon"].Value.ToString();

            if (dgv.Columns.Contains("TenMon"))
                txtTenMon.Text = row.Cells["TenMon"].Value.ToString();

            if (dgv.Columns.Contains("SoTinChi"))
                numSoTinChi.Value = Convert.ToDecimal(row.Cells["SoTinChi"].Value);

            if (dgv.Columns.Contains("MaKetQua"))
                txtMaKetQua.Text = row.Cells["MaKetQua"].Value.ToString();

            if (dgv.Columns.Contains("HocKy"))
                cboHocKy.Text = row.Cells["HocKy"].Value.ToString();

            if (dgv.Columns.Contains("NamHoc"))
                numNamHoc.Value = Convert.ToDecimal(row.Cells["NamHoc"].Value);

            if (dgv.Columns.Contains("Diem"))
                numDiem.Value = Convert.ToDecimal(row.Cells["Diem"].Value);
        }

        private void XuLyKetQua(string ketQua, string thongBaoThanhCong)
        {
            if (ketQua == "OK")
            {
                MessageBox.Show(thongBaoThanhCong);
                LamMoiForm();
            }
            else
            {
                MessageBox.Show(ketQua);
            }
        }

        private void LamMoiForm()
        {
            txtMaSV.Clear();
            txtHoTen.Clear();
            txtLop.Clear();
            txtMaMon.Clear();
            txtTenMon.Clear();
            txtMaKetQua.Clear();
            txtTuKhoa.Clear();

            dtpNgaySinh.Value = DateTime.Now;

            cboGioiTinh.SelectedIndex = -1;
            cboKhoaSV.SelectedIndex = -1;
            cboKhoaMon.SelectedIndex = -1;
            cboSinhVien.SelectedIndex = -1;
            cboMonHoc.SelectedIndex = -1;
            cboHocKy.SelectedIndex = -1;
            cboLocKhoa.SelectedIndex = -1;

            numTinChiTichLuy.Value = 0;
            numSoTinChi.Value = 0;
            numNamHoc.Value = DateTime.Now.Year;
            numDiem.Value = 0;
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void tabPhanCong_Click(object sender, EventArgs e)
        {

        }

        private void numNamHoc_ValueChanged(object sender, EventArgs e)
        {

        }
    }
}