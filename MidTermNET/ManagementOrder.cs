using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MidTermNET
{
    public partial class ManagementOrder : Form
    {
        string connectionString = "Data Source=.\\SQLEXPRESS;Initial Catalog=Store_Management_System;Integrated Security=True";

        public ManagementOrder()
        {
            InitializeComponent();
        }

        private void manageClient_Click(object sender, EventArgs e)
        {
            ManagerClient managerClient = new ManagerClient();

            managerClient.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            GenerateBill genBill = new GenerateBill();

            genBill.Show();
            this.Hide();
        }

        private void placeOrder_Click(object sender, EventArgs e)
        {
            PlaceOrder placeOrder = new PlaceOrder();

            placeOrder.Show();
            this.Hide();
        }

        private void manageProduct_Click(object sender, EventArgs e)
        {
            ManagerProduct managerProduct = new ManagerProduct();

            managerProduct.Show();
            this.Hide();
        }

        private void manageEmployee_Click(object sender, EventArgs e)
        {
            dateHireEmployee employeeForm = new dateHireEmployee();

            employeeForm.Show();
            this.Hide();
        }

        private void manageOrder_dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                int orderId = Convert.ToInt32(manageOrder_dataGridView1.Rows[e.RowIndex].Cells["ID"].Value);
                ShowOrderDetails(orderId);
            }
        }
        private void ShowOrderDetails(int orderId)
        {
            // You can use a new form or a panel to display order details
            // Here's an example using MessageBox to show basic details
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                string query = @"
                    SELECT p.Name AS ProductName, oi.Quantity, p.Price
                    FROM OrderItem oi
                    JOIN Product p ON oi.ProductID = p.ID
                    WHERE oi.OrderID = @orderId";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@orderId", orderId);

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        StringBuilder details = new StringBuilder();
                        while (reader.Read())
                        {
                            details.AppendLine($"Product: {reader["ProductName"]}, Quantity: {reader["Quantity"]}, Price: {reader["Price"]}");
                        }

                        MessageBox.Show($"Order Details:\n\n{details}");
                    }
                }
            }
        }

        private void ManagementOrder_Load(object sender, EventArgs e)
        {
            LoadOrders();
        }
        private void LoadOrders()
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                string query = @"
                    SELECT o.ID, c.Name AS ClientName, e.Name AS EmployeeName, o.OrderDate, o.TotalPrice
                    FROM [Order] o
                    JOIN Client c ON o.ClientID = c.ID
                    JOIN Employee e ON o.EmployeeID = e.ID";

                using (SqlDataAdapter adapter = new SqlDataAdapter(query, connection))
                {
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);


                    manageOrder_dataGridView1.DataSource = dataTable;
                    // Auto-size columns
                    manageOrder_dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                }
            }
        }

        private void deleteBtn_Click(object sender, EventArgs e)
        {
            if (manageOrder_dataGridView1.SelectedRows.Count > 0)
            {
                int orderId = Convert.ToInt32(manageOrder_dataGridView1.SelectedRows[0].Cells["ID"].Value);

                // Confirm deletion
                DialogResult result = MessageBox.Show($"Are you sure you want to delete order with ID {orderId}?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (result == DialogResult.Yes)
                {
                    try
                    {
                        using (SqlConnection connection = new SqlConnection(connectionString))

                        {
                            connection.Open();
                            using (SqlTransaction transaction = connection.BeginTransaction())

                            {
                                try
                                {
                                    // 1. Delete OrderItems related to the Order
                                    string deleteOrderItemsQuery = "DELETE FROM OrderItem WHERE OrderID = @orderId";
                                    using (SqlCommand command = new SqlCommand(deleteOrderItemsQuery, connection, transaction))
                                    {
                                        command.Parameters.AddWithValue("@orderId", orderId);
                                        command.ExecuteNonQuery();
                                    }

                                    // 2. Delete the Order
                                    string deleteOrderQuery = "DELETE FROM [Order] WHERE ID = @orderId";
                                    using (SqlCommand command = new SqlCommand(deleteOrderQuery, connection, transaction))
                                    {
                                        command.Parameters.AddWithValue("@orderId", orderId);
                                        command.ExecuteNonQuery();
                                    }

                                    transaction.Commit();
                                    MessageBox.Show("Order deleted successfully!");
                                    LoadOrders(); // Refresh the DataGridView
                                }
                                catch (Exception ex)
                                {
                                    transaction.Rollback();
                                    MessageBox.Show("Error deleting order: " + ex.Message);
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("An error occurred: " + ex.Message);
                    }
                }
            }
            else
            {
                MessageBox.Show("Please select an order to delete.");
            }
        }

        private void exitBtn_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure you want to exit?", "Confirmation", MessageBoxButtons.YesNo,
 MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                this.Close();

            }
        }
    }
}
