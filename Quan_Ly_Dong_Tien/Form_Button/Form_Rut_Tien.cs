using Quan_Ly_Dong_Tien.Data_Default;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Quan_Ly_Dong_Tien.Form_Button {
    public partial class Form_Rut_Tien : Form {

        Data_Tien db;
        Dictionary<double, int> ket_qua = new();

        public Form_Rut_Tien() {
            InitializeComponent();
            
        }
        public Form_Rut_Tien(Data_Tien dab) {
            InitializeComponent();
            db = dab;
        }


        private double Check_Lien_Ke_Phia_Sau_Con_Gan_Nhat(double start) {
            bool da_qua = false;
            foreach(var gia_tri in db.kho_tien) {
                if (da_qua && gia_tri.Value > 0)
                    return gia_tri.Key;
                if (gia_tri.Key == start)
                    da_qua = true;
            }
            return -1;
        }

        private bool Rut(double to, double con_lai) {
            if (con_lai == 0)
                return true;
            if (to == -1)
                return false;
            int so_to_tien_lay = Math.Min((int)(con_lai / to), (int)db.kho_tien[to]);
            double to_lien_ke_gan_nhat = Check_Lien_Ke_Phia_Sau_Con_Gan_Nhat(to);
            for(int i = so_to_tien_lay; i >= 0; i--) {
                ket_qua[to] = i;
                if (Rut(to_lien_ke_gan_nhat, con_lai - i * to))
                    return true;
            }
            ket_qua[to] = 0;
            return false;
        }


        private void Btt_Rut_Tien_Click(object sender, EventArgs e) {
            if(!double.TryParse(Text_Box_Nhap_Tien.Text, out double Tien_Nhap) || Tien_Nhap % 1000 != 0) {
                MessageBox.Show("Vui lòng nhập số tiền hợp lệ - Là số và bội của 1000", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            double so_du = 0;
            foreach (var i in db.kho_tien)
                so_du += i.Key * i.Value;
            if (Tien_Nhap > so_du) {
                MessageBox.Show("Rút vượt quá số dư", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Text_Box_Nhap_Tien.Text = "";
                Text_Box_Nhap_Tien.Focus();
                return;
            }
            ket_qua.Clear();
            bool check_ok = Rut(500000, Tien_Nhap);
            if(check_ok) {
                foreach(var i in ket_qua) 
                    db.kho_tien[i.Key] -= i.Value;
                db.chia_tien_lan_rut_gan_nhat = new Dictionary<double, int>(ket_qua);
                db.lich_su.Add(new Giao_Dich {
                    ma_giao_dich = "GD" + (db.lich_su.Count + 1),
                    loai_giao_dich = "Rút",
                    so_tien = Tien_Nhap,
                    date = DateTime.Now      
                });

                MessageBox.Show("Rút tiền thành công", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }   else {
                MessageBox.Show("Không rút được - không có số tờ hợp lý cho số tiền này.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Text_Box_Nhap_Tien.Text = "";
                Text_Box_Nhap_Tien.Focus();
            }

        }

        private void Form_Rut_Tien_Load(object sender, EventArgs e) {

        }


    }
}
