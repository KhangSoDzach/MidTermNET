using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using iTextSharp.text;
using iTextSharp.text.pdf;

namespace MidTermNET
{
    public partial class GenerateBill : Form
    {
        string connectionString = "Data Source=.\\SQLEXPRESS;Initial Catalog=Store_Management_System;Integrated Security=True";
        public GenerateBill()
        {
            InitializeComponent();
        }

        private void placeOrder_Click(object sender, EventArgs e)
        {
            PlaceOrder placeOrder = new PlaceOrder();

            placeOrder.Show();
            this.Hide();
        }

        private void manageEmployee_Click(object sender, EventArgs e)
        {
            dateHireEmployee employeeForm = new dateHireEmployee();

            employeeForm.Show();
            this.Hide();
        }

        private void manageClient_Click(object sender, EventArgs e)
        {
            ManagerClient managerClient = new ManagerClient();

            managerClient.Show();
            this.Hide();
        }

        private void manageProduct_Click(object sender, EventArgs e)
        {
            ManagerProduct managerProduct = new ManagerProduct();

            managerProduct.Show();
            this.Hide();
        }

        private void manageOrder_Click(object sender, EventArgs e)
        {
            ManagementOrder manageOrder = new ManagementOrder();

            manageOrder.Show();
            this.Hide();
        }

        private void GenerateBill_Load(object sender, EventArgs e)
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


