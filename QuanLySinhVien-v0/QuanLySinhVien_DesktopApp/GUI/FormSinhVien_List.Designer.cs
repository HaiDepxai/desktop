namespace QuanLySinhVien_DesktopApp
{
    partial class FormSinhVien_List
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormSinhVien_List));
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.btnNapDanhSach = new System.Windows.Forms.ToolStripButton();
            this.btnTaoMoi = new System.Windows.Forms.ToolStripButton();
            this.btnChinhSua = new System.Windows.Forms.ToolStripButton();
            this.btnXoa = new System.Windows.Forms.ToolStripButton();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.lblThongKe = new System.Windows.Forms.ToolStripStatusLabel();
            this.lbxSinhVien = new System.Windows.Forms.ListBox();
            this.txtChiTietSinhVien = new System.Windows.Forms.TextBox();
            this.bsSinhVien = new System.Windows.Forms.BindingSource(this.components);
            this.gridSinhVien = new System.Windows.Forms.DataGridView();
            this.colMaSinhVien = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHoTen = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colGioiTinhNam = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.toolStrip1.SuspendLayout();
            this.statusStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.bsSinhVien)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridSinhVien)).BeginInit();
            this.SuspendLayout();
            // 
            // toolStrip1
            // 
            this.toolStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.btnNapDanhSach,
            this.btnTaoMoi,
            this.btnChinhSua,
            this.btnXoa});
            this.toolStrip1.Location = new System.Drawing.Point(0, 0);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Size = new System.Drawing.Size(931, 31);
            this.toolStrip1.TabIndex = 0;
            this.toolStrip1.Text = "toolStrip1";
            // 
            // btnNapDanhSach
            // 
            this.btnNapDanhSach.Image = ((System.Drawing.Image)(resources.GetObject("btnNapDanhSach.Image")));
            this.btnNapDanhSach.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnNapDanhSach.Name = "btnNapDanhSach";
            this.btnNapDanhSach.Size = new System.Drawing.Size(131, 28);
            this.btnNapDanhSach.Text = "Nạp danh sách";
            this.btnNapDanhSach.Click += new System.EventHandler(this.btnNapDanhSach_Click);
            // 
            // btnTaoMoi
            // 
            this.btnTaoMoi.Image = ((System.Drawing.Image)(resources.GetObject("btnTaoMoi.Image")));
            this.btnTaoMoi.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnTaoMoi.Name = "btnTaoMoi";
            this.btnTaoMoi.Size = new System.Drawing.Size(88, 24);
            this.btnTaoMoi.Text = "Tạo mới";
            this.btnTaoMoi.Click += new System.EventHandler(this.btnTaoMoi_Click);
            // 
            // btnChinhSua
            // 
            this.btnChinhSua.Image = ((System.Drawing.Image)(resources.GetObject("btnChinhSua.Image")));
            this.btnChinhSua.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnChinhSua.Name = "btnChinhSua";
            this.btnChinhSua.Size = new System.Drawing.Size(97, 24);
            this.btnChinhSua.Text = "Chỉnh sửa";
            // 
            // btnXoa
            // 
            this.btnXoa.Image = ((System.Drawing.Image)(resources.GetObject("btnXoa.Image")));
            this.btnXoa.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(59, 24);
            this.btnXoa.Text = "Xoá";
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            // 
            // statusStrip1
            // 
            this.statusStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.lblThongKe});
            this.statusStrip1.Location = new System.Drawing.Point(0, 454);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Padding = new System.Windows.Forms.Padding(1, 0, 19, 0);
            this.statusStrip1.Size = new System.Drawing.Size(931, 26);
            this.statusStrip1.TabIndex = 1;
            this.statusStrip1.Text = "statusStrip1";
            // 
            // lblThongKe
            // 
            this.lblThongKe.Name = "lblThongKe";
            this.lblThongKe.Size = new System.Drawing.Size(180, 20);
            this.lblThongKe.Text = "Danh sách có {0} sinh viên";
            // 
            // lbxSinhVien
            // 
            this.lbxSinhVien.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.lbxSinhVien.FormattingEnabled = true;
            this.lbxSinhVien.IntegralHeight = false;
            this.lbxSinhVien.ItemHeight = 16;
            this.lbxSinhVien.Location = new System.Drawing.Point(525, 165);
            this.lbxSinhVien.Margin = new System.Windows.Forms.Padding(4);
            this.lbxSinhVien.Name = "lbxSinhVien";
            this.lbxSinhVien.Size = new System.Drawing.Size(315, 243);
            this.lbxSinhVien.TabIndex = 2;
            // 
            // txtChiTietSinhVien
            // 
            this.txtChiTietSinhVien.Location = new System.Drawing.Point(515, 34);
            this.txtChiTietSinhVien.Margin = new System.Windows.Forms.Padding(4);
            this.txtChiTietSinhVien.Multiline = true;
            this.txtChiTietSinhVien.Name = "txtChiTietSinhVien";
            this.txtChiTietSinhVien.Size = new System.Drawing.Size(325, 83);
            this.txtChiTietSinhVien.TabIndex = 3;
            // 
            // bsSinhVien
            // 
            this.bsSinhVien.CurrentChanged += new System.EventHandler(this.bsSinhVien_CurrentChanged);
            // 
            // gridSinhVien
            // 
            this.gridSinhVien.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridSinhVien.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colMaSinhVien,
            this.colHoTen,
            this.colGioiTinhNam});
            this.gridSinhVien.Location = new System.Drawing.Point(23, 34);
            this.gridSinhVien.Name = "gridSinhVien";
            this.gridSinhVien.RowHeadersWidth = 51;
            this.gridSinhVien.RowTemplate.Height = 24;
            this.gridSinhVien.Size = new System.Drawing.Size(387, 385);
            this.gridSinhVien.TabIndex = 4;
            this.gridSinhVien.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.gridSinhVien_CellContentClick);
            // 
            // colMaSinhVien
            // 
            this.colMaSinhVien.DataPropertyName = "MaSinhVien";
            this.colMaSinhVien.HeaderText = "Mã Sinh Viên";
            this.colMaSinhVien.MinimumWidth = 6;
            this.colMaSinhVien.Name = "colMaSinhVien";
            this.colMaSinhVien.Width = 111;
            // 
            // colHoTen
            // 
            this.colHoTen.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.colHoTen.DataPropertyName = "HoTen";
            this.colHoTen.HeaderText = "Họ Tên";
            this.colHoTen.MinimumWidth = 6;
            this.colHoTen.Name = "colHoTen";
            this.colHoTen.Width = 112;
            // 
            // colGioiTinhNam
            // 
            this.colGioiTinhNam.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.colGioiTinhNam.DataPropertyName = "GioiTinhNam";
            this.colGioiTinhNam.HeaderText = "GT";
            this.colGioiTinhNam.MinimumWidth = 6;
            this.colGioiTinhNam.Name = "colGioiTinhNam";
            this.colGioiTinhNam.Width = 111;
            // 
            // FormSinhVien_List
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(931, 480);
            this.Controls.Add(this.gridSinhVien);
            this.Controls.Add(this.txtChiTietSinhVien);
            this.Controls.Add(this.lbxSinhVien);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.toolStrip1);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "FormSinhVien_List";
            this.Text = "Quản lý sinh viên";
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.bsSinhVien)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridSinhVien)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripButton btnNapDanhSach;
        private System.Windows.Forms.ToolStripButton btnTaoMoi;
        private System.Windows.Forms.ToolStripButton btnChinhSua;
        private System.Windows.Forms.ToolStripButton btnXoa;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel lblThongKe;
        private System.Windows.Forms.ListBox lbxSinhVien;
        private System.Windows.Forms.BindingSource bsSinhVien;
        private System.Windows.Forms.TextBox txtChiTietSinhVien;
        private System.Windows.Forms.DataGridView gridSinhVien;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMaSinhVien;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHoTen;
        private System.Windows.Forms.DataGridViewCheckBoxColumn colGioiTinhNam;
    }
}

