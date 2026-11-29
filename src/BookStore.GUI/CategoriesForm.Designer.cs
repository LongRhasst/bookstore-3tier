using System;
using System.Drawing;
using System.Windows.Forms;

namespace BookStore.GUI
{
    partial class CategoriesForm
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblTenTheLoai;
        private Label lblMaTheLoai;
        private Label lblSoSach;
        private Label lblTieuDe;
        private TextBox txtTenTheLoai;
        private TextBox txtMaTheLoai;
        private TextBox txtSoSach;
        private Button btnThem;
        private Button btnSua;
        private Button btnXoa;
        private Button btnThoat;
        private DataGridView dgvTheLoai;
        private DataGridViewTextBoxColumn colName;
        private DataGridViewTextBoxColumn colId;
        private DataGridViewTextBoxColumn colBookCount;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblTenTheLoai = new Label();
            lblMaTheLoai = new Label();
            lblSoSach = new Label();
            lblTieuDe = new Label();
            txtTenTheLoai = new TextBox();
            txtMaTheLoai = new TextBox();
            txtSoSach = new TextBox();
            btnThem = new Button();
            btnSua = new Button();
            btnXoa = new Button();
            btnThoat = new Button();
            dgvTheLoai = new DataGridView();
            colName = new DataGridViewTextBoxColumn();
            colId = new DataGridViewTextBoxColumn();
            colBookCount = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dgvTheLoai).BeginInit();
            SuspendLayout();

            lblTenTheLoai.AutoSize = true;
            lblTenTheLoai.Location = new Point(72, 95);
            lblTenTheLoai.Name = "lblTenTheLoai";
            lblTenTheLoai.Size = new Size(69, 20);
            lblTenTheLoai.Text = "Thể loại:";

            lblMaTheLoai.AutoSize = true;
            lblMaTheLoai.Location = new Point(72, 141);
            lblMaTheLoai.Name = "lblMaTheLoai";
            lblMaTheLoai.Size = new Size(95, 20);
            lblMaTheLoai.Text = "Mã thể loại:";

            lblSoSach.AutoSize = true;
            lblSoSach.Location = new Point(72, 197);
            lblSoSach.Name = "lblSoSach";
            lblSoSach.Size = new Size(73, 20);
            lblSoSach.Text = "Số sách:";

            lblTieuDe.AutoSize = true;
            lblTieuDe.Location = new Point(221, 31);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Size = new Size(139, 20);
            lblTieuDe.Text = "Danh sách thể loại";

            txtTenTheLoai.Location = new Point(178, 92);
            txtTenTheLoai.Name = "txtTenTheLoai";
            txtTenTheLoai.Size = new Size(125, 27);
            txtTenTheLoai.MaxLength = 100;
            txtTenTheLoai.TabIndex = 0;

            txtMaTheLoai.Location = new Point(178, 138);
            txtMaTheLoai.Name = "txtMaTheLoai";
            txtMaTheLoai.Size = new Size(125, 27);
            txtMaTheLoai.ReadOnly = true;
            txtMaTheLoai.TabIndex = 1;

            txtSoSach.Location = new Point(178, 190);
            txtSoSach.Name = "txtSoSach";
            txtSoSach.Size = new Size(125, 27);
            txtSoSach.ReadOnly = true;
            txtSoSach.TabIndex = 2;

            btnThem.Location = new Point(42, 253);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(94, 29);
            btnThem.Text = "Thêm";
            btnThem.TabIndex = 3;
            btnThem.UseVisualStyleBackColor = true;

            btnSua.Location = new Point(150, 253);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(94, 29);
            btnSua.Text = "Sửa";
            btnSua.TabIndex = 4;
            btnSua.UseVisualStyleBackColor = true;

            btnXoa.Location = new Point(258, 253);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(94, 29);
            btnXoa.Text = "Xóa";
            btnXoa.TabIndex = 5;
            btnXoa.UseVisualStyleBackColor = true;

            btnThoat.Location = new Point(366, 253);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(94, 29);
            btnThoat.Text = "Thoát";
            btnThoat.TabIndex = 6;
            btnThoat.UseVisualStyleBackColor = true;

            dgvTheLoai.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTheLoai.ReadOnly = true;
            dgvTheLoai.AllowUserToAddRows = false;
            dgvTheLoai.AllowUserToDeleteRows = false;
            dgvTheLoai.AutoGenerateColumns = false;
            dgvTheLoai.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTheLoai.MultiSelect = false;
            dgvTheLoai.RowHeadersVisible = false;
            dgvTheLoai.BackgroundColor = Color.White;
            dgvTheLoai.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTheLoai.Columns.AddRange(new DataGridViewColumn[] { colName, colId, colBookCount });
            dgvTheLoai.Location = new Point(72, 329);
            dgvTheLoai.Name = "dgvTheLoai";
            dgvTheLoai.RowHeadersWidth = 51;
            dgvTheLoai.Size = new Size(492, 188);
            dgvTheLoai.TabIndex = 7;

            colName.DataPropertyName = "Name";
            colName.HeaderText = "Tên thể loại";
            colName.Name = "Name";
            colId.DataPropertyName = "CategoryId";
            colId.HeaderText = "Mã thể loại";
            colId.Name = "CategoryId";
            colBookCount.DataPropertyName = "BookCount";
            colBookCount.HeaderText = "Số sách";
            colBookCount.Name = "BookCount";

            Font = new Font("Segoe UI", 9F);
            BackColor = Color.WhiteSmoke;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(641, 585);
            Controls.Add(dgvTheLoai);
            Controls.Add(btnThoat);
            Controls.Add(btnXoa);
            Controls.Add(btnSua);
            Controls.Add(btnThem);
            Controls.Add(txtSoSach);
            Controls.Add(txtMaTheLoai);
            Controls.Add(txtTenTheLoai);
            Controls.Add(lblTieuDe);
            Controls.Add(lblSoSach);
            Controls.Add(lblMaTheLoai);
            Controls.Add(lblTenTheLoai);
            Name = "CategoriesForm";
            Text = "Quản lý thể loại";
            StartPosition = FormStartPosition.CenterScreen;
            ((System.ComponentModel.ISupportInitialize)dgvTheLoai).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
