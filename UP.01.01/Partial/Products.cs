using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UP._01._01
{
    public partial class Products
    {
        public string ImagePath => Photo != null ? $"/Images/{Photo}" : "/Images/picture.png";
    }
}
