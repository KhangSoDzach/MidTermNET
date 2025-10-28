namespace MidTermNET
{
    partial class PlaceOrder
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
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            this.panel1 = new System.Windows.Forms.Panel();
            this.manageEmployee = new System.Windows.Forms.Button();
            this.manageOrder = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.manageProduct = new System.Windows.Forms.Button();
            this.manageClient = new System.Windows.Forms.Button();
            this.submitBtn = new System.Windows.Forms.Button();
            this.cancelBtn = new System.Windows.Forms.Button();
            this.dateTimePicker1 = new System.Windows.Forms.DateTimePicker();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.amountText = new System.Windows.Forms.TextBox();
            this.dataSet1 = new MidTermNET.DataSet1();
            this.dataSet1BindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.label7 = new System.Windows.Forms.Label();
            this.search = new System.Windows.Forms.TextBox();
            this.searchOrder = new System.Windows.Forms.Button();
            this.comboBoxClientID = new System.Windows.Forms.ComboBox();
            this.comboBoxEmployeeID = new System.Windows.Forms.ComboBox();
            this.totalPriceText = new System.Windows.Forms.TextBox();
            this.product_dataGridView1 = new System.Windows.Forms.DataGridView();
            this.textBoxProductID = new System.Windows.Forms.TextBox();
            this.orderList_dataGridView1 = new System.Windows.Forms.DataGridView();
            this.orderBtn = new System.Windows.Forms.Button();
            this.deleteBtn = new System.Windows.Forms.Button();
            this.exitBtn = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataSet1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataSet1BindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.product_dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.orderList_dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(45)))), ((int)(((byte)(48)))));
            this.panel1.Controls.Add(this.manageEmployee);
            this.panel1.Controls.Add(this.manageOrder);
            this.panel1.Controls.Add(this.button1);
            this.panel1.Controls.Add(this.button2);
            this.panel1.Controls.Add(this.manageProduct);
            this.panel1.Controls.Add(this.manageClient);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Margin = new System.Windows.Forms.Padding(2);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(206, 634);
            this.panel1.TabIndex = 53;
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
            this.manageOrder.Click += new System.EventHandler(this.manageOrder_Click);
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
            // button2
            // 
            this.button2.FlatAppearance.BorderSize = 0;
            this.button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button2.Font = new System.Drawing.Font("Century Gothic", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button2.ForeColor = System.Drawing.Color.White;
            this.button2.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button2.Location = new System.Drawing.Point(18, 270);
            this.button2.Margin = new System.Windows.Forms.Padding(2);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(188, 63);
            this.button2.TabIndex = 55;
            this.button2.Text = "Place Order";
            this.button2.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.button2.UseVisualStyleBackColor = true;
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
            // submitBtn
            // 
            this.submitBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.submitBtn.FlatAppearance.BorderColor = System.Drawing.Color.Green;
            this.submitBtn.FlatAppearance.BorderSize = 2;
            this.submitBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.submitBtn.Font = new System.Drawing.Font("Century Gothic", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.submitBtn.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.submitBtn.Location = new System.Drawing.Point(311, 475);
            this.submitBtn.Margin = new System.Windows.Forms.Padding(2);
            this.submitBtn.Name = "submitBtn";
            this.submitBtn.Padding = new System.Windows.Forms.Padding(4);
            this.submitBtn.Size = new System.Drawing.Size(212, 41);
            this.submitBtn.TabIndex = 166;
            this.submitBtn.Text = "Submit";
            this.submitBtn.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.submitBtn.UseVisualStyleBackColor = false;
            this.submitBtn.Click += new System.EventHandler(this.submitBtn_Click);
            // 
            // cancelBtn
            // 
            this.cancelBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.cancelBtn.FlatAppearance.BorderColor = System.Drawing.Color.Green;
            this.cancelBtn.FlatAppearance.BorderSize = 2;
            this.cancelBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cancelBtn.Font = new System.Drawing.Font("Century Gothic", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cancelBtn.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.cancelBtn.Location = new System.Drawing.Point(311, 527);
            this.cancelBtn.Margin = new System.Windows.Forms.Padding(2);
            this.cancelBtn.Name = "cancelBtn";
            this.cancelBtn.Padding = new System.Windows.Forms.Padding(4);
            this.cancelBtn.Size = new System.Drawing.Size(212, 41);
            this.cancelBtn.TabIndex = 170;
            this.cancelBtn.Text = "Cancel";
            this.cancelBtn.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.cancelBtn.UseVisualStyleBackColor = false;
            this.cancelBtn.Click += new System.EventHandler(this.cancelBtn_Click);
            // 
            // dateTimePicker1
            // 
            this.dateTimePicker1.Location = new System.Drawing.Point(367, 332);
            this.dateTimePicker1.Name = "dateTimePicker1";
            this.dateTimePicker1.Size = new System.Drawing.Size(199, 20);
            this.dateTimePicker1.TabIndex = 174;
            this.dateTimePicker1.ValueChanged += new System.EventHandler(this.dateTimePicker1_ValueChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Century Gothic", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(216, 332);
            this.label4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(73, 20);
            this.label4.TabIndex = 173;
            this.label4.Text = "HireDate";
            this.label4.Click += new System.EventHandler(this.label4_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Century Gothic", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(216, 224);
            this.label5.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(87, 20);
            this.label5.TabIndex = 175;
            this.label5.Text = "Product ID";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Century Gothic", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(216, 174);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(101, 20);
            this.label2.TabIndex = 176;
            this.label2.Text = "Employee ID";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Century Gothic", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(216, 114);
            this.label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(71, 20);
            this.label3.TabIndex = 177;
            this.label3.Text = "Client ID";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 28F);
            this.label1.Location = new System.Drawing.Point(579, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(222, 44);
            this.label1.TabIndex = 178;
            this.label1.Text = "Place Order";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Century Gothic", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(216, 280);
            this.label6.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(66, 20);
            this.label6.TabIndex = 179;
            this.label6.Text = "Quanity";
            // 
            // amountText
            // 
            this.amountText.Location = new System.Drawing.Point(367, 279);
            this.amountText.Name = "amountText";
            this.amountText.Size = new System.Drawing.Size(199, 20);
            this.amountText.TabIndex = 180;
            this.amountText.TextChanged += new System.EventHandler(this.amountText_TextChanged);
            // 
            // dataSet1
            // 
            this.dataSet1.DataSetName = "DataSet1";
            this.dataSet1.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // dataSet1BindingSource
            // 
            this.dataSet1BindingSource.DataSource = this.dataSet1;
            this.dataSet1BindingSource.Position = 0;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Century Gothic", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(216, 383);
            this.label7.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(83, 20);
            this.label7.TabIndex = 181;
            this.label7.Text = "Total Price";
            // 
            // search
            // 
            this.search.Location = new System.Drawing.Point(767, 71);
            this.search.Name = "search";
            this.search.Size = new System.Drawing.Size(268, 20);
            this.search.TabIndex = 185;
            this.search.TextChanged += new System.EventHandler(this.search_TextChanged);
            // 
            // searchOrder
            // 
            this.searchOrder.Location = new System.Drawing.Point(1082, 71);
            this.searchOrder.Name = "searchOrder";
            this.searchOrder.Size = new System.Drawing.Size(75, 23);
            this.searchOrder.TabIndex = 184;
            this.searchOrder.Text = "Search";
            this.searchOrder.UseVisualStyleBackColor = true;
            this.searchOrder.Click += new System.EventHandler(this.searchOrder_Click);
            // 
            // comboBoxClientID
            // 
            this.comboBoxClientID.FormattingEnabled = true;
            this.comboBoxClientID.Location = new System.Drawing.Point(367, 115);
            this.comboBoxClientID.Name = "comboBoxClientID";
            this.comboBoxClientID.Size = new System.Drawing.Size(199, 21);
            this.comboBoxClientID.TabIndex = 187;
            this.comboBoxClientID.SelectedIndexChanged += new System.EventHandler(this.comboBoxClientID_SelectedIndexChanged);
            // 
            // comboBoxEmployeeID
            // 
            this.comboBoxEmployeeID.FormattingEnabled = true;
            this.comboBoxEmployeeID.Location = new System.Drawing.Point(367, 173);
            this.comboBoxEmployeeID.Name = "comboBoxEmployeeID";
            this.comboBoxEmployeeID.Size = new System.Drawing.Size(199, 21);
            this.comboBoxEmployeeID.TabIndex = 188;
            this.comboBoxEmployeeID.SelectedIndexChanged += new System.EventHandler(this.comboBoxEmployeeID_SelectedIndexChanged);
            // 
            // totalPriceText
            // 
            this.totalPriceText.Location = new System.Drawing.Point(367, 384);
            this.totalPriceText.Name = "totalPriceText";
            this.totalPriceText.Size = new System.Drawing.Size(199, 20);
            this.totalPriceText.TabIndex = 189;
            this.totalPriceText.TextChanged += new System.EventHandler(this.totalPriceText_TextChanged_1);
            // 
            // product_dataGridView1
            // 
            this.product_dataGridView1.AllowUserToAddRows = false;
            this.product_dataGridView1.BackgroundColor = System.Drawing.Color.Teal;
            this.product_dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.product_dataGridView1.Location = new System.Drawing.Point(598, 114);
            this.product_dataGridView1.Margin = new System.Windows.Forms.Padding(2);
            this.product_dataGridView1.Name = "product_dataGridView1";
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.product_dataGridView1.RowsDefaultCellStyle = dataGridViewCellStyle3;
            this.product_dataGridView1.RowTemplate.Height = 24;
            this.product_dataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.product_dataGridView1.Size = new System.Drawing.Size(610, 212);
            this.product_dataGridView1.TabIndex = 191;
            this.product_dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.product_dataGridView1_CellContentClick);
            // 
            // textBoxProductID
            // 
            this.textBoxProductID.Location = new System.Drawing.Point(367, 227);
            this.textBoxProductID.Name = "textBoxProductID";
            this.textBoxProductID.Size = new System.Drawing.Size(199, 20);
            this.textBoxProductID.TabIndex = 192;
            this.textBoxProductID.TextChanged += new System.EventHandler(this.textBoxProductID_TextChanged);
            // 
            // orderList_dataGridView1
            // 
            this.orderList_dataGridView1.AllowUserToAddRows = false;
            this.orderList_dataGridView1.BackgroundColor = System.Drawing.Color.Teal;
            this.orderList_dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.orderList_dataGridView1.Location = new System.Drawing.Point(598, 360);
            this.orderList_dataGridView1.Margin = new System.Windows.Forms.Padding(2);
            this.orderList_dataGridView1.Name = "orderList_dataGridView1";
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.orderList_dataGridView1.RowsDefaultCellStyle = dataGridViewCellStyle4;
            this.orderList_dataGridView1.RowTemplate.Height = 24;
            this.orderList_dataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.orderList_dataGridView1.Size = new System.Drawing.Size(610, 212);
            this.orderList_dataGridView1.TabIndex = 193;
            this.orderList_dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.orderList_dataGridView1_CellContentClick);
            // 
            // orderBtn
            // 
            this.orderBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.orderBtn.FlatAppearance.BorderColor = System.Drawing.Color.Green;
            this.orderBtn.FlatAppearance.BorderSize = 2;
            this.orderBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.orderBtn.Font = new System.Drawing.Font("Century Gothic", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.orderBtn.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.orderBtn.Location = new System.Drawing.Point(311, 420);
            this.orderBtn.Margin = new System.Windows.Forms.Padding(2);
            this.orderBtn.Name = "orderBtn";
            this.orderBtn.Padding = new System.Windows.Forms.Padding(4);
            this.orderBtn.Size = new System.Drawing.Size(212, 41);
            this.orderBtn.TabIndex = 194;
            this.orderBtn.Text = "Order";
            this.orderBtn.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.orderBtn.UseVisualStyleBackColor = false;
            this.orderBtn.Click += new System.EventHandler(this.orderBtn_Click);
            // 
            // deleteBtn
            // 
            this.deleteBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.deleteBtn.FlatAppearance.BorderColor = System.Drawing.Color.Green;
            this.deleteBtn.FlatAppearance.BorderSize = 2;
            this.deleteBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.deleteBtn.Font = new System.Drawing.Font("Century Gothic", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.deleteBtn.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.deleteBtn.Location = new System.Drawing.Point(311, 582);
            this.deleteBtn.Margin = new System.Windows.Forms.Padding(2);
            this.deleteBtn.Name = "deleteBtn";
            this.deleteBtn.Padding = new System.Windows.Forms.Padding(4);
            this.deleteBtn.Size = new System.Drawing.Size(212, 41);
            this.deleteBtn.TabIndex = 195;
            this.deleteBtn.Text = "Delete";
            this.deleteBtn.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.deleteBtn.UseVisualStyleBackColor = false;
            this.deleteBtn.Click += new System.EventHandler(this.deleteBtn_Click);
            // 
            // exitBtn
            // 
            this.exitBtn.BackColor = System.Drawing.Color.OrangeRed;
            this.exitBtn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.exitBtn.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.exitBtn.Location = new System.Drawing.Point(1050, 9);
            this.exitBtn.Name = "exitBtn";
            this.exitBtn.Size = new System.Drawing.Size(157, 40);
            this.exitBtn.TabIndex = 196;
            this.exitBtn.Text = "EXIT";
            this.exitBtn.UseVisualStyleBackColor = false;
            this.exitBtn.Click += new System.EventHandler(this.exitBtn_Click);
            // 
            // PlaceOrder
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1219, 634);
            this.Controls.Add(this.exitBtn);
            this.Controls.Add(this.deleteBtn);
            this.Controls.Add(this.orderBtn);
            this.Controls.Add(this.orderList_dataGridView1);
            this.Controls.Add(this.textBoxProductID);
            this.Controls.Add(this.product_dataGridView1);
            this.Controls.Add(this.totalPriceText);
            this.Controls.Add(this.comboBoxEmployeeID);
            this.Controls.Add(this.comboBoxClientID);
            this.Controls.Add(this.search);
            this.Controls.Add(this.searchOrder);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.amountText);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.dateTimePicker1);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.cancelBtn);
            this.Controls.Add(this.submitBtn);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "PlaceOrder";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "PlaceOrder";
            this.Load += new System.EventHandler(this.PlaceOrder_Load);
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataSet1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataSet1BindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.product_dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.orderList_dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button manageEmployee;
        private System.Windows.Forms.Button manageOrder;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button manageProduct;
        private System.Windows.Forms.Button manageClient;
        private System.Windows.Forms.Button submitBtn;
        private System.Windows.Forms.Button cancelBtn;
        private System.Windows.Forms.DateTimePicker dateTimePicker1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox amountText;
        private DataSet1 dataSet1;
        private System.Windows.Forms.BindingSource dataSet1BindingSource;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox search;
        private System.Windows.Forms.Button searchOrder;
        private System.Windows.Forms.ComboBox comboBoxClientID;
        private System.Windows.Forms.ComboBox comboBoxEmployeeID;
        private System.Windows.Forms.TextBox totalPriceText;
        private System.Windows.Forms.DataGridView product_dataGridView1;
        private System.Windows.Forms.TextBox textBoxProductID;
        private System.Windows.Forms.DataGridView orderList_dataGridView1;
        private System.Windows.Forms.Button orderBtn;
        private System.Windows.Forms.Button deleteBtn;
        private System.Windows.Forms.Button exitBtn;
    }
}