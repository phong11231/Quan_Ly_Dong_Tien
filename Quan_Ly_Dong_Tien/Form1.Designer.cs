namespace Quan_Ly_Dong_Tien {
    partial class Quan_Ly_Dong_Tien {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing) {
            if (disposing && (components != null)) {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent() {
            // ===== Tạo control =====
            Panel panelBanner = new Panel();
            Panel spacerLeft = new Panel();
            Panel logoPlate = new Panel();
            PictureBox logo = new PictureBox();
            Title = new Label();
            TableLayoutPanel mainTable = new TableLayoutPanel();
            TableLayoutPanel colKho = new TableLayoutPanel();
            TableLayoutPanel colMid = new TableLayoutPanel();
            TableLayoutPanel colGiao = new TableLayoutPanel();
            TableLayoutPanel buttonTable = new TableLayoutPanel();
            lbl_Kho = new Label();
            lbl_Chia = new Label();
            lbl_GiaoDich = new Label();
            label1 = new Label();
            Data_Grid_View_Kho_Tien = new DataGridView();
            Data_Grid_View_Chia_Tien = new DataGridView();
            Data_Grid_View_Giao_Dich_Gan_Day = new DataGridView();
            Btt_Nap_Tien = new Button();
            Btt_Rut_Tien = new Button();
            ((System.ComponentModel.ISupportInitialize)logo).BeginInit();
            ((System.ComponentModel.ISupportInitialize)Data_Grid_View_Kho_Tien).BeginInit();
            ((System.ComponentModel.ISupportInitialize)Data_Grid_View_Chia_Tien).BeginInit();
            ((System.ComponentModel.ISupportInitialize)Data_Grid_View_Giao_Dich_Gan_Day).BeginInit();
            panelBanner.SuspendLayout();
            mainTable.SuspendLayout();
            colKho.SuspendLayout();
            colMid.SuspendLayout();
            colGiao.SuspendLayout();
            buttonTable.SuspendLayout();
            SuspendLayout();
            //
            // panelBanner  (dải tiêu đề trên cùng, luôn full ngang)
            //
            panelBanner.BackColor = Color.FromArgb(13, 71, 161);
            panelBanner.Dock = DockStyle.Top;
            panelBanner.Height = 135;
            panelBanner.Name = "panelBanner";
            //
            // logoPlate (tấm nền TRẮNG cho logo, bên phải banner)
            //
            logoPlate.BackColor = Color.White;
            logoPlate.Dock = DockStyle.Right;
            logoPlate.Name = "logoPlate";
            logoPlate.Padding = new Padding(8);
            logoPlate.Width = 240;
            //
            // spacerLeft (ô trống trái cùng bề rộng -> tiêu đề cân giữa banner)
            //
            spacerLeft.Dock = DockStyle.Left;
            spacerLeft.Name = "spacerLeft";
            spacerLeft.Width = 240;
            //
            // logo HUTECH (nằm trong tấm nền trắng)
            //
            logo.Dock = DockStyle.Fill;
            logo.ImageLocation = @"C:\Users\yosua\Documents\Quan_Ly_Dong_Tien\Quan_Ly_Dong_Tien\Image\hutech-logo.png";
            logo.Name = "logo";
            logo.SizeMode = PictureBoxSizeMode.Zoom;
            logo.TabStop = false;
            //
            // Title (chữ tiêu đề, cân giữa banner)
            //
            Title.Dock = DockStyle.Fill;
            Title.Font = new Font("Segoe UI", 30F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Title.ForeColor = Color.White;
            Title.Name = "Title";
            Title.Text = "QUẢN LÝ DÒNG TIỀN";
            Title.TextAlign = ContentAlignment.MiddleCenter;
            //
            // mainTable  (3 cột %, co giãn theo màn hình)
            //
            mainTable.BackColor = Color.FromArgb(236, 242, 248);
            mainTable.ColumnCount = 3;
            mainTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 28F));
            mainTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32F));
            mainTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
            mainTable.Dock = DockStyle.Fill;
            mainTable.Name = "mainTable";
            mainTable.Padding = new Padding(12);
            mainTable.RowCount = 2;
            mainTable.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            mainTable.RowStyles.Add(new RowStyle(SizeType.Absolute, 110F));
            mainTable.Controls.Add(colKho, 0, 0);
            mainTable.Controls.Add(colMid, 1, 0);
            mainTable.Controls.Add(colGiao, 2, 0);
            mainTable.Controls.Add(buttonTable, 0, 1);
            mainTable.SetColumnSpan(buttonTable, 3);
            //
            // colKho  (header + grid kho)
            //
            colKho.ColumnCount = 1;
            colKho.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            colKho.Dock = DockStyle.Fill;
            colKho.Margin = new Padding(6);
            colKho.Name = "colKho";
            colKho.RowCount = 2;
            colKho.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            colKho.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            colKho.Controls.Add(lbl_Kho, 0, 0);
            colKho.Controls.Add(Data_Grid_View_Kho_Tien, 0, 1);
            //
            // colMid  (card tổng tiền + header + grid chia)
            //
            colMid.ColumnCount = 1;
            colMid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            colMid.Dock = DockStyle.Fill;
            colMid.Margin = new Padding(6);
            colMid.Name = "colMid";
            colMid.RowCount = 3;
            colMid.RowStyles.Add(new RowStyle(SizeType.Absolute, 110F));
            colMid.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            colMid.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            colMid.Controls.Add(label1, 0, 0);
            colMid.Controls.Add(lbl_Chia, 0, 1);
            colMid.Controls.Add(Data_Grid_View_Chia_Tien, 0, 2);
            //
            // colGiao  (header + grid giao dịch)
            //
            colGiao.ColumnCount = 1;
            colGiao.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            colGiao.Dock = DockStyle.Fill;
            colGiao.Margin = new Padding(6);
            colGiao.Name = "colGiao";
            colGiao.RowCount = 2;
            colGiao.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            colGiao.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            colGiao.Controls.Add(lbl_GiaoDich, 0, 0);
            colGiao.Controls.Add(Data_Grid_View_Giao_Dich_Gan_Day, 0, 1);
            //
            // buttonTable  (2 nút, mỗi nút giữa 1 nửa)
            //
            buttonTable.ColumnCount = 2;
            buttonTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            buttonTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            buttonTable.Dock = DockStyle.Fill;
            buttonTable.Margin = new Padding(6);
            buttonTable.Name = "buttonTable";
            buttonTable.RowCount = 1;
            buttonTable.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            buttonTable.Controls.Add(Btt_Nap_Tien, 0, 0);
            buttonTable.Controls.Add(Btt_Rut_Tien, 1, 0);
            //
            // lbl_Kho
            //
            lbl_Kho.Dock = DockStyle.Fill;
            lbl_Kho.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbl_Kho.ForeColor = Color.FromArgb(13, 71, 161);
            lbl_Kho.Name = "lbl_Kho";
            lbl_Kho.Text = "KHO TIỀN";
            lbl_Kho.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lbl_Chia
            //
            lbl_Chia.Dock = DockStyle.Fill;
            lbl_Chia.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbl_Chia.ForeColor = Color.FromArgb(13, 71, 161);
            lbl_Chia.Name = "lbl_Chia";
            lbl_Chia.Text = "CHIA TIỀN (LẦN RÚT GẦN NHẤT)";
            lbl_Chia.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lbl_GiaoDich
            //
            lbl_GiaoDich.Dock = DockStyle.Fill;
            lbl_GiaoDich.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbl_GiaoDich.ForeColor = Color.FromArgb(13, 71, 161);
            lbl_GiaoDich.Name = "lbl_GiaoDich";
            lbl_GiaoDich.Text = "GIAO DỊCH GẦN ĐÂY";
            lbl_GiaoDich.TextAlign = ContentAlignment.MiddleCenter;
            //
            // label1  (card Tổng tiền)
            //
            label1.BackColor = Color.FromArgb(21, 101, 192);
            label1.Dock = DockStyle.Fill;
            label1.Font = new Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Margin = new Padding(0, 0, 0, 8);
            label1.Name = "label1";
            label1.Text = "Tổng tiền: 0 VND";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            //
            // Data_Grid_View_Kho_Tien
            //
            Data_Grid_View_Kho_Tien.AllowUserToAddRows = false;
            Data_Grid_View_Kho_Tien.AllowUserToResizeRows = false;
            Data_Grid_View_Kho_Tien.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle { BackColor = Color.FromArgb(232, 240, 250) };
            Data_Grid_View_Kho_Tien.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            Data_Grid_View_Kho_Tien.BackgroundColor = Color.White;
            Data_Grid_View_Kho_Tien.BorderStyle = BorderStyle.None;
            Data_Grid_View_Kho_Tien.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle { BackColor = Color.FromArgb(21, 101, 192), ForeColor = Color.White, Font = new Font("Segoe UI", 11F, FontStyle.Bold), Alignment = DataGridViewContentAlignment.MiddleCenter };
            Data_Grid_View_Kho_Tien.ColumnHeadersHeight = 44;
            Data_Grid_View_Kho_Tien.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            Data_Grid_View_Kho_Tien.DefaultCellStyle = new DataGridViewCellStyle { Font = new Font("Segoe UI", 11F), SelectionBackColor = Color.FromArgb(187, 222, 251), SelectionForeColor = Color.Black };
            Data_Grid_View_Kho_Tien.Dock = DockStyle.Fill;
            Data_Grid_View_Kho_Tien.EnableHeadersVisualStyles = false;
            Data_Grid_View_Kho_Tien.Margin = new Padding(0);
            Data_Grid_View_Kho_Tien.Name = "Data_Grid_View_Kho_Tien";
            Data_Grid_View_Kho_Tien.ReadOnly = true;
            Data_Grid_View_Kho_Tien.RowHeadersVisible = false;
            Data_Grid_View_Kho_Tien.RowTemplate.Height = 30;
            Data_Grid_View_Kho_Tien.TabIndex = 1;
            //
            // Data_Grid_View_Chia_Tien
            //
            Data_Grid_View_Chia_Tien.AllowUserToAddRows = false;
            Data_Grid_View_Chia_Tien.AllowUserToResizeRows = false;
            Data_Grid_View_Chia_Tien.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle { BackColor = Color.FromArgb(232, 240, 250) };
            Data_Grid_View_Chia_Tien.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            Data_Grid_View_Chia_Tien.BackgroundColor = Color.White;
            Data_Grid_View_Chia_Tien.BorderStyle = BorderStyle.None;
            Data_Grid_View_Chia_Tien.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle { BackColor = Color.FromArgb(21, 101, 192), ForeColor = Color.White, Font = new Font("Segoe UI", 11F, FontStyle.Bold), Alignment = DataGridViewContentAlignment.MiddleCenter };
            Data_Grid_View_Chia_Tien.ColumnHeadersHeight = 44;
            Data_Grid_View_Chia_Tien.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            Data_Grid_View_Chia_Tien.DefaultCellStyle = new DataGridViewCellStyle { Font = new Font("Segoe UI", 11F), SelectionBackColor = Color.FromArgb(187, 222, 251), SelectionForeColor = Color.Black };
            Data_Grid_View_Chia_Tien.Dock = DockStyle.Fill;
            Data_Grid_View_Chia_Tien.EnableHeadersVisualStyles = false;
            Data_Grid_View_Chia_Tien.Margin = new Padding(0);
            Data_Grid_View_Chia_Tien.Name = "Data_Grid_View_Chia_Tien";
            Data_Grid_View_Chia_Tien.ReadOnly = true;
            Data_Grid_View_Chia_Tien.RowHeadersVisible = false;
            Data_Grid_View_Chia_Tien.RowTemplate.Height = 30;
            Data_Grid_View_Chia_Tien.TabIndex = 2;
            //
            // Data_Grid_View_Giao_Dich_Gan_Day
            //
            Data_Grid_View_Giao_Dich_Gan_Day.AllowUserToAddRows = false;
            Data_Grid_View_Giao_Dich_Gan_Day.AllowUserToResizeRows = false;
            Data_Grid_View_Giao_Dich_Gan_Day.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle { BackColor = Color.FromArgb(232, 240, 250) };
            Data_Grid_View_Giao_Dich_Gan_Day.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            Data_Grid_View_Giao_Dich_Gan_Day.BackgroundColor = Color.White;
            Data_Grid_View_Giao_Dich_Gan_Day.BorderStyle = BorderStyle.None;
            Data_Grid_View_Giao_Dich_Gan_Day.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle { BackColor = Color.FromArgb(21, 101, 192), ForeColor = Color.White, Font = new Font("Segoe UI", 11F, FontStyle.Bold), Alignment = DataGridViewContentAlignment.MiddleCenter };
            Data_Grid_View_Giao_Dich_Gan_Day.ColumnHeadersHeight = 44;
            Data_Grid_View_Giao_Dich_Gan_Day.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            Data_Grid_View_Giao_Dich_Gan_Day.DefaultCellStyle = new DataGridViewCellStyle { Font = new Font("Segoe UI", 11F), SelectionBackColor = Color.FromArgb(187, 222, 251), SelectionForeColor = Color.Black };
            Data_Grid_View_Giao_Dich_Gan_Day.Dock = DockStyle.Fill;
            Data_Grid_View_Giao_Dich_Gan_Day.EnableHeadersVisualStyles = false;
            Data_Grid_View_Giao_Dich_Gan_Day.Margin = new Padding(0);
            Data_Grid_View_Giao_Dich_Gan_Day.Name = "Data_Grid_View_Giao_Dich_Gan_Day";
            Data_Grid_View_Giao_Dich_Gan_Day.ReadOnly = true;
            Data_Grid_View_Giao_Dich_Gan_Day.RowHeadersVisible = false;
            Data_Grid_View_Giao_Dich_Gan_Day.RowTemplate.Height = 30;
            Data_Grid_View_Giao_Dich_Gan_Day.TabIndex = 3;
            //
            // Btt_Nap_Tien
            //
            Btt_Nap_Tien.Anchor = AnchorStyles.Right;
            Btt_Nap_Tien.Margin = new Padding(3, 3, 18, 3);
            Btt_Nap_Tien.BackColor = Color.FromArgb(46, 125, 50);
            Btt_Nap_Tien.Cursor = Cursors.Hand;
            Btt_Nap_Tien.FlatAppearance.BorderSize = 0;
            Btt_Nap_Tien.FlatAppearance.MouseDownBackColor = Color.FromArgb(27, 94, 32);
            Btt_Nap_Tien.FlatAppearance.MouseOverBackColor = Color.FromArgb(56, 142, 60);
            Btt_Nap_Tien.FlatStyle = FlatStyle.Flat;
            Btt_Nap_Tien.Font = new Font("Segoe UI", 15F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Btt_Nap_Tien.ForeColor = Color.White;
            Btt_Nap_Tien.Image = Image.FromFile(@"C:\Users\yosua\Documents\Quan_Ly_Dong_Tien\Quan_Ly_Dong_Tien\Image\nap_icon.png");
            Btt_Nap_Tien.ImageAlign = ContentAlignment.MiddleCenter;
            Btt_Nap_Tien.TextImageRelation = TextImageRelation.ImageBeforeText;
            Btt_Nap_Tien.Name = "Btt_Nap_Tien";
            Btt_Nap_Tien.Size = new Size(280, 72);
            Btt_Nap_Tien.TabIndex = 5;
            Btt_Nap_Tien.Text = "NẠP TIỀN";
            Btt_Nap_Tien.UseVisualStyleBackColor = false;
            Btt_Nap_Tien.Click += Btt_Rut_Nap_Tien;
            //
            // Btt_Rut_Tien
            //
            Btt_Rut_Tien.Anchor = AnchorStyles.Left;
            Btt_Rut_Tien.Margin = new Padding(18, 3, 3, 3);
            Btt_Rut_Tien.BackColor = Color.FromArgb(21, 101, 192);
            Btt_Rut_Tien.Cursor = Cursors.Hand;
            Btt_Rut_Tien.FlatAppearance.BorderSize = 0;
            Btt_Rut_Tien.FlatAppearance.MouseDownBackColor = Color.FromArgb(13, 71, 161);
            Btt_Rut_Tien.FlatAppearance.MouseOverBackColor = Color.FromArgb(33, 118, 210);
            Btt_Rut_Tien.FlatStyle = FlatStyle.Flat;
            Btt_Rut_Tien.Font = new Font("Segoe UI", 15F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Btt_Rut_Tien.ForeColor = Color.White;
            Btt_Rut_Tien.Image = Image.FromFile(@"C:\Users\yosua\Documents\Quan_Ly_Dong_Tien\Quan_Ly_Dong_Tien\Image\rut_icon.png");
            Btt_Rut_Tien.ImageAlign = ContentAlignment.MiddleCenter;
            Btt_Rut_Tien.TextImageRelation = TextImageRelation.ImageBeforeText;
            Btt_Rut_Tien.Name = "Btt_Rut_Tien";
            Btt_Rut_Tien.Size = new Size(280, 72);
            Btt_Rut_Tien.TabIndex = 9;
            Btt_Rut_Tien.Text = "RÚT TIỀN";
            Btt_Rut_Tien.UseVisualStyleBackColor = false;
            Btt_Rut_Tien.Click += Btt_Rut_Nap_Tien;
            //
            // panelBanner children
            //
            logoPlate.Controls.Add(logo);
            panelBanner.Controls.Add(Title);
            panelBanner.Controls.Add(logoPlate);
            panelBanner.Controls.Add(spacerLeft);
            //
            // Quan_Ly_Dong_Tien
            //
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(236, 242, 248);
            ClientSize = new Size(1280, 760);
            Controls.Add(mainTable);
            Controls.Add(panelBanner);
            MinimumSize = new Size(1000, 640);
            Name = "Quan_Ly_Dong_Tien";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản Lý Dòng Tiền";
            WindowState = FormWindowState.Maximized;
            Load += Quan_Ly_Dong_Tien_Load;
            ((System.ComponentModel.ISupportInitialize)logo).EndInit();
            ((System.ComponentModel.ISupportInitialize)Data_Grid_View_Kho_Tien).EndInit();
            ((System.ComponentModel.ISupportInitialize)Data_Grid_View_Chia_Tien).EndInit();
            ((System.ComponentModel.ISupportInitialize)Data_Grid_View_Giao_Dich_Gan_Day).EndInit();
            panelBanner.ResumeLayout(false);
            mainTable.ResumeLayout(false);
            colKho.ResumeLayout(false);
            colMid.ResumeLayout(false);
            colGiao.ResumeLayout(false);
            buttonTable.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Label Title;
        private Label lbl_Kho;
        private Label lbl_Chia;
        private Label lbl_GiaoDich;
        private DataGridView Data_Grid_View_Kho_Tien;
        private DataGridView Data_Grid_View_Chia_Tien;
        private DataGridView Data_Grid_View_Giao_Dich_Gan_Day;
        private Label label1;
        private Button Btt_Nap_Tien;
        private Button Btt_Rut_Tien;
    }
}
