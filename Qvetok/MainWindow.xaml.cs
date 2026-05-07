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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Qvetok
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            AppData.AppFreyn.frameMain.Navigate(new Registr1());
        }
        private void txtl_TextChanged(object sender, EventArgs e)
        {
            // Ваш код здесь
        }
        private void Button_Click_1(object sender, RoutedEventArgs e)
        {

            try
            {
                var userObj = AppData.AppConect.model0db.Pol.FirstOrDefault(x => x.Login == txtl.Text && x.Password == txtp.Password);
                if (userObj == null)
                {
                    MessageBox.Show("Такого пользотеля нет", "Ошибка Авторизвции", MessageBoxButton.OK, MessageBoxImage.Error);
                }
                else
                {
                    AppData.AppConect.CurrentUserId = userObj.IDP;

                    // Проверяем роль пользователя
                    if (userObj.Id == 1) // Убедитесь, что строка совпадает с данными в БД
                    {
                        MessageBox.Show("Здравствуйте, Администратор " + userObj.FIO + "!", "Уведомление", MessageBoxButton.OK, MessageBoxImage.Information);
                        AppData.AppFreyn.frameMain.Navigate(new PageA()); // Страница для администратора
                    }
                    else if (userObj.Id == 2) // Обычный пользователь a
                    {
                        MessageBox.Show("Здравствуйте, " + userObj.FIO + "!", "Уведомление", MessageBoxButton.OK, MessageBoxImage.Information);
                        AppData.AppFreyn.frameMain.Navigate(new PageT1()); // Страница для обычного пользователя
                    }
                    else
                    {
                        // Если роль неизвестна
                        MessageBox.Show("Ваша роль не определена. Обратитесь к администратору.", "Ошибка доступа", MessageBoxButton.OK, MessageBoxImage.Warning);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("" + ex.Message.ToString(), "Критическая ошибка приложение", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
    }
}
