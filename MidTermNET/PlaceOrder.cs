    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Data;
    using System.Data.SqlClient;
    using System.Diagnostics;
    using System.Drawing;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;
    using System.Windows.Forms;
    

    namespace MidTermNET
    {
        public partial class PlaceOrder : Form
        {
            string connectionString = "Data Source=.\\SQLEXPRESS;Initial Catalog=Store_Management_System;Integrated Security=True";

            public PlaceOrder()
            {
                InitializeComponent();
            }

            private void label2_Click(object sender, EventArgs e)
            {

            }

            private void label4_Click(object sender, EventArgs e)
            {

            }

            private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
            {

            }

            private void PlaceOrder_Load(object sender, EventArgs e)
            {

                LoadClients();
                LoadEmployees();
                LoadProducts();
                orderList_dataGridView1.Columns.Add("ProductID", "Product ID");
                orderList_dataGridView1.Columns.Add("Quantity", "Quantity");
                orderList_dataGridView1.Columns.Add("Price", "Price");
                orderList_dataGridView1.Columns.Add("TotalPrice", "Total Price");
        }
            private void LoadClients()
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = "SELECT ID, Name FROM Client"; // Adjust if you want to display other client details

                    using (SqlDataAdapter adapter = new SqlDataAdapter(query, connection))
                    {
                        DataTable dataTable = new DataTable();
                        adapter.Fill(dataTable);

                        comboBoxClientID.DataSource = dataTable;
                        comboBoxClientID.DisplayMember = "Name";
                        comboBoxClientID.ValueMember = "ID";
                    }
                }
            }
            private void LoadEmployees ()
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = "SELECT ID, Name FROM Employee"; // Adjust if you want to display other client details

                    using (SqlDataAdapter adapter = new SqlDataAdapter(query, connection))
                    {
                        DataTable dataTable = new DataTable();
                        adapter.Fill(dataTable);

                        comboBoxEmployeeID.DataSource
     = dataTable;
                        comboBoxEmployeeID.DisplayMember = "Name";
                    comboBoxEmployeeID.ValueMember = "ID";
                    }
                }
            }
            private void LoadProducts(string searchQuery = null)
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    string query = "SELECT * FROM Product";
                    if (!string.IsNullOrEmpty(searchQuery))
                    {
                        query += " WHERE Name LIKE @searchQuery OR ID LIKE @searchQuery";
                    }

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        if (!string.IsNullOrEmpty(searchQuery))
                        {
                            command.Parameters.AddWithValue("@searchQuery", "%" + searchQuery + "%");
                        }

                        using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                        {
                            DataTable dataTable = new DataTable();
                            adapter.Fill(dataTable);

                            product_dataGridView1.DataSource = dataTable;
                        }
                    }
                }
        }

            private void label1_Click(object sender, EventArgs e)
            {

            }

            private void comboBoxProduct_SelectedIndexChanged(object sender, EventArgs e)
            {

            }

            private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
            {

            }

            private void comboBoxClient_SelectedIndexChanged(object sender, EventArgs e)
            {

            }

            private void comboBoxEmployee_SelectedIndexChanged(object sender, EventArgs e)
            {

            }

            private void amountText_TextChanged(object sender, EventArgs e)
            {
            if (int.TryParse(amountText.Text, out int quantity) && quantity > 0)
            {
                // Get the product price from the selected row in the DataGridView
                decimal productPrice = Convert.ToDecimal(product_dataGridView1.SelectedRows[0].Cells["Price"].Value);

                // Calculate and display the total price
                decimal totalPrice = productPrice * quantity;
                totalPriceText.Text = totalPrice.ToString();
            }
            else
            {
                // Handle invalid input (optional):
                totalPriceText.Text = "0"; // Or clear the field, or show an error message
            }
        }

            private void totalPriceText_TextChanged(object sender, EventArgs e)
            {

            }

            private void submitBtn_Click(object sender, EventArgs e)
            {
            try
            {
                int clientId = (int)comboBoxClientID.SelectedValue;
                int employeeId = (int)comboBoxEmployeeID.SelectedValue;
                DateTime orderDate = dateTimePicker1.Value;

                // --- Calculate total price from orderList_dataGridView1 ---
                decimal totalPrice = 0;
                foreach (DataGridViewRow row in orderList_dataGridView1.Rows)
                {
                    if (row.Cells["TotalPrice"].Value != null)
                    {
                        totalPrice += Convert.ToDecimal(row.Cells["TotalPrice"].Value);
                    }
                }

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    using (SqlTransaction transaction = connection.BeginTransaction())
                    {
                        try
                        {
                            // 1. Insert into Order table and get the generated Order ID
                            int orderId = InsertOrder(clientId, employeeId, orderDate, totalPrice, connection, transaction);

                            // 2. Insert into OrderItem table (for each row in the DataGridView)
                            foreach (DataGridViewRow row in orderList_dataGridView1.Rows)
                            {
                                if (row.Cells["ProductID"].Value != null && row.Cells["Quantity"].Value != null)
                                {
                                    int productId = Convert.ToInt32(row.Cells["ProductID"].Value);
                                    int quantity = Convert.ToInt32(row.Cells["Quantity"].Value);
                                    InsertOrderItem(orderId, productId, quantity, connection, transaction);

                                    // 3. Update Product table (Deduct quantity)
                                    UpdateProductQuantity(productId, quantity, connection, transaction);
                                }
                            }

                            transaction.Commit(); // Commit if all successful
                            MessageBox.Show("Order placed successfully!");
                            LoadProducts(); // Refresh the DataGridView
                            orderList_dataGridView1.Rows.Clear(); // Clear the order items
                            ResetForm(); // Clear the form after placing the order
                        }
                        catch (Exception ex)
                        {
                            transaction.Rollback(); // Rollback if any error
                            MessageBox.Show("Error placing order: " + ex.Message);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message);
            }
        }
        private int InsertOrder(int clientId, int employeeId, DateTime orderDate, decimal totalPrice, SqlConnection connection, SqlTransaction transaction)
        {
            string query = "INSERT INTO [Order] (ClientID, EmployeeID, OrderDate, TotalPrice) " +
                   "VALUES (@clientId, @employeeId, @orderDate, @totalPrice); " +
                   "SELECT SCOPE_IDENTITY();"; // This line is important to get the ID

            using (SqlCommand command = new SqlCommand(query, connection, transaction))
            {
                command.Parameters.AddWithValue("@clientId", clientId);
                command.Parameters.AddWithValue("@employeeId", employeeId);
                command.Parameters.AddWithValue("@orderDate", orderDate);
                command.Parameters.AddWithValue("@totalPrice",
         totalPrice);

                // ExecuteScalar to get the generated ID
                return Convert.ToInt32(command.ExecuteScalar());
            }
        }

        private void InsertOrderItem(int orderId, int productId, int quantity, SqlConnection connection, SqlTransaction transaction)
        {
            string query = "INSERT INTO OrderItem (OrderID, ProductID, Quantity) " +
                           "VALUES (@orderId, @productId, @quantity)";

            using (SqlCommand command = new SqlCommand(query, connection, transaction))

            {
                command.Parameters.AddWithValue("@orderId", orderId);
                command.Parameters.AddWithValue("@productId", productId);
                command.Parameters.AddWithValue("@quantity",
         quantity);

                command.ExecuteNonQuery();

            }
        }

        private void UpdateProductQuantity(int productId, int quantity, SqlConnection connection, SqlTransaction transaction)
        {
            string query = "UPDATE Product SET Quantity = Quantity - @quantity " +
                           "WHERE ID = @productId";

            using (SqlCommand command = new SqlCommand(query, connection, transaction))
            {
                command.Parameters.AddWithValue("@quantity", quantity);
                command.Parameters.AddWithValue("@productId", productId);


                command.ExecuteNonQuery();

            }
        }

        private void cancelBtn_Click(object sender, EventArgs e)
        {
            if (orderList_dataGridView1.SelectedRows.Count > 0)
            {
                // Ask for confirmation before deleting
                DialogResult result = MessageBox.Show("Are you sure you want to remove the selected item(s)?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.Yes)
                {
                    foreach (DataGridViewRow row in
         orderList_dataGridView1.SelectedRows)
                    {
                        orderList_dataGridView1.Rows.Remove(row);
                    }

                    // Update the total price after deleting
                    UpdateTotalPrice();
                }
            }
            else
            {
                MessageBox.Show("Please select an item to remove.");
            }

            product_dataGridView1.ClearSelection();
        }
        private void ResetForm()
        {
            comboBoxClientID.SelectedIndex = -1; // Or 0 if you want to select the first item
            comboBoxEmployeeID.SelectedIndex = -1; // Or 0 if you want to select the first item
            dateTimePicker1.Value = DateTime.Now; // Reset to current date
            textBoxProductID.Clear();
            amountText.Clear();
            totalPriceText.Clear();

            // Optionally, clear the DataGridView selection
            product_dataGridView1.ClearSelection();

        }

        private void placeOrder_dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
            {

            }

            private void search_TextChanged(object sender, EventArgs e)
            {

            }

            private void searchOrder_Click(object sender, EventArgs e)
            {

            }

            private void quanityText_TextChanged(object sender, EventArgs e)
            {

            }

        private void comboBoxClientID_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void comboBoxEmployeeID_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void addBtn_Click(object sender, EventArgs e)
        {
            
        }

        private void product_dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = product_dataGridView1.Rows[e.RowIndex];
                int productId = Convert.ToInt32(row.Cells["ID"].Value);
                int productQuantity = Convert.ToInt32(row.Cells["Quantity"].Value);
                decimal productPrice = Convert.ToDecimal(row.Cells["Price"].Value);

                textBoxProductID.Text = productId.ToString();

                // --- Set the Employee ID (Choose one of the options below) ---
                // 1. If you want to select a specific employee by default:
                // comboBoxEmployeeID.SelectedValue = someEmployeeId; // Replace someEmployeeId with the actual ID


                amountText.Text = productQuantity.ToString();

                decimal totalPrice = productPrice * productQuantity;
                totalPriceText.Text = totalPrice.ToString();
            }
        }

        private void totalPriceText_TextChanged_1(object sender, EventArgs e)
        {

        }
        private int OrderItem(int clientId, int employeeId, DateTime orderDate, decimal totalPrice)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                string query = "INSERT INTO \"Order\" (ClientID, EmployeeID, OrderDate, TotalPrice) " +
                               "VALUES (@clientId, @employeeId, @orderDate, @totalPrice); " +
                               "SELECT SCOPE_IDENTITY();"; // Get the last inserted ID

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@clientId", clientId);
                    command.Parameters.AddWithValue("@employeeId",
         employeeId);
                    command.Parameters.AddWithValue("@orderDate", orderDate);
                    command.Parameters.AddWithValue("@totalPrice",
         totalPrice);

                    return Convert.ToInt32(command.ExecuteScalar());
                }
            }
        }
        private bool InsertOrderItemAndUpdateProduct(int orderId, int productId, int quantity)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                using (SqlTransaction transaction = connection.BeginTransaction()) // Use a transaction for atomicity
                {
                    try
                    {
                        // 1. Insert into OrderItem table
                        string orderItemQuery = "INSERT INTO OrderItem (OrderID, ProductID, Quantity) " +
                                               "VALUES (@orderId, @productId, @quantity)";
                        using (SqlCommand orderItemCommand = new SqlCommand(orderItemQuery, connection, transaction))
                        {
                            orderItemCommand.Parameters.AddWithValue("@orderId", orderId);
                            orderItemCommand.Parameters.AddWithValue("@productId", productId);
                            orderItemCommand.Parameters.AddWithValue("@quantity", quantity);
                            orderItemCommand.ExecuteNonQuery();
                        }

                        // 2. Update Product table (Deduct quantity)
                        string productUpdateQuery = "UPDATE Product SET Quantity = Quantity - @quantity " +
                                                   "WHERE ID = @productId";
                        using (SqlCommand productUpdateCommand = new SqlCommand(productUpdateQuery, connection, transaction))
                        {
                            productUpdateCommand.Parameters.AddWithValue("@quantity", quantity);
                            productUpdateCommand.Parameters.AddWithValue("@productId", productId);
                            productUpdateCommand.ExecuteNonQuery();
                        }

                        transaction.Commit(); // Commit the changes
                        return true;
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback(); // Rollback if an error occurs
                        MessageBox.Show("Error inserting order item and updating product: " + ex.Message);
                        return false;
                    }
                }
            }
        }

        private void textBoxProductID_TextChanged(object sender, EventArgs e)
        {

        }

        private void manageEmployee_Click(object sender, EventArgs e)
        {
            dateHireEmployee employeeForm = new dateHireEmployee();

            employeeForm.Show();
            this.Hide();
        }

        private void manageClient_Click(object sender, EventArgs e)
        {
            ManagerClient manageClient = new ManagerClient();

            manageClient.Show();
            this.Hide();
        }

        private void manageProduct_Click(object sender, EventArgs e)
        {
            ManagerProduct manageProduct = new ManagerProduct();

            manageProduct.Show();
            this.Hide();
        }

        private void manageOrder_Click(object sender, EventArgs e)
        {
            ManagementOrder managerOrder = new ManagementOrder();

            managerOrder.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            GenerateBill genBill = new GenerateBill();

            genBill.Show();
            this.Hide();
        }

        private void orderList_dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void orderBtn_Click(object sender, EventArgs e)
        {
            try
            {
                // --- Validation for Client and Employee selection ---
                if (comboBoxClientID.SelectedIndex == -1)
                {
                    MessageBox.Show("Please select a client.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (comboBoxEmployeeID.SelectedIndex == -1)
                {
                    MessageBox.Show("Please select an employee.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                int clientId = (int)comboBoxClientID.SelectedValue;
                int employeeId = (int)comboBoxEmployeeID.SelectedValue;
                DateTime orderDate = dateTimePicker1.Value;
                int productId = int.Parse(textBoxProductID.Text);

                if (!int.TryParse(amountText.Text, out int quantity) || quantity <= 0)
                {
                    MessageBox.Show("Invalid quantity. Please enter a valid positive number.");
                    return;
                }

                int availableQuantity = Convert.ToInt32(product_dataGridView1.SelectedRows[0].Cells["Quantity"].Value);

                if (quantity > availableQuantity)
                {
                    MessageBox.Show("Insufficient quantity in stock.");
                    return;
                }

                decimal productPrice = Convert.ToDecimal(product_dataGridView1.SelectedRows[0].Cells["Price"].Value);
                decimal totalPrice = productPrice * quantity;

                AddOrderItemToDataGridView(productId, quantity, productPrice, totalPrice);
                UpdateTotalPrice();

                textBoxProductID.Clear();
                amountText.Clear();
                dateTimePicker1.Value = DateTime.Now;
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message);
            }
        }
        private void AddOrderItemToDataGridView(int productId, int quantity, decimal productPrice, decimal totalPrice)
        {
            // Add a new row to the orderList_dataGridView1
            orderList_dataGridView1.Rows.Add(productId, quantity, productPrice, totalPrice);
        }
        private void UpdateTotalPrice()
        {
            // Calculate the total price from the DataGridView
            decimal total = 0;
            foreach (DataGridViewRow row in orderList_dataGridView1.Rows)
            {
                if (row.Cells["TotalPrice"].Value != null)
                {
                    total += Convert.ToDecimal(row.Cells["TotalPrice"].Value);
                }
            }
            totalPriceText.Text = total.ToString();
        }
        private DataTable GetOrderItems(int orderId)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                string query = "SELECT * FROM OrderItem WHERE OrderID = @orderId";

                using (SqlDataAdapter adapter = new SqlDataAdapter(query, connection))
                {
                    adapter.SelectCommand.Parameters.AddWithValue("@orderId", orderId);

                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);

                    return dataTable;

                }
            }
        }

        private void deleteBtn_Click(object sender, EventArgs e)
        {
            if (product_dataGridView1.SelectedRows.Count > 0)
            {
                // Check if there are any items in the DataGridView to delete
                if (product_dataGridView1.Rows.Count == 0)
                {
                    MessageBox.Show("There are no items to delete.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Ask for confirmation before deleting
                DialogResult result = MessageBox.Show("Are you sure you want to delete the selected item(s)?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);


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
                                    foreach
         (DataGridViewRow row in product_dataGridView1.SelectedRows)
                                    {
                                        int productId = Convert.ToInt32(row.Cells["ID"].Value);

                                        // 1. Delete related OrderItems (if any)
                                        string deleteOrderItemsQuery = "DELETE FROM OrderItem WHERE ProductID = @productId";
                                        using (SqlCommand command = new SqlCommand(deleteOrderItemsQuery, connection, transaction))
                                        {
                                            command.Parameters.AddWithValue("@productId", productId);
                                            command.ExecuteNonQuery();
                                        }

                                        // 2. Delete the Product
                                        string deleteProductQuery = "DELETE FROM Product WHERE ID = @productId";
                                        using (SqlCommand command = new SqlCommand(deleteProductQuery, connection, transaction))
                                        {
                                            command.Parameters.AddWithValue("@productId", productId);
                                            command.ExecuteNonQuery();
                                        }

                                        product_dataGridView1.Rows.Remove(row);
                                    }

                                    transaction.Commit();
                                    MessageBox.Show("Product(s) deleted successfully!");
                                    LoadProducts(); // Refresh the DataGridView
                                }
                                catch (Exception ex)
                                {
                                    transaction.Rollback();
                                    MessageBox.Show("Error deleting product(s): " + ex.Message);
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
                MessageBox.Show("Please select an item to delete.");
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
