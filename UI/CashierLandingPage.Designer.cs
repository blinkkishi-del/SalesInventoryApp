namespace UI
{
    partial class CashierLandingPage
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CashierLandingPage));
            panelMenu = new Panel();
            btnLogout = new FontAwesome.Sharp.IconButton();
            btnPOS = new FontAwesome.Sharp.IconButton();
            panelLogo = new Panel();
            picture_Logo = new PictureBox();
            panelTitleBar = new Panel();
            panelUser = new Panel();
            lblUserRole = new Label();
            lblUserName = new Label();
            iconUser = new FontAwesome.Sharp.IconPictureBox();
            panel1 = new Panel();
            btnExit = new FontAwesome.Sharp.IconButton();
            btnMaximize = new FontAwesome.Sharp.IconButton();
            btnMinimize = new FontAwesome.Sharp.IconButton();
            lblTitleChild = new Label();
            iconCurrentChildIcon = new FontAwesome.Sharp.IconPictureBox();
            panelShadow = new Panel();
            btnSupplier = new Button();
            panelMenuForm = new Panel();
            panelMenu.SuspendLayout();
            panelLogo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picture_Logo).BeginInit();
            panelTitleBar.SuspendLayout();
            panelUser.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)iconUser).BeginInit();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)iconCurrentChildIcon).BeginInit();
            panelShadow.SuspendLayout();
            SuspendLayout();
            // 
            // panelMenu
            // 
            panelMenu.BackColor = Color.FromArgb(26, 25, 62);
            panelMenu.Controls.Add(btnLogout);
            panelMenu.Controls.Add(btnPOS);
            panelMenu.Controls.Add(panelLogo);
            panelMenu.Dock = DockStyle.Left;
            panelMenu.Location = new Point(0, 0);
            panelMenu.Name = "panelMenu";
            panelMenu.Size = new Size(200, 664);
            panelMenu.TabIndex = 16;
            // 
            // btnLogout
            // 
            btnLogout.Dock = DockStyle.Bottom;
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.Font = new Font("Arial Black", 8F, FontStyle.Bold);
            btnLogout.ForeColor = Color.Gray;
            btnLogout.IconChar = FontAwesome.Sharp.IconChar.SignOut;
            btnLogout.IconColor = Color.White;
            btnLogout.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnLogout.IconSize = 28;
            btnLogout.ImageAlign = ContentAlignment.MiddleLeft;
            btnLogout.Location = new Point(0, 604);
            btnLogout.Name = "btnLogout";
            btnLogout.Padding = new Padding(10, 0, 20, 0);
            btnLogout.Size = new Size(200, 60);
            btnLogout.TabIndex = 20;
            btnLogout.Text = "Log Out";
            btnLogout.TextAlign = ContentAlignment.MiddleLeft;
            btnLogout.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnLogout.UseVisualStyleBackColor = true;
            btnLogout.Click += btnLogout_Click;
            // 
            // btnPOS
            // 
            btnPOS.Dock = DockStyle.Top;
            btnPOS.FlatAppearance.BorderSize = 0;
            btnPOS.FlatStyle = FlatStyle.Flat;
            btnPOS.Font = new Font("Arial Black", 10F, FontStyle.Bold);
            btnPOS.ForeColor = Color.Gainsboro;
            btnPOS.IconChar = FontAwesome.Sharp.IconChar.CartShopping;
            btnPOS.IconColor = Color.White;
            btnPOS.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnPOS.IconSize = 32;
            btnPOS.ImageAlign = ContentAlignment.MiddleLeft;
            btnPOS.Location = new Point(0, 158);
            btnPOS.Name = "btnPOS";
            btnPOS.Padding = new Padding(10, 0, 20, 0);
            btnPOS.Size = new Size(200, 60);
            btnPOS.TabIndex = 17;
            btnPOS.Text = "Point of Sales";
            btnPOS.TextAlign = ContentAlignment.MiddleLeft;
            btnPOS.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnPOS.UseVisualStyleBackColor = true;
            btnPOS.Click += btnPOS_Click;
            // 
            // panelLogo
            // 
            panelLogo.BackColor = Color.Cyan;
            panelLogo.Controls.Add(picture_Logo);
            panelLogo.Dock = DockStyle.Top;
            panelLogo.Location = new Point(0, 0);
            panelLogo.Name = "panelLogo";
            panelLogo.Size = new Size(200, 158);
            panelLogo.TabIndex = 0;
            // 
            // picture_Logo
            // 
            picture_Logo.BackgroundImage = (Image)resources.GetObject("picture_Logo.BackgroundImage");
            picture_Logo.BackgroundImageLayout = ImageLayout.Stretch;
            picture_Logo.BorderStyle = BorderStyle.Fixed3D;
            picture_Logo.Location = new Point(5, 9);
            picture_Logo.Name = "picture_Logo";
            picture_Logo.Size = new Size(191, 140);
            picture_Logo.TabIndex = 1;
            picture_Logo.TabStop = false;
            // 
            // panelTitleBar
            // 
            panelTitleBar.BackColor = Color.FromArgb(26, 25, 62);
            panelTitleBar.Controls.Add(panelUser);
            panelTitleBar.Controls.Add(panel1);
            panelTitleBar.Controls.Add(lblTitleChild);
            panelTitleBar.Controls.Add(iconCurrentChildIcon);
            panelTitleBar.Dock = DockStyle.Top;
            panelTitleBar.Location = new Point(200, 0);
            panelTitleBar.Name = "panelTitleBar";
            panelTitleBar.Size = new Size(1023, 65);
            panelTitleBar.TabIndex = 17;
            // 
            // panelUser
            // 
            panelUser.BackColor = Color.FromArgb(26, 25, 62);
            panelUser.Controls.Add(lblUserRole);
            panelUser.Controls.Add(lblUserName);
            panelUser.Controls.Add(iconUser);
            panelUser.Dock = DockStyle.Right;
            panelUser.Location = new Point(647, 0);
            panelUser.Name = "panelUser";
            panelUser.Size = new Size(240, 65);
            panelUser.TabIndex = 3;
            // 
            // lblUserRole
            // 
            lblUserRole.AutoEllipsis = true;
            lblUserRole.Font = new Font("Segoe UI", 10F);
            lblUserRole.ForeColor = Color.Silver;
            lblUserRole.Location = new Point(50, 37);
            lblUserRole.Name = "lblUserRole";
            lblUserRole.Size = new Size(186, 17);
            lblUserRole.TabIndex = 2;
            lblUserRole.Text = "Role";
            lblUserRole.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblUserName
            // 
            lblUserName.AutoEllipsis = true;
            lblUserName.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblUserName.ForeColor = Color.Gainsboro;
            lblUserName.Location = new Point(48, 9);
            lblUserName.Name = "lblUserName";
            lblUserName.Size = new Size(186, 22);
            lblUserName.TabIndex = 1;
            lblUserName.Text = "User Name";
            lblUserName.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // iconUser
            // 
            iconUser.BackColor = Color.FromArgb(26, 25, 62);
            iconUser.ForeColor = Color.Gainsboro;
            iconUser.IconChar = FontAwesome.Sharp.IconChar.UserCircle;
            iconUser.IconColor = Color.Gainsboro;
            iconUser.IconFont = FontAwesome.Sharp.IconFont.Auto;
            iconUser.IconSize = 34;
            iconUser.Location = new Point(15, 17);
            iconUser.Name = "iconUser";
            iconUser.Size = new Size(34, 34);
            iconUser.TabIndex = 0;
            iconUser.TabStop = false;
            // 
            // panel1
            // 
            panel1.Controls.Add(btnExit);
            panel1.Controls.Add(btnMaximize);
            panel1.Controls.Add(btnMinimize);
            panel1.Dock = DockStyle.Right;
            panel1.Location = new Point(887, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(136, 65);
            panel1.TabIndex = 2;
            // 
            // btnExit
            // 
            btnExit.BackColor = Color.Transparent;
            btnExit.FlatStyle = FlatStyle.Flat;
            btnExit.ForeColor = Color.DarkSalmon;
            btnExit.IconChar = FontAwesome.Sharp.IconChar.Close;
            btnExit.IconColor = Color.FromArgb(255, 128, 0);
            btnExit.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnExit.IconSize = 25;
            btnExit.Location = new Point(99, 3);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(30, 22);
            btnExit.TabIndex = 5;
            btnExit.UseVisualStyleBackColor = false;
            btnExit.Click += btnExit_Click;
            // 
            // btnMaximize
            // 
            btnMaximize.FlatStyle = FlatStyle.Flat;
            btnMaximize.ForeColor = Color.IndianRed;
            btnMaximize.IconChar = FontAwesome.Sharp.IconChar.WindowMaximize;
            btnMaximize.IconColor = Color.IndianRed;
            btnMaximize.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnMaximize.IconSize = 20;
            btnMaximize.Location = new Point(65, 3);
            btnMaximize.Name = "btnMaximize";
            btnMaximize.Size = new Size(30, 22);
            btnMaximize.TabIndex = 4;
            btnMaximize.UseVisualStyleBackColor = true;
            btnMaximize.Click += btnMaximize_Click;
            // 
            // btnMinimize
            // 
            btnMinimize.FlatStyle = FlatStyle.Flat;
            btnMinimize.ForeColor = Color.IndianRed;
            btnMinimize.IconChar = FontAwesome.Sharp.IconChar.SquareMinus;
            btnMinimize.IconColor = Color.IndianRed;
            btnMinimize.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnMinimize.Location = new Point(33, 3);
            btnMinimize.Name = "btnMinimize";
            btnMinimize.Size = new Size(26, 22);
            btnMinimize.TabIndex = 3;
            btnMinimize.UseVisualStyleBackColor = true;
            btnMinimize.Click += btnMinimize_Click;
            // 
            // lblTitleChild
            // 
            lblTitleChild.AutoSize = true;
            lblTitleChild.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitleChild.ForeColor = Color.Gainsboro;
            lblTitleChild.Location = new Point(58, 27);
            lblTitleChild.Name = "lblTitleChild";
            lblTitleChild.Size = new Size(50, 20);
            lblTitleChild.TabIndex = 1;
            lblTitleChild.Text = "Home";
            // 
            // iconCurrentChildIcon
            // 
            iconCurrentChildIcon.BackColor = Color.FromArgb(26, 25, 62);
            iconCurrentChildIcon.ForeColor = Color.MediumOrchid;
            iconCurrentChildIcon.IconChar = FontAwesome.Sharp.IconChar.House;
            iconCurrentChildIcon.IconColor = Color.MediumOrchid;
            iconCurrentChildIcon.IconFont = FontAwesome.Sharp.IconFont.Auto;
            iconCurrentChildIcon.Location = new Point(20, 21);
            iconCurrentChildIcon.Name = "iconCurrentChildIcon";
            iconCurrentChildIcon.Size = new Size(32, 32);
            iconCurrentChildIcon.TabIndex = 0;
            iconCurrentChildIcon.TabStop = false;
            // 
            // panelShadow
            // 
            panelShadow.BackColor = Color.FromArgb(26, 25, 62);
            panelShadow.Controls.Add(btnSupplier);
            panelShadow.Dock = DockStyle.Top;
            panelShadow.Location = new Point(200, 65);
            panelShadow.Name = "panelShadow";
            panelShadow.Size = new Size(1023, 10);
            panelShadow.TabIndex = 18;
            // 
            // btnSupplier
            // 
            btnSupplier.BackColor = SystemColors.WindowFrame;
            btnSupplier.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSupplier.Location = new Point(144, 70);
            btnSupplier.Margin = new Padding(2);
            btnSupplier.Name = "btnSupplier";
            btnSupplier.Size = new Size(249, 40);
            btnSupplier.TabIndex = 14;
            btnSupplier.Text = "Supplier";
            btnSupplier.UseVisualStyleBackColor = false;
            // 
            // panelMenuForm
            // 
            panelMenuForm.BackColor = Color.FromArgb(34, 33, 74);
            panelMenuForm.Dock = DockStyle.Fill;
            panelMenuForm.Location = new Point(200, 75);
            panelMenuForm.Name = "panelMenuForm";
            panelMenuForm.Size = new Size(1023, 589);
            panelMenuForm.TabIndex = 19;
            // 
            // CashierLandingPage
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1223, 664);
            Controls.Add(panelMenuForm);
            Controls.Add(panelShadow);
            Controls.Add(panelTitleBar);
            Controls.Add(panelMenu);
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            Margin = new Padding(2);
            Name = "CashierLandingPage";
            Text = "CashierDashboard";
            Load += CashierDashboard_Load;
            panelMenu.ResumeLayout(false);
            panelLogo.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picture_Logo).EndInit();
            panelTitleBar.ResumeLayout(false);
            panelTitleBar.PerformLayout();
            panelUser.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)iconUser).EndInit();
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)iconCurrentChildIcon).EndInit();
            panelShadow.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panelMenu;
        private FontAwesome.Sharp.IconButton btnLogout;
        private FontAwesome.Sharp.IconButton btnPOS;
        private Panel panelLogo;
        private Panel panelTitleBar;
        private Panel panel1;
        private Panel panelUser;
        private FontAwesome.Sharp.IconPictureBox iconUser;
        private Label lblUserName;
        private Label lblUserRole;
        private FontAwesome.Sharp.IconButton btnExit;
        private FontAwesome.Sharp.IconButton btnMaximize;
        private FontAwesome.Sharp.IconButton btnMinimize;
        private Label lblTitleChild;
        private FontAwesome.Sharp.IconPictureBox iconCurrentChildIcon;
        private Panel panelShadow;
        private Button btnSupplier;
        private Panel panelMenuForm;
        private PictureBox picture_Logo;
    }
}