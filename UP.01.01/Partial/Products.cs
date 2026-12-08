using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media.Imaging;

namespace UP._01._01
{
    public partial class Products
    {
        public BitmapImage CoverPath
        {
            get
            {
                var fileName = Photo == null ? "picture.png" : Photo;
                var ImagePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images", fileName);
                if (!File.Exists(ImagePath)) return null;

                BitmapImage bitmapImage = new BitmapImage();
                using (var stream = new FileStream(ImagePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                {
                    bitmapImage.BeginInit();
                    bitmapImage.CacheOption = BitmapCacheOption.OnLoad;
                    bitmapImage.StreamSource = stream;
                    bitmapImage.EndInit();
                }
                bitmapImage.Freeze();
                return bitmapImage;
            }
        }
    }
}
