namespace quan_ly_honda
{
    partial class frmLoaiXe
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnlHeader = new System.Windows.Forms.FlowLayoutPanel();
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.grpThongTinLX = new System.Windows.Forms.GroupBox();
            this.txtMoTa = new System.Windows.Forms.TextBox();
            this.lblMoTa = new System.Windows.Forms.Label();
            this.cboXuatXu = new System.Windows.Forms.ComboBox();
            this.lblXuatXu = new System.Windows.Forms.Label();
            this.cboHopSo = new System.Windows.Forms.ComboBox();
            this.lblHopSo = new System.Windows.Forms.Label();
            this.txtPhanKhoi = new System.Windows.Forms.TextBox();
            this.lblPhanKhoi = new System.Windows.Forms.Label();
            this.txtTenLoaiXe = new System.Windows.Forms.TextBox();
            this.cboNhaSanXuat = new System.Windows.Forms.ComboBox();
            this.cboDongXe = new System.Windows.Forms.ComboBox();
            this.txtMaLoaiXe = new System.Windows.Forms.TextBox();
            this.lblDongXe = new System.Windows.Forms.Label();
            this.lblNhaSanXuat = new System.Windows.Forms.Label();
            this.lblTenLoaiXe = new System.Windows.Forms.Label();
            this.lblMaLX = new System.Windows.Forms.Label();
            this.grpDanhSach = new System.Windows.Forms.GroupBox();
            this.txtTimKiem = new System.Windows.Forms.TextBox();
            this.lblTimKiem = new System.Windows.Forms.Label();
            this.dgvLoaiXe = new System.Windows.Forms.DataGridView();
            this.colSTT = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMaLoaiXe = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTenLoaiXe = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDongXe = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNhaSX = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPhanKhoi = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHopSo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMoTa = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnThem = new System.Windows.Forms.Button();
            this.btnSua = new System.Windows.Forms.Button();
            this.btnXoa = new System.Windows.Forms.Button();
            this.btnLamMoi = new System.Windows.Forms.Button();
            this.pnlHeader.SuspendLayout();
            this.grpThongTinLX.SuspendLayout();
            this.grpDanhSach.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLoaiXe)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(196)))), ((int)(((byte)(22)))), ((int)(((byte)(28)))));
            this.pnlHeader.Controls.Add(this.lblTieuDe);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1258, 60);
            this.pnlHeader.TabIndex = 1;
            // 
            // lblTieuDe
            // 
            this.lblTieuDe.AutoSize = true;
            this.lblTieuDe.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTieuDe.Font = new System.Drawing.Font("Segoe UI", 19.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTieuDe.ForeColor = System.Drawing.Color.White;
            this.lblTieuDe.Location = new System.Drawing.Point(3, 0);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Size = new System.Drawing.Size(354, 54);
            this.lblTieuDe.TabIndex = 0;
            this.lblTieuDe.Text = "QUẢN LÝ LOẠI XE";
            this.lblTieuDe.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // grpThongTinLX
            // 
            this.grpThongTinLX.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpThongTinLX.Controls.Add(this.btnLamMoi);
            this.grpThongTinLX.Controls.Add(this.txtMoTa);
            this.grpThongTinLX.Controls.Add(this.lblMoTa);
            this.grpThongTinLX.Controls.Add(this.btnXoa);
            this.grpThongTinLX.Controls.Add(this.cboXuatXu);
            this.grpThongTinLX.Controls.Add(this.btnSua);
            this.grpThongTinLX.Controls.Add(this.btnThem);
            this.grpThongTinLX.Controls.Add(this.lblXuatXu);
            this.grpThongTinLX.Controls.Add(this.cboHopSo);
            this.grpThongTinLX.Controls.Add(this.lblHopSo);
            this.grpThongTinLX.Controls.Add(this.txtPhanKhoi);
            this.grpThongTinLX.Controls.Add(this.lblPhanKhoi);
            this.grpThongTinLX.Controls.Add(this.txtTenLoaiXe);
            this.grpThongTinLX.Controls.Add(this.cboNhaSanXuat);
            this.grpThongTinLX.Controls.Add(this.cboDongXe);
            this.grpThongTinLX.Controls.Add(this.txtMaLoaiXe);
            this.grpThongTinLX.Controls.Add(this.lblDongXe);
            this.grpThongTinLX.Controls.Add(this.lblNhaSanXuat);
            this.grpThongTinLX.Controls.Add(this.lblTenLoaiXe);
            this.grpThongTinLX.Controls.Add(this.lblMaLX);
            this.grpThongTinLX.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpThongTinLX.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(196)))), ((int)(((byte)(22)))), ((int)(((byte)(28)))));
            this.grpThongTinLX.Location = new System.Drawing.Point(12, 66);
            this.grpThongTinLX.Name = "grpThongTinLX";
            this.grpThongTinLX.Size = new System.Drawing.Size(1029, 229);
            this.grpThongTinLX.TabIndex = 2;
            this.grpThongTinLX.TabStop = false;
            this.grpThongTinLX.Text = "Thông tin loại xe";
            // 
            // txtMoTa
            // 
            this.txtMoTa.Location = new System.Drawing.Point(443, 74);
            this.txtMoTa.Name = "txtMoTa";
            this.txtMoTa.Size = new System.Drawing.Size(327, 31);
            this.txtMoTa.TabIndex = 19;
            // 
            // lblMoTa
            // 
            this.lblMoTa.AutoSize = true;
            this.lblMoTa.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMoTa.ForeColor = System.Drawing.Color.Black;
            this.lblMoTa.Location = new System.Drawing.Point(374, 80);
            this.lblMoTa.Name = "lblMoTa";
            this.lblMoTa.Size = new System.Drawing.Size(63, 25);
            this.lblMoTa.TabIndex = 18;
            this.lblMoTa.Text = "Mô tả:";
            // 
            // cboXuatXu
            // 
            this.cboXuatXu.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboXuatXu.FormattingEnabled = true;
            this.cboXuatXu.Location = new System.Drawing.Point(609, 127);
            this.cboXuatXu.Name = "cboXuatXu";
            this.cboXuatXu.Size = new System.Drawing.Size(161, 33);
            this.cboXuatXu.TabIndex = 17;
            // 
            // lblXuatXu
            // 
            this.lblXuatXu.AutoSize = true;
            this.lblXuatXu.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblXuatXu.ForeColor = System.Drawing.Color.Black;
            this.lblXuatXu.Location = new System.Drawing.Point(527, 135);
            this.lblXuatXu.Name = "lblXuatXu";
            this.lblXuatXu.Size = new System.Drawing.Size(76, 25);
            this.lblXuatXu.TabIndex = 16;
            this.lblXuatXu.Text = "Xuất xứ:";
            // 
            // cboHopSo
            // 
            this.cboHopSo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboHopSo.FormattingEnabled = true;
            this.cboHopSo.Location = new System.Drawing.Point(335, 129);
            this.cboHopSo.Name = "cboHopSo";
            this.cboHopSo.Size = new System.Drawing.Size(164, 33);
            this.cboHopSo.TabIndex = 15;
            // 
            // lblHopSo
            // 
            this.lblHopSo.AutoSize = true;
            this.lblHopSo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHopSo.ForeColor = System.Drawing.Color.Black;
            this.lblHopSo.Location = new System.Drawing.Point(254, 129);
            this.lblHopSo.Name = "lblHopSo";
            this.lblHopSo.Size = new System.Drawing.Size(75, 25);
            this.lblHopSo.TabIndex = 14;
            this.lblHopSo.Text = "Hộp số:";
            // 
            // txtPhanKhoi
            // 
            this.txtPhanKhoi.Location = new System.Drawing.Point(110, 129);
            this.txtPhanKhoi.Name = "txtPhanKhoi";
            this.txtPhanKhoi.Size = new System.Drawing.Size(122, 31);
            this.txtPhanKhoi.TabIndex = 13;
            // 
            // lblPhanKhoi
            // 
            this.lblPhanKhoi.AutoSize = true;
            this.lblPhanKhoi.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPhanKhoi.ForeColor = System.Drawing.Color.Black;
            this.lblPhanKhoi.Location = new System.Drawing.Point(15, 129);
            this.lblPhanKhoi.Name = "lblPhanKhoi";
            this.lblPhanKhoi.Size = new System.Drawing.Size(94, 25);
            this.lblPhanKhoi.TabIndex = 12;
            this.lblPhanKhoi.Text = "Phân khối:";
            // 
            // txtTenLoaiXe
            // 
            this.txtTenLoaiXe.Location = new System.Drawing.Point(434, 29);
            this.txtTenLoaiXe.Name = "txtTenLoaiXe";
            this.txtTenLoaiXe.Size = new System.Drawing.Size(200, 31);
            this.txtTenLoaiXe.TabIndex = 6;
            // 
            // cboNhaSanXuat
            // 
            this.cboNhaSanXuat.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboNhaSanXuat.FormattingEnabled = true;
            this.cboNhaSanXuat.Location = new System.Drawing.Point(110, 75);
            this.cboNhaSanXuat.Name = "cboNhaSanXuat";
            this.cboNhaSanXuat.Size = new System.Drawing.Size(219, 33);
            this.cboNhaSanXuat.TabIndex = 9;
            // 
            // cboDongXe
            // 
            this.cboDongXe.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboDongXe.FormattingEnabled = true;
            this.cboDongXe.Location = new System.Drawing.Point(730, 30);
            this.cboDongXe.Name = "cboDongXe";
            this.cboDongXe.Size = new System.Drawing.Size(187, 33);
            this.cboDongXe.TabIndex = 8;
            // 
            // txtMaLoaiXe
            // 
            this.txtMaLoaiXe.Location = new System.Drawing.Point(110, 30);
            this.txtMaLoaiXe.Name = "txtMaLoaiXe";
            this.txtMaLoaiXe.Size = new System.Drawing.Size(200, 31);
            this.txtMaLoaiXe.TabIndex = 6;
            // 
            // lblDongXe
            // 
            this.lblDongXe.AutoSize = true;
            this.lblDongXe.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDongXe.ForeColor = System.Drawing.Color.Black;
            this.lblDongXe.Location = new System.Drawing.Point(650, 35);
            this.lblDongXe.Name = "lblDongXe";
            this.lblDongXe.Size = new System.Drawing.Size(83, 25);
            this.lblDongXe.TabIndex = 4;
            this.lblDongXe.Text = "Dòng xe:";
            // 
            // lblNhaSanXuat
            // 
            this.lblNhaSanXuat.AutoSize = true;
            this.lblNhaSanXuat.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNhaSanXuat.ForeColor = System.Drawing.Color.Black;
            this.lblNhaSanXuat.Location = new System.Drawing.Point(15, 80);
            this.lblNhaSanXuat.Name = "lblNhaSanXuat";
            this.lblNhaSanXuat.Size = new System.Drawing.Size(118, 25);
            this.lblNhaSanXuat.TabIndex = 2;
            this.lblNhaSanXuat.Text = "Nhà sản xuất:";
            // 
            // lblTenLoaiXe
            // 
            this.lblTenLoaiXe.AutoSize = true;
            this.lblTenLoaiXe.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTenLoaiXe.ForeColor = System.Drawing.Color.Black;
            this.lblTenLoaiXe.Location = new System.Drawing.Point(340, 35);
            this.lblTenLoaiXe.Name = "lblTenLoaiXe";
            this.lblTenLoaiXe.Size = new System.Drawing.Size(97, 25);
            this.lblTenLoaiXe.TabIndex = 1;
            this.lblTenLoaiXe.Text = "Tên loại xe:";
            // 
            // lblMaLX
            // 
            this.lblMaLX.AutoSize = true;
            this.lblMaLX.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMaLX.ForeColor = System.Drawing.Color.Black;
            this.lblMaLX.Location = new System.Drawing.Point(15, 35);
            this.lblMaLX.Name = "lblMaLX";
            this.lblMaLX.Size = new System.Drawing.Size(96, 25);
            this.lblMaLX.TabIndex = 0;
            this.lblMaLX.Text = "Mã loại xe:";
            // 
            // grpDanhSach
            // 
            this.grpDanhSach.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpDanhSach.Controls.Add(this.txtTimKiem);
            this.grpDanhSach.Controls.Add(this.lblTimKiem);
            this.grpDanhSach.Controls.Add(this.dgvLoaiXe);
            this.grpDanhSach.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpDanhSach.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(196)))), ((int)(((byte)(22)))), ((int)(((byte)(28)))));
            this.grpDanhSach.Location = new System.Drawing.Point(12, 301);
            this.grpDanhSach.Name = "grpDanhSach";
            this.grpDanhSach.Size = new System.Drawing.Size(1197, 306);
            this.grpDanhSach.TabIndex = 4;
            this.grpDanhSach.TabStop = false;
            this.grpDanhSach.Text = "Danh sách loại xe";
            // 
            // txtTimKiem
            // 
            this.txtTimKiem.Location = new System.Drawing.Point(845, 14);
            this.txtTimKiem.Name = "txtTimKiem";
            this.txtTimKiem.Size = new System.Drawing.Size(118, 31);
            this.txtTimKiem.TabIndex = 2;
            this.txtTimKiem.TextChanged += new System.EventHandler(this.txtTimKiem_TextChanged);
            // 
            // lblTimKiem
            // 
            this.lblTimKiem.AutoSize = true;
            this.lblTimKiem.Location = new System.Drawing.Point(754, 17);
            this.lblTimKiem.Name = "lblTimKiem";
            this.lblTimKiem.Size = new System.Drawing.Size(95, 25);
            this.lblTimKiem.TabIndex = 1;
            this.lblTimKiem.Text = "Tìm kiếm:";
            // 
            // dgvLoaiXe
            // 
            this.dgvLoaiXe.AllowUserToAddRows = false;
            this.dgvLoaiXe.AllowUserToDeleteRows = false;
            this.dgvLoaiXe.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvLoaiXe.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvLoaiXe.BackgroundColor = System.Drawing.Color.White;
            dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle7.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(196)))), ((int)(((byte)(22)))), ((int)(((byte)(28)))));
            dataGridViewCellStyle7.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle7.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle7.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle7.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle7.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvLoaiXe.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle7;
            this.dgvLoaiXe.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvLoaiXe.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colSTT,
            this.colMaLoaiXe,
            this.colTenLoaiXe,
            this.colDongXe,
            this.colNhaSX,
            this.colPhanKhoi,
            this.colHopSo,
            this.colMoTa});
            this.dgvLoaiXe.EnableHeadersVisualStyles = false;
            this.dgvLoaiXe.Location = new System.Drawing.Point(3, 54);
            this.dgvLoaiXe.MultiSelect = false;
            this.dgvLoaiXe.Name = "dgvLoaiXe";
            this.dgvLoaiXe.ReadOnly = true;
            this.dgvLoaiXe.RowHeadersVisible = false;
            this.dgvLoaiXe.RowHeadersWidth = 82;
            this.dgvLoaiXe.RowTemplate.Height = 33;
            this.dgvLoaiXe.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvLoaiXe.Size = new System.Drawing.Size(1113, 246);
            this.dgvLoaiXe.TabIndex = 0;
            this.dgvLoaiXe.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvLoaiXe_CellClick);
            this.dgvLoaiXe.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvChiTiet_CellContentClick);
            this.dgvLoaiXe.SelectionChanged += new System.EventHandler(this.dgvLoaiXe_SelectionChanged);
            // 
            // colSTT
            // 
            this.colSTT.HeaderText = "STT";
            this.colSTT.MinimumWidth = 10;
            this.colSTT.Name = "colSTT";
            this.colSTT.ReadOnly = true;
            // 
            // colMaLoaiXe
            // 
            this.colMaLoaiXe.HeaderText = "Mã loại xe";
            this.colMaLoaiXe.MinimumWidth = 10;
            this.colMaLoaiXe.Name = "colMaLoaiXe";
            this.colMaLoaiXe.ReadOnly = true;
            // 
            // colTenLoaiXe
            // 
            this.colTenLoaiXe.HeaderText = "Tên loại xe";
            this.colTenLoaiXe.MinimumWidth = 10;
            this.colTenLoaiXe.Name = "colTenLoaiXe";
            this.colTenLoaiXe.ReadOnly = true;
            // 
            // colDongXe
            // 
            this.colDongXe.HeaderText = "Dòng xe";
            this.colDongXe.MinimumWidth = 10;
            this.colDongXe.Name = "colDongXe";
            this.colDongXe.ReadOnly = true;
            // 
            // colNhaSX
            // 
            this.colNhaSX.HeaderText = "Nhà sản xuất";
            this.colNhaSX.MinimumWidth = 10;
            this.colNhaSX.Name = "colNhaSX";
            this.colNhaSX.ReadOnly = true;
            // 
            // colPhanKhoi
            // 
            this.colPhanKhoi.HeaderText = "Phân khối";
            this.colPhanKhoi.MinimumWidth = 10;
            this.colPhanKhoi.Name = "colPhanKhoi";
            this.colPhanKhoi.ReadOnly = true;
            // 
            // colHopSo
            // 
            this.colHopSo.HeaderText = "Hộp số";
            this.colHopSo.MinimumWidth = 10;
            this.colHopSo.Name = "colHopSo";
            this.colHopSo.ReadOnly = true;
            // 
            // colMoTa
            // 
            this.colMoTa.HeaderText = "Mô tả";
            this.colMoTa.MinimumWidth = 8;
            this.colMoTa.Name = "colMoTa";
            this.colMoTa.ReadOnly = true;
            // 
            // btnThem
            // 
            this.btnThem.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnThem.ForeColor = System.Drawing.Color.DarkRed;
            this.btnThem.Location = new System.Drawing.Point(231, 180);
            this.btnThem.Name = "btnThem";
            this.btnThem.Size = new System.Drawing.Size(126, 40);
            this.btnThem.TabIndex = 6;
            this.btnThem.Text = "Thêm mới";
            this.btnThem.UseVisualStyleBackColor = true;
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);
            // 
            // btnSua
            // 
            this.btnSua.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSua.ForeColor = System.Drawing.Color.DarkRed;
            this.btnSua.Location = new System.Drawing.Point(390, 180);
            this.btnSua.Name = "btnSua";
            this.btnSua.Size = new System.Drawing.Size(118, 40);
            this.btnSua.TabIndex = 7;
            this.btnSua.Text = "Sửa";
            this.btnSua.UseVisualStyleBackColor = true;
            this.btnSua.Click += new System.EventHandler(this.btnSua_Click);
            // 
            // btnXoa
            // 
            this.btnXoa.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnXoa.ForeColor = System.Drawing.Color.DarkRed;
            this.btnXoa.Location = new System.Drawing.Point(543, 180);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(126, 42);
            this.btnXoa.TabIndex = 8;
            this.btnXoa.Text = "Xóa";
            this.btnXoa.UseVisualStyleBackColor = true;
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            // 
            // btnLamMoi
            // 
            this.btnLamMoi.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnLamMoi.ForeColor = System.Drawing.Color.DarkRed;
            this.btnLamMoi.Location = new System.Drawing.Point(699, 180);
            this.btnLamMoi.Name = "btnLamMoi";
            this.btnLamMoi.Size = new System.Drawing.Size(126, 43);
            this.btnLamMoi.TabIndex = 9;
            this.btnLamMoi.Text = "Làm mới";
            this.btnLamMoi.UseVisualStyleBackColor = true;
            this.btnLamMoi.Click += new System.EventHandler(this.btnLamMoi_Click);
            // 
            // frmLoaiXe
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1258, 639);
            this.Controls.Add(this.grpDanhSach);
            this.Controls.Add(this.grpThongTinLX);
            this.Controls.Add(this.pnlHeader);
            this.ForeColor = System.Drawing.Color.DarkRed;
            this.Name = "frmLoaiXe";
            this.Text = "frmLoaiXe";
            this.Load += new System.EventHandler(this.frmLoaiXe_Load);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.grpThongTinLX.ResumeLayout(false);
            this.grpThongTinLX.PerformLayout();
            this.grpDanhSach.ResumeLayout(false);
            this.grpDanhSach.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLoaiXe)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.FlowLayoutPanel pnlHeader;
        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.GroupBox grpThongTinLX;
        private System.Windows.Forms.ComboBox cboNhaSanXuat;
        private System.Windows.Forms.ComboBox cboDongXe;
        private System.Windows.Forms.TextBox txtMaLoaiXe;
        private System.Windows.Forms.Label lblDongXe;
        private System.Windows.Forms.Label lblNhaSanXuat;
        private System.Windows.Forms.Label lblTenLoaiXe;
        private System.Windows.Forms.Label lblMaLX;
        private System.Windows.Forms.TextBox txtTenLoaiXe;
        private System.Windows.Forms.ComboBox cboXuatXu;
        private System.Windows.Forms.Label lblXuatXu;
        private System.Windows.Forms.ComboBox cboHopSo;
        private System.Windows.Forms.Label lblHopSo;
        private System.Windows.Forms.TextBox txtPhanKhoi;
        private System.Windows.Forms.Label lblPhanKhoi;
        private System.Windows.Forms.TextBox txtMoTa;
        private System.Windows.Forms.Label lblMoTa;
        private System.Windows.Forms.GroupBox grpDanhSach;
        private System.Windows.Forms.DataGridView dgvLoaiXe;
        private System.Windows.Forms.Label lblTimKiem;
        private System.Windows.Forms.TextBox txtTimKiem;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.Button btnLamMoi;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSTT;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMaLoaiXe;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTenLoaiXe;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDongXe;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNhaSX;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPhanKhoi;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHopSo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMoTa;
    }
}