using System;
using System.Drawing;
using System.Windows.Forms;

namespace Noora_BSIT201NS_Lesson4Activity
{
    public class PayslipForm : Form
    {
        private RichTextBox rtb;
        private Button btnClose;

        public PayslipForm(string content)
        {
            InitializeComponent();
            rtb.Text = content;
        }

        private void InitializeComponent()
        {
            this.rtb = new RichTextBox();
            this.btnClose = new Button();
            this.SuspendLayout();
       
            this.rtb.ReadOnly = true;
            this.rtb.Dock = DockStyle.Fill;
            this.rtb.Font = new Font("Consolas", 10);
        
            this.btnClose.Text = "Close";
            this.btnClose.Dock = DockStyle.Bottom;
            this.btnClose.Height = 32;
            this.btnClose.Click += (s, e) => this.Close();
        
            this.ClientSize = new Size(520, 640);
            this.Controls.Add(this.rtb);
            this.Controls.Add(this.btnClose);
            this.Text = "Payslip Review";
            this.StartPosition = FormStartPosition.CenterParent;
            this.ResumeLayout(false);
        }
    }
}
