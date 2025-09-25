using System;
using System.Windows.Forms;

namespace PartnerManagementSystem
{
    public partial class PartnerForm : Form
    {
        public PartnerForm()
        {
            InitializeComponent();
        }

        public string PartnerType
        {
            get => txtType.Text;
            set => txtType.Text = value ?? string.Empty;
        }

        public string PartnerName
        {
            get => txtName.Text;
            set => txtName.Text = value ?? string.Empty;
        }

        public string Email
        {
            get => txtEmail.Text;
            set => txtEmail.Text = value ?? string.Empty;
        }

        public string Phone
        {
            get => txtPhone.Text;
            set => txtPhone.Text = value ?? string.Empty;
        }

        public string LegalAddress
        {
            get => txtAddress.Text;
            set => txtAddress.Text = value ?? string.Empty;
        }

        public string INN
        {
            get => txtINN.Text;
            set => txtINN.Text = value ?? string.Empty;
        }

        public decimal Rating
        {
            get => numRating.Value;
            set => numRating.Value = Math.Max(numRating.Minimum, Math.Min(numRating.Maximum, value));
        }

        public string Director
        {
            get => txtDirector.Text;
            set => txtDirector.Text = value ?? string.Empty;
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Введите наименование партнера", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            DialogResult = DialogResult.OK;
            Close();
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}