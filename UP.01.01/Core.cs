using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace UP._01._01
{
    public static class Core
    {
        public static SaleShoesEntities Context =  new SaleShoesEntities();
    }
    public static class Manager
    {
        public static Frame MainFrame { get; set; }
    }
}
