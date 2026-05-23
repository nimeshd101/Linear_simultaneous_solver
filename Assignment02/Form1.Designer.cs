namespace Assignment02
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
            lblX = new Label();
            btnEvaluate = new Button();
            txtN = new MaskedTextBox();
            label2 = new Label();
            lblY = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            btnExit = new Button();
            btnNew = new Button();
            txtA = new MaskedTextBox();
            txtB = new MaskedTextBox();
            txtC = new MaskedTextBox();
            txtD = new MaskedTextBox();
            txtM = new MaskedTextBox();
            SuspendLayout();
            // 
            // lblX
            // 
            lblX.AutoSize = true;
            lblX.BackColor = SystemColors.Control;
            lblX.Font = new Font("Segoe UI", 16F);
            lblX.Location = new Point(410, 75);
            lblX.Name = "lblX";
            lblX.Size = new Size(131, 37);
            lblX.TabIndex = 0;
            lblX.Text = "ax+by=m";
            lblX.Click += label1_Click;
            // 
            // btnEvaluate
            // 
            btnEvaluate.FlatAppearance.MouseOverBackColor = Color.SkyBlue;
            btnEvaluate.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            btnEvaluate.Location = new Point(124, 487);
            btnEvaluate.Name = "btnEvaluate";
            btnEvaluate.Size = new Size(142, 44);
            btnEvaluate.TabIndex = 1;
            btnEvaluate.Text = "Evaluate";
            btnEvaluate.UseVisualStyleBackColor = true;
            btnEvaluate.Click += btnEvaluate_Click;
            // 
            // txtN
            // 
            txtN.Location = new Point(700, 304);
            txtN.Name = "txtN";
            txtN.Size = new Size(144, 27);
            txtN.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 14F);
            label2.Location = new Point(53, 232);
            label2.Name = "label2";
            label2.Size = new Size(42, 32);
            label2.TabIndex = 0;
            label2.Text = "a=";
            // 
            // lblY
            // 
            lblY.AutoSize = true;
            lblY.Font = new Font("Segoe UI", 16F);
            lblY.Location = new Point(410, 121);
            lblY.Name = "lblY";
            lblY.Size = new Size(121, 37);
            lblY.TabIndex = 0;
            lblY.Text = "cx+dy=n";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 14F);
            label4.Location = new Point(53, 292);
            label4.Name = "label4";
            label4.Size = new Size(44, 32);
            label4.TabIndex = 0;
            label4.Text = "b=";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 14F);
            label5.Location = new Point(350, 232);
            label5.Name = "label5";
            label5.Size = new Size(41, 32);
            label5.TabIndex = 0;
            label5.Text = "c=";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 14F);
            label6.Location = new Point(630, 299);
            label6.Name = "label6";
            label6.Size = new Size(44, 32);
            label6.TabIndex = 0;
            label6.Text = "n=";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 14F);
            label7.Location = new Point(630, 237);
            label7.Name = "label7";
            label7.Size = new Size(51, 32);
            label7.TabIndex = 0;
            label7.Text = "m=";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 14F);
            label8.Location = new Point(350, 298);
            label8.Name = "label8";
            label8.Size = new Size(44, 32);
            label8.TabIndex = 0;
            label8.Text = "d=";
            // 
            // btnExit
            // 
            btnExit.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            btnExit.Location = new Point(682, 487);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(142, 44);
            btnExit.TabIndex = 1;
            btnExit.Text = "Exit";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;
            // 
            // btnNew
            // 
            btnNew.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            btnNew.Location = new Point(410, 487);
            btnNew.Name = "btnNew";
            btnNew.Size = new Size(142, 44);
            btnNew.TabIndex = 1;
            btnNew.Text = "New";
            btnNew.UseVisualStyleBackColor = true;
            btnNew.Click += btnNew_Click;
            // 
            // txtA
            // 
            txtA.Location = new Point(122, 237);
            txtA.Name = "txtA";
            txtA.Size = new Size(144, 27);
            txtA.TabIndex = 2;
            // 
            // txtB
            // 
            txtB.Location = new Point(122, 298);
            txtB.Name = "txtB";
            txtB.Size = new Size(144, 27);
            txtB.TabIndex = 2;
            // 
            // txtC
            // 
            txtC.Location = new Point(410, 238);
            txtC.Name = "txtC";
            txtC.Size = new Size(144, 27);
            txtC.TabIndex = 2;
            // 
            // txtD
            // 
            txtD.Location = new Point(410, 298);
            txtD.Name = "txtD";
            txtD.Size = new Size(144, 27);
            txtD.TabIndex = 2;
            // 
            // txtM
            // 
            txtM.Location = new Point(700, 238);
            txtM.Name = "txtM";
            txtM.Size = new Size(144, 27);
            txtM.TabIndex = 2;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(932, 628);
            Controls.Add(txtM);
            Controls.Add(txtD);
            Controls.Add(txtC);
            Controls.Add(txtB);
            Controls.Add(txtA);
            Controls.Add(txtN);
            Controls.Add(btnNew);
            Controls.Add(btnExit);
            Controls.Add(btnEvaluate);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(lblY);
            Controls.Add(label2);
            Controls.Add(lblX);
            Name = "Form1";
            Text = "Application";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblX;
        private Button btnEvaluate;
        private MaskedTextBox txtN;
        private Label label2;
        private Label lblY;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private Button btnExit;
        private Button btnNew;
        private MaskedTextBox txtA;
        private MaskedTextBox txtB;
        private MaskedTextBox txtC;
        private MaskedTextBox txtD;
        private MaskedTextBox txtM;
    }
}
