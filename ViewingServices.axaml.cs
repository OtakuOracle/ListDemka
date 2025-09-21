using Avalonia.Controls;
using Avalonia.Interactivity;
using TaxiOrder.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Avalonia.Media.Imaging;
using System.Collections.ObjectModel;
using static System.Net.Mime.MediaTypeNames;

namespace TaxiOrder
{
    public partial class ViewingServices : Window
    {
        ObservableCollection<ProductPresenter> products;
        public ViewingServices()
        {
            InitializeComponent();
            using var context = new VakhitovaContext();
            var dataSource = context.Products.Select(product => new ProductPresenter
            {
                Id = product.Id,
                //etc
                Title = product.Title,
                Cost = product.Cost,

            });
            products = new ObservableCollection<ProductPresenter>(dataSource);
            ProductBox.ItemsSource = products;
        }
    }

    public class ProductPresenter(): Product
    {
        Bitmap? Image { get
            {
                try
                {
                    return new Bitmap(Mainimagepath);

                }
                catch
                {
                    return null;
                }

            }
    }


}