namespace CR1
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.loginbtn = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.userName = new System.Windows.Forms.TextBox();
            this.passwordtxt = new System.Windows.Forms.TextBox();
            this.ErrorLbl = new System.Windows.Forms.Label();
            this.itemPanel = new System.Windows.Forms.Panel();
            this.transactionPanel = new System.Windows.Forms.Panel();
            this.transactionBackBtn = new System.Windows.Forms.Button();
            this.transactionGrid = new System.Windows.Forms.DataGridView();
            this.label4 = new System.Windows.Forms.Label();
            this.inventoryPanel = new System.Windows.Forms.Panel();
            this.logoutBtn = new System.Windows.Forms.Button();
            this.backBtn = new System.Windows.Forms.Button();
            this.inventoryGrid = new System.Windows.Forms.DataGridView();
            this.addItemBtn = new System.Windows.Forms.Button();
            this.editItemBtn = new System.Windows.Forms.Button();
            this.deleteItemBtn = new System.Windows.Forms.Button();
            this.removeBtn = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.addBtn = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.totalTxt = new System.Windows.Forms.TextBox();
            this.inventoryBtn = new System.Windows.Forms.Button();
            this.transactionbtn = new System.Windows.Forms.Button();
            this.checkoutbtn = new System.Windows.Forms.Button();
            this.cartGrid = new System.Windows.Forms.DataGridView();
            this.itemGrid = new System.Windows.Forms.DataGridView();
            this.itemPanel.SuspendLayout();
            this.transactionPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.transactionGrid)).BeginInit();
            this.inventoryPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.inventoryGrid)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cartGrid)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.itemGrid)).BeginInit();
            this.SuspendLayout();

            this.loginbtn.BackColor = System.Drawing.Color.Green;
            this.loginbtn.FlatAppearance.BorderSize = 0;
            this.loginbtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.loginbtn.ForeColor = System.Drawing.Color.White;
            this.loginbtn.Location = new System.Drawing.Point(301, 250);
            this.loginbtn.Size = new System.Drawing.Size(197, 43);
            this.loginbtn.Text = "Login";
            this.loginbtn.Click += new System.EventHandler(this.loginbtn_Click);

            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(218, 95);
            this.label1.Text = "Username";

            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(218, 166);
            this.label2.Text = "Password";

            this.userName.Location = new System.Drawing.Point(314, 95);
            this.userName.Size = new System.Drawing.Size(184, 26);

            this.passwordtxt.Location = new System.Drawing.Point(314, 166);
            this.passwordtxt.PasswordChar = '*';
            this.passwordtxt.Size = new System.Drawing.Size(184, 26);

            this.ErrorLbl.AutoSize = true;
            this.ErrorLbl.Location = new System.Drawing.Point(310, 216);

            this.itemPanel.Controls.Add(this.transactionPanel);
            this.itemPanel.Controls.Add(this.label4);
            this.itemPanel.Controls.Add(this.inventoryPanel);
            this.itemPanel.Controls.Add(this.removeBtn);
            this.itemPanel.Controls.Add(this.label5);
            this.itemPanel.Controls.Add(this.addBtn);
            this.itemPanel.Controls.Add(this.label3);
            this.itemPanel.Controls.Add(this.totalTxt);
            this.itemPanel.Controls.Add(this.inventoryBtn);
            this.itemPanel.Controls.Add(this.transactionbtn);
            this.itemPanel.Controls.Add(this.checkoutbtn);
            this.itemPanel.Controls.Add(this.cartGrid);
            this.itemPanel.Controls.Add(this.itemGrid);
            this.itemPanel.Location = new System.Drawing.Point(1, 1);
            this.itemPanel.Size = new System.Drawing.Size(870, 500);

            this.transactionPanel.BackColor = System.Drawing.SystemColors.Control;
            this.transactionPanel.Controls.Add(this.transactionBackBtn);
            this.transactionPanel.Controls.Add(this.transactionGrid);
            this.transactionPanel.Location = new System.Drawing.Point(0, 0);
            this.transactionPanel.Size = new System.Drawing.Size(870, 500);

            this.transactionBackBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.transactionBackBtn.Location = new System.Drawing.Point(750, 440);
            this.transactionBackBtn.Size = new System.Drawing.Size(100, 40);
            this.transactionBackBtn.Text = "Back";
            this.transactionBackBtn.Click += new System.EventHandler(this.transactionBackBtn_Click);

            this.transactionGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.transactionGrid.Location = new System.Drawing.Point(10, 10);
            this.transactionGrid.RowHeadersWidth = 62;
            this.transactionGrid.RowTemplate.Height = 28;
            this.transactionGrid.Size = new System.Drawing.Size(840, 400);

            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(540, 10);
            this.label4.Text = "Cart";

            this.inventoryPanel.BackColor = System.Drawing.SystemColors.Control;
            this.inventoryPanel.Controls.Add(this.logoutBtn);
            this.inventoryPanel.Controls.Add(this.backBtn);
            this.inventoryPanel.Controls.Add(this.inventoryGrid);
            this.inventoryPanel.Controls.Add(this.addItemBtn);
            this.inventoryPanel.Controls.Add(this.editItemBtn);
            this.inventoryPanel.Controls.Add(this.deleteItemBtn);
            this.inventoryPanel.Location = new System.Drawing.Point(0, 0);
            this.inventoryPanel.Size = new System.Drawing.Size(870, 500);

            this.logoutBtn.BackColor = System.Drawing.Color.Red;
            this.logoutBtn.FlatAppearance.BorderSize = 0;
            this.logoutBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.logoutBtn.ForeColor = System.Drawing.Color.White;
            this.logoutBtn.Location = new System.Drawing.Point(630, 440);
            this.logoutBtn.Size = new System.Drawing.Size(100, 40);
            this.logoutBtn.Text = "Logout";
            this.logoutBtn.Click += new System.EventHandler(this.logoutBtn_Click);

            this.backBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.backBtn.Location = new System.Drawing.Point(750, 440);
            this.backBtn.Size = new System.Drawing.Size(100, 40);
            this.backBtn.Text = "Back";
            this.backBtn.Click += new System.EventHandler(this.backBtn_Click);

            this.inventoryGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.inventoryGrid.Location = new System.Drawing.Point(10, 10);
            this.inventoryGrid.RowHeadersWidth = 62;
            this.inventoryGrid.RowTemplate.Height = 28;
            this.inventoryGrid.Size = new System.Drawing.Size(840, 380);

            this.addItemBtn.BackColor = System.Drawing.Color.LimeGreen;
            this.addItemBtn.FlatAppearance.BorderSize = 0;
            this.addItemBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.addItemBtn.ForeColor = System.Drawing.Color.White;
            this.addItemBtn.Location = new System.Drawing.Point(10, 440);
            this.addItemBtn.Size = new System.Drawing.Size(110, 40);
            this.addItemBtn.Text = "Add Item";
            this.addItemBtn.Click += new System.EventHandler(this.addItemBtn_Click);

            this.editItemBtn.BackColor = System.Drawing.Color.MediumTurquoise;
            this.editItemBtn.FlatAppearance.BorderSize = 0;
            this.editItemBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.editItemBtn.ForeColor = System.Drawing.Color.White;
            this.editItemBtn.Location = new System.Drawing.Point(130, 440);
            this.editItemBtn.Size = new System.Drawing.Size(110, 40);
            this.editItemBtn.Text = "Edit Item";
            this.editItemBtn.Click += new System.EventHandler(this.editItemBtn_Click);

            this.deleteItemBtn.BackColor = System.Drawing.Color.Crimson;
            this.deleteItemBtn.FlatAppearance.BorderSize = 0;
            this.deleteItemBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.deleteItemBtn.ForeColor = System.Drawing.Color.White;
            this.deleteItemBtn.Location = new System.Drawing.Point(250, 440);
            this.deleteItemBtn.Size = new System.Drawing.Size(110, 40);
            this.deleteItemBtn.Text = "Delete Item";
            this.deleteItemBtn.Click += new System.EventHandler(this.deleteItemBtn_Click);

            this.removeBtn.BackColor = System.Drawing.Color.Crimson;
            this.removeBtn.FlatAppearance.BorderSize = 0;
            this.removeBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.removeBtn.ForeColor = System.Drawing.Color.White;
            this.removeBtn.Location = new System.Drawing.Point(358, 210);
            this.removeBtn.Size = new System.Drawing.Size(130, 40);
            this.removeBtn.Text = "<- Remove";
            this.removeBtn.Click += new System.EventHandler(this.removeBtn_Click);

            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(496, 400);
            this.label5.Text = "Total";

            this.addBtn.BackColor = System.Drawing.Color.SteelBlue;
            this.addBtn.FlatAppearance.BorderSize = 0;
            this.addBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.addBtn.ForeColor = System.Drawing.Color.White;
            this.addBtn.Location = new System.Drawing.Point(358, 160);
            this.addBtn.Size = new System.Drawing.Size(130, 40);
            this.addBtn.Text = "Add to Cart ->";
            this.addBtn.Click += new System.EventHandler(this.addBtn_Click);

            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(10, 10);
            this.label3.Text = "Items";

            this.totalTxt.Location = new System.Drawing.Point(550, 397);
            this.totalTxt.ReadOnly = true;
            this.totalTxt.Size = new System.Drawing.Size(100, 26);

            this.inventoryBtn.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.inventoryBtn.FlatAppearance.BorderSize = 0;
            this.inventoryBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.inventoryBtn.Location = new System.Drawing.Point(10, 440);
            this.inventoryBtn.Size = new System.Drawing.Size(120, 40);
            this.inventoryBtn.Text = "Inventory";
            this.inventoryBtn.Click += new System.EventHandler(this.inventoryBtn_Click);

            this.transactionbtn.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.transactionbtn.FlatAppearance.BorderSize = 0;
            this.transactionbtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.transactionbtn.Location = new System.Drawing.Point(140, 440);
            this.transactionbtn.Size = new System.Drawing.Size(120, 40);
            this.transactionbtn.Text = "Transactions";
            this.transactionbtn.Click += new System.EventHandler(this.transactionbtn_Click);

            this.checkoutbtn.BackColor = System.Drawing.Color.SteelBlue;
            this.checkoutbtn.FlatAppearance.BorderSize = 0;
            this.checkoutbtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.checkoutbtn.ForeColor = System.Drawing.Color.White;
            this.checkoutbtn.Location = new System.Drawing.Point(660, 440);
            this.checkoutbtn.Size = new System.Drawing.Size(150, 40);
            this.checkoutbtn.Text = "Checkout";
            this.checkoutbtn.Click += new System.EventHandler(this.checkoutbtn_Click);

            this.cartGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.cartGrid.Location = new System.Drawing.Point(496, 30);
            this.cartGrid.RowHeadersWidth = 62;
            this.cartGrid.RowTemplate.Height = 28;
            this.cartGrid.Size = new System.Drawing.Size(360, 360);

            this.itemGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.itemGrid.Location = new System.Drawing.Point(10, 30);
            this.itemGrid.RowHeadersWidth = 62;
            this.itemGrid.RowTemplate.Height = 28;
            this.itemGrid.Size = new System.Drawing.Size(340, 360);

            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(890, 510);
            this.Controls.Add(this.ErrorLbl);
            this.Controls.Add(this.passwordtxt);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.userName);
            this.Controls.Add(this.loginbtn);
            this.Controls.Add(this.itemPanel);
            this.Text = "Cash Register";
            this.itemPanel.ResumeLayout(false);
            this.itemPanel.PerformLayout();
            this.transactionPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.transactionGrid)).EndInit();
            this.inventoryPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.inventoryGrid)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cartGrid)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.itemGrid)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Button loginbtn, logoutBtn;
        private System.Windows.Forms.Label label1, label2, label3, label4, label5, ErrorLbl;
        private System.Windows.Forms.TextBox userName, passwordtxt, totalTxt;
        private System.Windows.Forms.Panel itemPanel, inventoryPanel, transactionPanel;
        private System.Windows.Forms.DataGridView itemGrid, cartGrid, inventoryGrid, transactionGrid;
        private System.Windows.Forms.Button addBtn, removeBtn, inventoryBtn, transactionbtn, checkoutbtn;
        private System.Windows.Forms.Button backBtn, addItemBtn, editItemBtn, deleteItemBtn, transactionBackBtn;
    }
}
