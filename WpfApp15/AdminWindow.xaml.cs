using System;
using System.Collections.Generic;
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
using WpfApp15.Data;
using WpfApp15.Models;

namespace WpfApp15
{
    /// <summary>
    /// Interaction logic for AdminWindow.xaml
    /// </summary>
    public partial class AdminWindow : Window
    {
        public AdminWindow()
        {
            InitializeComponent();
            LoadData();
        }
        public void LoadData()
        {
            using (var db = new MyDbcontext())
            {
                var all_Products = db.Products.ToList();
                dataGridProducts.ItemsSource = all_Products;
            }

            //dataGridProducts.ItemsSource=
        }

        private void btn_addproduct_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(txt_productname.Text)||string.IsNullOrEmpty(txt_quantity2.Text)||string.IsNullOrEmpty(txt_price.Text)||string.IsNullOrEmpty(txt_Id.Text))
            {
                MessageBox.Show("Please fill all fields.", "Input Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            if (!txt_price.Text.Trim().All(char.IsDigit)||!txt_quantity2.Text.Trim().All(char.IsDigit))
            {
                MessageBox.Show("Please enter valid (Number) values for Price and Quantity.", "Input Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            string destriptiondeafault = "no description";
            int product_Id = int.Parse(txt_Id.Text);
            using (var db = new MyDbcontext())
            {
                var checkproduct = db.Products.FirstOrDefault(t => t.Product_ID==product_Id||t.Product_Name==txt_productname.Text);
                if (checkproduct!=null)
                {
                    MessageBox.Show("This Product Exists Alroady!");
                    return;
                }
                var newproduct = new Product
                {
                    Product_ID= product_Id,
                    Product_Name=txt_productname.Text,
                    Product_Price=decimal.Parse(txt_price.Text),
                    Product_Description= destriptiondeafault,
                    Product_Amount=int.Parse(txt_quantity2.Text)
                };
                db.Products.Add(newproduct);
                db.SaveChanges();
                MessageBox.Show("Product Added Succefully😉💕");
                LoadData();
            }
        }

        private void btn_edit_Click(object sender, RoutedEventArgs e)
        {
            string destriptiondeafault = "no description";
            if (string.IsNullOrEmpty(txt_productname.Text)||string.IsNullOrEmpty(txt_quantity2.Text)||string.IsNullOrEmpty(txt_price.Text)||string.IsNullOrEmpty(txt_Id.Text))
            {
                MessageBox.Show("Please fill all fields.", "Input Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            if (!txt_price.Text.Trim().All(char.IsDigit)||!txt_quantity2.Text.Trim().All(char.IsDigit))
            {
                MessageBox.Show("Please enter valid (Number) values for Price and Quantity.", "Input Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            using (var db = new MyDbcontext())
            {
                var prduct = dataGridProducts.SelectedItem;
                if (prduct==null)
                {
                    MessageBox.Show("Please select a product to edit.", "Selection Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
                int Id = int.Parse(txt_Id.Text);
                var checkvalid = db.Products.FirstOrDefault(t => t.Product_ID==Id);
                if (checkvalid!=null)
                {
                    checkvalid.Product_Name=txt_productname.Text;
                    checkvalid.Product_Price=decimal.Parse(txt_price.Text);
                    checkvalid.Product_Amount=int.Parse(txt_quantity2.Text);
                    checkvalid.Product_ID =int.Parse(txt_Id.Text);
                    checkvalid.Product_Description=destriptiondeafault;
                    db.SaveChanges();
                    MessageBox.Show("Product Edited Succefully🥳💕");
                    txt_Id.Clear();
                    txt_price.Clear();
                    txt_productname.Clear();
                    txt_quantity2.Clear();
                    LoadData();

                }

            }

        }
        private void dataGridProducts_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dataGridProducts.SelectedItem==null)
            {
                return;
            }
            dynamic selectedpro = dataGridProducts.SelectedItem;
            txt_Id.Text=selectedpro.Product_ID.ToString();
            txt_productname.Text=selectedpro.Product_Name;
            txt_price.Text=selectedpro.Product_Price.ToString();
            txt_quantity2.Text=selectedpro.Product_Amount.ToString();
        }

        private void btn_deleteProduct_Click(object sender, RoutedEventArgs e)
        {
            var prduct = dataGridProducts.SelectedItem;
            if (prduct == null)
            {
                MessageBox.Show("Please select a product to delete.", "Selection Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            using (var db = new MyDbcontext())
            {
                dynamic selectedpro = dataGridProducts.SelectedItem;
                int Id = selectedpro.Product_ID;
                var checkvalid = db.Products.FirstOrDefault(t => t.Product_ID == Id);
                if (checkvalid != null)
                {
                    db.Products.Remove(checkvalid);
                    db.SaveChanges();
                    MessageBox.Show("Product Deleted Succefully🗑️💔");
                    txt_Id.Clear();
                    txt_price.Clear();
                    txt_productname.Clear();
                    txt_quantity2.Clear();
                    LoadData();
                }
            }
        }

    }
}
