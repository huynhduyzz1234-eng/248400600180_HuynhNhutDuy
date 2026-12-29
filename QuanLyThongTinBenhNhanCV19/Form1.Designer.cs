namespace QuanLyThongTinBenhNhanCV19
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            textBox3 = new TextBox();
            cboTinhTrang = new ComboBox();
            cboLayNhiemTu = new ComboBox();
            label5 = new Label();
            btnCapNhat = new Button();
            btnThoat = new Button();
            sqlCommand1 = new Microsoft.Data.SqlClient.SqlCommand();
            dgvBenhNhan = new DataGridView();
            lblTieuDe = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvBenhNhan).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(41, 59);
            label1.Name = "label1";
            label1.Size = new Size(54, 20);
            label1.TabIndex = 0;
            label1.Text = "Mã BN";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(41, 122);
            label2.Name = "label2";
            label2.Size = new Size(56, 20);
            label2.TabIndex = 0;
            label2.Text = "Tên BN";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(41, 195);
            label3.Name = "label3";
            label3.Size = new Size(78, 20);
            label3.TabIndex = 0;
            label3.Text = "Tình Trạng";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(41, 248);
            label4.Name = "label4";
            label4.Size = new Size(60, 20);
            label4.TabIndex = 0;
            label4.Text = "Ghi Chú";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(123, 59);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(153, 27);
            textBox1.TabIndex = 2;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(123, 119);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(153, 27);
            textBox2.TabIndex = 2;
            // 
            // textBox3
            // 
            textBox3.Location = new Point(125, 248);
            textBox3.Multiline = true;
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(240, 156);
            textBox3.TabIndex = 2;
            textBox3.TextChanged += textBox3_TextChanged;
            // 
            // cboTinhTrang
            // 
            cboTinhTrang.FormattingEnabled = true;
            cboTinhTrang.Location = new Point(125, 195);
            cboTinhTrang.Name = "cboTinhTrang";
            cboTinhTrang.Size = new Size(151, 28);
            cboTinhTrang.TabIndex = 3;
            // 
            // cboLayNhiemTu
            // 
            cboLayNhiemTu.FormattingEnabled = true;
            cboLayNhiemTu.Location = new Point(140, 410);
            cboLayNhiemTu.Name = "cboLayNhiemTu";
            cboLayNhiemTu.Size = new Size(151, 28);
            cboLayNhiemTu.TabIndex = 3;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(19, 413);
            label5.Name = "label5";
            label5.Size = new Size(100, 20);
            label5.TabIndex = 0;
            label5.Text = "Lây Nhiễm Từ";
            // 
            // btnCapNhat
            // 
            btnCapNhat.Location = new Point(137, 461);
            btnCapNhat.Name = "btnCapNhat";
            btnCapNhat.Size = new Size(94, 29);
            btnCapNhat.TabIndex = 5;
            btnCapNhat.Text = "Cập Nhật";
            btnCapNhat.UseVisualStyleBackColor = true;
            // 
            // btnThoat
            // 
            btnThoat.Location = new Point(257, 461);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(94, 29);
            btnThoat.TabIndex = 5;
            btnThoat.Text = "Thoát";
            btnThoat.UseVisualStyleBackColor = true;
            // 
            // sqlCommand1
            // 
            sqlCommand1.CommandTimeout = 30;
            sqlCommand1.EnableOptimizedParameterBinding = false;
            // 
            // dgvBenhNhan
            // 
            dgvBenhNhan.AllowUserToAddRows = false;
            dgvBenhNhan.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBenhNhan.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvBenhNhan.Location = new Point(398, 59);
            dgvBenhNhan.Name = "dgvBenhNhan";
            dgvBenhNhan.ReadOnly = true;
            dgvBenhNhan.RowHeadersWidth = 51;
            dgvBenhNhan.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBenhNhan.Size = new Size(483, 404);
            dgvBenhNhan.TabIndex = 6;
            // 
            // lblTieuDe
            // 
            lblTieuDe.AutoSize = true;
            lblTieuDe.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTieuDe.ForeColor = Color.Brown;
            lblTieuDe.Location = new Point(162, 8);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Size = new Size(577, 38);
            lblTieuDe.TabIndex = 0;
            lblTieuDe.Text = "Thông Tin Ca Bệnh COVID-19 tại Việt Nam";
            lblTieuDe.Click += label1_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(893, 514);
            Controls.Add(dgvBenhNhan);
            Controls.Add(btnThoat);
            Controls.Add(btnCapNhat);
            Controls.Add(cboLayNhiemTu);
            Controls.Add(cboTinhTrang);
            Controls.Add(textBox3);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(lblTieuDe);
            Controls.Add(label1);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "`";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dgvBenhNhan).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox textBox1;
        private TextBox textBox2;
        private TextBox textBox3;
        private ComboBox cboTinhTrang;
        private ComboBox cboLayNhiemTu;
        private Label label5;
        private Button btnCapNhat;
        private Button btnThoat;
        private Microsoft.Data.SqlClient.SqlCommand sqlCommand1;
        private DataGridView dgvBenhNhan;
        private Label lblTieuDe;
    }
}
