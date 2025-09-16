namespace Calculator_Humphrey_Bryce
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            iblTitle = new Label();
            txtNumber1 = new TextBox();
            txtNumber2 = new TextBox();
            cmbOperator = new ComboBox();
            btnCalculator = new Button();
            lblResult = new Label();
            SuspendLayout();
            // 
            // iblTitle
            // 
            iblTitle.AutoSize = true;
            iblTitle.BackColor = SystemColors.Window;
            iblTitle.Location = new Point(804, 142);
            iblTitle.Name = "iblTitle";
            iblTitle.Size = new Size(150, 41);
            iblTitle.TabIndex = 0;
            iblTitle.Text = "Calculator";
            // 
            // txtNumber1
            // 
            txtNumber1.BackColor = Color.SeaShell;
            txtNumber1.Location = new Point(408, 408);
            txtNumber1.Name = "txtNumber1";
            txtNumber1.Size = new Size(250, 47);
            txtNumber1.TabIndex = 1;
            // 
            // txtNumber2
            // 
            txtNumber2.BackColor = Color.SeaShell;
            txtNumber2.Location = new Point(1083, 408);
            txtNumber2.Name = "txtNumber2";
            txtNumber2.Size = new Size(250, 47);
            txtNumber2.TabIndex = 2;
            // 
            // cmbOperator
            // 
            cmbOperator.BackColor = SystemColors.InactiveCaption;
            cmbOperator.FormattingEnabled = true;
            cmbOperator.Items.AddRange(new object[] { "+", "-", "*", "/" });
            cmbOperator.Location = new Point(717, 408);
            cmbOperator.Name = "cmbOperator";
            cmbOperator.Size = new Size(302, 49);
            cmbOperator.TabIndex = 3;
            // 
            // btnCalculator
            // 
            btnCalculator.BackColor = Color.LightSalmon;
            btnCalculator.Location = new Point(781, 573);
            btnCalculator.Name = "btnCalculator";
            btnCalculator.Size = new Size(188, 58);
            btnCalculator.TabIndex = 4;
            btnCalculator.Text = "Calculate";
            btnCalculator.UseVisualStyleBackColor = false;
            btnCalculator.Click += btnCalculate_Click;
            // 
            // lblResult
            // 
            lblResult.AutoSize = true;
            lblResult.BackColor = SystemColors.Window;
            lblResult.Location = new Point(1413, 411);
            lblResult.Name = "lblResult";
            lblResult.Size = new Size(105, 41);
            lblResult.TabIndex = 5;
            lblResult.Text = "Result:";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(17F, 41F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlDarkDark;
            ClientSize = new Size(1893, 1451);
            Controls.Add(lblResult);
            Controls.Add(btnCalculator);
            Controls.Add(cmbOperator);
            Controls.Add(txtNumber2);
            Controls.Add(txtNumber1);
            Controls.Add(iblTitle);
            ForeColor = SystemColors.ControlText;
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label iblTitle;
        private TextBox txtNumber1;
        private TextBox txtNumber2;
        private ComboBox cmbOperator;
        private Button btnCalculator;
        private Label lblResult;
    }
}
