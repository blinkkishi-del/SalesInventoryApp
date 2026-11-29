using Model;

namespace UI
{
    public partial class DiscountForm : Form
    {
        private readonly OrderProductModel selected;

        public decimal DiscountPercent => nudPercent.Value;

        public DiscountForm(OrderProductModel selected)
        {
            InitializeComponent();
            this.selected = selected;

            lblItemValue.Text = $"{selected.ItemName}  ×{selected.Quantity}";
            nudPercent.Value = selected.DiscountPercent;
            UpdatePreview();
        }

        private void UpdatePreview()
        {
            decimal amount = selected.Quantity * selected.Price;
            decimal discount = Math.Round(amount * nudPercent.Value / 100m, 2);

            lblAmountValue.Text = "₱" + amount.ToString("N2");
            lblDiscountValue.Text = "-₱" + discount.ToString("N2");
            lblNewTotalValue.Text = "₱" + (amount - discount).ToString("N2");
        }

        private void nudPercent_ValueChanged(object sender, EventArgs e) => UpdatePreview();

        private void btn5_Click(object sender, EventArgs e) => nudPercent.Value = 5;
        private void btn10_Click(object sender, EventArgs e) => nudPercent.Value = 10;
        private void btnNone_Click(object sender, EventArgs e) => nudPercent.Value = 0;
    }
}