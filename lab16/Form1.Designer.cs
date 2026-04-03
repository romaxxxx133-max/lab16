namespace lab16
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            lblResult = new Label();
            cmbCard = new ComboBox();
            cmbPaymentType = new ComboBox();
            txtAmount = new TextBox();
            btnPay = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(171, 82);
            label1.Name = "label1";
            label1.Size = new Size(44, 15);
            label1.TabIndex = 0;
            label1.Text = "Картка";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(171, 163);
            label2.Name = "label2";
            label2.Size = new Size(69, 15);
            label2.TabIndex = 1;
            label2.Text = "Вид оплати";
            label2.Click += label2_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(171, 230);
            label3.Name = "label3";
            label3.Size = new Size(36, 15);
            label3.TabIndex = 2;
            label3.Text = "Сума";
            label3.Click += label3_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(171, 380);
            label4.Name = "label4";
            label4.Size = new Size(63, 15);
            label4.TabIndex = 3;
            label4.Text = "Результат:";
            label4.Click += label4_Click;
            // 
            // lblResult
            // 
            lblResult.AutoSize = true;
            lblResult.Location = new Point(230, 380);
            lblResult.Name = "lblResult";
            lblResult.Size = new Size(117, 15);
            lblResult.TabIndex = 4;
            lblResult.Text = "Очікується оплата...";
            lblResult.Click += lblResult_Click;
            // 
            // cmbCard
            // 
            cmbCard.FormattingEnabled = true;
            cmbCard.Location = new Point(276, 82);
            cmbCard.Name = "cmbCard";
            cmbCard.Size = new Size(174, 23);
            cmbCard.TabIndex = 5;
            // 
            // cmbPaymentType
            // 
            cmbPaymentType.FormattingEnabled = true;
            cmbPaymentType.Location = new Point(276, 155);
            cmbPaymentType.Name = "cmbPaymentType";
            cmbPaymentType.Size = new Size(174, 23);
            cmbPaymentType.TabIndex = 6;
            // 
            // txtAmount
            // 
            txtAmount.Location = new Point(276, 227);
            txtAmount.Name = "txtAmount";
            txtAmount.Size = new Size(174, 23);
            txtAmount.TabIndex = 7;
            txtAmount.TextChanged += txtAmount_TextChanged;
            // 
            // btnPay
            // 
            btnPay.Location = new Point(171, 319);
            btnPay.Name = "btnPay";
            btnPay.Size = new Size(176, 23);
            btnPay.TabIndex = 8;
            btnPay.Text = "Оплатити";
            btnPay.UseVisualStyleBackColor = true;
            btnPay.Click += btnPay_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(640, 546);
            Controls.Add(btnPay);
            Controls.Add(txtAmount);
            Controls.Add(cmbPaymentType);
            Controls.Add(cmbCard);
            Controls.Add(lblResult);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Система банківської оплати";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label lblResult;
        private ComboBox cmbCard;
        private ComboBox cmbPaymentType;
        private TextBox txtAmount;
        private Button btnPay;
    }
}
