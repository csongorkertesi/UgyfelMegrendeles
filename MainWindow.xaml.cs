using System.Data;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using MySql.Data.MySqlClient;

namespace UgyfelMegrendeles
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public static string connectionString = "server=localhost;user=root;database=shop;password='';";

        public MainWindow()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                using MySqlConnection connection = new MySqlConnection(connectionString);
                connection.Open();

                MySqlDataAdapter adapter = new MySqlDataAdapter("select Customers.Name, Orders.Product, Orders.Quantity, Orders.OrderDate, Orders.Delivered from Customers join Orders on Orders.CustomerId = Customers.Id and Customers.IsActive = true", connection);
                var table = new DataTable();
                adapter.Fill(table);
                megrendelesek.ItemsSource = table.DefaultView;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Nem sikerült csatlakozni a szerverhez!\n" + ex.Message, "Sikertelen csatlakozás", MessageBoxButton.OK, MessageBoxImage.Error);
                Close();
            }
        }

		private void Button_Click(object sender, RoutedEventArgs e)
		{
            new UjRendelesAblak().ShowDialog();
            LoadData();
		}

		private void megrendelesek_RowEditEnding(object sender, DataGridRowEditEndingEventArgs e)
		{
            
		}
	}
}