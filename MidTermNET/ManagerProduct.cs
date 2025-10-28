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
    public partial class ManagerProduct : Form
    {
        string connectionString = "Data Source=.\\SQLEXPRESS;Initial Catalog=Store_Management_System;Integrated Security=True";
        public ManagerProduct()
        {
            InitializeComponent();
            
        }

        private void nameProduct_TextChanged(object sender, EventArgs e)
        {

        }

        private void descriptionProduct_TextChanged(object sender, EventArgs e)
        {

        }

        private void priceProduct_TextChanged(object sender, EventArgs e)
        {

        }

        private void quanityProduct_TextChanged(object sender, EventArgs e)
        {

        }

        private void addProduct_Click(object sender, EventArgs e)
        {
            string name = nameProduct.Text;
            string description = descriptionProduct.Text;
            decimal price;
            int quantity;

            if (!decimal.TryParse(priceProduct.Text, out price) ||
                !int.TryParse(quanityProduct.Text, out quantity))
            {
                MessageBox.Show("Invalid price or quantity. Please enter valid numeric values.");
                return;
            }
            if (name.Any(char.IsDigit))
            {
                MessageBox.Show("Name should not contain numbers.");
                return;
            }
            // 2. Insert into database
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                string query = "INSERT INTO Product (Name, Description, Price, Quantity) " +
                               "VALUES (@Name, @Description, @Price, @Quantity)";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Name", name);
                    command.Parameters.AddWithValue("@Description",
 description);
                    command.Parameters.AddWithValue("@Price", price);
                    command.Parameters.AddWithValue("@Quantity", quantity);

                    command.ExecuteNonQuery();
                    LoadData();
                }
            }
            
        }

        private void editProduct_Click(object sender, EventArgs e)
        {
            if (product_dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a product to edit.");
                return;
            }

            // Enable fields for editing
            nameProduct.Enabled = true;
            descriptionProduct.Enabled = true;
            priceProduct.Enabled = true;
            quanityProduct.Enabled = true;

            try
            {
                // Get the ID of the selected product from the DataGridView
                if (!int.TryParse(product_dataGridView1.SelectedRows[0].Cells["ID"].Value?.ToString(), out int id))
                {
                    MessageBox.Show("Invalid Product ID.");
                    return;
                }

                // Fill the text boxes with the current product data
                nameProduct.Text = product_dataGridView1.SelectedRows[0].Cells["Name"].Value.ToString();
                descriptionProduct.Text = product_dataGridView1.SelectedRows[0].Cells["Description"].Value.ToString();
                priceProduct.Text = product_dataGridView1.SelectedRows[0].Cells["Price"].Value.ToString();
                quanityProduct.Text = product_dataGridView1.SelectedRows[0].Cells["Quantity"].Value.ToString();

                // You might want to consider disabling the 'Add Product' button here
                // and enabling the 'Save Product' button to indicate edit mode
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while fetching product data: " + ex.Message);
            }
        }

        private void deleteProduct_Click(object sender, EventArgs e)
        {
            if (product_dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a product to delete.");
                return;
            }

            // Get the ID of the selected product
            int id = Convert.ToInt32(product_dataGridView1.SelectedRows[0].Cells["ID"].Value);

            // Confirm deletion with the user
            DialogResult result = MessageBox.Show("Are you sure you want to delete this product?", "Confirm Deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result != DialogResult.Yes)
            {
                return; // User cancelled the deletion
            }

            string query = "DELETE FROM Product WHERE ID = @ID";

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@ID", id);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Product deleted successfully!");

                    // Reload products
                    LoadData();
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("An error occurred while deleting the product: " + ex.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show("An unexpected error occurred: " + ex.Message);
            }
        }

        private void saveProduct_Click(object sender, EventArgs e)
        {
            string name = nameProduct.Text;
            string description = descriptionProduct.Text;
            if (product_dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a product to edit.");
                return;
            }

            // Get the ID of the selected product from the DataGridView
            if (!int.TryParse(product_dataGridView1.SelectedRows[0].Cells["ID"].Value?.ToString(), out int id))
            {
                MessageBox.Show("Invalid Product ID.");
                return;
            }

            // Input validation for price and quantity
            if (!decimal.TryParse(priceProduct.Text, out decimal price) || price <= 0)
            {
                MessageBox.Show("Invalid price. Please enter a valid positive number.");
                return;
            }

            if (!int.TryParse(quanityProduct.Text, out int quantity) || quantity < 0)
            {
                MessageBox.Show("Invalid quantity. Please enter a valid non-negative number.");
                return;
            }
            if (price % 10 != 0)
            {
                MessageBox.Show("Price must be a multiple of 10.");
                return;
            }

            // Corrected query to update the Product table
            string query = "UPDATE Product SET Name = @Name, Description = @Description, Price = @Price, Quantity = @Quantity WHERE ID = @ID";

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@ID", id);
                    cmd.Parameters.AddWithValue("@Name", name);
                    cmd.Parameters.AddWithValue("@Description", description);
                    cmd.Parameters.AddWithValue("@Price", price);
                    cmd.Parameters.AddWithValue("@Quantity", quantity);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Product updated successfully!");

                    // Reload products to reflect the changes in the DataGridView
                    LoadData();

                    // Clear the input fields and disable them after saving
                    nameProduct.Text = "";
                    descriptionProduct.Text = "";
                    priceProduct.Text = "";
                    quanityProduct.Text = "";

                    // Disable input fields when no row is selected
                    nameProduct.Enabled = true;
                    descriptionProduct.Enabled = true;
                    priceProduct.Enabled = true;
                    quanityProduct.Enabled = true;
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("An error occurred while updating the product: " + ex.Message);
            }
        }

        private void product_dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) // Ensure a valid row is clicked
            {
                DataGridViewRow row = product_dataGridView1.Rows[e.RowIndex];

                // Populate text boxes with selected product data
                nameProduct.Text = row.Cells["Name"].Value.ToString();
                descriptionProduct.Text = row.Cells["Description"].Value.ToString();
                priceProduct.Text = row.Cells["Price"].Value.ToString();
                quanityProduct.Text = row.Cells["Quantity"].Value.ToString();
            }
        }

        private void manageEmployee_Click(object sender, EventArgs e)
        {
            dateHireEmployee employeeForm = new dateHireEmployee();

            employeeForm.Show();
            this.Hide();
        }

        private void manageClient_Click(object sender, EventArgs e)
        {
            ManagerClient clientForm = new ManagerClient();


            clientForm.Show();
            this.Hide();
        }

        private void ManagerProduct_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void search_TextChanged(object sender, EventArgs e)
        {

        }
        private void LoadData(string searchQuery = null)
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

        private void placeOrder_Click(object sender, EventArgs e)
        {
            PlaceOrder placeOrder = new PlaceOrder();

            placeOrder.Show();
            this.Hide();
        }

        private void manageOrder_Click(object sender, EventArgs e)
        {
            ManagementOrder manageOrder = new ManagementOrder();

            manageOrder.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            GenerateBill genBill = new GenerateBill();

            genBill.Show();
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
