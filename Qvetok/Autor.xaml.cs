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
    /// Логика взаимодействия для Autor.xaml
    /// </summary>
    public partial class Autor : Page
    {
        public Autor()
        {
            InitializeComponent();
        }
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            AppData.AppFreyn.frameMain.Navigate(new Registr1());
        }
       
        private void Button_Click_1(object sender, RoutedEventArgs e)
        {

            try
            {
                var userObj = AppData.AppConect.model0db.Pol.FirstOrDefault(x => x.Login == txtl.Text && x.Password == txtp.Password);

                if (userObj == null)
                {
                    MessageBox.Show("Такого пользователя нет", "Ошибка Авторизации",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
                else
                {
                    AppData.AppConect.CurrentUserId = userObj.IDP;

                    if (userObj.Id == 1) // Администратор
                    {
                        MessageBox.Show("Здравствуйте, Администратор " + userObj.FIO + "!",
                            "Уведомление", MessageBoxButton.OK, MessageBoxImage.Information);
                        AppData.AppFreyn.frameMain.Navigate(new PageA());
                    }
                    else if (userObj.Id == 2) // Обычный пользователь
                    {
                        MessageBox.Show("Здравствуйте, " + userObj.FIO + "!",
                            "Уведомление", MessageBoxButton.OK, MessageBoxImage.Information);
                        AppData.AppFreyn.frameMain.Navigate(new PageT1());
                    }
                    else
                    {
                        MessageBox.Show("Ваша роль не определена. Обратитесь к администратору.",
                            "Ошибка доступа", MessageBoxButton.OK, MessageBoxImage.Warning);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Критическая ошибка приложения",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }

        }
    }
}
