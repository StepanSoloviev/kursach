using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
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
    /// Логика взаимодействия для PageAddProduct.xaml
    /// </summary>
    public partial class PageAddProduct : Page
    {
        private string connectionString = "Data Source=(localdb)\\mssqllocaldb;Initial Catalog=M;Integrated Security=True;";

       

        public PageAddProduct()
        {
            InitializeComponent();
            // Загружаем данные в ComboBox при создании страницы
            LoadComboBoxes();
        }

        private void LoadComboBoxes()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // --- 1. Загрузка Типов (для IDV) ---

                    // --- 2. Загрузка Категорий (для IDC) ---
                    DataTable dtCat = new DataTable();
                    using (SqlCommand cmd = new SqlCommand("SELECT IDV, Vnaz FROM Vid", conn))
                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        adapter.Fill(dtCat);
                    }
                    CategoryComboBox.ItemsSource = dtCat.DefaultView;
                    CategoryComboBox.DisplayMemberPath = "Vnaz";
                    CategoryComboBox.SelectedValuePath = "IDV";

                    // --- 3. Загрузка Производителей (для IDM) ---
                    DataTable dtProizv = new DataTable();
                    using (SqlCommand cmd = new SqlCommand("SELECT IDM, Mnaz FROM Material", conn))
                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        adapter.Fill(dtProizv);
                    }

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при загрузке данных: " + ex.Message);
            }

        }

        private void BrowseImage_Click(object sender, RoutedEventArgs e)
        {

            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Image files (*.jpg, *.jpeg, *.png) | *.jpg; *.jpeg; *.png";
            openFileDialog.Title = "Выберите изображение товара";

            if (openFileDialog.ShowDialog() == true)
            {
                ImagePathTextBox.Text = openFileDialog.FileName;
                LoadImagePreview(openFileDialog.FileName);
            }

        }
        private void LoadImagePreview(string imagePath)
        {
           

            try
            {
                var bitmap = new BitmapImage();
                bitmap.BeginInit();
                bitmap.UriSource = new Uri(imagePath);
                bitmap.CacheOption = BitmapCacheOption.OnLoad;
                bitmap.CreateOptions = BitmapCreateOptions.IgnoreImageCache;
                bitmap.EndInit();
                bitmap.Freeze(); // Для потокобезопасности

                ImagePreview.Source = bitmap;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при загрузки изображения: " + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                ImagePreview.Source = null;
            }
        }
        private void ImagePathTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            // Автоматический предпросмотр при изменении пути
            if (!string.IsNullOrEmpty(ImagePathTextBox.Text))
            {
                LoadImagePreview(ImagePathTextBox.Text);
            }
        }

        private void AddTovar_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Проверка на заполненность обязательных полей
                if (string.IsNullOrWhiteSpace(TnazTextBox.Text))
                {
                    MessageBox.Show("Пожалуйста, введите название товара.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (CategoryComboBox.SelectedValue == null)
                {
                    MessageBox.Show("Пожалуйста, выберите Вид.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

               

                if (string.IsNullOrWhiteSpace(QenaTextBox.Text))
                {
                    MessageBox.Show("Пожалуйста, введите Цена.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Проверка цены
                decimal price;
                if (!decimal.TryParse(QenaTextBox.Text, out price))
                {
                    MessageBox.Show("Цена должна быть числовым значением.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Проверка кода товара
                if (string.IsNullOrWhiteSpace(KTextBox.Text))
                {
                    MessageBox.Show("Пожалуйста, введите Код товара.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    string query = @"INSERT INTO [Tovars] 
                             ([Tnaz], [IDM], [IDV], [IDF], [IDX], [Image1], [Qena], [IDC], [IDT]) 
                             VALUES 
                             (@Tnaz, @IDM, @IDV, @IDF, @IDX, @Image1, @Qena, @IDC, @IDT)";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Tnaz", TnazTextBox.Text);
                   
                        command.Parameters.AddWithValue("@IDV", CategoryComboBox.SelectedValue);
                    
                        command.Parameters.AddWithValue("@Image1", ImagePathTextBox.Text ?? "");
                        command.Parameters.AddWithValue("@Qena", price);
                      
                        command.Parameters.AddWithValue("@IDT", KTextBox.Text);

                        int rowsInserted = command.ExecuteNonQuery();

                        if (rowsInserted > 0)
                        {
                            MessageBox.Show("Товар успешно добавлен!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                            ClearFields();
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                // Обрабатываем ALL SQL ошибки включая превышение размера параметра
                string errorMessage = ex.Message;

                if (errorMessage.Contains("anski") || errorMessage.Contains("overflow") || errorMessage.Contains("длина"))
                {
                    MessageBox.Show("Ошибка: Размер поля слишком большой. Уменьшите длину текста в полях.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
                else
                {
                    MessageBox.Show("Ошибка SQL: " + ex.Message + "\n\nВероятно, таблица Tovars не существует или колонки не совпадают.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при добавлении товара: " + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ClearFields()
        {
            TnazTextBox.Clear();
          
            CategoryComboBox.SelectedIndex = -1;
           
            ImagePathTextBox.Clear();
            QenaTextBox.Clear();
            KTextBox.Clear();
        }

        private void N_Click(object sender, RoutedEventArgs e)
        {
            AppData.AppFreyn.frameMain.Navigate(new PageA());
        }

        private void CategoryComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }

        private void TypeComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }


    }
}

