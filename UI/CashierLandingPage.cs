using FontAwesome.Sharp;
using Model;

namespace UI
{
    public partial class CashierLandingPage : Form
    {
        private IconButton currentBtn;
        private Panel leftBorderBtn;
        private Form currentChildForm;

        internal UserModel UserSession;

        public CashierLandingPage()
        {
            InitializeComponent();
            leftBorderBtn = new Panel();
            leftBorderBtn.Size = new Size(7, 60);
            panelMenu.Controls.Add(leftBorderBtn);

            this.Text = string.Empty;
            this.ControlBox = false;
            this.DoubleBuffered = true;
            this.MaximizedBounds = Screen.FromHandle(this.Handle).WorkingArea;
            this.WindowState = FormWindowState.Maximized;
        }

        private struct RGBColors
        {
            public static Color color1 = Color.FromArgb(172, 126, 241);
            public static Color color2 = Color.FromArgb(249, 118, 176);
        }

        private void ActivateButton(object senderBtn, Color color)
        {
            if (senderBtn != null)
            {
                DisableButton();
                currentBtn = (IconButton)senderBtn;
                currentBtn.BackColor = Color.FromArgb(37, 36, 81);
                currentBtn.ForeColor = color;
                currentBtn.TextAlign = ContentAlignment.MiddleCenter;
                currentBtn.IconColor = color;
                currentBtn.TextImageRelation = TextImageRelation.TextBeforeImage;
                currentBtn.ImageAlign = ContentAlignment.MiddleRight;
                leftBorderBtn.BackColor = color;
                leftBorderBtn.Location = new Point(0, currentBtn.Location.Y);
                leftBorderBtn.Visible = true;
                leftBorderBtn.BringToFront();
                iconCurrentChildIcon.IconChar = currentBtn.IconChar;
                iconCurrentChildIcon.IconColor = color;
            }
        }

        private void DisableButton()
        {
            if (currentBtn != null)
            {
                currentBtn.BackColor = Color.FromArgb(31, 30, 68);
                currentBtn.ForeColor = Color.Gainsboro;
                currentBtn.TextAlign = ContentAlignment.MiddleLeft;
                currentBtn.IconColor = Color.Gainsboro;
                currentBtn.TextImageRelation = TextImageRelation.ImageBeforeText;
                currentBtn.ImageAlign = ContentAlignment.MiddleLeft;
            }
        }

        private void CashierDashboard_Load(object sender, EventArgs e)
        {
            if (UserSession != null)
                lblTitleChild.Text = $"Welcome, {UserSession.Username}";

            ShowCurrentUser();
            btnPOS_Click(btnPOS, EventArgs.Empty);
        }

        private void ShowCurrentUser()
        {
            lblUserName.Text = string.IsNullOrWhiteSpace(UserSession?.FullName) ? UserSession?.Username ?? "" : UserSession.FullName;
            lblUserRole.Text = UserSession?.Role ?? "";
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to log out?",
                "Confirm Logout",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                UserSession?.Clear();
                Login login = new Login();
                login.Show();
                this.Close();
            }
        }

        private void btnPOS_Click(object sender, EventArgs e)
        {
            if (currentBtn == sender) return;
            ActivateButton(sender, RGBColors.color2);
            var pos = new PointofSales();
            pos.CurrentUser = UserSession;
            OpenChildForm(pos);
        }

        private void OpenChildForm(Form childForm)
        {
            if (currentChildForm != null)
                currentChildForm.Close();

            currentChildForm = childForm;
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;
            panelMenuForm.Controls.Add(childForm);
            panelMenuForm.Tag = childForm;
            childForm.BringToFront();
            try
            {
                childForm.Show();
            }
            catch (Exception ex)
            {
                // let the same menu button be clicked again to retry
                currentChildForm = null;
                childForm.Dispose();
                DisableButton();
                currentBtn = null;
                leftBorderBtn.Visible = false;
                lblTitleChild.Text = "Home";
                AppErrors.Show(ex);
                return;
            }
            lblTitleChild.Text = childForm.Text;
        }

        private void btnMaximize_Click(object sender, EventArgs e)
        {
            WindowState = WindowState == FormWindowState.Normal
                ? FormWindowState.Maximized
                : FormWindowState.Normal;
        }

        private void btnExit_Click(object sender, EventArgs e) => Application.Exit();

        private void btnMinimize_Click(object sender, EventArgs e) => WindowState = FormWindowState.Minimized;
    }
}
