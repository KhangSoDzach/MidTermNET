using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace MidTermNET
{
    public partial class dateHireEmployee : Form
    {
        string connectionString = "Data Source=KhangsPC\\SQLEXPRESS;Initial Catalog=Store_Management_System;Integrated Security=True";

        public dateHireEmployee()
        {
            InitializeComponent();
        }

        private void slide_panel_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label24_Click(object sender, EventArgs e)
        {

        }

        private void label23_Click(object sender, EventArgs e)
        {

        }

        private void p_order_idTxt_TextChanged(object sender, EventArgs e)
        {

        }

        private void label29_Click(object sender, EventArgs e)
        {

        }

        private void p_order_detailsTxt_TextChanged(object sender, EventArgs e)
        {

        }

        private void phoneEmployee_TextChanged(object sender, EventArgs e)
        {

        }

        private void salaryEmployee_TextChanged(object sender, EventArgs e)
        {

        }

        private void addressEmployees_TextChanged(object sender, EventArgs e)
        {

        }

        private void emailEmployee_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void nameEmployee_TextChanged(object sender, EventArgs e)
        {

        }

        private void make_unPaid_btn_Click(object sender, EventArgs e)
        {

        }

        private void createEmployee_Click(object sender, EventArgs e)
        {

        }

        private void paid_dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void employee_dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dateHireEmployee_Load(object sender, EventArgs e)
        {
            LoadEmployees();
            //nameEmployee.Enabled = true;
            //emailEmployee.Enabled = true;
            //phoneEmployee.Enabled = true;
            //addressEmployees.Enabled = true;
            //salaryEmployee.Enabled = true;
            //dateTimePicker1.Enabled = true;
        }

        private void idEmployee_TextChanged(object sender, EventArgs e)
        {

        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }




        private void deleteEmployee_Click(object sender, EventArgs e)
        {
            if (employee_dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select an employee to delete.");
                return;
            }

            // Get the ID of the selected employee
            int id = Convert.ToInt32(employee_dataGridView1.SelectedRows[0].Cells["ID"].Value);

            string query = "DELETE FROM Employee WHERE ID = @ID";

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@ID", id);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Employee deleted successfully!");

                    // Reload employees
                    LoadEmployees();
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("An error occurred while deleting the employee: " + ex.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show("An unexpected error occurred: " + ex.Message);
            }
        }

        private void editEmployee_Click(object sender, EventArgs e)
        {
            if (employee_dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select an employee to edit.");
                return;
            }

            //Enable fields for editing
            nameEmployee.Enabled = true;
            emailEmployee.Enabled = true;
            phoneEmployee.Enabled = true;
            addressEmployees.Enabled = true;
            salaryEmployee.Enabled = true;
            dateTimePicker1.Enabled = true;

            try
            {
                // Get the ID of the selected employee from the DataGridView
                if (!int.TryParse(employee_dataGridView1.SelectedRows[0].Cells["ID"].Value?.ToString(), out int id))
                {
                    MessageBox.Show("Invalid Employee ID.");
                    return;
                }

                // Fill the text boxes with the current employee data
                nameEmployee.Text = employee_dataGridView1.SelectedRows[0].Cells["Name"].Value.ToString();
                emailEmployee.Text = employee_dataGridView1.SelectedRows[0].Cells["Email"].Value.ToString();
                phoneEmployee.Text = employee_dataGridView1.SelectedRows[0].Cells["Phone"].Value.ToString();
                addressEmployees.Text = employee_dataGridView1.SelectedRows[0].Cells["Address"].Value.ToString();
                salaryEmployee.Text = employee_dataGridView1.SelectedRows[0].Cells["Salary"].Value.ToString();
                dateTimePicker1.Value = Convert.ToDateTime(employee_dataGridView1.SelectedRows[0].Cells["HireDate"].Value);
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while fetching employee data: " + ex.Message);
            }
        }





        private void addEmployee_Click(object sender, EventArgs e)
        {
            string name = nameEmployee.Text;
            string email = emailEmployee.Text;
            string phone = phoneEmployee.Text;
            string address = addressEmployees.Text;
            DateTime hireDate = dateTimePicker1.Value;

            // Validate salary input
            if (!int.TryParse(salaryEmployee.Text, out int salary) || salary <= 0)
            {
                MessageBox.Show("Please enter a valid salary (positive integer).");
                return;
            }

            // Validate phone input
            if (!long.TryParse(phoneEmployee.Text, out long phoneNumber))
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
            // Input validation for other fields
            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(email))
            {
                MessageBox.Show("Please fill all required fields correctly.");
                return;
            }

            string query = "INSERT INTO Employee (Name, Email, Phone, Address, Salary, HireDate) VALUES (@Name, @Email, @Phone, @Address, @Salary, @HireDate)";
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@Name", name);
                    cmd.Parameters.AddWithValue("@Email", email);
                    cmd.Parameters.AddWithValue("@Phone", phone);
                    cmd.Parameters.AddWithValue("@Address", address);
                    cmd.Parameters.AddWithValue("@Salary", salary);
                    cmd.Parameters.AddWithValue("@HireDate", hireDate);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Employee added successfully!");

                    // Reload employees
                    LoadEmployees();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while fetching employee data: " + ex.Message);
            }
        }


        private void LoadEmployees()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT * FROM Employee";
                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                employee_dataGridView1.DataSource = dt;
            }
        }

        private void search_TextChanged(object sender, EventArgs e)
        {
            TextBox searchBox = sender as TextBox;
            string searchQuery = searchBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(searchQuery))
            {
                // If search box is empty, reload all employees
                LoadEmployees();
                return;
            }

            // SQL query to search employees by name or email
            string query = "SELECT * FROM Employee WHERE Name LIKE @search OR Email LIKE @search";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                adapter.SelectCommand.Parameters.AddWithValue("@search", "%" + searchQuery + "%");

                DataTable dt = new DataTable();
                adapter.Fill(dt);

                // Bind the filtered data to the DataGridView
                employee_dataGridView1.DataSource = dt;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void saveEmployee_Click(object sender, EventArgs e)
        {
            if (employee_dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select an employee to edit.");
                return;
            }

            // Get the ID of the selected employee from the DataGridView
            if (!int.TryParse(employee_dataGridView1.SelectedRows[0].Cells["ID"].Value?.ToString(), out int id))
            {
                MessageBox.Show("Invalid Employee ID.");
                return;
            }

            // Get the updated details from the input fields
            string name = nameEmployee.Text;
            string email = emailEmployee.Text;
            string phone = phoneEmployee.Text;
            string address = addressEmployees.Text;

            if (!int.TryParse(salaryEmployee.Text, out int salary))
            {
                MessageBox.Show("Invalid salary. Please enter a valid number.");
                return;
            }

            DateTime hireDate = dateTimePicker1.Value;

            // Input validation
            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(email) || salary <= 0)
            {
                MessageBox.Show("Please fill all fields correctly.");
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

            string query = "UPDATE Employee SET Name = @Name, Email = @Email, Phone = @Phone, Address = @Address, Salary = @Salary, HireDate = @HireDate WHERE ID = @ID";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@ID",id);
                cmd.Parameters.AddWithValue("@Name", name);
                cmd.Parameters.AddWithValue("@Email", email);
                cmd.Parameters.AddWithValue("@Phone", phone);
                cmd.Parameters.AddWithValue("@Address", address);
                cmd.Parameters.AddWithValue("@Salary", salary);
                cmd.Parameters.AddWithValue("@HireDate", hireDate);

                conn.Open();
                cmd.ExecuteNonQuery();
                MessageBox.Show("Employee updated successfully!");

                // Reload employees to reflect the changes in the DataGridView
                LoadEmployees();

                // Clear the input fields
                nameEmployee.Text = "";
                emailEmployee.Text = "";
                phoneEmployee.Text = "";
                addressEmployees.Text = "";
                salaryEmployee.Text = "";
                dateTimePicker1.Value = DateTime.Now;  // Reset to current date

                // Optionally disable the fields again after saving
                nameEmployee.Enabled = true;
                emailEmployee.Enabled = true;
                phoneEmployee.Enabled = true;
                addressEmployees.Enabled = true;
                salaryEmployee.Enabled = true;
                dateTimePicker1.Enabled = true;
            }
        
    }

        private void manageClient_Click(object sender, EventArgs e)
        {
            ManagerClient clientForm = new ManagerClient();


            clientForm.Show();
            this.Hide();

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
            ManagementOrder manageOrder = new ManagementOrder();

            manageOrder.Show();
            this.Hide();
        }

        private void add_Click(object sender, EventArgs e)
        {

        }

        private void manageEmployee_Click(object sender, EventArgs e)
        {
            
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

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
