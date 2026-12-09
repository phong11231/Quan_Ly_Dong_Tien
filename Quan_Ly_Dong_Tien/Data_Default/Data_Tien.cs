using System;
using System.Collections.Generic;
using System.Text;

namespace Quan_Ly_Dong_Tien.Data_Default {
    public class Data_Tien {
        public Dictionary<double, double> kho_tien = new() {
                {500000, 50},
                {200000, 50},
                {100000, 100},
                {50000, 100},
                {20000, 200},
                {10000, 200},
                {5000, 300},
                {2000, 500},
                {1000, 1000}
        };
        public Dictionary<double, int> chia_tien_lan_rut_gan_nhat = new Dictionary<double, int>();
        public List<Giao_Dich> lich_su = new List<Giao_Dich>();
    }
}
