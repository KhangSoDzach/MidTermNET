namespace MidTermNET
{
    partial class GenerateBill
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
            this.genBillBtn = new System.Windows.Forms.Button();
            this.cancelBtn = new System.Windows.Forms.Button();
            this.exportBtn = new System.Windows.Forms.Button();
            this.bill_dataGridView1 = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.exitBtn = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.bill_dataGridView1)).BeginInit();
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
            this.search.Location = new System.Drawing.Point(753, 91);
            this.search.Name = "search";
            this.search.Size = new System.Drawing.Size(268, 20);
            this.search.TabIndex = 130;
            this.search.TextChanged += new System.EventHandler(this.search_TextChanged);
            // 
            // searchEmployee
            // 
            this.searchEmployee.Location = new System.Drawing.Point(1088, 89);
            this.searchEmployee.Name = "searchEmployee";
            this.searchEmployee.Size = new System.Drawing.Size(75, 23);
            this.searchEmployee.TabIndex = 129;
            this.searchEmployee.Text = "Search";
            this.searchEmployee.UseVisualStyleBackColor = true;
            // 
            // genBillBtn
            // 
            this.genBillBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.genBillBtn.FlatAppearance.BorderColor = System.Drawing.Color.Green;
            this.genBillBtn.FlatAppearance.BorderSize = 2;
            this.genBillBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.genBillBtn.Font = new System.Drawing.Font("Century Gothic", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.genBillBtn.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.genBillBtn.Location = new System.Drawing.Point(293, 214);
            this.genBillBtn.Margin = new System.Windows.Forms.Padding(2);
            this.genBillBtn.Name = "genBillBtn";
            this.genBillBtn.Padding = new System.Windows.Forms.Padding(4);
            this.genBillBtn.Size = new System.Drawing.Size(212, 41);
            this.genBillBtn.TabIndex = 131;
            this.genBillBtn.Text = "Generate Bill";
            this.genBillBtn.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.genBillBtn.UseVisualStyleBackColor = false;
            this.genBillBtn.Click += new System.EventHandler(this.genBillBtn_Click);
            // 
            // cancelBtn
            // 
            this.cancelBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.cancelBtn.FlatAppearance.BorderColor = System.Drawing.Color.Green;
            this.cancelBtn.FlatAppearance.BorderSize = 2;
            this.cancelBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cancelBtn.Font = new System.Drawing.Font("Century Gothic", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cancelBtn.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.cancelBtn.Location = new System.Drawing.Point(293, 383);
            this.cancelBtn.Margin = new System.Windows.Forms.Padding(2);
            this.cancelBtn.Name = "cancelBtn";
            this.cancelBtn.Padding = new System.Windows.Forms.Padding(4);
            this.cancelBtn.Size = new System.Drawing.Size(212, 41);
            this.cancelBtn.TabIndex = 171;
            this.cancelBtn.Text = "Cancel";
            this.cancelBtn.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.cancelBtn.UseVisualStyleBackColor = false;
            this.cancelBtn.Click += new System.EventHandler(this.cancelBtn_Click);
            // 
            // exportBtn
            // 
            this.exportBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.exportBtn.FlatAppearance.BorderColor = System.Drawing.Color.Green;
            this.exportBtn.FlatAppearance.BorderSize = 2;
            this.exportBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.exportBtn.Font = new System.Drawing.Font("Century Gothic", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.exportBtn.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.exportBtn.Location = new System.Drawing.Point(293, 292);
            this.exportBtn.Margin = new System.Windows.Forms.Padding(2);
            this.exportBtn.Name = "exportBtn";
            this.exportBtn.Padding = new System.Windows.Forms.Padding(4);
            this.exportBtn.Size = new System.Drawing.Size(212, 41);
            this.exportBtn.TabIndex = 172;
            this.exportBtn.Text = "Export Bill";
            this.exportBtn.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.exportBtn.UseVisualStyleBackColor = false;
            this.exportBtn.Click += new System.EventHandler(this.exportBtn_Click);
            // 
            // bill_dataGridView1
            // 
            this.bill_dataGridView1.AllowUserToAddRows = false;
            this.bill_dataGridView1.BackgroundColor = System.Drawing.Color.Teal;
            this.bill_dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.bill_dataGridView1.Location = new System.Drawing.Point(569, 138);
            this.bill_dataGridView1.Margin = new System.Windows.Forms.Padding(2);
            this.bill_dataGridView1.Name = "bill_dataGridView1";
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.bill_dataGridView1.RowsDefaultCellStyle = dataGridViewCellStyle2;
            this.bill_dataGridView1.RowTemplate.Height = 24;
            this.bill_dataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.bill_dataGridView1.Size = new System.Drawing.Size(610, 424);
            this.bill_dataGridView1.TabIndex = 173;
            this.bill_dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.bill_dataGridView1_CellContentClick);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 28F);
            this.label1.Location = new System.Drawing.Point(582, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(240, 44);
            this.label1.TabIndex = 179;
            this.label1.Text = "Generate Bill";
            // 
            // exitBtn
            // 
            this.exitBtn.BackColor = System.Drawing.Color.OrangeRed;
            this.exitBtn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.exitBtn.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.exitBtn.Location = new System.Drawing.Point(1050, 9);
            this.exitBtn.Name = "exitBtn";
            this.exitBtn.Size = new System.Drawing.Size(157, 40);
            this.exitBtn.TabIndex = 180;
            this.exitBtn.Text = "EXIT";
            this.exitBtn.UseVisualStyleBackColor = false;
            this.exitBtn.Click += new System.EventHandler(this.exitBtn_Click);
            // 
            // GenerateBill
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1219, 634);
            this.Controls.Add(this.exitBtn);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.bill_dataGridView1);
            this.Controls.Add(this.exportBtn);
            this.Controls.Add(this.cancelBtn);
            this.Controls.Add(this.genBillBtn);
            this.Controls.Add(this.search);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.searchEmployee);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "GenerateBill";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "GenerateBill";
            this.Load += new System.EventHandler(this.GenerateBill_Load);
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.bill_dataGridView1)).EndInit();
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
        private System.Windows.Forms.Button genBillBtn;
        private System.Windows.Forms.Button cancelBtn;
        private System.Windows.Forms.Button exportBtn;
        private System.Windows.Forms.DataGridView bill_dataGridView1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button exitBtn;
    }
}