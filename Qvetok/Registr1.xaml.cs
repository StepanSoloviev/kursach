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
    /// Логика взаимодействия для Registr1.xaml
    /// </summary>
    public partial class Registr1 : Page
    {
        public Registr1()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)

        {
            try
            {
                // 1. Проверка на существующего пользователя с таким логином
                if (AppData.AppConect.model0db.Pol.Any(x => x.Login == txtl.Text))
                {
                    MessageBox.Show("Пользователь с таким логином уже есть!", "Уведомление", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                // 2. Проверка на заполнение всех полей
                if (String.IsNullOrEmpty(txtl.Text) || String.IsNullOrEmpty(txtf.Text) ||
                    String.IsNullOrEmpty(txtp.Password) || String.IsNullOrEmpty(txtpp.Password) ||
                    String.IsNullOrEmpty(txtt.Text))
                {
                    MessageBox.Show("Не заполнены все поля!", "Уведомление", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                // 3. Проверка совпадения паролей
                if (txtp.Password != txtpp.Password)
                {
                    MessageBox.Show("Пароли не совпадают!", "Уведомление", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // 4. Логика определения роли для нового пользователя
                int roleIdToAssign;

                // Проверяем, есть ли в таблице Pol уже зарегистрированные пользователи.
                // Если нет, то это первый пользователь -> Админ.
                if (!AppData.AppConect.model0db.Pol.Any())
                {
                    // Получаем роль "Admin" из таблицы Roles.
                    // Используем FirstOrDefault на случай, если по какой-то причине роли нет.
                    var adminRole = AppData.AppConect.model0db.Roles.FirstOrDefault(r => r.Name == "Admin");

                    if (adminRole == null)
                    {
                        MessageBox.Show("Критическая ошибка: роль 'админ' не найдена в базе данных.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }
                    roleIdToAssign = adminRole.Id;
                }
                else
                {
                    // Если пользователи уже есть, назначаем роль "User".
                    var userRole = AppData.AppConect.model0db.Roles.FirstOrDefault(r => r.Name == "User");

                    if (userRole == null)
                    {
                        MessageBox.Show("Критическая ошибка: роль 'User' не найдена в базе данных.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }
                    roleIdToAssign = userRole.Id;
                }

                // 5. Создание и сохранение нового пользователя
                Pol userObj = new Pol()
                {
                    Login = txtl.Text,
                    FIO = txtf.Text,
                    Password = txtp.Password,
                    Tel = txtt.Text,
                    Id = roleIdToAssign // Присваиваем ID нужной роли
                };

                AppData.AppConect.model0db.Pol.Add(userObj);
                AppData.AppConect.model0db.SaveChanges();

                // Сообщение об успешной регистрации
                string message = roleIdToAssign == 1 ? "Вы стали первым пользователем и были назначены администратором!" : "Регистрация прошла успешно!";
                MessageBox.Show(message, "Уведомление", MessageBoxButton.OK, MessageBoxImage.Information);

                AppData.AppFreyn.frameMain.GoBack();
            }
            catch (FormatException)
            {
                // Специфическая обработка ошибки парсинга числа (например, в поле Tel)
                MessageBox.Show("Неверный формат номера телефона. Введите только цифры.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (Exception ex)
            {
                // Общая обработка других ошибок
                MessageBox.Show("Ошибка при добавлении данных! Подробности: " + ex.Message, "Уведомление", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void TextBox_TextChanged(object sender, TextChangedEventArgs e)
        {

        }

        private void txtt_TextChanged(object sender, TextChangedEventArgs e)
        {

        }
    }
}
