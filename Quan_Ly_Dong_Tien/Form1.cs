using Quan_Ly_Dong_Tien.Data_Default;
using Quan_Ly_Dong_Tien.Form_Button;

namespace Quan_Ly_Dong_Tien {
    public partial class Quan_Ly_Dong_Tien : Form {
        Data_Tien db = new Data_Tien();
        public Quan_Ly_Dong_Tien() {
            InitializeComponent();

        }

        private void Hien_Ban() {
            Data_Grid_View_Kho_Tien.Columns.Clear();
            Data_Grid_View_Kho_Tien.Columns.Add("Kho_Tien_Menh_Gia", "Mệnh giá");
            Data_Grid_View_Kho_Tien.Columns.Add("Kho_Tien_So_To", "Sồ tò");
            Data_Grid_View_Kho_Tien.Columns.Add("Kho_Tien_Thanh_Tien", "Thành Tiền");
            foreach (var i in db.kho_tien) {
                double thanh_tien = i.Key * i.Value;
                Data_Grid_View_Kho_Tien.Rows.Add(
                    i.Key.ToString("#,##0") + " VND",
                    i.Value.ToString(),
                    thanh_tien.ToString("#,##0") + " VND"
                    );

            }
        }

        private void Hien_View_Chia_Tien() {
            Data_Grid_View_Chia_Tien.Columns.Clear();
            Data_Grid_View_Chia_Tien.Columns.Add("Chia_Tien_Menh_Gia", "Mệnh giá");
            Data_Grid_View_Chia_Tien.Columns.Add("Chia_Tien_So_To", "Số tờ");
            Data_Grid_View_Chia_Tien.Columns.Add("Chia_Tien_Thanh_Tien", "Thành tiền");
            foreach (var i in db.chia_tien_lan_rut_gan_nhat) {
                if (i.Value == 0)
                    continue;
                double thanh_tien = i.Key * i.Value;
                Data_Grid_View_Chia_Tien.Rows.Add(
                    i.Key.ToString("#,##0") + " VND",
                    i.Value.ToString(),
                    thanh_tien.ToString("#,##0") + " VND"
                    );
            }
        }

        private void Hien_Giao_Dich() {
            Data_Grid_View_Giao_Dich_Gan_Day.Columns.Clear();
            Data_Grid_View_Giao_Dich_Gan_Day.Columns.Add("g_magd", "Mã GD");   
            Data_Grid_View_Giao_Dich_Gan_Day.Columns.Add("g_loai", "Loại");
            Data_Grid_View_Giao_Dich_Gan_Day.Columns.Add("g_sotien", "Số tiền");
            Data_Grid_View_Giao_Dich_Gan_Day.Columns.Add("g_date", "Thời gian");

            for (int i = db.lich_su.Count - 1; i >= 0; i--) {   
                Giao_Dich gd = db.lich_su[i];
                Data_Grid_View_Giao_Dich_Gan_Day.Rows.Add(
                    gd.ma_giao_dich,
                    gd.loai_giao_dich,
                    gd.so_tien.ToString("#,##0") + " VND",
                    gd.date.ToString("HH:mm:ss dd/MM/yyyy")
                );
            }
        }

        private void Hien_Tong_Tien() {
            double tong = 0;
            foreach (var i in db.kho_tien)
                tong += i.Key * i.Value;
            label1.Text = "Tổng tiền: " + tong.ToString("#,##0") + " VND";
        }

        private void Quan_Ly_Dong_Tien_Load(object sender, EventArgs e) {
            Hien_Ban();
            Hien_View_Chia_Tien();
            Hien_Giao_Dich();
            Hien_Tong_Tien();
        }

        private void Btt_Rut_Nap_Tien(object sender, EventArgs e) {
            Button btt = (Button)sender;
            String detail_btt = btt.Name.Substring(btt.Name.IndexOf("_") + 1);
            if (detail_btt == "Nap_Tien")
                (new Form_Nap_Tien(db)).ShowDialog();
            else
                (new Form_Rut_Tien(db)).ShowDialog();
            Hien_Ban();
            Hien_View_Chia_Tien();
            Hien_Giao_Dich();
            Hien_Tong_Tien();
        }

        
    }
}
