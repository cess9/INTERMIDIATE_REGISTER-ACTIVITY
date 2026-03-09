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
            txtFirstNumber = new TextBox();
            txtSecondNumber = new TextBox();
            btnAdd = new Button();
            btnDiv = new Button();
            btnMul = new Button();
            btnSub = new Button();
            btnMod = new Button();
            btnclear = new Button();
            lblResult = new Label();
            SuspendLayout();
            // 
            // txtFirstNumber
            // 
            txtFirstNumber.Location = new Point(49, 53);
            txtFirstNumber.Name = "txtFirstNumber";
            txtFirstNumber.Size = new Size(189, 23);
            txtFirstNumber.TabIndex = 0;
            txtFirstNumber.Text = "1";
            txtFirstNumber.TextChanged += txtFirstNumber_TextChanged;
            // 
            // txtSecondNumber
            // 
            txtSecondNumber.Location = new Point(49, 82);
            txtSecondNumber.Name = "txtSecondNumber";
            txtSecondNumber.Size = new Size(189, 23);
            txtSecondNumber.TabIndex = 1;
            txtSecondNumber.Text = "2";
            txtSecondNumber.TextChanged += textBox2_TextChanged;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(49, 157);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(75, 23);
            btnAdd.TabIndex = 3;
            btnAdd.Text = "+Add";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnDiv
            // 
            btnDiv.Location = new Point(128, 189);
            btnDiv.Name = "btnDiv";
            btnDiv.Size = new Size(72, 38);
            btnDiv.TabIndex = 4;
            btnDiv.Text = "/Division";
            btnDiv.UseVisualStyleBackColor = true;
            // 
            // btnMul
            // 
            btnMul.Location = new Point(49, 189);
            btnMul.Name = "btnMul";
            btnMul.Size = new Size(75, 38);
            btnMul.TabIndex = 5;
            btnMul.Text = "*Multiply";
            btnMul.UseVisualStyleBackColor = true;
            btnMul.Click += button3_Click;
            // 
            // btnSub
            // 
            btnSub.Location = new Point(127, 155);
            btnSub.Name = "btnSub";
            btnSub.Size = new Size(75, 23);
            btnSub.TabIndex = 6;
            btnSub.Text = "-Subtract";
            btnSub.UseVisualStyleBackColor = true;
            btnSub.Click += button4_Click;
            // 
            // btnMod
            // 
            btnMod.Location = new Point(49, 233);
            btnMod.Name = "btnMod";
            btnMod.Size = new Size(75, 28);
            btnMod.TabIndex = 7;
            btnMod.Text = "%Modulos";
            btnMod.TextAlign = ContentAlignment.MiddleRight;
            btnMod.UseVisualStyleBackColor = true;
            // 
            // btnclear
            // 
            btnclear.Location = new Point(127, 228);
            btnclear.Name = "btnclear";
            btnclear.Size = new Size(75, 33);
            btnclear.TabIndex = 8;
            btnclear.Text = "Clear";
            btnclear.UseVisualStyleBackColor = true;
            // 
            // lblResult
            // 
            lblResult.AutoSize = true;
            lblResult.Location = new Point(49, 127);
            lblResult.Name = "lblResult";
            lblResult.Size = new Size(42, 15);
            lblResult.TabIndex = 9;
            lblResult.Text = "Result:";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblResult);
            Controls.Add(btnclear);
            Controls.Add(btnMod);
            Controls.Add(btnSub);
            Controls.Add(btnMul);
            Controls.Add(btnDiv);
            Controls.Add(btnAdd);
            Controls.Add(txtSecondNumber);
            Controls.Add(txtFirstNumber);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtFirstNumber;
        private TextBox txtSecondNumber;
        private Button btnAdd;
        private Button btnDiv;
        private Button btnMul;
        private Button btnSub;
        private Button btnMod;
        private Button btnclear;
        private Label lblResult;
    }
}
