namespace QuanLySv_DestopApp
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
            this.lblThongke = new System.Windows.Forms.ToolStripStatusLabel();
            this.lbxSinhVien = new System.Windows.Forms.ListBox();
            this.bsSinhVien = new System.Windows.Forms.BindingSource(this.components);
            this.txtChiTietSinhVien = new System.Windows.Forms.TextBox();
            this.toolStrip1.SuspendLayout();
            this.statusStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.bsSinhVien)).BeginInit();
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
            this.toolStrip1.Size = new System.Drawing.Size(651, 27);
            this.toolStrip1.TabIndex = 0;
            this.toolStrip1.Text = "toolStrip1";
            // 
            // btnNapDanhSach
            // 
            this.btnNapDanhSach.Image = ((System.Drawing.Image)(resources.GetObject("btnNapDanhSach.Image")));
            this.btnNapDanhSach.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnNapDanhSach.Name = "btnNapDanhSach";
            this.btnNapDanhSach.Size = new System.Drawing.Size(135, 24);
            this.btnNapDanhSach.Text = "Nạp danh sách ";
            // 
            // btnTaoMoi
            // 
            this.btnTaoMoi.Image = ((System.Drawing.Image)(resources.GetObject("btnTaoMoi.Image")));
            this.btnTaoMoi.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnTaoMoi.Name = "btnTaoMoi";
            this.btnTaoMoi.Size = new System.Drawing.Size(88, 24);
            this.btnTaoMoi.Text = "Tạo mới";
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
            this.btnXoa.Text = "Xóa";
            // 
            // statusStrip1
            // 
            this.statusStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.lblThongke});
            this.statusStrip1.Location = new System.Drawing.Point(0, 394);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(651, 26);
            this.statusStrip1.TabIndex = 1;
            this.statusStrip1.Text = "statusStrip1";
            // 
            // lblThongke
            // 
            this.lblThongke.Name = "lblThongke";
            this.lblThongke.Size = new System.Drawing.Size(153, 20);
            this.lblThongke.Text = "Danh sách có {0} sinh ";
            // 
            // lbxSinhVien
            // 
            this.lbxSinhVien.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.lbxSinhVien.FormattingEnabled = true;
            this.lbxSinhVien.ItemHeight = 16;
            this.lbxSinhVien.Location = new System.Drawing.Point(26, 51);
            this.lbxSinhVien.Name = "lbxSinhVien";
            this.lbxSinhVien.Size = new System.Drawing.Size(244, 308);
            this.lbxSinhVien.TabIndex = 3;
            // 
            // txtChiTietSinhVien
            // 
            this.txtChiTietSinhVien.Location = new System.Drawing.Point(295, 51);
            this.txtChiTietSinhVien.Multiline = true;
            this.txtChiTietSinhVien.Name = "txtChiTietSinhVien";
            this.txtChiTietSinhVien.Size = new System.Drawing.Size(198, 83);
            this.txtChiTietSinhVien.TabIndex = 4;
            // 
            // FormSinhVien_List
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(651, 420);
            this.Controls.Add(this.txtChiTietSinhVien);
            this.Controls.Add(this.lbxSinhVien);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.toolStrip1);
            this.Name = "FormSinhVien_List";
            this.Text = "Quản lý sinh viên";
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.bsSinhVien)).EndInit();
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
        private System.Windows.Forms.ToolStripStatusLabel lblThongke;
        private System.Windows.Forms.ListBox lbxSinhVien;
        private System.Windows.Forms.BindingSource bsSinhVien;
        private System.Windows.Forms.TextBox txtChiTietSinhVien;
    }
}

