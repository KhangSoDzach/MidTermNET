namespace MidTermNET
{
    partial class ManagementOrder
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
            this.search = new System.Windows.Forms.TextBox();
            this.searchOrder = new System.Windows.Forms.Button();
            this.manageOrder_dataGridView1 = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.manageEmployee = new System.Windows.Forms.Button();
            this.manageOrder = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.placeOrder = new System.Windows.Forms.Button();
            this.manageProduct = new System.Windows.Forms.Button();
            this.manageClient = new System.Windows.Forms.Button();
            this.deleteBtn = new System.Windows.Forms.Button();
            this.exitBtn = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.manageOrder_dataGridView1)).BeginInit();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // search
            // 
            this.search.Location = new System.Drawing.Point(519, 106);
            this.search.Name = "search";
            this.search.Size = new System.Drawing.Size(256, 20);
            this.search.TabIndex = 188;
            // 
            // searchOrder
            // 
            this.searchOrder.Location = new System.Drawing.Point(858, 104);
            this.searchOrder.Name = "searchOrder";
            this.searchOrder.Size = new System.Drawing.Size(75, 23);
            this.searchOrder.TabIndex = 187;
            this.searchOrder.Text = "Search";
            this.searchOrder.UseVisualStyleBackColor = true;
            // 
            // manageOrder_dataGridView1
            // 
            this.manageOrder_dataGridView1.AllowUserToAddRows = false;
            this.manageOrder_dataGridView1.BackgroundColor = System.Drawing.Color.Teal;
            this.manageOrder_dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.manageOrder_dataGridView1.Location = new System.Drawing.Point(484, 138);
            this.manageOrder_dataGridView1.Margin = new System.Windows.Forms.Padding(2);
            this.manageOrder_dataGridView1.Name = "manageOrder_dataGridView1";
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.manageOrder_dataGridView1.RowsDefaultCellStyle = dataGridViewCellStyle2;
            this.manageOrder_dataGridView1.RowTemplate.Height = 24;
            this.manageOrder_dataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.manageOrder_dataGridView1.Size = new System.Drawing.Size(439, 424);
            this.manageOrder_dataGridView1.TabIndex = 186;
            this.manageOrder_dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.manageOrder_dataGridView1_CellContentClick);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 28F);
            this.label1.Location = new System.Drawing.Point(558, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(264, 44);
            this.label1.TabIndex = 189;
            this.label1.Text = "Manage Order";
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
            this.panel1.TabIndex = 190;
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
            // deleteBtn
            // 
            this.deleteBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.deleteBtn.FlatAppearance.BorderColor = System.Drawing.Color.Green;
            this.deleteBtn.FlatAppearance.BorderSize = 2;
            this.deleteBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.deleteBtn.Font = new System.Drawing.Font("Century Gothic", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.deleteBtn.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.deleteBtn.Location = new System.Drawing.Point(610, 582);
            this.deleteBtn.Margin = new System.Windows.Forms.Padding(2);
            this.deleteBtn.Name = "deleteBtn";
            this.deleteBtn.Padding = new System.Windows.Forms.Padding(4);
            this.deleteBtn.Size = new System.Drawing.Size(212, 41);
            this.deleteBtn.TabIndex = 191;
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
            this.exitBtn.Location = new System.Drawing.Point(1050, 19);
            this.exitBtn.Name = "exitBtn";
            this.exitBtn.Size = new System.Drawing.Size(157, 40);
            this.exitBtn.TabIndex = 192;
            this.exitBtn.Text = "EXIT";
            this.exitBtn.UseVisualStyleBackColor = false;
            this.exitBtn.Click += new System.EventHandler(this.exitBtn_Click);
            // 
            // ManagementOrder
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1219, 634);
            this.Controls.Add(this.exitBtn);
            this.Controls.Add(this.deleteBtn);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.search);
            this.Controls.Add(this.searchOrder);
            this.Controls.Add(this.manageOrder_dataGridView1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "ManagementOrder";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "ManagementOrder";
            this.Load += new System.EventHandler(this.ManagementOrder_Load);
            ((System.ComponentModel.ISupportInitialize)(this.manageOrder_dataGridView1)).EndInit();
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.TextBox search;
        private System.Windows.Forms.Button searchOrder;
        private System.Windows.Forms.DataGridView manageOrder_dataGridView1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button manageEmployee;
        private System.Windows.Forms.Button manageOrder;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button placeOrder;
        private System.Windows.Forms.Button manageProduct;
        private System.Windows.Forms.Button manageClient;
        private System.Windows.Forms.Button deleteBtn;
        private System.Windows.Forms.Button exitBtn;
    }
}