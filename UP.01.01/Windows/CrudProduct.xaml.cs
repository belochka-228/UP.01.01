using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using Path = System.IO.Path;

namespace UP._01._01.Windows
{
    /// <summary>
    /// Логика взаимодействия для CrudProduct.xaml
    /// </summary>
    public partial class CrudProduct : Window
    {
        private string _selectedNewFilePath = null; //путь к новому файлу
        private string _currentSavedFilePath = null; //путь к текущему сохраненному файлу
        private readonly string _imagesFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images");
        private Products _currentProduct;
        public CrudProduct(Products products)
        {
            InitializeComponent();
            _currentProduct = products ?? new Products();
            _currentSavedFilePath = _currentProduct.Photo;
            FillFields();
            LoadData();
        }
        private void LoadData()
        {
            cmbCategory.ItemsSource = Core.Context.Categories.ToList();
            cmbManufacturer.ItemsSource = Core.Context.Manufacturers.ToList();
            cmbSupplier.ItemsSource = Core.Context.Suppliers.ToList();
        }
        private void FillFields()
        {
            if (!string.IsNullOrEmpty(_currentSavedFilePath))
            {
                string fileName = Path.GetFileName(_currentSavedFilePath);
                DisplayImage(Path.Combine(_imagesFolder, fileName));
            }


            if (!string.IsNullOrWhiteSpace(_currentProduct.Article))
            {
                spID.Visibility = Visibility.Visible;
                txtID.Text = _currentProduct.IDProduct.ToString();
                txtImage.Text = _currentProduct.Photo ?? string.Empty;
                txtName.Text = _currentProduct.ProductName;

                var cat = Core.Context.Categories.FirstOrDefault(c => c.CategoryID == _currentProduct.CategoryID);
                if (cat != null) cmbCategory.SelectedItem = cat;

                var man = Core.Context.Manufacturers.FirstOrDefault(m => m.ManufacturerID == _currentProduct.ManufacturerID);
                if (man != null) cmbManufacturer.SelectedItem = man;

                var sup = Core.Context.Suppliers.FirstOrDefault(s => s.SupplierID == _currentProduct.SupplierID);
                if (sup != null) cmbSupplier.SelectedItem = sup;

                txtDescription.Text = _currentProduct.Description;
                txtPrice.Text = _currentProduct.Price.ToString();
                txtUnit.Text = _currentProduct.Units.UnitName.ToString();
                txtQuantity.Text = _currentProduct.StockQuantity.ToString();
                txtDiscount.Text = _currentProduct.Discount.ToString();
            }
            else
            {
                spID.Visibility = Visibility.Collapsed;
                txtUnit.Text = "шт.";
            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text) ||
                cmbCategory.SelectedValue == null ||
                cmbManufacturer.SelectedValue == null ||
                cmbSupplier.SelectedValue == null ||
                string.IsNullOrWhiteSpace(txtPrice.Text) ||
                string.IsNullOrWhiteSpace(txtUnit.Text) ||
                string.IsNullOrWhiteSpace(txtQuantity.Text) ||
                string.IsNullOrWhiteSpace(txtDiscount.Text))
            {
                Message.MessageHelper.ShowError("Заполните обязательные поля!");
                return;
            }

            if (!decimal.TryParse(txtPrice.Text, out decimal price) || price <= 0)
            {
                Message.MessageHelper.ShowError("Цена должна быть числом больше 0");
                return;
            }

            if (!int.TryParse(txtQuantity.Text, out int quantity) || quantity < 0)
            {
                Message.MessageHelper.ShowError("Количество товара не может быть отрицательным");
                return;
            }

            if (!double.TryParse(txtDiscount.Text, out double discount) || discount < 0)
            {
                Message.MessageHelper.ShowError("Скидка должна быть числом не меньше 0");
                return;
            }

            if (!string.IsNullOrEmpty(_selectedNewFilePath))
            {
                try
                {
                    if (!Directory.Exists(_imagesFolder))
                    {
                        Directory.CreateDirectory(_imagesFolder);
                    }
                    string fileName = Path.GetFileName(_selectedNewFilePath);
                    string destinationPath = Path.Combine(_imagesFolder, fileName);
                    if (!string.Equals(_currentSavedFilePath, "picture.png"))
                    {
                        string oldImagePath = Path.Combine(_imagesFolder, _currentSavedFilePath);
                        if (File.Exists(oldImagePath) && !File.Equals(destinationPath, oldImagePath))
                        {
                            File.Delete(oldImagePath);
                        }
                    }
                    var encoder = new JpegBitmapEncoder();
                    encoder.Frames.Add(BitmapFrame.Create(ImgPreview.Source as BitmapImage));

                    using (var stream = new FileStream(destinationPath, FileMode.Create, FileAccess.Write, FileShare.None))
                    {
                        encoder.Save(stream);
                    }
                }
                catch (Exception ex)
                {
                    Message.MessageHelper.ShowError($"Ошибка при сохранении изображения: {ex.Message}");
                    return;
                }
            }
            _currentProduct.ProductName = txtName.Text.Trim();
            _currentProduct.Description = txtDescription.Text.Trim();
            _currentProduct.Photo = string.IsNullOrWhiteSpace(txtImage.Text) ? null : txtImage.Text.Trim();
            _currentProduct.CategoryID = (int)cmbCategory.SelectedValue;
            _currentProduct.ManufacturerID = (int)cmbManufacturer.SelectedValue;
            _currentProduct.SupplierID = (int)cmbSupplier.SelectedValue;
            _currentProduct.Price = price;
            _currentProduct.Units.UnitName = txtUnit.Text.Trim();
            _currentProduct.StockQuantity = quantity;
            _currentProduct.Discount = (decimal)discount;

            if (_currentProduct.IDProduct == 0)
            {
                Core.Context.Products.Add(_currentProduct);
            }

            try
            {
                Core.Context.SaveChanges();
                Message.MessageHelper.ShowInfo("Данные успешно сохранены!");
                Close();
            }
            catch (Exception ex)
            {
                Message.MessageHelper.ShowError($"Ошибка при сохранении: {ex.Message}");
            }
        }

        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            _selectedNewFilePath = null;
            Close();
        }

        private void BtnDowlound_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog()
            {
                Title = "Выберите изображение",
                Filter = "Изображения (*.jpg;*.jpeg;*.png)|*.jpg;*.jpeg;*.png"
            };
            if (openFileDialog.ShowDialog() == true)
            {
                _selectedNewFilePath = openFileDialog.FileName;
                txtImage.Text = Path.GetFileName(_selectedNewFilePath);
                DisplayImage(_selectedNewFilePath);
            }
        }
        /// <summary>
        /// Загружает изображение по указанному пути и отображает его в элементе предпросмотра <c>ImgPreview</c>.
        /// Если путь пустой или файл не существует, очищает текущее изображение.
        /// </summary>
        /// <param name="FileName">Полный путь к файлу изображения.</param>
        private void DisplayImage(string FileName)
        {
            if (string.IsNullOrWhiteSpace(FileName) || !File.Exists(FileName))
            {
                ImgPreview.Source = null;
                return;
            }
            BitmapImage bitmap = new BitmapImage();
            bitmap.BeginInit();
            bitmap.UriSource = new Uri(FileName);
            bitmap.CacheOption = BitmapCacheOption.OnLoad;
            bitmap.EndInit();

            ImgPreview.Source = bitmap;
        }
    }
}