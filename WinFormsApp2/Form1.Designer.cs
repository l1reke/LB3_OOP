namespace WinFormsApp2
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
            textBoxAmount = new TextBox();
            textBoxRate = new TextBox();
            radioButtonUSD = new RadioButton();
            radioButtonEUR = new RadioButton();
            btnConvert = new Button();
            label1 = new Label();
            label2 = new Label();
            SuspendLayout();
            // 
            // textBoxAmount
            // 
            textBoxAmount.Location = new Point(76, 64);
            textBoxAmount.Name = "textBoxAmount";
            textBoxAmount.Size = new Size(131, 27);
            textBoxAmount.TabIndex = 0;
            textBoxAmount.KeyPress += textBoxAmount_KeyPress;
            // 
            // textBoxRate
            // 
            textBoxRate.Location = new Point(213, 64);
            textBoxRate.Name = "textBoxRate";
            textBoxRate.Size = new Size(188, 27);
            textBoxRate.TabIndex = 1;
            textBoxRate.KeyPress += textBoxAmount_KeyPress;
            // 
            // radioButtonUSD
            // 
            radioButtonUSD.AutoSize = true;
            radioButtonUSD.Checked = true;
            radioButtonUSD.Location = new Point(76, 97);
            radioButtonUSD.Name = "radioButtonUSD";
            radioButtonUSD.Size = new Size(117, 24);
            radioButtonUSD.TabIndex = 2;
            radioButtonUSD.TabStop = true;
            radioButtonUSD.Text = "Долар (USD)";
            radioButtonUSD.UseVisualStyleBackColor = true;
            // 
            // radioButtonEUR
            // 
            radioButtonEUR.AutoSize = true;
            radioButtonEUR.Location = new Point(76, 127);
            radioButtonEUR.Name = "radioButtonEUR";
            radioButtonEUR.Size = new Size(106, 24);
            radioButtonEUR.TabIndex = 3;
            radioButtonEUR.Text = "Євро (EUR)";
            radioButtonEUR.UseVisualStyleBackColor = true;
            // 
            // btnConvert
            // 
            btnConvert.Location = new Point(213, 97);
            btnConvert.Name = "btnConvert";
            btnConvert.Size = new Size(188, 29);
            btnConvert.TabIndex = 4;
            btnConvert.Text = "Перевести в гривні";
            btnConvert.UseVisualStyleBackColor = true;
            btnConvert.Click += btnConvert_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(94, 41);
            label1.Name = "label1";
            label1.Size = new Size(99, 20);
            label1.TabIndex = 5;
            label1.Text = "Введіть суму:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(260, 41);
            label2.Name = "label2";
            label2.Size = new Size(97, 20);
            label2.TabIndex = 6;
            label2.Text = "Курс обміну:";
            label2.Click += label2_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnConvert);
            Controls.Add(radioButtonEUR);
            Controls.Add(radioButtonUSD);
            Controls.Add(textBoxRate);
            Controls.Add(textBoxAmount);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBoxAmount;
        private TextBox textBoxRate;
        private RadioButton radioButtonUSD;
        private RadioButton radioButtonEUR;
        private Button btnConvert;
        private Label label1;
        private Label label2;
    }
}
