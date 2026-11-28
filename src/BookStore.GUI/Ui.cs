using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using BookStore.BLL;

namespace BookStore.GUI
{
    /// <summary>Các hàm dựng giao diện dùng chung.</summary>
    internal static class Ui
    {
        public static void ShowError(Exception ex)
        {
            bool business = ex is BusinessException;
            MessageBox.Show(business ? ex.Message : "Lỗi hệ thống: " + ex.Message, "Thông báo",
                MessageBoxButtons.OK, business ? MessageBoxIcon.Warning : MessageBoxIcon.Error);
        }

        public static void Info(string message)
        {
            MessageBox.Show(message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public static bool Confirm(string message)
        {
            return MessageBox.Show(message, "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
        }

        /// <summary>Chạy một thao tác, mọi lỗi nghiệp vụ được hiện thành thông báo.</summary>
        public static void Try(Action action)
        {
            try { action(); }
            catch (Exception ex) { ShowError(ex); }
        }

        public static Button Button(string text, Action onClick)
        {
            var button = new Button { Text = text, AutoSize = true, MinimumSize = new Size(90, 28) };
            button.Click += (s, e) => Try(onClick);
            return button;
        }

        public static Label Label(string text)
        {
            return new Label { Text = text, AutoSize = true, Anchor = AnchorStyles.Left, Margin = new Padding(3, 8, 3, 3) };
        }

        public static FlowLayoutPanel Bar(params Control[] controls)
        {
            var bar = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true, Padding = new Padding(4) };
            bar.Controls.AddRange(controls);
            return bar;
        }

        public static NumericUpDown Number(decimal max, decimal value)
        {
            return new NumericUpDown { Maximum = max, Value = value, ThousandsSeparator = true, Width = 130 };
        }

        public static ComboBox Combo(int width)
        {
            return new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = width };
        }

        public static void Fill<T>(ComboBox combo, IEnumerable<T> items)
        {
            combo.Items.Clear();
            foreach (var item in items) combo.Items.Add(item);
            if (combo.Items.Count > 0) combo.SelectedIndex = 0;
        }

        /// <summary>Bảng chỉ đọc. Mỗi cột khai báo dạng "TênThuộcTính|Tiêu đề".</summary>
        public static DataGridView Grid(params string[] columns)
        {
            var grid = new DataGridView
            {
                Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false, AllowUserToDeleteRows = false,
                AutoGenerateColumns = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false, RowHeadersVisible = false, BackgroundColor = Color.White,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            foreach (var column in columns)
            {
                var parts = column.Split('|');
                var c = new DataGridViewTextBoxColumn { DataPropertyName = parts[0], HeaderText = parts[1], Name = parts[0] };
                if (parts[0].EndsWith("Price") || parts[0].EndsWith("Amount") || parts[0].EndsWith("Value") ||
                    parts[0] == "Revenue" || parts[0] == "AmountPaid")
                {
                    c.DefaultCellStyle.Format = "N0";
                    c.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                }
                if (parts[0] == "CreatedAt")
                {
                    c.DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
                    c.FillWeight = 170;
                }
                if (parts[0] == "Title" || parts[0] == "BookTitle" || parts[0] == "SupplierName") c.FillWeight = 220;
                grid.Columns.Add(c);
            }
            return grid;
        }

        public static void Bind<T>(DataGridView grid, List<T> data)
        {
            grid.DataSource = null;
            grid.DataSource = data;
        }

        public static T Selected<T>(DataGridView grid) where T : class
        {
            return grid.CurrentRow == null ? null : grid.CurrentRow.DataBoundItem as T;
        }

        public static GroupBox Group(string title, Control content)
        {
            var box = new GroupBox { Text = title, Dock = DockStyle.Fill, Padding = new Padding(6) };
            box.Controls.Add(content);
            return box;
        }

        /// <summary>Xếp thanh công cụ ở trên, nội dung chiếm phần còn lại.</summary>
        public static Panel Stack(Control fill, params Control[] topBars)
        {
            var panel = new Panel { Dock = DockStyle.Fill };
            panel.Controls.Add(fill);
            for (int i = topBars.Length - 1; i >= 0; i--) panel.Controls.Add(topBars[i]);
            return panel;
        }

        public static TableLayoutPanel Split(Control left, Control right, float leftPercent)
        {
            var table = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1 };
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, leftPercent));
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100 - leftPercent));
            table.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            table.Controls.Add(left, 0, 0);
            table.Controls.Add(right, 1, 0);
            return table;
        }

        /// <summary>Hộp thoại nhập liệu gồm các cặp nhãn - ô nhập. Trả về true nếu bấm Đồng ý.</summary>
        public static bool Dialog(string title, Action save, params object[] labelThenControl)
        {
            using (var form = new Form
            {
                Text = title, FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false, MinimizeBox = false,
                StartPosition = FormStartPosition.CenterParent, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink,
                Font = new Font("Segoe UI", 9.5f)
            })
            {
                var table = new TableLayoutPanel { ColumnCount = 2, AutoSize = true, Padding = new Padding(12) };
                for (int i = 0; i < labelThenControl.Length; i += 2)
                {
                    var control = (Control)labelThenControl[i + 1];
                    if (!(control is CheckBox)) control.Width = 260;
                    table.Controls.Add(Label((string)labelThenControl[i]));
                    table.Controls.Add(control);
                }
                var ok = new Button { Text = "Đồng ý", Width = 90, Height = 28 };
                var cancel = new Button { Text = "Hủy", Width = 90, Height = 28, DialogResult = DialogResult.Cancel };
                ok.Click += (s, e) => Try(() => { save(); form.DialogResult = DialogResult.OK; });
                var buttons = new FlowLayoutPanel { AutoSize = true, Anchor = AnchorStyles.Right };
                buttons.Controls.Add(ok);
                buttons.Controls.Add(cancel);
                table.Controls.Add(buttons);
                table.SetColumnSpan(buttons, 2);
                form.Controls.Add(table);
                form.AcceptButton = ok;
                form.CancelButton = cancel;
                bool result = form.ShowDialog() == DialogResult.OK;
                // Giữ lại các ô nhập để nơi gọi còn đọc được giá trị
                table.Controls.Clear();
                return result;
            }
        }
    }
}
