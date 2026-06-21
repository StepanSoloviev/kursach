using QRCoder;
using System;
using System.Data.SqlClient;
using System.Drawing.Imaging;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;

namespace Qvetok
{
    /// <summary>
    /// Логика взаимодействия для CheckPage.xaml
    /// </summary>
    public partial class CheckPage : Page
    {
        
            private int orderId;

        public CheckPage(int orderId)
        {
            InitializeComponent();
            this.orderId = orderId;

            LoadOrderInfo();
            GenerateQrCode();
        }

        private void LoadOrderInfo()
        {
            string connStr = "Server=(localdb)\\mssqllocaldb ;Database=Qvet;Trusted_Connection=true;"; // твоя строка

            using (var conn = new SqlConnection(connStr))
            {
                conn.Open();

                // Загрузка заголовка заказа
                using (var cmd = new SqlCommand(
                    @"SELECT Id, OrderDate, TotalPrice
                      FROM Orders
                      WHERE Id = @OrderId",
                    conn))
                {
                    cmd.Parameters.AddWithValue("@OrderId", orderId);

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            int id = reader.GetInt32(reader.GetOrdinal("Id"));
                            DateTime orderDate = reader.GetDateTime(reader.GetOrdinal("OrderDate"));
                            decimal totalPrice = reader.GetDecimal(reader.GetOrdinal("TotalPrice"));

                            OrderInfoText.Text = $"Заказ №{id}\n" +
                                                 $"Дата: {orderDate:dd.MM.yyyy HH:mm}\n" +
                                                 $"Сумма: {totalPrice:C}";
                        }
                    }
                }
            }
        }
        private string GetOrderQrText(int orderId)
        {
            string connStr = "Server=(localdb)\\mssqllocaldb;Database=Qvet1;Trusted_Connection=true;";

            var sb = new System.Text.StringBuilder();
            sb.AppendLine($"Order {orderId}:");

            using (var conn = new SqlConnection(connStr))
            {
                conn.Open();

                using (var cmd = new SqlCommand(
                    @"SELECT T.Tnaz, T.Qena, OI.Count
              FROM OrderItems OI
              INNER JOIN Tovars T ON OI.TovarId = T.IDT
              WHERE OI.OrderId = @OrderId",
                    conn))
                {
                    cmd.Parameters.AddWithValue("@OrderId", orderId);

                    using (var reader = cmd.ExecuteReader())
                    {
                        bool hasItems = false;

                        while (reader.Read())
                        {
                            string name = reader.GetString(reader.GetOrdinal("Tnaz"));
                            decimal price = reader.GetDecimal(reader.GetOrdinal("Qena"));
                            int count = reader.GetInt32(reader.GetOrdinal("Count"));

                            sb.AppendLine($"{name} | Цена: {price:C} | Кол-во: {count}");
                            hasItems = true;
                        }

                        if (!hasItems)
                        {
                            sb.AppendLine("В заказе нет товаров.");
                        }
                    }
                }
            }

            return sb.ToString();
        }
        private void GenerateQrCode()
        {
            // Получаем текст с товарами заказа
            string qrText = GetOrderQrText(orderId);

            using (var qrGenerator = new QRCodeGenerator())
            {
                var qrCodeData = qrGenerator.CreateQrCode(qrText, QRCodeGenerator.ECCLevel.Q);
                using (var qrCode = new QRCode(qrCodeData))
                {
                    var bitmap = qrCode.GetGraphic(20);

                    // Конвертируем Bitmap в BitmapImage для WPF
                    var bitmapImage = BitmapToImageSource(bitmap);
                    QrCodeImage.Source = bitmapImage;
                }
            }
        }

        private BitmapImage BitmapToImageSource(System.Drawing.Bitmap bitmap)
        {
            using (var stream = new MemoryStream())
            {
                bitmap.Save(stream, ImageFormat.Png);
                stream.Position = 0;

                var bitmapImage = new BitmapImage();
                bitmapImage.BeginInit();
                bitmapImage.StreamSource = stream;
                bitmapImage.CacheOption = BitmapCacheOption.OnLoad;
                bitmapImage.EndInit();
                bitmapImage.Freeze();

                return bitmapImage;
            }
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            if (NavigationService.CanGoBack)
            {
                NavigationService.GoBack();
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {

        }
    }
}