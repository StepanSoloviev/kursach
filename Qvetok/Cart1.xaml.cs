using Qvetok.AppData;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data.SqlClient;
using System.Globalization;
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
    /// Логика взаимодействия для Cart1.xaml
    /// </summary>
    public partial class Cart1 : Page
    {
        private ObservableCollection<CartItem> _cartItems = new ObservableCollection<CartItem>();

        public Cart1()
        {
            InitializeComponent();
            LoadCart();
        }

        private void LoadCart()
        {
            var currentUserId = AppData.AppConect.CurrentUserId;

            var items = AppConect.model0db.Cart
                .Where(z => z.IDP == currentUserId)  // ← должно работать!
                .Join(AppConect.model0db.Tovars,
                      z => z.IDT,
                      t => t.IDT,
                      (z, t) => new CartItem
                      {
                          IDZ = z.IDC,     // ID записи для удаления
                          IDT = t.IDT,
                          Name = t.Tnaz,
                          Price = (decimal)t.Qena,
                          Quantity = (int)z.K,
                      })
                .ToList();

            _cartItems.Clear();
            foreach (var item in items)
                _cartItems.Add(item);

            CartListView.ItemsSource = _cartItems;
            UpdateTotalPrice();
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && int.TryParse(button.Tag?.ToString(), out int zakazId))
            {
                try
                {
                    using (var db = AppConect.model0db)
                    {
                        var zakazItem = db.Cart.Find(zakazId);  // ← IDZ!
                        if (zakazItem != null)
                        {
                            db.Cart.Remove(zakazItem);
                            db.SaveChanges();
                        }
                    }

                    var item = _cartItems.FirstOrDefault(x => x.IDZ == zakazId);
                    if (item != null)
                        _cartItems.Remove(item);

                    UpdateTotalPrice();
                    MessageBox.Show("Товар удалён из корзины!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка удаления: {ex.Message}");
                }
            }
        }

        private void UpdateTotalPrice()
        {
            decimal total = _cartItems.Sum(item => item.Price * item.Quantity);
            TotalSumText.Text = total.ToString("C", CultureInfo.GetCultureInfo("ru-RU"));
        }

        private void PlaceOrderButton_Click(object sender, RoutedEventArgs e)
        {
            if (_cartItems.Count == 0)
            {
                MessageBox.Show("Корзина пуста!");
                return;
            }

            try
            {
                int orderId = CreateOrderFromCart(AppData.AppConect.CurrentUserId);

                if (orderId < 0)
                {
                    MessageBox.Show("Не удалось оформить заказ. Проверьте базу данных.");
                    return;
                }

                _cartItems.Clear();
                UpdateTotalPrice();

               var checkPage = new CheckPage(orderId);
              NavigationService.Navigate(checkPage);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка оформления заказа:\n{ex.Message}");
            }
        }

        private int CreateOrderFromCart(int userId)
        {
            string connStr = "Server=(localdb)\\mssqllocaldb;Database=Qvet1;Trusted_Connection=true;";

            using (var conn = new SqlConnection(connStr))
            {
                conn.Open();
                using (var trans = conn.BeginTransaction())
                {
                    try
                    {
                        // 1. Создать заказ
                        int orderId;
                        using (var cmd = new SqlCommand(
                            "INSERT INTO Orders (UserId, OrderDate, TotalPrice) VALUES (@UserId, GETDATE(), 0); SELECT SCOPE_IDENTITY();",
                            conn, trans))
                        {
                            cmd.Parameters.AddWithValue("@UserId", userId);
                            orderId = Convert.ToInt32(cmd.ExecuteScalar());
                        }

                        // 2. Перенести товары
                        using (var cmd = new SqlCommand(
                            "INSERT INTO OrderItems (OrderId, TovarId, Count, Price) " +
                            "SELECT @OrderId, Z.IDT, Z.K, T.Qena FROM Cart Z " +
                            "INNER JOIN Tovars T ON Z.IDT = T.IDT WHERE Z.IDP = @UserId;",
                            conn, trans))
                        {
                            cmd.Parameters.AddWithValue("@OrderId", orderId);
                            cmd.Parameters.AddWithValue("@UserId", userId);
                            int rows = cmd.ExecuteNonQuery();

                            if (rows == 0)
                            {
                                trans.Rollback();
                                return -1;
                            }
                        }

                        // 3. Обновить сумму
                        using (var cmd = new SqlCommand(
                            @"UPDATE Orders SET TotalPrice = (
                                SELECT SUM(OI.Count * T.Qena) 
                                FROM OrderItems OI 
                                INNER JOIN Tovars T ON OI.TovarId = T.IDT 
                                WHERE OI.OrderId = @OrderId
                            ) WHERE Id = @OrderId;", conn, trans))
                        {
                            cmd.Parameters.AddWithValue("@OrderId", orderId);
                            cmd.ExecuteNonQuery();
                        }

                        // 4. Очистить корзину
                        using (var cmd = new SqlCommand("DELETE FROM Cart WHERE IDP = @UserId", conn, trans))
                        {
                            cmd.Parameters.AddWithValue("@UserId", userId);
                            cmd.ExecuteNonQuery();
                        }

                        trans.Commit();
                        return orderId;
                    }
                    catch (Exception ex)
                    {
                        trans.Rollback();
                        throw;
                    }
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

        private void CartListView_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }
    }
}