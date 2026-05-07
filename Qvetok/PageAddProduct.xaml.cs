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
                    DataTable dtVid = new DataTable();
                    using (SqlCommand cmd = new SqlCommand("SELECT IDV, Vnaz FROM Vid", conn))
                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        adapter.Fill(dtVid);
                    }
                    CategoryComboBox.ItemsSource = dtVid.DefaultView;
                    CategoryComboBox.DisplayMemberPath = "Vnaz";
                    CategoryComboBox.SelectedValuePath = "IDV";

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
            openFileDialog.Filter = "Image files (*.jpg, *.jpeg, *.jpe, *.jfif, *.png) | *.jpg; *.jpeg; *.jpe; *.jfif; *.png";
            if (openFileDialog.ShowDialog() == true)
            {
                ImagePathTextBox.Text = openFileDialog.FileName;
            }
        }

        private void AddTovar_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Проверка на заполненность обязательных полей и выбор в ComboBox-ах
                if (string.IsNullOrWhiteSpace(TnazTextBox.Text) ||
                    CategoryComboBox.SelectedValue == null )
                 
                {
                    MessageBox.Show("Пожалуйста, заполните все обязательные поля.");
                    return;
                }

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = @"INSERT INTO [M].[dbo].[Tovars] 
                                     ([Tnaz], [IDM], [IDV], [IDF], [IDX], [Image], [Qena], [IDC],[IDT]) 
                                     VALUES 
                                     (@Tnaz, @IDM, @IDV, @IDF, @IDX, @Image, @Qena, @IDC,@IDT)";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Tnaz", TnazTextBox.Text);
                      
                        command.Parameters.AddWithValue("@Image", ImagePathTextBox.Text);
                        command.Parameters.AddWithValue("@Qena", QenaTextBox.Text);
                        command.Parameters.AddWithValue("@IDC", CategoryComboBox.SelectedValue);
                      

                        command.ExecuteNonQuery();
                    }
                }
                MessageBox.Show("Товар успешно добавлен!");
                ClearFields();

            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при добавлении товара: " + ex.Message);
            }
        }

        private void ClearFields()
        {
            TnazTextBox.Clear();
          
            CategoryComboBox.SelectedIndex = -1;
           
            ImagePathTextBox.Clear();
            QenaTextBox.Clear();
           
        }

        private void N_Click(object sender, RoutedEventArgs e)
        {
            if (NavigationService.CanGoBack)
            {
                NavigationService.GoBack();
            }
        }
    }
}