                    bill_dataGridView1.DataSource = dataTable;
                    // Auto-size columns
                    bill_dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                }
            }
        }
        private void genBillBtn_Click(object sender, EventArgs e)
        {
            if (bill_dataGridView1.SelectedRows.Count > 0)
            {
                int orderId = Convert.ToInt32(bill_dataGridView1.SelectedRows[0].Cells["ID"].Value);
                GenerateBillPDF(orderId);
            }
            else
            {
                MessageBox.Show("Please select an order to generate a bill.");
            }
        }
        //private void GenerateBillPDF(int orderId)
        //{
        //    try
        //    {
        //        using (SqlConnection connection = new SqlConnection(connectionString))
        //        {
        //            connection.Open();

        //            // 1. Get Order details
        //            string query = @"
        //        SELECT c.Name AS ClientName, e.Name AS EmployeeName, o.OrderDate, o.TotalPrice
        //        FROM [Order] o
        //        JOIN Client c ON o.ClientID = c.ID
        //        JOIN Employee e ON o.EmployeeID = e.ID
        //        WHERE o.ID = @orderId";

        //            string clientName = "";
        //            DateTime orderDate = DateTime.Now;
        //            decimal totalPrice = 0;

        //            using (SqlCommand command = new SqlCommand(query, connection))
        //            {
        //                command.Parameters.AddWithValue("@orderId", orderId);
        //                using (SqlDataReader reader = command.ExecuteReader())
        //                {
        //                    if (reader.Read())
        //                    {
        //                        clientName = reader["ClientName"].ToString();
        //                        orderDate = reader.GetDateTime(reader.GetOrdinal("OrderDate"));
        //                        totalPrice = reader.GetDecimal(reader.GetOrdinal("TotalPrice"));
        //                    }
        //                    else
        //                    {
        //                        throw new Exception("Order not found.");
        //                    }
        //                }
        //            }

        //            // Get order items (after closing the previous SqlDataReader)
        //            var orderItems = GetOrderItems(orderId, connection);

        //            // 2. Create PDF document
        //            Document document = new Document();
        //            SaveFileDialog saveFileDialog = new SaveFileDialog();
        //            saveFileDialog.Filter = "PDF files (*.pdf)|*.pdf|All files (*.*)|*.*";
        //            if (saveFileDialog.ShowDialog() == DialogResult.OK)
        //            {
        //                string filePath = saveFileDialog.FileName;
        //                PdfWriter.GetInstance(document, new FileStream(filePath, FileMode.Create));
        //                document.Open();

        //                // 3. Add content to PDF
        //                // (a) Customer details
        //                document.Add(new Paragraph($"Client: {clientName}"));
        //                document.Add(Chunk.NEWLINE);

        //                // (b) Order Items Table
        //                PdfPTable table = new PdfPTable(5); // 5 columns
        //                table.WidthPercentage = 100;
        //                table.AddCell(new Phrase("ID"));
        //                table.AddCell(new Phrase("Product"));
        //                table.AddCell(new Phrase("Amount"));
        //                table.AddCell(new Phrase("Price"));
        //                table.AddCell(new Phrase("Total Price"));

        //                for (int i = 0; i < orderItems.Count; i++)
        //                {
        //                    table.AddCell(new Phrase((i + 1).ToString()));
        //                    table.AddCell(new Phrase(orderItems[i].ProductName));
        //                    table.AddCell(new Phrase(orderItems[i].Quantity.ToString()));
        //                    table.AddCell(new Phrase(orderItems[i].Price.ToString()));
        //                    table.AddCell(new Phrase((orderItems[i].Quantity * orderItems[i].Price).ToString()));
        //                }

        //                // Add a row for "CỘNG" at the end
        //                table.AddCell(new Phrase(""));
        //                table.AddCell(new Phrase("Plus"));
        //                table.AddCell(new Phrase(""));
        //                table.AddCell(new Phrase(""));
        //                table.AddCell(new Phrase(""));

        //                document.Add(table);

        //                // (d) Footer
        //                document.Add(new Paragraph($"Day {orderDate.Day} Month {orderDate.Month} Year {orderDate.Year}"));

        //                document.Close();

        //                MessageBox.Show("Bill generated successfully!");
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        MessageBox.Show("Error generating bill: " + ex.Message);
        //    }
        //}
        private void GenerateBillPDF(int orderId)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    // 1. Get Order details
                    string query = @"
                SELECT c.Name AS ClientName, o.OrderDate, o.TotalPrice
                FROM [Order] o
                JOIN Client c ON o.ClientID = c.ID
                WHERE o.ID = @orderId";

                    string clientName = "";
                    DateTime orderDate = DateTime.Now;
                    decimal totalPrice = 0;

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@orderId", orderId);
                        using (SqlDataReader reader
         = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                clientName = reader["ClientName"].ToString();
                                orderDate = reader.GetDateTime(reader.GetOrdinal("OrderDate"));
                                totalPrice = reader.GetDecimal(reader.GetOrdinal("TotalPrice"));
                            }
                            else
                            {
                                throw new Exception("Order not found.");
                            }
                        }
                    }

                    // Get order items
                    var orderItems = GetOrderItems(orderId, connection);

                    // 2. Create PDF document
                    Document document = new Document(PageSize.A4, 20f, 20f, 30f, 30f); // Set margins
                    SaveFileDialog saveFileDialog = new SaveFileDialog();
                    saveFileDialog.Filter = "PDF files (*.pdf)|*.pdf|All files (*.*)|*.*";
                    if (saveFileDialog.ShowDialog() == DialogResult.OK)
                    {
                        string
         filePath = saveFileDialog.FileName;
                        PdfWriter.GetInstance(document, new FileStream(filePath, FileMode.Create));
                        document.Open();

                        // 3. Add content to PDF
                        // (a) Title
                        iTextSharp.text.Font titleFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 20);
                        Paragraph title = new Paragraph("BILL", titleFont);
                        title.Alignment = Element.ALIGN_CENTER;
                        document.Add(title);
                        document.Add(Chunk.NEWLINE);

                        // (b) Customer details
                        iTextSharp.text.Font customerFont = FontFactory.GetFont(FontFactory.HELVETICA, 12);
                        Paragraph customer = new Paragraph($"Client: {clientName}", customerFont);
                        customer.Alignment = Element.ALIGN_LEFT;
                        document.Add(customer);
                        document.Add(Chunk.NEWLINE);

                        // (c) Order Items Table
                        PdfPTable table = new PdfPTable(5); // 5 columns
                        table.WidthPercentage = 100;
                        table.SetWidths(new float[] { 1f, 3f, 1.5f, 1.5f, 2f }); // Set column widths
                        iTextSharp.text.Font tableHeaderFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 12);
                        iTextSharp.text.Font tableCellFont = FontFactory.GetFont(FontFactory.HELVETICA, 12);

                        table.AddCell(new Phrase("ID", tableHeaderFont));
                        table.AddCell(new Phrase("Product", tableHeaderFont));
                        table.AddCell(new Phrase("Amount", tableHeaderFont));
                        table.AddCell(new Phrase("Price", tableHeaderFont));
                        table.AddCell(new Phrase("Total Price", tableHeaderFont));

                        for (int i = 0; i < orderItems.Count; i++)
                        {
                            table.AddCell(new Phrase((i + 1).ToString(), tableCellFont));
                            table.AddCell(new Phrase(orderItems[i].ProductName, tableCellFont));
                            table.AddCell(new Phrase(orderItems[i].Quantity.ToString(), tableCellFont));
                            table.AddCell(new Phrase(orderItems[i].Price.ToString(), tableCellFont));
                            decimal itemTotalPrice = orderItems[i].Quantity * orderItems[i].Price;
                            table.AddCell(new Phrase(itemTotalPrice.ToString(), tableCellFont));
                        }

                        // Add a row for "CỘNG" at the end
                        table.AddCell(new Phrase(""));
                        table.AddCell(new Phrase("Plus", tableHeaderFont)); // Sửa lỗi CS1503
                        table.AddCell(new Phrase(""));
                        table.AddCell(new Phrase(""));
                        table.AddCell(new Phrase(totalPrice.ToString(), tableHeaderFont)); // Show total price

                        document.Add(table);
                        document.Add(Chunk.NEWLINE);

                        // (d) Footer
                        Paragraph footer = new Paragraph($"Day {orderDate.Day} Month {orderDate.Month} Year {orderDate.Year}", customerFont);
                        footer.Alignment = Element.ALIGN_RIGHT;
                        document.Add(footer);

                        document.Close();

                        MessageBox.Show("Bill generated successfully!");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error generating bill: " + ex.Message);
            }
        }

        private List<(string ProductName, int Quantity, decimal Price)> GetOrderItems(int orderId, SqlConnection connection)
        {
            string query = @"
                SELECT p.Name AS ProductName, oi.Quantity, p.Price
                FROM OrderItem oi
                JOIN Product p ON oi.ProductID = p.ID
                WHERE oi.OrderID = @orderId";

            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@orderId", orderId);
                using (SqlDataReader reader
 = command.ExecuteReader())
                {
                    List<(string ProductName, int Quantity, decimal Price)> orderItems = new List<(string ProductName, int Quantity, decimal Price)>();
                    while (reader.Read())
                    {
                        orderItems.Add((
                            reader["ProductName"].ToString(),
                            Convert.ToInt32(reader["Quantity"]),
                            Convert.ToDecimal(reader["Price"])
                        ));
                    }
                    return orderItems;
                }
            }
        }

        private (string ClientName, string EmployeeName, DateTime OrderDate, decimal TotalPrice) GetOrderDetails(int orderId, SqlConnection connection)
        {
            string query = @"
                SELECT c.Name AS ClientName, e.Name AS EmployeeName, o.OrderDate, o.TotalPrice
                FROM [Order] o
                JOIN Client c ON o.ClientID = c.ID
                JOIN Employee e ON o.EmployeeID = e.ID
                WHERE o.ID = @orderId";

            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@orderId", orderId);
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return (
                            reader["ClientName"].ToString(),
                            reader["EmployeeName"].ToString(),
                            reader.GetDateTime(reader.GetOrdinal("OrderDate")),
                            reader.GetDecimal(reader.GetOrdinal("TotalPrice"))
                        );
                    }
                    else
                    {
                        throw new Exception("Order not found.");
                    }
                }
            }
        }
        //private void GenerateBillForOrder(int orderId)
        //{
        //    try
        //    {
        //        using (SqlConnection connection = new SqlConnection(connectionString))
        //        {
        //            connection.Open();

        //            // 1. Get Order details (ClientID, EmployeeID, TotalPrice)
        //            var orderDetails = GetOrderDetails(orderId, connection);

        //            // 2. Insert into Bill table
        //            InsertBill(orderId, orderDetails.ClientID, orderDetails.EmployeeID, orderDetails.TotalPrice, connection);

        //            MessageBox.Show("Bill generated successfully!");
        //            // You might want to update the UI or load bills here
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        MessageBox.Show("Error generating bill: " + ex.Message);
        //    }
        //}
        //private (int ClientID, int EmployeeID, decimal TotalPrice) GetOrderDetails(int orderId, SqlConnection connection)
        //{
        //    string query = "SELECT ClientID, EmployeeID, TotalPrice FROM [Order] WHERE ID = @orderId";
        //    using (SqlCommand command = new SqlCommand(query, connection))
        //    {
        //        command.Parameters.AddWithValue("@orderId", orderId);
        //        using (SqlDataReader reader = command.ExecuteReader())
        //        {
        //            if (reader.Read())
        //            {
        //                return (
        //                    reader.GetInt32(reader.GetOrdinal("ClientID")),
        //                    reader.GetInt32(reader.GetOrdinal("EmployeeID")),
        //                    reader.GetDecimal(reader.GetOrdinal("TotalPrice"))
        //                );
        //            }
        //            else
        //            {
        //                throw new Exception("Order not found.");
        //            }
        //        }
        //    }
        //}

        private void InsertBill(int orderId, int clientId, int employeeId, decimal totalPrice, SqlConnection connection)
        {
            string query = "INSERT INTO Bill (OrderID, ClientID, EmployeeID, BillDate, TotalPrice) " +
                           "VALUES (@orderId, @clientId, @employeeId, GETDATE(), @totalPrice)"; // GETDATE() for current date

            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@orderId", orderId);
                command.Parameters.AddWithValue("@clientId",clientId);
                command.Parameters.AddWithValue("@employeeId",employeeId);
                command.Parameters.AddWithValue("@totalPrice", totalPrice);

                command.ExecuteNonQuery();
            }
        }
        private void cancelBtn_Click(object sender, EventArgs e)
        {

        }

        private void employee_dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void search_TextChanged(object sender, EventArgs e)
        {

        }

        private void bill_dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void exportBtn_Click(object sender, EventArgs e)
        {
            // 1. Get the data from the DataGridView
            DataTable dt = (DataTable)bill_dataGridView1.DataSource;

            // 2. Choose a file path to save the CSV
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "CSV files (*.csv)|*.csv|All files (*.*)|*.*";
            if (saveFileDialog.ShowDialog() == DialogResult.OK)

            {
                string filePath = saveFileDialog.FileName;


                // 3. Export the data to the CSV file
                try
                {
                    ExportToCSV(dt, filePath);
                    MessageBox.Show("Data exported to CSV successfully!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error exporting to CSV: " + ex.Message);
                }
            }
        }
        private void ExportToCSV(DataTable dt, string filePath)
        {
            StringBuilder sb = new StringBuilder();

            // Write column headers
            IEnumerable<string> columnNames = dt.Columns.Cast<DataColumn>().Select(column => column.ColumnName);
            sb.AppendLine(string.Join(",", columnNames));

            // Write data   
            foreach (DataRow row in dt.Rows)
            {
                IEnumerable<string> fields = row.ItemArray.Select(field => field.ToString());
                sb.AppendLine(string.Join(",", fields));
            }

            File.WriteAllText(filePath,sb.ToString());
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
