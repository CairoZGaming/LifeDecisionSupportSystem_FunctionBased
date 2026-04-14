namespace LifeDecisionSupportSystem_FunctionBased
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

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
            this.label1 = new System.Windows.Forms.Label();
            this.BudgetTBX = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.EstimatedTBX = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.ImportanceCBX = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.UrgencyCBX = new System.Windows.Forms.ComboBox();
            this.label6 = new System.Windows.Forms.Label();
            this.RiskCBX = new System.Windows.Forms.ComboBox();
            this.AffordabilityResultTBX = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.PriorityTBX = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.RiskResultTBX = new System.Windows.Forms.TextBox();
            this.FinalTBX = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.ExplanationTBX = new System.Windows.Forms.TextBox();
            this.label13 = new System.Windows.Forms.Label();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(134, 20);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(322, 25);
            this.label1.TabIndex = 0;
            this.label1.Text = "Life Decision Support System";
            // 
            // BudgetTBX
            // 
            this.BudgetTBX.Location = new System.Drawing.Point(114, 29);
            this.BudgetTBX.Name = "BudgetTBX";
            this.BudgetTBX.Size = new System.Drawing.Size(100, 20);
            this.BudgetTBX.TabIndex = 1;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(20, 36);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(41, 13);
            this.label2.TabIndex = 2;
            this.label2.Text = "Budget";
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(274, 107);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 3;
            this.button1.Text = "Evaluate";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.Evaluate_Button_Click);
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(380, 107);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(75, 23);
            this.button2.TabIndex = 3;
            this.button2.Text = "Reset";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // EstimatedTBX
            // 
            this.EstimatedTBX.Location = new System.Drawing.Point(114, 64);
            this.EstimatedTBX.Name = "EstimatedTBX";
            this.EstimatedTBX.Size = new System.Drawing.Size(100, 20);
            this.EstimatedTBX.TabIndex = 1;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(20, 72);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(77, 13);
            this.label3.TabIndex = 2;
            this.label3.Text = "Estimated Cost";
            // 
            // ImportanceCBX
            // 
            this.ImportanceCBX.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.ImportanceCBX.FormattingEnabled = true;
            this.ImportanceCBX.Items.AddRange(new object[] {
            "1",
            "2",
            "3",
            "4",
            "5",
            "6",
            "7",
            "8",
            "9",
            "10"});
            this.ImportanceCBX.Location = new System.Drawing.Point(364, 28);
            this.ImportanceCBX.Name = "ImportanceCBX";
            this.ImportanceCBX.Size = new System.Drawing.Size(100, 21);
            this.ImportanceCBX.TabIndex = 4;
            this.ImportanceCBX.SelectedIndexChanged += new System.EventHandler(this.comboBox1_SelectedIndexChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(19, 107);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(76, 13);
            this.label4.TabIndex = 2;
            this.label4.Text = "Urgency Level";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(260, 32);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(89, 13);
            this.label5.TabIndex = 2;
            this.label5.Text = "Importance Level";
            // 
            // UrgencyCBX
            // 
            this.UrgencyCBX.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.UrgencyCBX.FormattingEnabled = true;
            this.UrgencyCBX.Items.AddRange(new object[] {
            "Low",
            "Medium",
            "High"});
            this.UrgencyCBX.Location = new System.Drawing.Point(114, 104);
            this.UrgencyCBX.Name = "UrgencyCBX";
            this.UrgencyCBX.Size = new System.Drawing.Size(100, 21);
            this.UrgencyCBX.TabIndex = 4;
            this.UrgencyCBX.SelectedIndexChanged += new System.EventHandler(this.comboBox2_SelectedIndexChanged);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(260, 66);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(57, 13);
            this.label6.TabIndex = 2;
            this.label6.Text = "Risk Level";
            // 
            // RiskCBX
            // 
            this.RiskCBX.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.RiskCBX.FormattingEnabled = true;
            this.RiskCBX.Items.AddRange(new object[] {
            "Low",
            "Medium",
            "High"});
            this.RiskCBX.Location = new System.Drawing.Point(364, 63);
            this.RiskCBX.Name = "RiskCBX";
            this.RiskCBX.Size = new System.Drawing.Size(100, 21);
            this.RiskCBX.TabIndex = 4;
            this.RiskCBX.SelectedIndexChanged += new System.EventHandler(this.comboBox2_SelectedIndexChanged);
            // 
            // AffordabilityResultTBX
            // 
            this.AffordabilityResultTBX.Location = new System.Drawing.Point(156, 277);
            this.AffordabilityResultTBX.Name = "AffordabilityResultTBX";
            this.AffordabilityResultTBX.ReadOnly = true;
            this.AffordabilityResultTBX.Size = new System.Drawing.Size(100, 20);
            this.AffordabilityResultTBX.TabIndex = 1;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(56, 280);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(94, 13);
            this.label7.TabIndex = 2;
            this.label7.Text = "Affordability Result";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(262, 240);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(91, 25);
            this.label9.TabIndex = 5;
            this.label9.Text = "Results";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.BudgetTBX);
            this.groupBox1.Controls.Add(this.EstimatedTBX);
            this.groupBox1.Controls.Add(this.RiskCBX);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.UrgencyCBX);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.ImportanceCBX);
            this.groupBox1.Controls.Add(this.button1);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.button2);
            this.groupBox1.Location = new System.Drawing.Point(55, 72);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(481, 155);
            this.groupBox1.TabIndex = 6;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Inputs";
            // 
            // PriorityTBX
            // 
            this.PriorityTBX.Location = new System.Drawing.Point(156, 303);
            this.PriorityTBX.Name = "PriorityTBX";
            this.PriorityTBX.ReadOnly = true;
            this.PriorityTBX.Size = new System.Drawing.Size(72, 20);
            this.PriorityTBX.TabIndex = 1;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(56, 306);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(69, 13);
            this.label8.TabIndex = 2;
            this.label8.Text = "Priority Score";
            // 
            // RiskResultTBX
            // 
            this.RiskResultTBX.Location = new System.Drawing.Point(385, 277);
            this.RiskResultTBX.Name = "RiskResultTBX";
            this.RiskResultTBX.ReadOnly = true;
            this.RiskResultTBX.Size = new System.Drawing.Size(150, 20);
            this.RiskResultTBX.TabIndex = 1;
            // 
            // FinalTBX
            // 
            this.FinalTBX.Location = new System.Drawing.Point(385, 303);
            this.FinalTBX.Name = "FinalTBX";
            this.FinalTBX.ReadOnly = true;
            this.FinalTBX.Size = new System.Drawing.Size(150, 20);
            this.FinalTBX.TabIndex = 1;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(285, 280);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(57, 13);
            this.label10.TabIndex = 2;
            this.label10.Text = "Risk Level";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(285, 306);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(73, 13);
            this.label11.TabIndex = 2;
            this.label11.Text = "Final Decision";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(66, 348);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(62, 13);
            this.label12.TabIndex = 2;
            this.label12.Text = "Explanation";
            // 
            // ExplanationTBX
            // 
            this.ExplanationTBX.Location = new System.Drawing.Point(156, 341);
            this.ExplanationTBX.Multiline = true;
            this.ExplanationTBX.Name = "ExplanationTBX";
            this.ExplanationTBX.ReadOnly = true;
            this.ExplanationTBX.Size = new System.Drawing.Size(379, 46);
            this.ExplanationTBX.TabIndex = 1;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(232, 310);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(24, 13);
            this.label13.TabIndex = 2;
            this.label13.Text = "/30";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(565, 406);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.label13);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.ExplanationTBX);
            this.Controls.Add(this.FinalTBX);
            this.Controls.Add(this.PriorityTBX);
            this.Controls.Add(this.RiskResultTBX);
            this.Controls.Add(this.AffordabilityResultTBX);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox BudgetTBX;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.TextBox EstimatedTBX;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox ImportanceCBX;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox UrgencyCBX;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.ComboBox RiskCBX;
        private System.Windows.Forms.TextBox AffordabilityResultTBX;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox PriorityTBX;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox RiskResultTBX;
        private System.Windows.Forms.TextBox FinalTBX;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.TextBox ExplanationTBX;
        private System.Windows.Forms.Label label13;
    }
}

