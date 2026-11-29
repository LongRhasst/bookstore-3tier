using System;
using System.Drawing;
using System.Windows.Forms;

namespace BookStore.GUI
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;
        private MenuStrip msMenuChinh;
        private ToolStripMenuItem mnuHeThong;
        private ToolStripMenuItem mnuThoat;
        private ToolStripMenuItem mnuDangNhap;
        private ToolStripMenuItem mnuDangXuat;
        private ToolStripMenuItem mnuDanhMuc;
        private ToolStripMenuItem mnuSach;
        private ToolStripMenuItem mnuTheLoai;
        private ToolStripMenuItem mnuCuaSo;
        private ToolStripMenuItem mnuCascade;
        private ToolStripMenuItem mnuTileHorizontal;
        private ToolStripMenuItem mnuTileVertical;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            msMenuChinh = new MenuStrip();
            mnuHeThong = new ToolStripMenuItem();
            mnuThoat = new ToolStripMenuItem();
            mnuDangNhap = new ToolStripMenuItem();
            mnuDangXuat = new ToolStripMenuItem();
            mnuDanhMuc = new ToolStripMenuItem();
            mnuSach = new ToolStripMenuItem();
            mnuTheLoai = new ToolStripMenuItem();
            mnuCuaSo = new ToolStripMenuItem();
            mnuCascade = new ToolStripMenuItem();
            mnuTileHorizontal = new ToolStripMenuItem();
            mnuTileVertical = new ToolStripMenuItem();

            msMenuChinh.SuspendLayout();
            SuspendLayout();

            msMenuChinh.Items.AddRange(new ToolStripItem[]
            {
                mnuHeThong, mnuDanhMuc, mnuCuaSo
            });
            msMenuChinh.Location = new Point(0, 0);
            msMenuChinh.Name = "msMenuChinh";
            msMenuChinh.Size = new Size(900, 24);
            msMenuChinh.TabIndex = 0;
            msMenuChinh.Dock = DockStyle.Top;
            msMenuChinh.MdiWindowListItem = mnuCuaSo;

            mnuHeThong.DropDownItems.AddRange(new ToolStripItem[] { mnuDangNhap, mnuDangXuat, mnuThoat });
            mnuHeThong.Name = "mnuHeThong";
            mnuHeThong.Text = "Hệ thống";

            mnuDangNhap.Name = "mnuDangNhap";
            mnuDangNhap.Text = "Đăng nhập";

            mnuDangXuat.Name = "mnuDangXuat";
            mnuDangXuat.Text = "Đăng xuất";

            mnuThoat.Name = "mnuThoat";
            mnuThoat.Text = "Thoát";

            mnuDanhMuc.DropDownItems.AddRange(new ToolStripItem[]
            {
                mnuSach, mnuTheLoai
            });
            mnuDanhMuc.Name = "mnuDanhMuc";
            mnuDanhMuc.Text = "Danh mục";

            mnuSach.Name = "mnuSach";
            mnuSach.Text = "Sách";

            mnuTheLoai.Name = "mnuTheLoai";
            mnuTheLoai.Text = "Thể loại";

            mnuCuaSo.DropDownItems.AddRange(new ToolStripItem[]
            {
                mnuCascade, mnuTileHorizontal, mnuTileVertical
            });
            mnuCuaSo.Name = "mnuCuaSo";
            mnuCuaSo.Text = "Cửa sổ";

            mnuCascade.Name = "mnuCascade";
            mnuCascade.Text = "Cascade";

            mnuTileHorizontal.Name = "mnuTileHorizontal";
            mnuTileHorizontal.Text = "Tile Horizontal";

            mnuTileVertical.Name = "mnuTileVertical";
            mnuTileVertical.Text = "Tile Vertical";

            Font = new Font("Segoe UI", 9F);
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(900, 600);
            Controls.Add(msMenuChinh);
            MainMenuStrip = msMenuChinh;
            Name = "MainForm";
            Text = "Hệ thống quản lý cửa hàng sách";
            IsMdiContainer = true;
            WindowState = FormWindowState.Maximized;
            StartPosition = FormStartPosition.CenterScreen;

            msMenuChinh.ResumeLayout(false);
            msMenuChinh.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
