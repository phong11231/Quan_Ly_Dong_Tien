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
            foreach (var i in gia_tri) {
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
            String detail_btt = btt.Name.Split("_")[2];
            TextBox oSoLuong = (TextBox)this.Controls.Find("Text_Box_So_Luong_" + detail_btt, true)[0];

            int sl = 0;
            int.TryParse(oSoLuong.Text, out sl);

            if (!answer && sl <= 0) 
                return;                

            oSoLuong.Text = (answer ? sl + 1 : sl - 1).ToString();
           
        }



        private void Btt_So_Luong_Tru(object sender, EventArgs e) {
            Button btt = (Button)sender;
            Support_Btt_Cong_Tru(false, btt);

        }

        private void Btt_So_Luong_Cong(object sender, EventArgs e) {
            Button btt = (Button)sender;
            Support_Btt_Cong_Tru(true, btt);
        }

        private void panel1_Paint(object sender, PaintEventArgs e) {

        }

        private void Change_Text_So_Luong(object sender, EventArgs e) {
            TextBox tb = (TextBox)sender;
            if (!int.TryParse(tb.Text, out int sl)) {
                if (tb.Text.Length > 0)
                    tb.Text = tb.Text.Remove(tb.Text.Length - 1);
                tb.SelectionStart = tb.Text.Length;
                return;
            }

            int[] menhGias = { 1, 2, 5, 10, 20, 50, 100, 200, 500 };
            double tongTien = 0;
            int tongSoTo = 0;

            foreach (int m in menhGias) {
                TextBox oSoLuong = (TextBox)this.Controls.Find("Text_Box_So_Luong_" + m, true)[0];
                TextBox oThanhTien = (TextBox)this.Controls.Find("Text_Box_Thanh_Tien_" + m, true)[0];

                int soLuong = 0;
                int.TryParse(oSoLuong.Text, out soLuong);        

                double thanhTien = (double)m * 1000 * soLuong;
                oThanhTien.Text = thanhTien.ToString("#,##0") + " VND";

                tongTien += thanhTien;
                tongSoTo += soLuong;
            }

            Text_Box_So_To.Text = tongSoTo + " TỜ";
            Text_Box_Tong_Tien.Text = tongTien.ToString("#,##0") + " VND";
        }
    }
}
