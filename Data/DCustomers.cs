using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using Entity;

namespace Data
{
    public class DCustomer
    {
        public string _connectionString = "Server=LAB411-026\\SQLEXPRESS;Database=InvoicesCDB_;Integrated Security=true; TrustServerCertificate=true";

        public List<Customer> Read()
        {
            List<Customer> customers = new List<Customer>();

            using (SqlConnection connection = new SqlConnection(_connectionString))
            using (SqlCommand command = new SqlCommand("sp_ListarCustomers", connection))
            {
                command.CommandType = CommandType.StoredProcedure;

                connection.Open();
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Customer customer = new Customer
                        {
                            CustomerId = Convert.ToInt32(reader["customer_id"]),
                            Name = reader["name"].ToString(),
                            Address = reader["address"] == DBNull.Value ? null : reader["address"].ToString(),
                            Phone = reader["phone"] == DBNull.Value ? null : reader["phone"].ToString(),
                            Active = Convert.ToBoolean(reader["active"])
                        };
                        customers.Add(customer);
                    }
                }
            }

            return customers;
        }

        public void Create(Customer customer)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            using (SqlCommand command = new SqlCommand("sp_InsertarCustomer", connection))
            {
                command.CommandType = CommandType.StoredProcedure;

                // Parámetros del procedimiento almacenado
                command.Parameters.AddWithValue("@name", customer.Name);
                command.Parameters.AddWithValue("@address", (object)customer.Address ?? DBNull.Value);
                command.Parameters.AddWithValue("@phone", (object)customer.Phone ?? DBNull.Value);

                connection.Open();
                command.ExecuteNonQuery();
            }
        }

        public void Update(Customer customer)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            using (SqlCommand command = new SqlCommand("sp_ActualizarCustomer", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@CustomerId", customer.CustomerId);
                command.Parameters.AddWithValue("@Name", customer.Name);
                command.Parameters.AddWithValue("@Address", customer.Address);
                command.Parameters.AddWithValue("@Phone", customer.Phone);

                connection.Open();
                command.ExecuteNonQuery();
            }
        }

        public void Delete(int customerId)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            using (SqlCommand command = new SqlCommand("sp_EliminarCustomer", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@CustomerId", customerId);

                connection.Open();
                command.ExecuteNonQuery();
            }
        }

    }
}
