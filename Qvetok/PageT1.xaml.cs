using Qvetok.AppData;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Qvetok
{
    /// <summary>
    /// Логика взаимодействия для PageT1.xaml
    /// </summary>
    public partial class PageT1 : Page
    {
        public PageT1()
        {
            InitializeComponent();
            listProducts.ItemsSource = AppConect.model0db.Tovars.ToList();
            Fill();
       
        }




        public void Fill()
        {
            ComboFilter.SelectedIndex = 0;
         

            var Vids = AppConect.model0db.Vid;
            ComboFilter.Items.Add("Вид");
            foreach (var item in Vids)
            {
                ComboFilter.Items.Add(item.Vnaz);
            }
           


        }

        private T FindVisualChild<T>(DependencyObject obj) where T : DependencyObject
        {
            for (int i = 0; i < VisualTreeHelper.GetChildrenCount(obj); i++)
            {
                var child = VisualTreeHelper.GetChild(obj, i);
                if (child != null && child is T)
                    return (T)child;
                else
                {
                    var childOfChild = FindVisualChild<T>(child);
                    if (childOfChild != null)
                        return childOfChild;
                }
            }
            return null;
        }
        private void AdminButton_Click(object sender, RoutedEventArgs e)
        {
        }

        private void Button_Click_Delete(object sender, RoutedEventArgs e)
        {
            // Логика удаления товара (для админа)
        }

        private void Button_Click_Manage(object sender, RoutedEventArgs e)
        {
            // Логика перехода к управлению (для админа)
        }
        Tovars[] TovarList()
        {
            try
            {
                List<Tovars> recipes = AppConect.model0db.Tovars.ToList();
                if (ComboSearch != null)
                {
                    recipes = recipes.Where(x =>
                    x.Tnaz.ToLower().Contains(ComboSearch.Text.ToLower())).ToList();

                }
               

                
                if (ComboFilter.SelectedIndex > 0)
                {
                    switch (ComboFilter.SelectedIndex)
                    {
                        case 1:
                            recipes = recipes.Where(x => x.IDV == 1).ToList();
                            break;
                        case 2:
                            recipes = recipes.Where(x => x.IDV == 2).ToList();
                            break;
                        case 3:
                            recipes = recipes.Where(x => x.IDV == 3).ToList();
                            break;
                        case 4:
                            recipes = recipes.Where(x => x.IDV == 4).ToList();
                            break;
                    }
                }
              
                return recipes.ToArray();
            }


            catch
            {
                System.Windows.MessageBox.Show("Повторите попытку позже");
                return null;
            }
        }



        private void ComboFilter_SelectionChanger(object sender, SelectionChangedEventArgs e)
        {
            listProducts.ItemsSource = TovarList();
        }
        private void ComboM_SelectionChanger(object sender, SelectionChangedEventArgs e)
        {
            listProducts.ItemsSource = TovarList();
        }

        private void ComboSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            listProducts.ItemsSource = TovarList();
        }

        private void ComboSort_SelectionChanger(object sender, SelectionChangedEventArgs e)
        {
            listProducts.ItemsSource = TovarList();

        }
        private void TextSea(object sender, SelectionChangedEventArgs e)
        {
            listProducts.ItemsSource = TovarList();
        }



        private void Tovari(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {

        }


        private ObservableCollection<CartItem> _cartItems = new ObservableCollection<CartItem>();


        // Предполагаем, что _cartItems объявлен как:
        // private ObservableCollection<CartItem> _cartItems = new ObservableCollection<CartItem>();

        private void Button_Click_2(object sender, RoutedEventArgs e)
        {
            if (sender is System.Windows.Controls.Button button && button.DataContext is var item)
            {
                // Получаем ID товара из контекста данных
                if (item.GetType().GetProperty("IDT")?.GetValue(item) is int IDT)
                {
                    int IDP = AppData.AppConect.CurrentUserId;

                    // Ищем уже существующую запись в заказе для этого товара и пользователя
                    var existingBasketItem = AppConect.model0db.Cart
                        .FirstOrDefault(z => z.IDT == IDT && z.IDP == IDP);

                    if (existingBasketItem != null)
                    {
                        // Товар уже есть в заказе — увеличиваем количество
                        existingBasketItem.K += 1;
                        AppConect.model0db.SaveChanges();
                        System.Windows.MessageBox.Show("Количество увеличено");
                    }
                    else
                    {
                        // Товара ещё нет в заказе — добавляем новую запись
                        Cart basketObj = new Cart();
                        basketObj.IDT = IDT;
                        basketObj.K = 1;
                        basketObj.IDP = IDP;
                        AppConect.model0db.Cart.Add(basketObj);
                        AppConect.model0db.SaveChanges();
                        System.Windows.MessageBox.Show("Добавлено");
                    }
                }
                else
                {
                    System.Windows.MessageBox.Show("Ошибка: не удалось получить ID товара");
                }
            }
        }
        public class ByteArrayToImageConverter : IValueConverter
        {
            public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
            {
                if (value is byte[] byteArray && byteArray.Length > 0)
                {
                    using (var ms = new MemoryStream(byteArray))
                    {
                        var image = new BitmapImage();
                        image.BeginInit();
                        image.CacheOption = BitmapCacheOption.OnLoad;
                        image.StreamSource = ms;
                        image.EndInit();
                        image.Freeze(); // Для потокобезопасности
                        return image;
                    }
                }
                return null;
            }

            public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            {
                throw new NotImplementedException();
            }
        }
        private void AdminDeleteButton_Click(object sender, RoutedEventArgs e)
        {

        }
        private void AdminOrdersButton_Click(object sender, RoutedEventArgs e)
        {

        }

        private void Button_Click_3(object sender, RoutedEventArgs e)
        {
            var mainWindow = System.Windows.Application.Current.MainWindow as MainWindow;

            if (mainWindow != null)
            {
                AppData.AppFreyn.frameMain.Navigate(new Cart1());
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (NavigationService.CanGoBack)
            {
                NavigationService.GoBack();
            }
        }
    }
}



