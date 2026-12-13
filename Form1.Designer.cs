namespace Task2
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
            txtNumberOne = new TextBox();
            txtNumberTwo = new TextBox();
            label2 = new Label();
            label3 = new Label();
            cmbCommand = new ComboBox();
            label4 = new Label();
            btnResult = new Button();
            btnClear = new Button();
            lblAnswer = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10F);
            label1.ForeColor = Color.White;
            label1.Location = new Point(26, 10);
            label1.Name = "label1";
            label1.Size = new Size(86, 19);
            label1.TabIndex = 0;
            label1.Text = "Number one";
            // 
            // txtNumberOne
            // 
            txtNumberOne.Location = new Point(26, 32);
            txtNumberOne.Name = "txtNumberOne";
            txtNumberOne.Size = new Size(237, 23);
            txtNumberOne.TabIndex = 1;
            txtNumberOne.TextChanged += txtNumberOne_TextChanged;
            // 
            // txtNumberTwo
            // 
            txtNumberTwo.Location = new Point(26, 87);
            txtNumberTwo.Name = "txtNumberTwo";
            txtNumberTwo.Size = new Size(237, 23);
            txtNumberTwo.TabIndex = 2;
            txtNumberTwo.TextChanged += txtNumberTwo_TextChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10F);
            label2.ForeColor = Color.White;
            label2.Location = new Point(26, 65);
            label2.Name = "label2";
            label2.Size = new Size(86, 19);
            label2.TabIndex = 3;
            label2.Text = "Number two";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10F);
            label3.ForeColor = Color.White;
            label3.Location = new Point(26, 129);
            label3.Name = "label3";
            label3.Size = new Size(73, 19);
            label3.TabIndex = 4;
            label3.Text = "Command";
            // 
            // cmbCommand
            // 
            cmbCommand.FormattingEnabled = true;
            cmbCommand.Items.AddRange(new object[] { "+", "-", "*", "/" });
            cmbCommand.Location = new Point(26, 151);
            cmbCommand.Name = "cmbCommand";
            cmbCommand.Size = new Size(237, 23);
            cmbCommand.TabIndex = 5;
            cmbCommand.SelectedIndexChanged += cmbCommand_SelectedIndexChanged;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10F);
            label4.ForeColor = Color.White;
            label4.Location = new Point(26, 189);
            label4.Name = "label4";
            label4.Size = new Size(57, 19);
            label4.TabIndex = 6;
            label4.Text = "Answer:";
            // 
            // btnResult
            // 
            btnResult.Location = new Point(26, 220);
            btnResult.Name = "btnResult";
            btnResult.Size = new Size(237, 37);
            btnResult.TabIndex = 7;
            btnResult.Text = "Result";
            btnResult.UseVisualStyleBackColor = true;
            btnResult.Click += btnResult_Click;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(26, 263);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(237, 37);
            btnClear.TabIndex = 8;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // lblAnswer
            // 
            lblAnswer.AutoSize = true;
            lblAnswer.Font = new Font("Segoe UI", 10F);
            lblAnswer.ForeColor = Color.White;
            lblAnswer.Location = new Point(89, 189);
            lblAnswer.Name = "lblAnswer";
            lblAnswer.Size = new Size(17, 19);
            lblAnswer.TabIndex = 9;
            lblAnswer.Text = "0";
            lblAnswer.Click += lblAnswer_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Teal;
            ClientSize = new Size(288, 342);
            Controls.Add(lblAnswer);
            Controls.Add(btnClear);
            Controls.Add(btnResult);
            Controls.Add(label4);
            Controls.Add(cmbCommand);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(txtNumberTwo);
            Controls.Add(txtNumberOne);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtNumberOne;
        private TextBox txtNumberTwo;
        private Label label2;
        private Label label3;
        private ComboBox cmbCommand;
        private Label label4;
        private Button btnResult;
        private Button btnClear;
        private Label lblAnswer;
    }
}
