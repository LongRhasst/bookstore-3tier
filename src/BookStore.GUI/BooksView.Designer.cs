using System;
using System.Drawing;
using System.Windows.Forms;



namespace BookStore.GUI
{
    partial class BooksView
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblTenSach;
        private Label lblMaSach;
        private Label lblTacGia;
        private Label lblTheLoai;
        private Label lblGiaBan;
        private TextBox txtTenSach;
        private TextBox txtMaSach;
        private TextBox txtTacGia;
        private Button btnThem;
        private Button btnSua;
        private Button btnXoa;
        private Button btnThoat;
        private DataGridView dgvSach;
        private ComboBox cboTheLoai;
        private NumericUpDown nudGiaBan;
        private DataGridViewTextBoxColumn colTitle;
        private DataGridViewTextBoxColumn colCode;
        private DataGridViewTextBoxColumn colAuthor;
        private DataGridViewTextBoxColumn colCategory;
        private DataGridViewTextBoxColumn colPrice;
        private DataGridViewTextBoxColumn colPublisher;
        private DataGridViewTextBoxColumn colQuantity;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblTenSach = new Label();
            lblMaSach = new Label();
            lblTacGia = new Label();
            lblTheLoai = new Label();
            lblGiaBan = new Label();
            txtTenSach = new TextBox();
            txtMaSach = new TextBox();
            txtTacGia = new TextBox();
            btnThem = new Button();
            btnSua = new Button();
            btnXoa = new Button();
            btnThoat = new Button();
            dgvSach = new DataGridView();
            cboTheLoai = new ComboBox();
            nudGiaBan = new NumericUpDown();
            colTitle = new DataGridViewTextBoxColumn();
            colCode = new DataGridViewTextBoxColumn();
            colAuthor = new DataGridViewTextBoxColumn();
            colCategory = new DataGridViewTextBoxColumn();
            colPrice = new DataGridViewTextBoxColumn();
            colPublisher = new DataGridViewTextBoxColumn();
            colQuantity = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dgvSach).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudGiaBan).BeginInit();
            SuspendLayout();

            lblTenSach.AutoSize = true;
            lblTenSach.Location = new Point(55, 57);
            lblTenSach.Name = "lblTenSach";
            lblTenSach.Size = new Size(57, 20);
            lblTenSach.Text = "Tên sách:";

            lblMaSach.AutoSize = true;
            lblMaSach.Location = new Point(55, 99);
            lblMaSach.Name = "lblMaSach";
            lblMaSach.Size = new Size(94, 20);
            lblMaSach.Text = "Mã sách:";

            lblTacGia.AutoSize = true;
            lblTacGia.Location = new Point(55, 141);
            lblTacGia.Name = "lblTacGia";
            lblTacGia.Size = new Size(37, 20);
            lblTacGia.Text = "Tác giả:";

            lblTheLoai.AutoSize = true;
            lblTheLoai.Location = new Point(55, 190);
            lblTheLoai.Name = "lblTheLoai";
            lblTheLoai.Size = new Size(68, 20);
            lblTheLoai.Text = "Thể loại:";

            lblGiaBan.AutoSize = true;
            lblGiaBan.Location = new Point(55, 244);
            lblGiaBan.Name = "lblGiaBan";
            lblGiaBan.Size = new Size(77, 20);
            lblGiaBan.Text = "Giá bán:";

            txtTenSach.Location = new Point(135, 50);
            txtTenSach.Name = "txtTenSach";
            txtTenSach.Size = new Size(203, 27);
            txtTenSach.MaxLength = 200;
            txtTenSach.TabIndex = 0;

            txtMaSach.Location = new Point(166, 92);
            txtMaSach.Name = "txtMaSach";
            txtMaSach.Size = new Size(172, 27);
            txtMaSach.MaxLength = 20;
            txtMaSach.TabIndex = 1;

            txtTacGia.Location = new Point(135, 134);
            txtTacGia.Name = "txtTacGia";
            txtTacGia.Size = new Size(203, 27);
            txtTacGia.MaxLength = 100;
            txtTacGia.TabIndex = 2;

            cboTheLoai.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTheLoai.Location = new Point(135, 186);
            cboTheLoai.Name = "cboTheLoai";
            cboTheLoai.Size = new Size(203, 27);
            cboTheLoai.TabIndex = 3;

            nudGiaBan.Location = new Point(153, 237);
            nudGiaBan.Name = "nudGiaBan";
            nudGiaBan.Size = new Size(185, 27);
            nudGiaBan.Maximum = 1000000000;
            nudGiaBan.ThousandsSeparator = true;
            nudGiaBan.TabIndex = 5;

            btnThem.Location = new Point(30, 305);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(94, 29);
            btnThem.Text = "Thêm";
            btnThem.TabIndex = 6;
            btnThem.UseVisualStyleBackColor = true;

            btnSua.Location = new Point(145, 305);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(94, 29);
            btnSua.Text = "Sửa";
            btnSua.TabIndex = 7;
            btnSua.UseVisualStyleBackColor = true;

            btnXoa.Location = new Point(260, 305);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(94, 29);
            btnXoa.Text = "Xóa";
            btnXoa.TabIndex = 8;
            btnXoa.UseVisualStyleBackColor = true;

            btnThoat.Location = new Point(375, 305);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(94, 29);
            btnThoat.Text = "Thoát";
            btnThoat.TabIndex = 9;
            btnThoat.UseVisualStyleBackColor = true;

            dgvSach.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSach.ReadOnly = true;
            dgvSach.AllowUserToAddRows = false;
            dgvSach.AllowUserToDeleteRows = false;
            dgvSach.AutoGenerateColumns = false;
            dgvSach.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSach.MultiSelect = false;
            dgvSach.RowHeadersVisible = false;
            dgvSach.BackgroundColor = Color.White;
            dgvSach.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSach.Columns.AddRange(new DataGridViewColumn[]
            {
                colTitle, colCode, colAuthor, colCategory, colPrice, colPublisher, colQuantity
            });
            dgvSach.Location = new Point(55, 376);
            dgvSach.Name = "dgvSach";
            dgvSach.RowHeadersWidth = 51;
            dgvSach.Size = new Size(531, 188);
            dgvSach.TabIndex = 10;

            colTitle.DataPropertyName = "Title";
            colTitle.HeaderText = "Tên sách";
            colTitle.Name = "Title";
            colTitle.FillWeight = 220;
            colCode.DataPropertyName = "Code";
            colCode.HeaderText = "Mã sách";
            colCode.Name = "Code";
            colAuthor.DataPropertyName = "Author";
            colAuthor.HeaderText = "Tác giả";
            colAuthor.Name = "Author";
            colCategory.DataPropertyName = "CategoryName";
            colCategory.HeaderText = "Thể loại";
            colCategory.Name = "CategoryName";
            colPrice.DataPropertyName = "SalePrice";
            colPrice.HeaderText = "Giá bán";
            colPrice.Name = "SalePrice";
            colPrice.DefaultCellStyle.Format = "N0";
            colPrice.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            colPublisher.DataPropertyName = "Publisher";
            colPublisher.HeaderText = "Nhà XB";
            colPublisher.Name = "Publisher";
            colQuantity.DataPropertyName = "Quantity";
            colQuantity.HeaderText = "Tồn kho";
            colQuantity.Name = "Quantity";

            Font = new Font("Segoe UI", 9F);
            BackColor = Color.WhiteSmoke;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(642, 597);
            Controls.Add(nudGiaBan);
            Controls.Add(cboTheLoai);
            Controls.Add(dgvSach);
            Controls.Add(btnThoat);
            Controls.Add(btnXoa);
            Controls.Add(btnSua);
            Controls.Add(btnThem);
            Controls.Add(txtTacGia);
            Controls.Add(txtMaSach);
            Controls.Add(txtTenSach);
            Controls.Add(lblGiaBan);
            Controls.Add(lblTheLoai);
            Controls.Add(lblTacGia);
            Controls.Add(lblMaSach);
            Controls.Add(lblTenSach);
            Name = "BooksView";
            Text = "Quản lý sách";
            StartPosition = FormStartPosition.CenterScreen;
            ((System.ComponentModel.ISupportInitialize)dgvSach).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudGiaBan).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
