using System;
using System.Windows;
using Business;
using Entity;

namespace Demo07CapasC
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            LoadCustomers();
        }

        private void LoadCustomers()
        {
            var business = new BCustomer();
            dataGrid.ItemsSource = business.Read();
        }

        private void Button_LoadCustomers_Click(object sender, RoutedEventArgs e)
        {
            LoadCustomers();
        }

        private void Button_CreateCustomer_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var business = new BCustomer();
                business.Create(new Customer
                {
                    Name = txtName.Text,
                    Address = txtAddress.Text,
                    Phone = txtPhone.Text
                });
                MessageBox.Show("Cliente registrado exitosamente");
                ClearInputs();
                LoadCustomers();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }

        private void Button_UpdateCustomer_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!int.TryParse(txtCustomerId.Text, out int id))
                {
                    MessageBox.Show("Seleccione un cliente válido para actualizar.");
                    return;
                }

                var business = new BCustomer();
                business.Update(new Customer
                {
                    CustomerId = id,
                    Name = txtName.Text,
                    Address = txtAddress.Text,
                    Phone = txtPhone.Text
                });
                MessageBox.Show("Cliente actualizado exitosamente");
                ClearInputs();
                LoadCustomers();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }

        private void Button_DeleteCustomer_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!int.TryParse(txtCustomerId.Text, out int id))
                {
                    MessageBox.Show("Seleccione un cliente válido para eliminar.");
                    return;
                }

                var business = new BCustomer();
                business.Delete(id);
                MessageBox.Show("Cliente eliminado exitosamente");
                ClearInputs();
                LoadCustomers();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }

        private void DataGrid_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            if (dataGrid.SelectedItem is Customer selected)
            {
                txtCustomerId.Text = selected.CustomerId.ToString();
                txtName.Text = selected.Name;
                txtAddress.Text = selected.Address;
                txtPhone.Text = selected.Phone;
            }
        }

        private void ClearInputs()
        {
            txtCustomerId.Clear();
            txtName.Clear();
            txtAddress.Clear();
            txtPhone.Clear();
        }
    }
}
