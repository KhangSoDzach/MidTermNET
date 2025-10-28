using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;
using System.Xml.Linq;

namespace MidTermNET
{
    public partial class ManagerClient : Form
    {
        string connectionString = "Data Source=KhangsPC\\SQLEXPRESS;Initial Catalog=Store_Management_System;Integrated Security=True";
        public ManagerClient()
        {
            InitializeComponent();
            LoadClients();
        }

        private void nameClient_TextChanged(object sender, EventArgs e)
        {

        }

        private void emailClient_TextChanged(object sender, EventArgs e)
        {

        }

        private void phoneClient_TextChanged(object sender, EventArgs e)
        {

        }

        private void addressClient_TextChanged(object sender, EventArgs e)
        {

        }
        private void LoadClients()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT * FROM Client";
                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                client_dataGridView1.DataSource = dt;
            }
        }

        private void addClient_Click(object sender, EventArgs e)
        {
            string name = nameClient.Text;
            string email = emailClient.Text;
            string phone = phoneClient.Text;
            string address = addressClient.Text;

            // Validate phone input
            if (!long.TryParse(phone, out long phoneNumber))
            {
                MessageBox.Show("Please enter a valid phone number (only numbers).");
                return;
            }

            // Validate email format
            if (!email.Contains("@gmail.com"))
            {
                MessageBox.Show("Please enter a valid email address with '@gmail.com'.");
                return;
            }

            // Validate name (no numbers)
            if (name.Any(char.IsDigit))
            {
                MessageBox.Show("Name should not contain numbers.");
                return;
            }
            // Input validation for client fields
            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(email))
            {
                MessageBox.Show("Please fill all required fields correctly.");
                return;
            }

            string query = "INSERT INTO Client (Name, Email, Phone, Address) VALUES (@Name, @Email, @Phone, @Address)";

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@Name",name);
                    cmd.Parameters.AddWithValue("@Email", email);
                    cmd.Parameters.AddWithValue("@Phone", phone);
                    cmd.Parameters.AddWithValue("@Address",address);


                    conn.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Client added successfully!");

                    LoadClients();
                }
            }
            catch (SqlException ex)
            {
                // Handle potential SQL errors, particularly duplicate key violations
                if (ex.Number == 2627) // Unique key violation error number
                {
                    MessageBox.Show("A client with this email already exists.");
                }
                else
                {
                    MessageBox.Show("An error occurred while adding the client: " + ex.Message);
                }
            }
        }

        private void editClient_Click(object sender, EventArgs e)
        {
            if (client_dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select an client to edit.");
                return;
            }

            //Enable fields for editing
            nameClient.Enabled = true;
            emailClient.Enabled = true;
            phoneClient.Enabled = true;
            addressClient.Enabled = true;

            try
            {
                // Get the ID of the selected employee from the DataGridView
                if (!int.TryParse(client_dataGridView1.SelectedRows[0].Cells["ID"].Value?.ToString(), out int id))
                {
                    MessageBox.Show("Invalid Client ID.");
                    return;
                }

                // Fill the text boxes with the current employee data
                nameClient.Text = client_dataGridView1.SelectedRows[0].Cells["Name"].Value.ToString();
                emailClient.Text = client_dataGridView1.SelectedRows[0].Cells["Email"].Value.ToString();
                phoneClient.Text = client_dataGridView1.SelectedRows[0].Cells["Phone"].Value.ToString();
                addressClient.Text = client_dataGridView1.SelectedRows[0].Cells["Address"].Value.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while fetching client data: " + ex.Message);
            }
        }

        // Consider adding an event handler for DataGridView selection change
        private void client_dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            // Check if a row is selected
            if (client_dataGridView1.SelectedRows.Count > 0)
            {
                // Populate input fields with the selected row's data
                nameClient.Text = client_dataGridView1.SelectedRows[0].Cells["Name"].Value.ToString();
                emailClient.Text = client_dataGridView1.SelectedRows[0].Cells["Email"].Value.ToString();
                phoneClient.Text = client_dataGridView1.SelectedRows[0].Cells["Phone"].Value.ToString();
                addressClient.Text = client_dataGridView1.SelectedRows[0].Cells["Address"].Value.ToString();

                // Enable input fields for editing
                nameClient.Enabled = true;
                emailClient.Enabled = true;
                phoneClient.Enabled = true;
                addressClient.Enabled = true;
            }
            else
            {
                // Clear input fields if no row is selected
                nameClient.Text = "";
                emailClient.Text = "";
                phoneClient.Text = "";
                addressClient.Text = "";

                // Disable input fields when no row is selected
                nameClient.Enabled = false;
                emailClient.Enabled = false;
                phoneClient.Enabled = false;
                addressClient.Enabled = false;
            }
        }


        private void deleteClient_Click(object sender, EventArgs e)
        {
            if (client_dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a client to delete.");
                return;
            }

            // Get the ID of the selected client
            int clientId = Convert.ToInt32(client_dataGridView1.SelectedRows[0].Cells["ID"].Value);

            // 1. Check for existing orders related to the client
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string checkOrderQuery = "SELECT COUNT(*) FROM [Order] WHERE ClientID = @ClientID";
                using (SqlCommand checkOrderCmd = new SqlCommand(checkOrderQuery, conn))
                {
                    checkOrderCmd.Parameters.AddWithValue("@ClientID", clientId);
                    int orderCount = (int)checkOrderCmd.ExecuteScalar();

                    if (orderCount > 0)
                    {
                        MessageBox.Show("Cannot delete client. There are existing orders associated with this client.");
                        return;
                    }
                }
            }

            // 2. If no orders exist, proceed with deleting the client
            string deleteClientQuery = "DELETE FROM Client WHERE ID = @ClientID";

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    SqlCommand cmd = new SqlCommand(deleteClientQuery, conn);
                    cmd.Parameters.AddWithValue("@ClientID", clientId);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Client deleted successfully!");

                    // Reload clients
                    LoadClients();
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("An error occurred while deleting the client: " + ex.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show("An unexpected error occurred: " + ex.Message);
            }
        }

        private void manageClient_Click(object sender, EventArgs e)
        {

        }

        private void manageEmployee_Click(object sender, EventArgs e)
        {
            dateHireEmployee employeeForm = new dateHireEmployee();

            employeeForm.Show();
            this.Hide();
        }

        private void ManagerClient_Load(object sender, EventArgs e)
        {

        }

        private void client_dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void saveClient_Click(object sender, EventArgs e)
        {
            if (client_dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a client to edit."); // Correct the message to reflect "client"
                return;
            }

            // Get the ID of the selected client from the DataGridView
            if (!int.TryParse(client_dataGridView1.SelectedRows[0].Cells["ID"].Value?.ToString(), out int id))
            {
                MessageBox.Show("Invalid Client ID."); // Correct the message to reflect "client"
                return;
            }

            // Get the updated details from the input fields
            string name = nameClient.Text;
            string email = emailClient.Text;
            string phone = phoneClient.Text;
            string address = addressClient.Text;

            // Input validation - consider adding more checks as needed
            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(email))
            {
                MessageBox.Show("Please fill all required fields correctly.");
                return;
            }

            // Validate phone input
            if (!long.TryParse(phone, out long phoneNumber))
            {
                MessageBox.Show("Please enter a valid phone number (only numbers).");
                return;
            }

            // Validate email format
            if (!email.Contains("@gmail.com"))
            {
                MessageBox.Show("Please enter a valid email address with '@gmail.com'.");
                return;
            }

            // Validate name (no numbers)
            if (name.Any(char.IsDigit))
            {
                MessageBox.Show("Name should not contain numbers.");
                return;
            }
            // Input validation - consider adding more checks as needed
            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(email))
            {
                MessageBox.Show("Please fill all required fields correctly.");
                return;
            }

            // Corrected query - remove the trailing comma
            string query = "UPDATE Client SET Name = @Name, Email = @Email, Phone = @Phone, Address = @Address WHERE ID = @ID";

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@ID",
         id);
                    cmd.Parameters.AddWithValue("@Name", name);
                    cmd.Parameters.AddWithValue("@Email", email);
                    cmd.Parameters.AddWithValue("@Phone",
         phone);
                    cmd.Parameters.AddWithValue("@Address", address);


                    conn.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Client updated successfully!");

                    // Reload clients to reflect the changes in the DataGridView
                    LoadClients();

                    // Clear the input fields and disable them after saving
                    nameClient.Text = "";
                    emailClient.Text = "";
                    phoneClient.Text = "";
                    addressClient.Text = "";

                    // Disable input fields when no row is selected
                    nameClient.Enabled = true;
                    emailClient.Enabled = true;
                    phoneClient.Enabled = true;
                    addressClient.Enabled = true;
                }
            
            }
            catch (SqlException ex)
            {
                MessageBox.Show("An error occurred while updating the client: " + ex.Message);
            }
        }

        private void search_TextChanged(object sender, EventArgs e)
        {
            TextBox searchBox = sender as TextBox;
            string searchQuery = searchBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(searchQuery))
            {
                // If search box is empty, reload all employees
                LoadClients();
                return;
            }

            // SQL query to search employees by name or email
            string query = "SELECT * FROM Client WHERE Name LIKE @search OR Email LIKE @search";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                adapter.SelectCommand.Parameters.AddWithValue("@search", "%" + searchQuery + "%");

                DataTable dt = new DataTable();
                adapter.Fill(dt);

                // Bind the filtered data to the DataGridView
                client_dataGridView1.DataSource = dt;
            }
        }

        private void manageProduct_Click(object sender, EventArgs e)
        {
            ManagerProduct productForm = new ManagerProduct();


            productForm.Show();
            this.Hide();
        }

        private void placeOrder_Click(object sender, EventArgs e)
        {
            PlaceOrder placeOrder = new PlaceOrder();


            placeOrder.Show();
            this.Hide();
        }

        private void genBill_Click(object sender, EventArgs e)
        {
            GenerateBill genBIll = new GenerateBill();


            genBIll.Show();
            this.Hide();
        }

        private void manageOrder_Click(object sender, EventArgs e)
        {
            ManagementOrder managerOrder = new ManagementOrder();


            manageOrder.Show();
            this.Hide();
        }

        private void manageOrder_Click_1(object sender, EventArgs e)
        {
            ManagementOrder manageOrder = new ManagementOrder();

            manageOrder.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            GenerateBill genBIll = new GenerateBill();

            genBIll.Show();
            this.Hide();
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
