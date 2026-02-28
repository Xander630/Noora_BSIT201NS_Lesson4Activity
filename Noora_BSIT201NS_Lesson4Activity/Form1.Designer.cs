namespace Noora_BSIT201NS_Lesson4Activity
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        // Designer controls
        private System.Windows.Forms.Label lblEmployeeNumber;
        private System.Windows.Forms.TextBox txtEmployeeNumber;
        private System.Windows.Forms.Label lblFirstname;
        private System.Windows.Forms.TextBox txtFirstname;
        private System.Windows.Forms.Label lblMiddle;
        private System.Windows.Forms.TextBox txtMiddle;
        private System.Windows.Forms.Label lblSurname;
        private System.Windows.Forms.TextBox txtSurname;
        private System.Windows.Forms.Label lblCivilStatus;
        private System.Windows.Forms.TextBox txtCivilStatus;
        private System.Windows.Forms.Label lblDesignation;
        private System.Windows.Forms.TextBox txtDesignation;

        private System.Windows.Forms.Label lblDependents;
        private System.Windows.Forms.NumericUpDown nudDependents;
        private System.Windows.Forms.Label lblPayDate;
        private System.Windows.Forms.DateTimePicker dtpPayDate;
        private System.Windows.Forms.Label lblEmployeeStatus;
        private System.Windows.Forms.TextBox txtEmployeeStatus;
        private System.Windows.Forms.Label lblDepartment;
        private System.Windows.Forms.TextBox txtDepartment;
        private System.Windows.Forms.PictureBox pictureBox;
        private System.Windows.Forms.Button btnBrowse;

        private System.Windows.Forms.GroupBox gbBasicPay;
        private System.Windows.Forms.TextBox txtBasicRate;
        private System.Windows.Forms.TextBox txtBasicHours;
        private System.Windows.Forms.TextBox txtBasicIncome;

        private System.Windows.Forms.GroupBox gbHonorarium;
        private System.Windows.Forms.TextBox txtHonorRate;
        private System.Windows.Forms.TextBox txtHonorHours;
        private System.Windows.Forms.TextBox txtHonorTotal;

        private System.Windows.Forms.GroupBox gbOtherIncome;
        private System.Windows.Forms.TextBox txtOtherRate;
        private System.Windows.Forms.TextBox txtOtherHours;
        private System.Windows.Forms.TextBox txtOtherTotal;

        private System.Windows.Forms.GroupBox gbIncomeSummary;
        private System.Windows.Forms.TextBox txtGrossIncome;
        private System.Windows.Forms.TextBox txtNetIncome;

        private System.Windows.Forms.GroupBox gbRegularDeductions;
        private System.Windows.Forms.TextBox txtSSS;
        private System.Windows.Forms.TextBox txtPhilHealth;
        private System.Windows.Forms.TextBox txtPagibig;
        private System.Windows.Forms.TextBox txtTax;

        private System.Windows.Forms.GroupBox gbOtherDeductions;
        private System.Windows.Forms.TextBox txtSSSLoan;
        private System.Windows.Forms.TextBox txtPagibigLoan;
        private System.Windows.Forms.TextBox txtFacultySavingsDeposit;
        private System.Windows.Forms.TextBox txtFacultySavingsLoan;
        private System.Windows.Forms.TextBox txtSalaryLoan;
        private System.Windows.Forms.ComboBox cmbOthers;

        private System.Windows.Forms.GroupBox gbDeductionSummary;
        private System.Windows.Forms.TextBox txtTotalDeductions;

        private System.Windows.Forms.Button btnCalculate;
        private System.Windows.Forms.Button btnNew;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnPrint;
        private System.Windows.Forms.Button btnPreview;
        private System.Windows.Forms.Button btnExit;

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
            this.lblEmployeeNumber = new System.Windows.Forms.Label();
            this.txtEmployeeNumber = new System.Windows.Forms.TextBox();
            this.lblFirstname = new System.Windows.Forms.Label();
            this.txtFirstname = new System.Windows.Forms.TextBox();
            this.lblMiddle = new System.Windows.Forms.Label();
            this.txtMiddle = new System.Windows.Forms.TextBox();
            this.lblSurname = new System.Windows.Forms.Label();
            this.txtSurname = new System.Windows.Forms.TextBox();
            this.lblCivilStatus = new System.Windows.Forms.Label();
            this.txtCivilStatus = new System.Windows.Forms.TextBox();
            this.lblDesignation = new System.Windows.Forms.Label();
            this.txtDesignation = new System.Windows.Forms.TextBox();
            this.lblDependents = new System.Windows.Forms.Label();
            this.nudDependents = new System.Windows.Forms.NumericUpDown();
            this.lblPayDate = new System.Windows.Forms.Label();
            this.dtpPayDate = new System.Windows.Forms.DateTimePicker();
            this.lblEmployeeStatus = new System.Windows.Forms.Label();
            this.txtEmployeeStatus = new System.Windows.Forms.TextBox();
            this.lblDepartment = new System.Windows.Forms.Label();
            this.txtDepartment = new System.Windows.Forms.TextBox();
            this.pictureBox = new System.Windows.Forms.PictureBox();
            this.btnBrowse = new System.Windows.Forms.Button();
            this.gbBasicPay = new System.Windows.Forms.GroupBox();
            this.lblRate = new System.Windows.Forms.Label();
            this.txtBasicRate = new System.Windows.Forms.TextBox();
            this.lblHours = new System.Windows.Forms.Label();
            this.txtBasicHours = new System.Windows.Forms.TextBox();
            this.lblIncome = new System.Windows.Forms.Label();
            this.txtBasicIncome = new System.Windows.Forms.TextBox();
            this.gbHonorarium = new System.Windows.Forms.GroupBox();
            this.lblHRate = new System.Windows.Forms.Label();
            this.txtHonorRate = new System.Windows.Forms.TextBox();
            this.lblHHours = new System.Windows.Forms.Label();
            this.txtHonorHours = new System.Windows.Forms.TextBox();
            this.lblHTotal = new System.Windows.Forms.Label();
            this.txtHonorTotal = new System.Windows.Forms.TextBox();
            this.gbOtherIncome = new System.Windows.Forms.GroupBox();
            this.lblORate = new System.Windows.Forms.Label();
            this.txtOtherRate = new System.Windows.Forms.TextBox();
            this.lblOHours = new System.Windows.Forms.Label();
            this.txtOtherHours = new System.Windows.Forms.TextBox();
            this.lblOTotal = new System.Windows.Forms.Label();
            this.txtOtherTotal = new System.Windows.Forms.TextBox();
            this.gbIncomeSummary = new System.Windows.Forms.GroupBox();
            this.lblGross = new System.Windows.Forms.Label();
            this.txtGrossIncome = new System.Windows.Forms.TextBox();
            this.lblNet = new System.Windows.Forms.Label();
            this.txtNetIncome = new System.Windows.Forms.TextBox();
            this.gbRegularDeductions = new System.Windows.Forms.GroupBox();
            this.lblSSS = new System.Windows.Forms.Label();
            this.txtSSS = new System.Windows.Forms.TextBox();
            this.lblPhil = new System.Windows.Forms.Label();
            this.txtPhilHealth = new System.Windows.Forms.TextBox();
            this.lblPag = new System.Windows.Forms.Label();
            this.txtPagibig = new System.Windows.Forms.TextBox();
            this.lblTax = new System.Windows.Forms.Label();
            this.txtTax = new System.Windows.Forms.TextBox();
            this.gbOtherDeductions = new System.Windows.Forms.GroupBox();
            this.lblSSSLoan = new System.Windows.Forms.Label();
            this.txtSSSLoan = new System.Windows.Forms.TextBox();
            this.lblPagLoan = new System.Windows.Forms.Label();
            this.txtPagibigLoan = new System.Windows.Forms.TextBox();
            this.lblFSD = new System.Windows.Forms.Label();
            this.txtFacultySavingsDeposit = new System.Windows.Forms.TextBox();
            this.lblFSL = new System.Windows.Forms.Label();
            this.txtFacultySavingsLoan = new System.Windows.Forms.TextBox();
            this.lblSalaryLoan = new System.Windows.Forms.Label();
            this.txtSalaryLoan = new System.Windows.Forms.TextBox();
            this.lblOthers = new System.Windows.Forms.Label();
            this.cmbOthers = new System.Windows.Forms.ComboBox();
            this.gbDeductionSummary = new System.Windows.Forms.GroupBox();
            this.lblTotalDed = new System.Windows.Forms.Label();
            this.txtTotalDeductions = new System.Windows.Forms.TextBox();
            this.btnCalculate = new System.Windows.Forms.Button();
            this.btnNew = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnPrint = new System.Windows.Forms.Button();
            this.btnPreview = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.nudDependents)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox)).BeginInit();
            this.gbBasicPay.SuspendLayout();
            this.gbHonorarium.SuspendLayout();
            this.gbOtherIncome.SuspendLayout();
            this.gbIncomeSummary.SuspendLayout();
            this.gbRegularDeductions.SuspendLayout();
            this.gbOtherDeductions.SuspendLayout();
            this.gbDeductionSummary.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblEmployeeNumber
            // 
            this.lblEmployeeNumber.AutoSize = true;
            this.lblEmployeeNumber.Location = new System.Drawing.Point(12, 12);
            this.lblEmployeeNumber.Name = "lblEmployeeNumber";
            this.lblEmployeeNumber.Size = new System.Drawing.Size(96, 13);
            this.lblEmployeeNumber.TabIndex = 0;
            this.lblEmployeeNumber.Text = "Employee Number:";
            // 
            // txtEmployeeNumber
            // 
            this.txtEmployeeNumber.Location = new System.Drawing.Point(114, 9);
            this.txtEmployeeNumber.Name = "txtEmployeeNumber";
            this.txtEmployeeNumber.Size = new System.Drawing.Size(220, 20);
            this.txtEmployeeNumber.TabIndex = 1;
            // 
            // lblFirstname
            // 
            this.lblFirstname.AutoSize = true;
            this.lblFirstname.Location = new System.Drawing.Point(12, 40);
            this.lblFirstname.Name = "lblFirstname";
            this.lblFirstname.Size = new System.Drawing.Size(55, 13);
            this.lblFirstname.TabIndex = 2;
            this.lblFirstname.Text = "Firstname:";
            // 
            // txtFirstname
            // 
            this.txtFirstname.Location = new System.Drawing.Point(114, 40);
            this.txtFirstname.Name = "txtFirstname";
            this.txtFirstname.Size = new System.Drawing.Size(220, 20);
            this.txtFirstname.TabIndex = 3;
            // 
            // lblMiddle
            // 
            this.lblMiddle.AutoSize = true;
            this.lblMiddle.Location = new System.Drawing.Point(12, 68);
            this.lblMiddle.Name = "lblMiddle";
            this.lblMiddle.Size = new System.Drawing.Size(72, 13);
            this.lblMiddle.TabIndex = 4;
            this.lblMiddle.Text = "Middle Name:";
            // 
            // txtMiddle
            // 
            this.txtMiddle.Location = new System.Drawing.Point(114, 67);
            this.txtMiddle.Name = "txtMiddle";
            this.txtMiddle.Size = new System.Drawing.Size(220, 20);
            this.txtMiddle.TabIndex = 5;
            // 
            // lblSurname
            // 
            this.lblSurname.AutoSize = true;
            this.lblSurname.Location = new System.Drawing.Point(12, 96);
            this.lblSurname.Name = "lblSurname";
            this.lblSurname.Size = new System.Drawing.Size(52, 13);
            this.lblSurname.TabIndex = 6;
            this.lblSurname.Text = "Surname:";
            // 
            // txtSurname
            // 
            this.txtSurname.Location = new System.Drawing.Point(114, 93);
            this.txtSurname.Name = "txtSurname";
            this.txtSurname.Size = new System.Drawing.Size(220, 20);
            this.txtSurname.TabIndex = 7;
            // 
            // lblCivilStatus
            // 
            this.lblCivilStatus.AutoSize = true;
            this.lblCivilStatus.Location = new System.Drawing.Point(12, 124);
            this.lblCivilStatus.Name = "lblCivilStatus";
            this.lblCivilStatus.Size = new System.Drawing.Size(62, 13);
            this.lblCivilStatus.TabIndex = 8;
            this.lblCivilStatus.Text = "Civil Status:";
            // 
            // txtCivilStatus
            // 
            this.txtCivilStatus.Location = new System.Drawing.Point(114, 117);
            this.txtCivilStatus.Name = "txtCivilStatus";
            this.txtCivilStatus.Size = new System.Drawing.Size(220, 20);
            this.txtCivilStatus.TabIndex = 9;
            // 
            // lblDesignation
            // 
            this.lblDesignation.AutoSize = true;
            this.lblDesignation.Location = new System.Drawing.Point(12, 152);
            this.lblDesignation.Name = "lblDesignation";
            this.lblDesignation.Size = new System.Drawing.Size(66, 13);
            this.lblDesignation.TabIndex = 10;
            this.lblDesignation.Text = "Designation:";
            // 
            // txtDesignation
            // 
            this.txtDesignation.Location = new System.Drawing.Point(114, 149);
            this.txtDesignation.Name = "txtDesignation";
            this.txtDesignation.Size = new System.Drawing.Size(220, 20);
            this.txtDesignation.TabIndex = 11;
            // 
            // lblDependents
            // 
            this.lblDependents.AutoSize = true;
            this.lblDependents.Location = new System.Drawing.Point(630, 12);
            this.lblDependents.Name = "lblDependents";
            this.lblDependents.Size = new System.Drawing.Size(120, 13);
            this.lblDependents.TabIndex = 12;
            this.lblDependents.Text = "Number of Dependents:";
            // 
            // nudDependents
            // 
            this.nudDependents.Location = new System.Drawing.Point(779, 9);
            this.nudDependents.Name = "nudDependents";
            this.nudDependents.Size = new System.Drawing.Size(112, 20);
            this.nudDependents.TabIndex = 13;
            this.nudDependents.ValueChanged += new System.EventHandler(this.nudDependents_ValueChanged);
            // 
            // lblPayDate
            // 
            this.lblPayDate.AutoSize = true;
            this.lblPayDate.Location = new System.Drawing.Point(630, 37);
            this.lblPayDate.Name = "lblPayDate";
            this.lblPayDate.Size = new System.Drawing.Size(49, 13);
            this.lblPayDate.TabIndex = 14;
            this.lblPayDate.Text = "Paydate:";
            // 
            // dtpPayDate
            // 
            this.dtpPayDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpPayDate.Location = new System.Drawing.Point(721, 31);
            this.dtpPayDate.Name = "dtpPayDate";
            this.dtpPayDate.Size = new System.Drawing.Size(200, 20);
            this.dtpPayDate.TabIndex = 15;
            // 
            // lblEmployeeStatus
            // 
            this.lblEmployeeStatus.AutoSize = true;
            this.lblEmployeeStatus.Location = new System.Drawing.Point(633, 65);
            this.lblEmployeeStatus.Name = "lblEmployeeStatus";
            this.lblEmployeeStatus.Size = new System.Drawing.Size(89, 13);
            this.lblEmployeeStatus.TabIndex = 16;
            this.lblEmployeeStatus.Text = "Employee Status:";
            // 
            // txtEmployeeStatus
            // 
            this.txtEmployeeStatus.Location = new System.Drawing.Point(728, 62);
            this.txtEmployeeStatus.Name = "txtEmployeeStatus";
            this.txtEmployeeStatus.Size = new System.Drawing.Size(180, 20);
            this.txtEmployeeStatus.TabIndex = 17;
            // 
            // lblDepartment
            // 
            this.lblDepartment.AutoSize = true;
            this.lblDepartment.Location = new System.Drawing.Point(633, 93);
            this.lblDepartment.Name = "lblDepartment";
            this.lblDepartment.Size = new System.Drawing.Size(65, 13);
            this.lblDepartment.TabIndex = 18;
            this.lblDepartment.Text = "Department:";
            // 
            // txtDepartment
            // 
            this.txtDepartment.Location = new System.Drawing.Point(721, 89);
            this.txtDepartment.Name = "txtDepartment";
            this.txtDepartment.Size = new System.Drawing.Size(180, 20);
            this.txtDepartment.TabIndex = 19;
            // 
            // pictureBox
            // 
            this.pictureBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pictureBox.Location = new System.Drawing.Point(946, 12);
            this.pictureBox.Name = "pictureBox";
            this.pictureBox.Size = new System.Drawing.Size(220, 160);
            this.pictureBox.TabIndex = 20;
            this.pictureBox.TabStop = false;
            // 
            // btnBrowse
            // 
            this.btnBrowse.Location = new System.Drawing.Point(1025, 178);
            this.btnBrowse.Name = "btnBrowse";
            this.btnBrowse.Size = new System.Drawing.Size(80, 23);
            this.btnBrowse.TabIndex = 21;
            this.btnBrowse.Text = "Browse";
            this.btnBrowse.Click += new System.EventHandler(this.btnBrowse_Click);
            // 
            // gbBasicPay
            // 
            this.gbBasicPay.Controls.Add(this.lblRate);
            this.gbBasicPay.Controls.Add(this.txtBasicRate);
            this.gbBasicPay.Controls.Add(this.lblHours);
            this.gbBasicPay.Controls.Add(this.txtBasicHours);
            this.gbBasicPay.Controls.Add(this.lblIncome);
            this.gbBasicPay.Controls.Add(this.txtBasicIncome);
            this.gbBasicPay.Location = new System.Drawing.Point(12, 200);
            this.gbBasicPay.Name = "gbBasicPay";
            this.gbBasicPay.Size = new System.Drawing.Size(420, 90);
            this.gbBasicPay.TabIndex = 22;
            this.gbBasicPay.TabStop = false;
            this.gbBasicPay.Text = "BASIC PAY";
            // 
            // lblRate
            // 
            this.lblRate.AutoSize = true;
            this.lblRate.Location = new System.Drawing.Point(8, 22);
            this.lblRate.Name = "lblRate";
            this.lblRate.Size = new System.Drawing.Size(67, 13);
            this.lblRate.TabIndex = 0;
            this.lblRate.Text = "Rate / Hour:";
            // 
            // txtBasicRate
            // 
            this.txtBasicRate.Location = new System.Drawing.Point(120, 20);
            this.txtBasicRate.Name = "txtBasicRate";
            this.txtBasicRate.Size = new System.Drawing.Size(140, 20);
            this.txtBasicRate.TabIndex = 1;
            this.txtBasicRate.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.NumericTextBox_KeyPress);
            // 
            // lblHours
            // 
            this.lblHours.AutoSize = true;
            this.lblHours.Location = new System.Drawing.Point(8, 50);
            this.lblHours.Name = "lblHours";
            this.lblHours.Size = new System.Drawing.Size(114, 13);
            this.lblHours.TabIndex = 2;
            this.lblHours.Text = "No. of Hours / Cut Off:";
            // 
            // txtBasicHours
            // 
            this.txtBasicHours.Location = new System.Drawing.Point(120, 48);
            this.txtBasicHours.Name = "txtBasicHours";
            this.txtBasicHours.Size = new System.Drawing.Size(140, 20);
            this.txtBasicHours.TabIndex = 3;
            this.txtBasicHours.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.NumericTextBox_KeyPress);
            // 
            // lblIncome
            // 
            this.lblIncome.AutoSize = true;
            this.lblIncome.Location = new System.Drawing.Point(270, 22);
            this.lblIncome.Name = "lblIncome";
            this.lblIncome.Size = new System.Drawing.Size(100, 13);
            this.lblIncome.TabIndex = 4;
            this.lblIncome.Text = "Income Per Cut Off:";
            // 
            // txtBasicIncome
            // 
            this.txtBasicIncome.Location = new System.Drawing.Point(270, 48);
            this.txtBasicIncome.Name = "txtBasicIncome";
            this.txtBasicIncome.ReadOnly = true;
            this.txtBasicIncome.Size = new System.Drawing.Size(120, 20);
            this.txtBasicIncome.TabIndex = 5;
            // 
            // gbHonorarium
            // 
            this.gbHonorarium.Controls.Add(this.lblHRate);
            this.gbHonorarium.Controls.Add(this.txtHonorRate);
            this.gbHonorarium.Controls.Add(this.lblHHours);
            this.gbHonorarium.Controls.Add(this.txtHonorHours);
            this.gbHonorarium.Controls.Add(this.lblHTotal);
            this.gbHonorarium.Controls.Add(this.txtHonorTotal);
            this.gbHonorarium.Location = new System.Drawing.Point(12, 300);
            this.gbHonorarium.Name = "gbHonorarium";
            this.gbHonorarium.Size = new System.Drawing.Size(420, 90);
            this.gbHonorarium.TabIndex = 23;
            this.gbHonorarium.TabStop = false;
            this.gbHonorarium.Text = "HONORARIUM";
            // 
            // lblHRate
            // 
            this.lblHRate.AutoSize = true;
            this.lblHRate.Location = new System.Drawing.Point(8, 22);
            this.lblHRate.Name = "lblHRate";
            this.lblHRate.Size = new System.Drawing.Size(67, 13);
            this.lblHRate.TabIndex = 0;
            this.lblHRate.Text = "Rate / Hour:";
            // 
            // txtHonorRate
            // 
            this.txtHonorRate.Location = new System.Drawing.Point(120, 20);
            this.txtHonorRate.Name = "txtHonorRate";
            this.txtHonorRate.Size = new System.Drawing.Size(140, 20);
            this.txtHonorRate.TabIndex = 1;
            this.txtHonorRate.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.NumericTextBox_KeyPress);
            // 
            // lblHHours
            // 
            this.lblHHours.AutoSize = true;
            this.lblHHours.Location = new System.Drawing.Point(8, 50);
            this.lblHHours.Name = "lblHHours";
            this.lblHHours.Size = new System.Drawing.Size(114, 13);
            this.lblHHours.TabIndex = 2;
            this.lblHHours.Text = "No. of Hours / Cut Off:";
            // 
            // txtHonorHours
            // 
            this.txtHonorHours.Location = new System.Drawing.Point(120, 48);
            this.txtHonorHours.Name = "txtHonorHours";
            this.txtHonorHours.Size = new System.Drawing.Size(140, 20);
            this.txtHonorHours.TabIndex = 3;
            this.txtHonorHours.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.NumericTextBox_KeyPress);
            // 
            // lblHTotal
            // 
            this.lblHTotal.AutoSize = true;
            this.lblHTotal.Location = new System.Drawing.Point(270, 22);
            this.lblHTotal.Name = "lblHTotal";
            this.lblHTotal.Size = new System.Drawing.Size(112, 13);
            this.lblHTotal.TabIndex = 4;
            this.lblHTotal.Text = "Total Honorarium Pay:";
            // 
            // txtHonorTotal
            // 
            this.txtHonorTotal.Location = new System.Drawing.Point(270, 48);
            this.txtHonorTotal.Name = "txtHonorTotal";
            this.txtHonorTotal.ReadOnly = true;
            this.txtHonorTotal.Size = new System.Drawing.Size(120, 20);
            this.txtHonorTotal.TabIndex = 5;
            // 
            // gbOtherIncome
            // 
            this.gbOtherIncome.Controls.Add(this.lblORate);
            this.gbOtherIncome.Controls.Add(this.txtOtherRate);
            this.gbOtherIncome.Controls.Add(this.lblOHours);
            this.gbOtherIncome.Controls.Add(this.txtOtherHours);
            this.gbOtherIncome.Controls.Add(this.lblOTotal);
            this.gbOtherIncome.Controls.Add(this.txtOtherTotal);
            this.gbOtherIncome.Location = new System.Drawing.Point(12, 400);
            this.gbOtherIncome.Name = "gbOtherIncome";
            this.gbOtherIncome.Size = new System.Drawing.Size(420, 90);
            this.gbOtherIncome.TabIndex = 24;
            this.gbOtherIncome.TabStop = false;
            this.gbOtherIncome.Text = "OTHER INCOME";
            // 
            // lblORate
            // 
            this.lblORate.AutoSize = true;
            this.lblORate.Location = new System.Drawing.Point(8, 22);
            this.lblORate.Name = "lblORate";
            this.lblORate.Size = new System.Drawing.Size(67, 13);
            this.lblORate.TabIndex = 0;
            this.lblORate.Text = "Rate / Hour:";
            // 
            // txtOtherRate
            // 
            this.txtOtherRate.Location = new System.Drawing.Point(120, 20);
            this.txtOtherRate.Name = "txtOtherRate";
            this.txtOtherRate.Size = new System.Drawing.Size(140, 20);
            this.txtOtherRate.TabIndex = 1;
            this.txtOtherRate.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.NumericTextBox_KeyPress);
            // 
            // lblOHours
            // 
            this.lblOHours.AutoSize = true;
            this.lblOHours.Location = new System.Drawing.Point(8, 50);
            this.lblOHours.Name = "lblOHours";
            this.lblOHours.Size = new System.Drawing.Size(114, 13);
            this.lblOHours.TabIndex = 2;
            this.lblOHours.Text = "No. of Hours / Cut Off:";
            // 
            // txtOtherHours
            // 
            this.txtOtherHours.Location = new System.Drawing.Point(120, 48);
            this.txtOtherHours.Name = "txtOtherHours";
            this.txtOtherHours.Size = new System.Drawing.Size(140, 20);
            this.txtOtherHours.TabIndex = 3;
            this.txtOtherHours.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.NumericTextBox_KeyPress);
            // 
            // lblOTotal
            // 
            this.lblOTotal.AutoSize = true;
            this.lblOTotal.Location = new System.Drawing.Point(270, 22);
            this.lblOTotal.Name = "lblOTotal";
            this.lblOTotal.Size = new System.Drawing.Size(122, 13);
            this.lblOTotal.TabIndex = 4;
            this.lblOTotal.Text = "Total Other Income Pay:";
            // 
            // txtOtherTotal
            // 
            this.txtOtherTotal.Location = new System.Drawing.Point(270, 48);
            this.txtOtherTotal.Name = "txtOtherTotal";
            this.txtOtherTotal.ReadOnly = true;
            this.txtOtherTotal.Size = new System.Drawing.Size(120, 20);
            this.txtOtherTotal.TabIndex = 5;
            // 
            // gbIncomeSummary
            // 
            this.gbIncomeSummary.Controls.Add(this.lblGross);
            this.gbIncomeSummary.Controls.Add(this.txtGrossIncome);
            this.gbIncomeSummary.Controls.Add(this.lblNet);
            this.gbIncomeSummary.Controls.Add(this.txtNetIncome);
            this.gbIncomeSummary.Location = new System.Drawing.Point(12, 510);
            this.gbIncomeSummary.Name = "gbIncomeSummary";
            this.gbIncomeSummary.Size = new System.Drawing.Size(420, 80);
            this.gbIncomeSummary.TabIndex = 25;
            this.gbIncomeSummary.TabStop = false;
            this.gbIncomeSummary.Text = "INCOME SUMMARY";
            // 
            // lblGross
            // 
            this.lblGross.AutoSize = true;
            this.lblGross.Location = new System.Drawing.Point(8, 22);
            this.lblGross.Name = "lblGross";
            this.lblGross.Size = new System.Drawing.Size(93, 13);
            this.lblGross.TabIndex = 0;
            this.lblGross.Text = "GROSS INCOME:";
            // 
            // txtGrossIncome
            // 
            this.txtGrossIncome.Location = new System.Drawing.Point(140, 20);
            this.txtGrossIncome.Name = "txtGrossIncome";
            this.txtGrossIncome.ReadOnly = true;
            this.txtGrossIncome.Size = new System.Drawing.Size(180, 20);
            this.txtGrossIncome.TabIndex = 1;
            // 
            // lblNet
            // 
            this.lblNet.AutoSize = true;
            this.lblNet.Location = new System.Drawing.Point(8, 48);
            this.lblNet.Name = "lblNet";
            this.lblNet.Size = new System.Drawing.Size(77, 13);
            this.lblNet.TabIndex = 2;
            this.lblNet.Text = "NET INCOME:";
            // 
            // txtNetIncome
            // 
            this.txtNetIncome.Location = new System.Drawing.Point(140, 46);
            this.txtNetIncome.Name = "txtNetIncome";
            this.txtNetIncome.ReadOnly = true;
            this.txtNetIncome.Size = new System.Drawing.Size(180, 20);
            this.txtNetIncome.TabIndex = 3;
            // 
            // gbRegularDeductions
            // 
            this.gbRegularDeductions.Controls.Add(this.lblSSS);
            this.gbRegularDeductions.Controls.Add(this.txtSSS);
            this.gbRegularDeductions.Controls.Add(this.lblPhil);
            this.gbRegularDeductions.Controls.Add(this.txtPhilHealth);
            this.gbRegularDeductions.Controls.Add(this.lblPag);
            this.gbRegularDeductions.Controls.Add(this.txtPagibig);
            this.gbRegularDeductions.Controls.Add(this.lblTax);
            this.gbRegularDeductions.Controls.Add(this.txtTax);
            this.gbRegularDeductions.Location = new System.Drawing.Point(633, 215);
            this.gbRegularDeductions.Name = "gbRegularDeductions";
            this.gbRegularDeductions.Size = new System.Drawing.Size(420, 120);
            this.gbRegularDeductions.TabIndex = 26;
            this.gbRegularDeductions.TabStop = false;
            this.gbRegularDeductions.Text = "REGULAR DEDUCTIONS";
            // 
            // lblSSS
            // 
            this.lblSSS.AutoSize = true;
            this.lblSSS.Location = new System.Drawing.Point(8, 22);
            this.lblSSS.Name = "lblSSS";
            this.lblSSS.Size = new System.Drawing.Size(90, 13);
            this.lblSSS.TabIndex = 0;
            this.lblSSS.Text = "SSS Contribution:";
            // 
            // txtSSS
            // 
            this.txtSSS.Location = new System.Drawing.Point(160, 20);
            this.txtSSS.Name = "txtSSS";
            this.txtSSS.Size = new System.Drawing.Size(120, 20);
            this.txtSSS.TabIndex = 1;
            this.txtSSS.Text = "0.00";
            // 
            // lblPhil
            // 
            this.lblPhil.AutoSize = true;
            this.lblPhil.Location = new System.Drawing.Point(8, 48);
            this.lblPhil.Name = "lblPhil";
            this.lblPhil.Size = new System.Drawing.Size(117, 13);
            this.lblPhil.TabIndex = 2;
            this.lblPhil.Text = "PhilHealth Contribution:";
            // 
            // txtPhilHealth
            // 
            this.txtPhilHealth.Location = new System.Drawing.Point(160, 46);
            this.txtPhilHealth.Name = "txtPhilHealth";
            this.txtPhilHealth.Size = new System.Drawing.Size(120, 20);
            this.txtPhilHealth.TabIndex = 3;
            this.txtPhilHealth.Text = "0.00";
            // 
            // lblPag
            // 
            this.lblPag.AutoSize = true;
            this.lblPag.Location = new System.Drawing.Point(8, 74);
            this.lblPag.Name = "lblPag";
            this.lblPag.Size = new System.Drawing.Size(104, 13);
            this.lblPag.TabIndex = 4;
            this.lblPag.Text = "Pagibig Contribution:";
            // 
            // txtPagibig
            // 
            this.txtPagibig.Location = new System.Drawing.Point(160, 72);
            this.txtPagibig.Name = "txtPagibig";
            this.txtPagibig.Size = new System.Drawing.Size(120, 20);
            this.txtPagibig.TabIndex = 5;
            this.txtPagibig.Text = "0.00";
            // 
            // lblTax
            // 
            this.lblTax.AutoSize = true;
            this.lblTax.Location = new System.Drawing.Point(8, 100);
            this.lblTax.Name = "lblTax";
            this.lblTax.Size = new System.Drawing.Size(28, 13);
            this.lblTax.TabIndex = 6;
            this.lblTax.Text = "Tax:";
            // 
            // txtTax
            // 
            this.txtTax.Location = new System.Drawing.Point(160, 98);
            this.txtTax.Name = "txtTax";
            this.txtTax.Size = new System.Drawing.Size(120, 20);
            this.txtTax.TabIndex = 7;
            this.txtTax.Text = "0.00";
            // 
            // gbOtherDeductions
            // 
            this.gbOtherDeductions.Controls.Add(this.lblSSSLoan);
            this.gbOtherDeductions.Controls.Add(this.txtSSSLoan);
            this.gbOtherDeductions.Controls.Add(this.lblPagLoan);
            this.gbOtherDeductions.Controls.Add(this.txtPagibigLoan);
            this.gbOtherDeductions.Controls.Add(this.lblFSD);
            this.gbOtherDeductions.Controls.Add(this.txtFacultySavingsDeposit);
            this.gbOtherDeductions.Controls.Add(this.lblFSL);
            this.gbOtherDeductions.Controls.Add(this.txtFacultySavingsLoan);
            this.gbOtherDeductions.Controls.Add(this.lblSalaryLoan);
            this.gbOtherDeductions.Controls.Add(this.txtSalaryLoan);
            this.gbOtherDeductions.Controls.Add(this.lblOthers);
            this.gbOtherDeductions.Controls.Add(this.cmbOthers);
            this.gbOtherDeductions.Location = new System.Drawing.Point(633, 355);
            this.gbOtherDeductions.Name = "gbOtherDeductions";
            this.gbOtherDeductions.Size = new System.Drawing.Size(420, 160);
            this.gbOtherDeductions.TabIndex = 27;
            this.gbOtherDeductions.TabStop = false;
            this.gbOtherDeductions.Text = "OTHER DEDUCTIONS";
            // 
            // lblSSSLoan
            // 
            this.lblSSSLoan.AutoSize = true;
            this.lblSSSLoan.Location = new System.Drawing.Point(8, 22);
            this.lblSSSLoan.Name = "lblSSSLoan";
            this.lblSSSLoan.Size = new System.Drawing.Size(58, 13);
            this.lblSSSLoan.TabIndex = 0;
            this.lblSSSLoan.Text = "SSS Loan:";
            // 
            // txtSSSLoan
            // 
            this.txtSSSLoan.Location = new System.Drawing.Point(160, 20);
            this.txtSSSLoan.Name = "txtSSSLoan";
            this.txtSSSLoan.Size = new System.Drawing.Size(120, 20);
            this.txtSSSLoan.TabIndex = 1;
            this.txtSSSLoan.Text = "0.00";
            // 
            // lblPagLoan
            // 
            this.lblPagLoan.AutoSize = true;
            this.lblPagLoan.Location = new System.Drawing.Point(8, 48);
            this.lblPagLoan.Name = "lblPagLoan";
            this.lblPagLoan.Size = new System.Drawing.Size(80, 13);
            this.lblPagLoan.TabIndex = 2;
            this.lblPagLoan.Text = "PAGIBIG Loan:";
            // 
            // txtPagibigLoan
            // 
            this.txtPagibigLoan.Location = new System.Drawing.Point(160, 46);
            this.txtPagibigLoan.Name = "txtPagibigLoan";
            this.txtPagibigLoan.Size = new System.Drawing.Size(120, 20);
            this.txtPagibigLoan.TabIndex = 3;
            this.txtPagibigLoan.Text = "0.00";
            // 
            // lblFSD
            // 
            this.lblFSD.AutoSize = true;
            this.lblFSD.Location = new System.Drawing.Point(8, 74);
            this.lblFSD.Name = "lblFSD";
            this.lblFSD.Size = new System.Drawing.Size(124, 13);
            this.lblFSD.TabIndex = 4;
            this.lblFSD.Text = "Faculty Savings Deposit:";
            // 
            // txtFacultySavingsDeposit
            // 
            this.txtFacultySavingsDeposit.Location = new System.Drawing.Point(160, 72);
            this.txtFacultySavingsDeposit.Name = "txtFacultySavingsDeposit";
            this.txtFacultySavingsDeposit.Size = new System.Drawing.Size(120, 20);
            this.txtFacultySavingsDeposit.TabIndex = 5;
            this.txtFacultySavingsDeposit.Text = "0.00";
            // 
            // lblFSL
            // 
            this.lblFSL.AutoSize = true;
            this.lblFSL.Location = new System.Drawing.Point(8, 100);
            this.lblFSL.Name = "lblFSL";
            this.lblFSL.Size = new System.Drawing.Size(112, 13);
            this.lblFSL.TabIndex = 6;
            this.lblFSL.Text = "Faculty Savings Loan:";
            // 
            // txtFacultySavingsLoan
            // 
            this.txtFacultySavingsLoan.Location = new System.Drawing.Point(160, 98);
            this.txtFacultySavingsLoan.Name = "txtFacultySavingsLoan";
            this.txtFacultySavingsLoan.Size = new System.Drawing.Size(120, 20);
            this.txtFacultySavingsLoan.TabIndex = 7;
            this.txtFacultySavingsLoan.Text = "0.00";
            // 
            // lblSalaryLoan
            // 
            this.lblSalaryLoan.AutoSize = true;
            this.lblSalaryLoan.Location = new System.Drawing.Point(8, 126);
            this.lblSalaryLoan.Name = "lblSalaryLoan";
            this.lblSalaryLoan.Size = new System.Drawing.Size(66, 13);
            this.lblSalaryLoan.TabIndex = 8;
            this.lblSalaryLoan.Text = "Salary Loan:";
            // 
            // txtSalaryLoan
            // 
            this.txtSalaryLoan.Location = new System.Drawing.Point(160, 124);
            this.txtSalaryLoan.Name = "txtSalaryLoan";
            this.txtSalaryLoan.Size = new System.Drawing.Size(120, 20);
            this.txtSalaryLoan.TabIndex = 9;
            this.txtSalaryLoan.Text = "0.00";
            // 
            // lblOthers
            // 
            this.lblOthers.AutoSize = true;
            this.lblOthers.Location = new System.Drawing.Point(300, 22);
            this.lblOthers.Name = "lblOthers";
            this.lblOthers.Size = new System.Drawing.Size(41, 13);
            this.lblOthers.TabIndex = 10;
            this.lblOthers.Text = "Others:";
            // 
            // cmbOthers
            // 
            this.cmbOthers.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbOthers.Items.AddRange(new object[] {
            "Select other deduction",
            "Union",
            "Insurance",
            "Other"});
            this.cmbOthers.Location = new System.Drawing.Point(300, 44);
            this.cmbOthers.Name = "cmbOthers";
            this.cmbOthers.Size = new System.Drawing.Size(100, 21);
            this.cmbOthers.TabIndex = 11;
            this.cmbOthers.SelectedIndexChanged += new System.EventHandler(this.cmbOthers_SelectedIndexChanged);
            // 
            // gbDeductionSummary
            // 
            this.gbDeductionSummary.Controls.Add(this.lblTotalDed);
            this.gbDeductionSummary.Controls.Add(this.txtTotalDeductions);
            this.gbDeductionSummary.Location = new System.Drawing.Point(633, 539);
            this.gbDeductionSummary.Name = "gbDeductionSummary";
            this.gbDeductionSummary.Size = new System.Drawing.Size(420, 60);
            this.gbDeductionSummary.TabIndex = 28;
            this.gbDeductionSummary.TabStop = false;
            this.gbDeductionSummary.Text = "DEDUCTION SUMMARY";
            // 
            // lblTotalDed
            // 
            this.lblTotalDed.AutoSize = true;
            this.lblTotalDed.Location = new System.Drawing.Point(8, 24);
            this.lblTotalDed.Name = "lblTotalDed";
            this.lblTotalDed.Size = new System.Drawing.Size(91, 13);
            this.lblTotalDed.TabIndex = 0;
            this.lblTotalDed.Text = "Total Deductions:";
            // 
            // txtTotalDeductions
            // 
            this.txtTotalDeductions.Location = new System.Drawing.Point(160, 22);
            this.txtTotalDeductions.Name = "txtTotalDeductions";
            this.txtTotalDeductions.ReadOnly = true;
            this.txtTotalDeductions.Size = new System.Drawing.Size(180, 20);
            this.txtTotalDeductions.TabIndex = 1;
            // 
            // btnCalculate
            // 
            this.btnCalculate.Location = new System.Drawing.Point(278, 649);
            this.btnCalculate.Name = "btnCalculate";
            this.btnCalculate.Size = new System.Drawing.Size(100, 30);
            this.btnCalculate.TabIndex = 29;
            this.btnCalculate.Text = "CALCULATE";
            this.btnCalculate.Click += new System.EventHandler(this.btnCalculate_Click);
            // 
            // btnNew
            // 
            this.btnNew.Location = new System.Drawing.Point(388, 649);
            this.btnNew.Name = "btnNew";
            this.btnNew.Size = new System.Drawing.Size(80, 30);
            this.btnNew.TabIndex = 30;
            this.btnNew.Text = "NEW";
            this.btnNew.Click += new System.EventHandler(this.btnNew_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(476, 649);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(80, 30);
            this.btnCancel.TabIndex = 31;
            this.btnCancel.Text = "CANCEL";
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnPrint
            // 
            this.btnPrint.Location = new System.Drawing.Point(566, 649);
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.Size = new System.Drawing.Size(110, 30);
            this.btnPrint.TabIndex = 32;
            this.btnPrint.Text = "PRINT PAYSLIP";
            this.btnPrint.Click += new System.EventHandler(this.btnPrint_Click);
            // 
            // btnPreview
            // 
            this.btnPreview.Location = new System.Drawing.Point(768, 649);
            this.btnPreview.Name = "btnPreview";
            this.btnPreview.Size = new System.Drawing.Size(190, 30);
            this.btnPreview.TabIndex = 33;
            this.btnPreview.Text = "PREVIEW PAYSLIP DETAILS";
            this.btnPreview.Click += new System.EventHandler(this.btnPreview_Click);
            // 
            // btnExit
            // 
            this.btnExit.Location = new System.Drawing.Point(682, 649);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(80, 30);
            this.btnExit.TabIndex = 34;
            this.btnExit.Text = "EXIT";
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1178, 778);
            this.Controls.Add(this.lblEmployeeNumber);
            this.Controls.Add(this.txtEmployeeNumber);
            this.Controls.Add(this.lblFirstname);
            this.Controls.Add(this.txtFirstname);
            this.Controls.Add(this.lblMiddle);
            this.Controls.Add(this.txtMiddle);
            this.Controls.Add(this.lblSurname);
            this.Controls.Add(this.txtSurname);
            this.Controls.Add(this.lblCivilStatus);
            this.Controls.Add(this.txtCivilStatus);
            this.Controls.Add(this.lblDesignation);
            this.Controls.Add(this.txtDesignation);
            this.Controls.Add(this.lblDependents);
            this.Controls.Add(this.nudDependents);
            this.Controls.Add(this.lblPayDate);
            this.Controls.Add(this.dtpPayDate);
            this.Controls.Add(this.lblEmployeeStatus);
            this.Controls.Add(this.txtEmployeeStatus);
            this.Controls.Add(this.lblDepartment);
            this.Controls.Add(this.txtDepartment);
            this.Controls.Add(this.pictureBox);
            this.Controls.Add(this.btnBrowse);
            this.Controls.Add(this.gbBasicPay);
            this.Controls.Add(this.gbHonorarium);
            this.Controls.Add(this.gbOtherIncome);
            this.Controls.Add(this.gbIncomeSummary);
            this.Controls.Add(this.gbRegularDeductions);
            this.Controls.Add(this.gbOtherDeductions);
            this.Controls.Add(this.gbDeductionSummary);
            this.Controls.Add(this.btnCalculate);
            this.Controls.Add(this.btnNew);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnPrint);
            this.Controls.Add(this.btnPreview);
            this.Controls.Add(this.btnExit);
            this.Name = "Form1";
            this.Text = "Payroll - Lesson 4 Activity";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.nudDependents)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox)).EndInit();
            this.gbBasicPay.ResumeLayout(false);
            this.gbBasicPay.PerformLayout();
            this.gbHonorarium.ResumeLayout(false);
            this.gbHonorarium.PerformLayout();
            this.gbOtherIncome.ResumeLayout(false);
            this.gbOtherIncome.PerformLayout();
            this.gbIncomeSummary.ResumeLayout(false);
            this.gbIncomeSummary.PerformLayout();
            this.gbRegularDeductions.ResumeLayout(false);
            this.gbRegularDeductions.PerformLayout();
            this.gbOtherDeductions.ResumeLayout(false);
            this.gbOtherDeductions.PerformLayout();
            this.gbDeductionSummary.ResumeLayout(false);
            this.gbDeductionSummary.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblRate;
        private System.Windows.Forms.Label lblHours;
        private System.Windows.Forms.Label lblIncome;
        private System.Windows.Forms.Label lblHRate;
        private System.Windows.Forms.Label lblHHours;
        private System.Windows.Forms.Label lblHTotal;
        private System.Windows.Forms.Label lblORate;
        private System.Windows.Forms.Label lblOHours;
        private System.Windows.Forms.Label lblOTotal;
        private System.Windows.Forms.Label lblGross;
        private System.Windows.Forms.Label lblNet;
        private System.Windows.Forms.Label lblSSS;
        private System.Windows.Forms.Label lblPhil;
        private System.Windows.Forms.Label lblPag;
        private System.Windows.Forms.Label lblTax;
        private System.Windows.Forms.Label lblSSSLoan;
        private System.Windows.Forms.Label lblPagLoan;
        private System.Windows.Forms.Label lblFSD;
        private System.Windows.Forms.Label lblFSL;
        private System.Windows.Forms.Label lblSalaryLoan;
        private System.Windows.Forms.Label lblOthers;
        private System.Windows.Forms.Label lblTotalDed;
    }
}

