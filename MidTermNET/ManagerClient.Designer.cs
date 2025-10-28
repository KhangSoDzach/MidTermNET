namespace MidTermNET
{
    partial class ManagerClient
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.panel1 = new System.Windows.Forms.Panel();
            this.manageEmployee = new System.Windows.Forms.Button();
            this.manageOrder = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.placeOrder = new System.Windows.Forms.Button();
            this.manageProduct = new System.Windows.Forms.Button();
            this.manageClient = new System.Windows.Forms.Button();
            this.search = new System.Windows.Forms.TextBox();
            this.searchEmployee = new System.Windows.Forms.Button();
            this.addClient = new System.Windows.Forms.Button();
            this.editClient = new System.Windows.Forms.Button();
            this.deleteClient = new System.Windows.Forms.Button();
            this.nameClient = new System.Windows.Forms.TextBox();
            this.label23 = new System.Windows.Forms.Label();
            this.addressClient = new System.Windows.Forms.TextBox();
            this.phoneClient = new System.Windows.Forms.TextBox();
            this.emailClient = new System.Windows.Forms.TextBox();
            this.label24 = new System.Windows.Forms.Label();
            this.label25 = new System.Windows.Forms.Label();
            this.label26 = new System.Windows.Forms.Label();
            this.p_user = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.client_dataGridView1 = new System.Windows.Forms.DataGridView();
            this.saveClient = new System.Windows.Forms.Button();
            this.exitBtn = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.client_dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(45)))), ((int)(((byte)(48)))));
            this.panel1.Controls.Add(this.manageEmployee);
            this.panel1.Controls.Add(this.manageOrder);
            this.panel1.Controls.Add(this.button1);
            this.panel1.Controls.Add(this.placeOrder);
            this.panel1.Controls.Add(this.manageProduct);
            this.panel1.Controls.Add(this.manageClient);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Margin = new System.Windows.Forms.Padding(2);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(206, 634);
            this.panel1.TabIndex = 51;
            // 
            // manageEmployee
            // 
            this.manageEmployee.FlatAppearance.BorderSize = 0;
            this.manageEmployee.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.manageEmployee.Font = new System.Drawing.Font("Century Gothic", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.manageEmployee.ForeColor = System.Drawing.Color.White;
            this.manageEmployee.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.manageEmployee.Location = new System.Drawing.Point(14, 71);
            this.manageEmployee.Margin = new System.Windows.Forms.Padding(2);
            this.manageEmployee.Name = "manageEmployee";
            this.manageEmployee.Size = new System.Drawing.Size(190, 63);
            this.manageEmployee.TabIndex = 59;
            this.manageEmployee.Text = "Manager Employees";
            this.manageEmployee.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.manageEmployee.UseVisualStyleBackColor = true;
            this.manageEmployee.Click += new System.EventHandler(this.manageEmployee_Click);
            // 
            // manageOrder
            // 
            this.manageOrder.FlatAppearance.BorderSize = 0;
            this.manageOrder.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.manageOrder.Font = new System.Drawing.Font("Century Gothic", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.manageOrder.ForeColor = System.Drawing.Color.White;
            this.manageOrder.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.manageOrder.Location = new System.Drawing.Point(15, 340);
            this.manageOrder.Margin = new System.Windows.Forms.Padding(2);
            this.manageOrder.Name = "manageOrder";
            this.manageOrder.Size = new System.Drawing.Size(189, 63);
            this.manageOrder.TabIndex = 58;
            this.manageOrder.Text = "Manage Order";
            this.manageOrder.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.manageOrder.UseVisualStyleBackColor = true;
            this.manageOrder.Click += new System.EventHandler(this.manageOrder_Click_1);
            // 
            // button1
            // 
            this.button1.FlatAppearance.BorderSize = 0;
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.Font = new System.Drawing.Font("Century Gothic", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.Color.White;
            this.button1.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button1.Location = new System.Drawing.Point(18, 404);
            this.button1.Margin = new System.Windows.Forms.Padding(2);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(189, 63);
            this.button1.TabIndex = 57;
            this.button1.Text = "Generate  Bill";
            this.button1.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // placeOrder
            // 
            this.placeOrder.FlatAppearance.BorderSize = 0;
            this.placeOrder.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.placeOrder.Font = new System.Drawing.Font("Century Gothic", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.placeOrder.ForeColor = System.Drawing.Color.White;
            this.placeOrder.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.placeOrder.Location = new System.Drawing.Point(18, 270);
            this.placeOrder.Margin = new System.Windows.Forms.Padding(2);
            this.placeOrder.Name = "placeOrder";
            this.placeOrder.Size = new System.Drawing.Size(188, 63);
            this.placeOrder.TabIndex = 55;
            this.placeOrder.Text = "Place Order";
            this.placeOrder.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.placeOrder.UseVisualStyleBackColor = true;
            this.placeOrder.Click += new System.EventHandler(this.placeOrder_Click);
            // 
            // manageProduct
            // 
            this.manageProduct.FlatAppearance.BorderSize = 0;
            this.manageProduct.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.manageProduct.Font = new System.Drawing.Font("Century Gothic", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.manageProduct.ForeColor = System.Drawing.Color.White;
            this.manageProduct.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.manageProduct.Location = new System.Drawing.Point(16, 204);
            this.manageProduct.Margin = new System.Windows.Forms.Padding(2);
            this.manageProduct.Name = "manageProduct";
            this.manageProduct.Size = new System.Drawing.Size(190, 63);
            this.manageProduct.TabIndex = 54;
            this.manageProduct.Text = "Manage Product";
            this.manageProduct.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.manageProduct.UseVisualStyleBackColor = true;
            this.manageProduct.Click += new System.EventHandler(this.manageProduct_Click);
            // 
            // manageClient
            // 
            this.manageClient.FlatAppearance.BorderSize = 0;
            this.manageClient.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.manageClient.Font = new System.Drawing.Font("Century Gothic", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.manageClient.ForeColor = System.Drawing.Color.White;
            this.manageClient.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.manageClient.Location = new System.Drawing.Point(16, 138);
            this.manageClient.Margin = new System.Windows.Forms.Padding(2);
            this.manageClient.Name = "manageClient";
            this.manageClient.Size = new System.Drawing.Size(190, 63);
            this.manageClient.TabIndex = 53;
            this.manageClient.Text = "Manage Client";
            this.manageClient.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.manageClient.UseVisualStyleBackColor = true;
            this.manageClient.Click += new System.EventHandler(this.manageClient_Click);
            // 
            // search
            // 
            this.search.Location = new System.Drawing.Point(769, 91);
            this.search.Name = "search";
            this.search.Size = new System.Drawing.Size(268, 20);
            this.search.TabIndex = 149;
            this.search.TextChanged += new System.EventHandler(this.search_TextChanged);
            // 
            // searchEmployee
            // 
            this.searchEmployee.Location = new System.Drawing.Point(1104, 89);
            this.searchEmployee.Name = "searchEmployee";
            this.searchEmployee.Size = new System.Drawing.Size(75, 23);
            this.searchEmployee.TabIndex = 148;
            this.searchEmployee.Text = "Search";
            this.searchEmployee.UseVisualStyleBackColor = true;
            // 
            // addClient
            // 
            this.addClient.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.addClient.FlatAppearance.BorderColor = System.Drawing.Color.Green;
            this.addClient.FlatAppearance.BorderSize = 2;
            this.addClient.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.addClient.Font = new System.Drawing.Font("Century Gothic", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.addClient.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.addClient.Location = new System.Drawing.Point(325, 461);
            this.addClient.Margin = new System.Windows.Forms.Padding(2);
            this.addClient.Name = "addClient";
            this.addClient.Padding = new System.Windows.Forms.Padding(4);
            this.addClient.Size = new System.Drawing.Size(212, 41);
            this.addClient.TabIndex = 146;
            this.addClient.Text = "Add Client";
            this.addClient.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.addClient.UseVisualStyleBackColor = false;
            this.addClient.Click += new System.EventHandler(this.addClient_Click);
            // 
            // editClient
            // 
            this.editClient.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.editClient.FlatAppearance.BorderColor = System.Drawing.Color.Green;
            this.editClient.FlatAppearance.BorderSize = 2;
            this.editClient.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.editClient.Font = new System.Drawing.Font("Century Gothic", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.editClient.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.editClient.Location = new System.Drawing.Point(325, 519);
            this.editClient.Margin = new System.Windows.Forms.Padding(2);
            this.editClient.Name = "editClient";
            this.editClient.Padding = new System.Windows.Forms.Padding(4);
            this.editClient.Size = new System.Drawing.Size(212, 43);
            this.editClient.TabIndex = 145;
            this.editClient.Text = "Edit Client";
            this.editClient.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.editClient.UseVisualStyleBackColor = false;
            this.editClient.Click += new System.EventHandler(this.editClient_Click);
            // 
            // deleteClient
            // 
            this.deleteClient.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.deleteClient.FlatAppearance.BorderColor = System.Drawing.Color.Green;
            this.deleteClient.FlatAppearance.BorderSize = 2;
            this.deleteClient.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.deleteClient.Font = new System.Drawing.Font("Century Gothic", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.deleteClient.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.deleteClient.Location = new System.Drawing.Point(325, 582);
            this.deleteClient.Margin = new System.Windows.Forms.Padding(2);
            this.deleteClient.Name = "deleteClient";
            this.deleteClient.Padding = new System.Windows.Forms.Padding(4);
            this.deleteClient.Size = new System.Drawing.Size(212, 41);
            this.deleteClient.TabIndex = 131;
            this.deleteClient.Text = "Delete Client";
            this.deleteClient.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.deleteClient.UseVisualStyleBackColor = false;
            this.deleteClient.Click += new System.EventHandler(this.deleteClient_Click);
            // 
            // nameClient
            // 
            this.nameClient.Location = new System.Drawing.Point(397, 177);
            this.nameClient.Name = "nameClient";
            this.nameClient.Size = new System.Drawing.Size(137, 20);
            this.nameClient.TabIndex = 144;
            this.nameClient.TextChanged += new System.EventHandler(this.nameClient_TextChanged);
            // 
            // label23
            // 
            this.label23.AutoSize = true;
            this.label23.Font = new System.Drawing.Font("Century Gothic", 11.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label23.Location = new System.Drawing.Point(322, 138);
            this.label23.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label23.Name = "label23";
            this.label23.Size = new System.Drawing.Size(138, 18);
            this.label23.TabIndex = 139;
            this.label23.Text = "Client Information";
            // 
            // addressClient
            // 
            this.addressClient.Location = new System.Drawing.Point(400, 314);
            this.addressClient.Margin = new System.Windows.Forms.Padding(2);
            this.addressClient.Name = "addressClient";
            this.addressClient.Size = new System.Drawing.Size(137, 20);
            this.addressClient.TabIndex = 138;
            this.addressClient.TextChanged += new System.EventHandler(this.addressClient_TextChanged);
            // 
            // phoneClient
            // 
            this.phoneClient.Location = new System.Drawing.Point(397, 271);
            this.phoneClient.Margin = new System.Windows.Forms.Padding(2);
            this.phoneClient.Name = "phoneClient";
            this.phoneClient.Size = new System.Drawing.Size(137, 20);
            this.phoneClient.TabIndex = 137;
            this.phoneClient.TextChanged += new System.EventHandler(this.phoneClient_TextChanged);
            // 
            // emailClient
            // 
            this.emailClient.Location = new System.Drawing.Point(397, 227);
            this.emailClient.Margin = new System.Windows.Forms.Padding(2);
            this.emailClient.Name = "emailClient";
            this.emailClient.Size = new System.Drawing.Size(137, 20);
            this.emailClient.TabIndex = 136;
            this.emailClient.TextChanged += new System.EventHandler(this.emailClient_TextChanged);
            // 
            // label24
            // 
            this.label24.AutoSize = true;
            this.label24.Font = new System.Drawing.Font("Century Gothic", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label24.Location = new System.Drawing.Point(283, 177);
            this.label24.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label24.Name = "label24";
            this.label24.Size = new System.Drawing.Size(53, 20);
            this.label24.TabIndex = 135;
            this.label24.Text = "Name";
            // 
            // label25
            // 
            this.label25.AutoSize = true;
            this.label25.Font = new System.Drawing.Font("Century Gothic", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label25.Location = new System.Drawing.Point(269, 313);
            this.label25.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label25.Name = "label25";
            this.label25.Size = new System.Drawing.Size(67, 20);
            this.label25.TabIndex = 134;
            this.label25.Text = "Address";
            // 
            // label26
            // 
            this.label26.AutoSize = true;
            this.label26.Font = new System.Drawing.Font("Century Gothic", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label26.Location = new System.Drawing.Point(279, 270);
            this.label26.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label26.Name = "label26";
            this.label26.Size = new System.Drawing.Size(56, 20);
            this.label26.TabIndex = 133;
            this.label26.Text = "Phone";
            // 
            // p_user
            // 
            this.p_user.AutoSize = true;
            this.p_user.Font = new System.Drawing.Font("Century Gothic", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.p_user.Location = new System.Drawing.Point(283, 226);
            this.p_user.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.p_user.Name = "p_user";
            this.p_user.Size = new System.Drawing.Size(46, 20);
            this.p_user.TabIndex = 132;
            this.p_user.Text = "Email";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 28F);
            this.label1.Location = new System.Drawing.Point(504, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(264, 44);
            this.label1.TabIndex = 130;
            this.label1.Text = "Manage Client";
            // 
            // client_dataGridView1
            // 
            this.client_dataGridView1.AllowUserToAddRows = false;
            this.client_dataGridView1.BackgroundColor = System.Drawing.Color.Teal;
            this.client_dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.client_dataGridView1.Location = new System.Drawing.Point(598, 138);
            this.client_dataGridView1.Margin = new System.Windows.Forms.Padding(2);
            this.client_dataGridView1.Name = "client_dataGridView1";
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.client_dataGridView1.RowsDefaultCellStyle = dataGridViewCellStyle2;
            this.client_dataGridView1.RowTemplate.Height = 24;
            this.client_dataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.client_dataGridView1.Size = new System.Drawing.Size(610, 424);
            this.client_dataGridView1.TabIndex = 151;
            this.client_dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.client_dataGridView1_CellContentClick);
            // 
            // saveClient
            // 
            this.saveClient.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.saveClient.FlatAppearance.BorderColor = System.Drawing.Color.Green;
            this.saveClient.FlatAppearance.BorderSize = 2;
            this.saveClient.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.saveClient.Font = new System.Drawing.Font("Century Gothic", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.saveClient.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.saveClient.Location = new System.Drawing.Point(790, 566);
            this.saveClient.Margin = new System.Windows.Forms.Padding(2);
            this.saveClient.Name = "saveClient";
            this.saveClient.Padding = new System.Windows.Forms.Padding(4);
            this.saveClient.Size = new System.Drawing.Size(212, 43);
            this.saveClient.TabIndex = 152;
            this.saveClient.Text = "Save";
            this.saveClient.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.saveClient.UseVisualStyleBackColor = false;
            this.saveClient.Click += new System.EventHandler(this.saveClient_Click);
            // 
            // exitBtn
            // 
            this.exitBtn.BackColor = System.Drawing.Color.OrangeRed;
            this.exitBtn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.exitBtn.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.exitBtn.Location = new System.Drawing.Point(1050, 9);
            this.exitBtn.Name = "exitBtn";
            this.exitBtn.Size = new System.Drawing.Size(157, 40);
            this.exitBtn.TabIndex = 153;
            this.exitBtn.Text = "EXIT";
            this.exitBtn.UseVisualStyleBackColor = false;
            this.exitBtn.Click += new System.EventHandler(this.exitBtn_Click);
            // 
            // ManagerClient
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1219, 634);
            this.Controls.Add(this.exitBtn);
            this.Controls.Add(this.saveClient);
            this.Controls.Add(this.client_dataGridView1);
            this.Controls.Add(this.search);
            this.Controls.Add(this.searchEmployee);
            this.Controls.Add(this.addClient);
            this.Controls.Add(this.editClient);
            this.Controls.Add(this.deleteClient);
            this.Controls.Add(this.nameClient);
            this.Controls.Add(this.label23);
            this.Controls.Add(this.addressClient);
            this.Controls.Add(this.phoneClient);
            this.Controls.Add(this.emailClient);
            this.Controls.Add(this.label24);
            this.Controls.Add(this.label25);
            this.Controls.Add(this.label26);
            this.Controls.Add(this.p_user);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "ManagerClient";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "ManagerClient";
            this.Load += new System.EventHandler(this.ManagerClient_Load);
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.client_dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button manageEmployee;
        private System.Windows.Forms.Button manageOrder;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button placeOrder;
        private System.Windows.Forms.Button manageProduct;
        private System.Windows.Forms.Button manageClient;
        private System.Windows.Forms.TextBox search;
        private System.Windows.Forms.Button searchEmployee;
        private System.Windows.Forms.Button addClient;
        private System.Windows.Forms.Button editClient;
        private System.Windows.Forms.Button deleteClient;
        private System.Windows.Forms.TextBox nameClient;
        private System.Windows.Forms.Label label23;
        private System.Windows.Forms.TextBox addressClient;
        private System.Windows.Forms.TextBox phoneClient;
        private System.Windows.Forms.TextBox emailClient;
        private System.Windows.Forms.Label label24;
        private System.Windows.Forms.Label label25;
        private System.Windows.Forms.Label label26;
        private System.Windows.Forms.Label p_user;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView client_dataGridView1;
        private System.Windows.Forms.Button saveClient;
        private System.Windows.Forms.Button exitBtn;
    }
}