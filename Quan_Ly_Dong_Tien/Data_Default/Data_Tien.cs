using System;
using System.Collections.Generic;
using System.Text;

namespace Quan_Ly_Dong_Tien.Data_Default {
    public class Data_Tien {
        public Dictionary<double, double> kho_tien = new() {
                {500000, 0},
                {200000, 0},
                {100000, 0},
                {50000, 0},
                {20000, 0},
                {10000, 0},
                {5000, 0},
                {2000, 0},
                {1000, 0}
        };
        public Dictionary<double, int> chia_tien_lan_rut_gan_nhat = new Dictionary<double, int>();
        public List<Giao_Dich> lich_su = new List<Giao_Dich>();
    }
}
