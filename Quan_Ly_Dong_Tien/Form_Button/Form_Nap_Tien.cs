using Quan_Ly_Dong_Tien.Data_Default;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Quan_Ly_Dong_Tien.Form_Button {
    public partial class Form_Nap_Tien : Form {
        Data_Tien db;
        public Form_Nap_Tien() {
            InitializeComponent();
        }
        public Form_Nap_Tien(Data_Tien dab) {
            InitializeComponent();
            db = dab;
        }

        // default data
        private void Set_Default_Data() {
            // Số lượng tờ — reset 0
            Text_Box_So_Luong_500.Text = "0";
            Text_Box_So_Luong_200.Text = "0";
            Text_Box_So_Luong_100.Text = "0";
            Text_Box_So_Luong_50.Text = "0";
            Text_Box_So_Luong_20.Text = "0";
            Text_Box_So_Luong_10.Text = "0";
            Text_Box_So_Luong_5.Text = "0";
            Text_Box_So_Luong_2.Text = "0";
            Text_Box_So_Luong_1.Text = "0";

            // Thành tiền — reset 0
            Text_Box_Thanh_Tien_500.Text = "0";
            Text_Box_Thanh_Tien_200.Text = "0";
            Text_Box_Thanh_Tien_100.Text = "0";
            Text_Box_Thanh_Tien_50.Text = "0";
            Text_Box_Thanh_Tien_20.Text = "0";
            Text_Box_Thanh_Tien_10.Text = "0";
            Text_Box_Thanh_Tien_5.Text = "0";
            Text_Box_Thanh_Tien_2.Text = "0";
            Text_Box_Thanh_Tien_1.Text = "0";

            // Tổng nạp
            Text_Box_Tong_Tien.Text = "0 VND";
            Text_Box_So_To.Text = "0 TỜ";
        }

        //======================================================
        private void Form_Nap_Tien_Load(object sender, EventArgs e) {
            Set_Default_Data();

        }


        private void Btt_Huy_Click(object sender, EventArgs e) {
            Set_Default_Data();
        }

        private void Btt_Nap_Tien_Click(object sender, EventArgs e) {
            string so_to = Text_Box_So_To.Text.Split(" ")[0];
            double.TryParse(so_to, out double double_so_to);
            if (double_so_to == 0) {
                MessageBox.Show("Chưa có số tiền muốn nạp.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            List<string> gia_tri = new List<string> {
                "500", "200", "100", "50", "20", "10", "5", "2", "1" 
            };
            foreach(var i in gia_tri) {
                TextBox text_box = (TextBox)this.Controls.Find("Text_Box_So_Luong_" + i, true)[0];
                int so_luong_i = int.Parse(text_box.Text);
                if (so_luong_i == 0)
                    continue;
                db.kho_tien[double.Parse(i) * 1000] += so_luong_i;
            }
            db.lich_su.Add(new Giao_Dich {
                ma_giao_dich = "GD" + (db.lich_su.Count + 1),
                loai_giao_dich = "Nạp",
                so_tien = double.Parse(Text_Box_Tong_Tien.Text.Split(" ")[0]),
                date = DateTime.Now
            });
            MessageBox.Show("Nạp thành công", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            Set_Default_Data();
        }


        private void Support_Btt_Cong_Tru(bool answer, Button btt) {
            String detail_btt = (btt.Name).Split("_")[2];
            TextBox text_box_so_luong = (TextBox)this.Controls.Find("Text_Box_So_Luong_" + detail_btt, true)[0];
            if(!answer) {
                if (int.Parse(text_box_so_luong.Text) <= 0)
                    return;
            }
            double gia_tri = double.Parse(detail_btt) * 1000;
            TextBox text_box_thanh_tien = (TextBox)this.Controls.Find("Text_Box_Thanh_Tien_" + detail_btt, true)[0];
            int so_to = int.Parse(Text_Box_So_To.Text.Split(" ")[0]);
            double tong_tien = double.Parse(Text_Box_Tong_Tien.Text.Split(" ")[0]);
            //==================
            int so_to_sau_khi_click = answer ? (so_to + 1) : (so_to - 1);
            int so_luong_sau_khi_click = answer ? (int.Parse(text_box_so_luong.Text) + 1) : (int.Parse(text_box_so_luong.Text) - 1);
            double tong_tien_sau_khi_click = answer ? (tong_tien + gia_tri) : (tong_tien - gia_tri);
            double thanh_tien_sau_khi_click = answer ? (double.Parse(text_box_thanh_tien.Text.Split(" ")[0]) + gia_tri) : (double.Parse(text_box_thanh_tien.Text.Split(" ")[0]) - gia_tri);
            //==================
            Text_Box_So_To.Text = so_to_sau_khi_click.ToString() + " TỜ";
            text_box_so_luong.Text = so_luong_sau_khi_click.ToString();
            Text_Box_Tong_Tien.Text = tong_tien_sau_khi_click.ToString("#,##0") + " VND";
            text_box_thanh_tien.Text = thanh_tien_sau_khi_click.ToString("#,##0") + " VND";
        }



        private void Btt_So_Luong_Tru(object sender, EventArgs e) {
            Button btt = (Button)sender;
            Support_Btt_Cong_Tru(false, btt);

        }

        private void Btt_So_Luong_Cong(object sender, EventArgs e) {
            Button btt = (Button)sender;
            Support_Btt_Cong_Tru(true, btt);
        }
    }
}
