using System;
using System.Windows.Forms;

namespace lab16
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            cmbCard.Items.Add("PrivatBank Card");
            cmbCard.Items.Add("OschadBank Card");
            cmbCard.Items.Add("MonoBank Card");

            cmbPaymentType.Items.Add("Комунальні послуги");
            cmbPaymentType.Items.Add("Мобільний зв'язок");
            cmbPaymentType.Items.Add("Інтернет");

            cmbCard.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPaymentType.DropDownStyle = ComboBoxStyle.DropDownList;

            cmbCard.SelectedIndex = 0;
            cmbPaymentType.SelectedIndex = 0;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }

        private void btnPay_Click(object sender, EventArgs e)
        {
            double amount;

            if (cmbCard.SelectedItem == null)
            {
                MessageBox.Show("Оберіть картку!");
                return;
            }

            if (cmbPaymentType.SelectedItem == null)
            {
                MessageBox.Show("Оберіть вид оплати!");
                return;
            }

            if (!double.TryParse(txtAmount.Text, out amount) || amount <= 0)
            {
                MessageBox.Show("Введіть коректну суму!");
                return;
            }

            string card = cmbCard.SelectedItem.ToString();
            string paymentType = cmbPaymentType.SelectedItem.ToString();

            IPaymentMediator mediator = new PaymentMediator();
            string result = mediator.ProcessPayment(card, paymentType, amount);

            lblResult.Text = result;
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void label2_Click(object sender, EventArgs e)
        {
        }

        private void label3_Click(object sender, EventArgs e)
        {
        }

        private void label4_Click(object sender, EventArgs e)
        {
        }

        private void lblResult_Click(object sender, EventArgs e)
        {
        }

        private void txtAmount_TextChanged(object sender, EventArgs e)
        {
        }
    }
}