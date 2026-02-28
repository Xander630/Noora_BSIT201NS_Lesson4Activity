using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Noora_BSIT201NS_Lesson4Activity
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            try
            {
                using (OpenFileDialog ofd = new OpenFileDialog())
                {
                    ofd.Filter = "Image Files|*.bmp;*.jpg;*.jpeg;*.png;*.gif|All Files|*.*";
                    if (ofd.ShowDialog() == DialogResult.OK)
                    {
                        pictureBox.Image = Image.FromFile(ofd.FileName);
                        pictureBox.SizeMode = PictureBoxSizeMode.StretchImage;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load image: " + ex.Message);
            }
        }


        private void btnCalculate_Click(object sender, EventArgs e)
        {
     
            if (string.IsNullOrWhiteSpace(txtBasicRate.Text) || string.IsNullOrWhiteSpace(txtBasicHours.Text))
            {
                MessageBox.Show("Basic pay rate and number of hours are required before calculating.", "Missing Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                if (string.IsNullOrWhiteSpace(txtBasicRate.Text)) txtBasicRate.Focus(); else txtBasicHours.Focus();
                return;
            }

           
            if (!TryParseDecimal(txtBasicRate.Text, out decimal basicRate, "Basic Rate", txtBasicRate)) return;
            if (!TryParseDecimal(txtBasicHours.Text, out decimal basicHours, "Basic Hours", txtBasicHours)) return;

            decimal basicIncome = basicRate * basicHours;
            txtBasicIncome.Text = basicIncome.ToString("0.00");

            if (!TryParseDecimal(txtHonorRate.Text, out decimal honorRate, "Honorarium Rate", txtHonorRate)) return;
            if (!TryParseDecimal(txtHonorHours.Text, out decimal honorHours, "Honorarium Hours", txtHonorHours)) return;
            decimal honorTotal = honorRate * honorHours;
            txtHonorTotal.Text = honorTotal.ToString("0.00");

            if (!TryParseDecimal(txtOtherRate.Text, out decimal otherRate, "Other Income Rate", txtOtherRate)) return;
            if (!TryParseDecimal(txtOtherHours.Text, out decimal otherHours, "Other Income Hours", txtOtherHours)) return;
            decimal otherTotal = otherRate * otherHours;
            txtOtherTotal.Text = otherTotal.ToString("0.00");

            decimal gross = basicIncome + honorTotal + otherTotal;
            txtGrossIncome.Text = gross.ToString("0.00");

            if (!TryParseDecimal(txtSSS.Text, out decimal sss, "SSS Contribution", txtSSS, true)) return;
            if (!TryParseDecimal(txtPhilHealth.Text, out decimal phil, "PhilHealth Contribution", txtPhilHealth, true)) return;
            if (!TryParseDecimal(txtPagibig.Text, out decimal pagibig, "Pagibig Contribution", txtPagibig, true)) return;
            if (!TryParseDecimal(txtTax.Text, out decimal tax, "Tax", txtTax, true)) return;

            if (!TryParseDecimal(txtSSSLoan.Text, out decimal sssLoan, "SSS Loan", txtSSSLoan, true)) return;
            if (!TryParseDecimal(txtPagibigLoan.Text, out decimal pagibigLoan, "PAGIBIG Loan", txtPagibigLoan, true)) return;
            if (!TryParseDecimal(txtFacultySavingsDeposit.Text, out decimal fsd, "Faculty Savings Deposit", txtFacultySavingsDeposit, true)) return;
            if (!TryParseDecimal(txtFacultySavingsLoan.Text, out decimal fsl, "Faculty Savings Loan", txtFacultySavingsLoan, true)) return;
            if (!TryParseDecimal(txtSalaryLoan.Text, out decimal salaryLoan, "Salary Loan", txtSalaryLoan, true)) return;

            decimal totalDeductions = sss + phil + pagibig + tax + sssLoan + pagibigLoan + fsd + fsl + salaryLoan;
            txtTotalDeductions.Text = totalDeductions.ToString("0.00");

            decimal net = gross - totalDeductions;
            txtNetIncome.Text = net.ToString("0.00");
        }

        private decimal ParseDecimal(string s)
        {
            if (string.IsNullOrWhiteSpace(s)) return 0m;
            return decimal.Parse(s);
        }

   
        private bool TryParseDecimal(string input, out decimal value, string friendlyName, Control culprit = null, bool allowEmptyAsZero = false)
        {
            value = 0m;
            if (string.IsNullOrWhiteSpace(input))
            {
                if (allowEmptyAsZero) { value = 0m; return true; }
                MessageBox.Show($"{friendlyName} is required.", "Missing Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                culprit?.Focus();
                return false;
            }

            if (!decimal.TryParse(input, out value))
            {
                MessageBox.Show($"{friendlyName} must be a valid number.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                culprit?.Focus();
                return false;
            }

            return true;
        }


        private void NumericTextBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            var tb = sender as TextBox;
            if (char.IsControl(e.KeyChar)) return;
            if (char.IsDigit(e.KeyChar)) return;
            if (e.KeyChar == '.')
            {
                if (tb != null && tb.Text.Contains('.')) e.Handled = true;
                return;
            }
            e.Handled = true; 
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
           
            txtEmployeeNumber.Text = "";
            txtFirstname.Text = "";
            txtMiddle.Text = "";
            txtSurname.Text = "";
            txtCivilStatus.Text = "";
            txtDesignation.Text = "";
            nudDependents.Value = 0;
            dtpPayDate.Value = DateTime.Today;
            txtEmployeeStatus.Text = "";
            txtDepartment.Text = "";
            pictureBox.Image = null;

            txtBasicRate.Text = "";
            txtBasicHours.Text = "";
            txtBasicIncome.Text = "";
            txtHonorRate.Text = "";
            txtHonorHours.Text = "";
            txtHonorTotal.Text = "";
            txtOtherRate.Text = "";
            txtOtherHours.Text = "";
            txtOtherTotal.Text = "";

            txtGrossIncome.Text = "";
            txtNetIncome.Text = "";

            txtSSS.Text = "0.00";
            txtPhilHealth.Text = "0.00";
            txtPagibig.Text = "0.00";
            txtTax.Text = "0.00";

            txtSSSLoan.Text = "0.00";
            txtPagibigLoan.Text = "0.00";
            txtFacultySavingsDeposit.Text = "0.00";
            txtFacultySavingsLoan.Text = "0.00";
            txtSalaryLoan.Text = "0.00";
            txtTotalDeductions.Text = "";

            cmbOthers.SelectedIndex = -1;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
           
            btnNew_Click(sender, e);
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {

            string payslip = BuildPayslipText();
            using (PayslipForm pf = new PayslipForm(payslip))
            {
                pf.ShowDialog(this);
            }
        }

        private string BuildPayslipText()
        {
            var sb = new System.Text.StringBuilder();
            sb.AppendLine("--- Payslip ---");
            sb.AppendLine($"Employee Number: {txtEmployeeNumber.Text}");
            sb.AppendLine($"Name: {txtFirstname.Text} {txtMiddle.Text} {txtSurname.Text}");
            sb.AppendLine($"Designation: {txtDesignation.Text}");
            sb.AppendLine($"Department: {txtDepartment.Text}");
            sb.AppendLine($"Paydate: {dtpPayDate.Value:d}");
            sb.AppendLine();
            sb.AppendLine("Income:");
            sb.AppendLine($"  Basic: {txtBasicIncome.Text}");
            sb.AppendLine($"  Honorarium: {txtHonorTotal.Text}");
            sb.AppendLine($"  Other Income: {txtOtherTotal.Text}");
            sb.AppendLine($"  Gross Income: {txtGrossIncome.Text}");
            sb.AppendLine();
            sb.AppendLine("Deductions:");
            sb.AppendLine($"  SSS: {txtSSS.Text}");
            sb.AppendLine($"  PhilHealth: {txtPhilHealth.Text}");
            sb.AppendLine($"  Pagibig: {txtPagibig.Text}");
            sb.AppendLine($"  Tax: {txtTax.Text}");
            sb.AppendLine($"  Other Deductions: {txtTotalDeductions.Text}");
            sb.AppendLine();
            sb.AppendLine($"Net Income: {txtNetIncome.Text}");
            sb.AppendLine();
            sb.AppendLine("Generated: " + DateTime.Now.ToString("g"));
            return sb.ToString();
        }

        private void btnPreview_Click(object sender, EventArgs e)
        {
            
            string preview = $"Employee: {txtFirstname.Text} {txtSurname.Text}\r\n" +
                             $"Gross Income: {txtGrossIncome.Text}\r\n" +
                             $"Total Deductions: {txtTotalDeductions.Text}\r\n" +
                             $"Net Income: {txtNetIncome.Text}";
            MessageBox.Show(preview, "Payslip Preview");
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void nudDependents_ValueChanged(object sender, EventArgs e)
        {

        }

        private void cmbOthers_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
