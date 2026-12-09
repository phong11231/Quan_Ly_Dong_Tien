namespace Quan_Ly_Dong_Tien.Form_Button {
    partial class Form_Rut_Tien {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent() {
            Title = new Label();
            Nhap_Tien = new Label();
            Btt_Rut_Tien = new Button();
            Text_Box_Nhap_Tien = new TextBox();
            SuspendLayout();
            // 
            // Title
            // 
            Title.AutoSize = true;
            Title.Font = new Font("Segoe UI", 28.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Title.ForeColor = Color.FromArgb(13, 71, 161);
            Title.Location = new Point(180, 30);
            Title.Name = "Title";
            Title.Size = new Size(234, 56);
            Title.TabIndex = 0;
            Title.Text = "Rút Tiền";
            // 
            // Nhap_Tien
            // 
            Nhap_Tien.AutoSize = true;
            Nhap_Tien.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Nhap_Tien.ForeColor = Color.FromArgb(13, 71, 161);
            Nhap_Tien.Location = new Point(40, 135);
            Nhap_Tien.Name = "Nhap_Tien";
            Nhap_Tien.Size = new Size(284, 28);
            Nhap_Tien.TabIndex = 1;
            Nhap_Tien.Text = "Nhập số tiền muốn rút:";
            // 
            // Btt_Rut_Tien
            // 
            Btt_Rut_Tien.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Btt_Rut_Tien.FlatStyle = FlatStyle.Flat;
            Btt_Rut_Tien.FlatAppearance.BorderSize = 0;
            Btt_Rut_Tien.FlatAppearance.MouseOverBackColor = Color.FromArgb(33, 118, 210);
            Btt_Rut_Tien.FlatAppearance.MouseDownBackColor = Color.FromArgb(13, 71, 161);
            Btt_Rut_Tien.BackColor = Color.FromArgb(21, 101, 192);
            Btt_Rut_Tien.ForeColor = Color.White;
            Btt_Rut_Tien.Location = new Point(190, 215);
            Btt_Rut_Tien.Name = "Btt_Rut_Tien";
            Btt_Rut_Tien.Size = new Size(180, 60);
            Btt_Rut_Tien.TabIndex = 2;
            Btt_Rut_Tien.Text = "Rút tiền";
            Btt_Rut_Tien.UseVisualStyleBackColor = true;
            Btt_Rut_Tien.Click += Btt_Rut_Tien_Click;
            // 
            // Text_Box_Nhap_Tien
            // 
            Text_Box_Nhap_Tien.Font = new Font("Segoe UI", 15F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Text_Box_Nhap_Tien.ForeColor = Color.FromArgb(13, 71, 161);
            Text_Box_Nhap_Tien.Location = new Point(320, 134);
            Text_Box_Nhap_Tien.Name = "Text_Box_Nhap_Tien";
            Text_Box_Nhap_Tien.Size = new Size(200, 34);
            Text_Box_Nhap_Tien.TabIndex = 3;
            // 
            // Form_Rut_Tien
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(560, 300);
            Controls.Add(Text_Box_Nhap_Tien);
            Controls.Add(Btt_Rut_Tien);
            Controls.Add(Nhap_Tien);
            Controls.Add(Title);
            BackColor = Color.FromArgb(236, 242, 248);
            StartPosition = FormStartPosition.CenterScreen;
            Name = "Form_Rut_Tien";
            Text = "Rút Tiền";
            Load += Form_Rut_Tien_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label Title;
        private Label Nhap_Tien;
        private Button Btt_Rut_Tien;
        private TextBox Text_Box_Nhap_Tien;
    }
}