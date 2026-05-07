using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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
using Qvetok.AppData;


namespace Qvetok
{
    /// <summary>
    /// Логика взаимодействия для PageA.xaml
    /// </summary>
    public partial class PageA : Page
    {
        public PageA()
        {

            InitializeComponent();
            listProducts.ItemsSource = AppConect.model0db.Tovars.ToList();
            Fill();
            // Проверяем роль пользователя
            // Меняем кнопку в зависимости от роли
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

        private void Button_Click_3(object sender, RoutedEventArgs e)
        {
            var navService = NavigationService.GetNavigationService(this);

            if (navService != null)
            {
                // Создаём экземпляр целевой страницы
                // Replace 'PageB' на реальное имя вашей второй страницы
                var nextPage = new PageAddProduct();

                // Если нужно передать данные, используйте свойство Tag или другой способ
                // Например, если Tag содержит ID товара:
                // nextPage.DataContext = ((Button)sender).Tag;

                // Выполняем переход
                navService.Navigate(nextPage);
            }
        }

        private void Button_Click_2(object sender, RoutedEventArgs e)
        {
            
            try
            {
                var button = sender as Button;
                if (button?.Tag == null) return;

                int tovarId = (int)button.Tag;

                // Находим товар по ID
                var tovar = AppConect.model0db.Tovars.FirstOrDefault(t => t.IDT == tovarId);
                if (tovar == null)
                {
                    MessageBox.Show("Товар не найден!");
                    return;
                }

                // Подтверждение удаления
                var result = MessageBox.Show($"Удалить товар '{tovar.Tnaz}'?",
                                           "Подтверждение",
                                           MessageBoxButton.YesNo,
                                           MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    // Удаляем товар из контекста
                    AppConect.model0db.Tovars.Remove(tovar);

                    // Сохраняем изменения в БД
                    AppConect.model0db.SaveChanges();

                    // Обновляем список
                    listProducts.ItemsSource = TovarList();

                    MessageBox.Show("Товар успешно удален!", "Успех",
                                  MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при удалении товара: {ex.Message}",
                               "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        

        }

        private void GoToAddProductButton_Click(object sender, RoutedEventArgs e)
        {
            var mainWindow = Window.GetWindow(this);

            if (mainWindow != null)
            {
                // 2. Ищем элемент Frame в главном окне по его имени.
                //    Убедитесь, что в MainWindow.xaml у Frame есть имя "MainFrame".
                var frame = mainWindow.FindName("MainFrame") as Frame;

                if (frame != null)
                {
                    // 3. Выполняем навигацию на новую страницу PageAddProduct.
                    frame.Navigate(new PageAddProduct());
                }
            }
        }

        private void N_Click(object sender, RoutedEventArgs e)
        {
            if (NavigationService.CanGoBack)
            {
                NavigationService.GoBack();
            }

        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            AppData.AppFreyn.frameMain.Navigate(new Registr2());
        }
    }
}