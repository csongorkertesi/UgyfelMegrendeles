using MySql.Data.MySqlClient;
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
using System.Windows.Shapes;

namespace UgyfelMegrendeles
{
    /// <summary>
    /// Interaction logic for UjRendelesAblak.xaml
    /// </summary>
    public partial class UjRendelesAblak : Window
    {
        public UjRendelesAblak()
        {
            InitializeComponent();
            LoadCustomers();
        }

        private void LoadCustomers()
        {
			using MySqlConnection connection = new MySqlConnection(MainWindow.connectionString);
			connection.Open();

            MySqlDataReader reader;
            MySqlCommand command = connection.CreateCommand();
            command.CommandText = "select Id, Name from Customers where IsActive = 1";
            reader = command.ExecuteReader();
            List<Customer> customers = new();
            while (reader.Read())
            {
                customers.Add(new Customer(reader.GetInt32(0), reader.GetString(1)));
            }
            inputUgyfel.ItemsSource = customers;
		}

        private class Customer
        {
            public string Name { get; set; }
            public int Id {  get; set; }

            public Customer(int id, string name)
            {
                this.Id = id;
                this.Name = name;
            }

			public override string ToString()
			{
				return $"(#{Id}) {Name}";
			}
        }

		private void Button_Click(object sender, RoutedEventArgs e)
		{
			int mennyiseg;
			{
                if (inputUgyfel.SelectedIndex == -1)
                {
                    MessageBox.Show("Válasszon ki ügyfelet!", "Hiba", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
                if (inputTermek.Text.Trim().Length == 0)
                {
                    MessageBox.Show("Adjon meg terméket!", "Hiba", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
                try
                {
                    mennyiseg = Convert.ToInt32(inputMennyiseg.Text.Trim());
                }
                catch
                {
                    MessageBox.Show("Adjon meg érvényes mennyiséget!", "Hiba", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
                if (inputDatum.Text == "")
                {
                    MessageBox.Show("Adjon meg dátumot!", "Hiba", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
            }
            using MySqlConnection connection = new MySqlConnection(MainWindow.connectionString);
            connection.Open();

            string query = "insert into Orders(CustomerId, Product, Quantity, OrderDate, Delivered) values (@cid, @prod, @quantity, @date, @delivered)";
            MySqlCommand command = new MySqlCommand(query, connection);
            command.Parameters.AddWithValue("@cid", ((Customer)inputUgyfel.SelectedItem).Id);
            command.Parameters.AddWithValue("@prod", inputTermek.Text.Trim());
            command.Parameters.AddWithValue("@quantity", mennyiseg);
            command.Parameters.AddWithValue("@date", inputDatum.SelectedDate);
            command.Parameters.AddWithValue("@delivered", inputDelivered.IsChecked);
            command.ExecuteNonQuery();

            MessageBox.Show("Sikeres művelet!", "Hurrá", MessageBoxButton.OK, MessageBoxImage.Information);
            Close();
        }
    }
}
