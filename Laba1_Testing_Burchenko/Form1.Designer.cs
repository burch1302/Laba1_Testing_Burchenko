using System.Windows.Forms.DataVisualization.Charting;

namespace Laba1_Testing_Burchenko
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
        private void InitializeComponent() {
            groupBox1 = new GroupBox();
            numM_1 = new NumericUpDown();
            numL_1 = new NumericUpDown();
            numY0_1 = new NumericUpDown();
            numX0_1 = new NumericUpDown();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            groupBox2 = new GroupBox();
            numM_2 = new NumericUpDown();
            numL_2 = new NumericUpDown();
            numY0_2 = new NumericUpDown();
            numX0_2 = new NumericUpDown();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            groupBox3 = new GroupBox();
            numM_3 = new NumericUpDown();
            numL_3 = new NumericUpDown();
            numY0_3 = new NumericUpDown();
            numX0_3 = new NumericUpDown();
            label9 = new Label();
            label10 = new Label();
            label11 = new Label();
            label12 = new Label();
            btnCalculate = new Button();
            rtbResult = new RichTextBox();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numM_1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numL_1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numY0_1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numX0_1).BeginInit();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numM_2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numL_2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numY0_2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numX0_2).BeginInit();
            groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numM_3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numL_3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numY0_3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numX0_3).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(numM_1);
            groupBox1.Controls.Add(numL_1);
            groupBox1.Controls.Add(numY0_1);
            groupBox1.Controls.Add(numX0_1);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Font = new Font("Tahoma", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            groupBox1.Location = new Point(12, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(985, 94);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Пряма 1";
            // 
            // numM_1
            // 
            numM_1.Location = new Point(207, 55);
            numM_1.Maximum = new decimal(new int[] { 132, 0, 0, 0 });
            numM_1.Minimum = new decimal(new int[] { 132, 0, 0, int.MinValue });
            numM_1.Name = "numM_1";
            numM_1.Size = new Size(59, 28);
            numM_1.TabIndex = 7;
            // 
            // numL_1
            // 
            numL_1.Location = new Point(142, 55);
            numL_1.Maximum = new decimal(new int[] { 132, 0, 0, 0 });
            numL_1.Minimum = new decimal(new int[] { 132, 0, 0, int.MinValue });
            numL_1.Name = "numL_1";
            numL_1.Size = new Size(59, 28);
            numL_1.TabIndex = 6;
            // 
            // numY0_1
            // 
            numY0_1.Location = new Point(77, 55);
            numY0_1.Maximum = new decimal(new int[] { 132, 0, 0, 0 });
            numY0_1.Minimum = new decimal(new int[] { 132, 0, 0, int.MinValue });
            numY0_1.Name = "numY0_1";
            numY0_1.Size = new Size(59, 28);
            numY0_1.TabIndex = 5;
            // 
            // numX0_1
            // 
            numX0_1.Location = new Point(12, 55);
            numX0_1.Maximum = new decimal(new int[] { 132, 0, 0, 0 });
            numX0_1.Minimum = new decimal(new int[] { 132, 0, 0, int.MinValue });
            numX0_1.Name = "numX0_1";
            numX0_1.Size = new Size(59, 28);
            numX0_1.TabIndex = 4;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(207, 24);
            label4.Name = "label4";
            label4.RightToLeft = RightToLeft.No;
            label4.Size = new Size(24, 21);
            label4.TabIndex = 3;
            label4.Text = "m";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(142, 26);
            label3.Name = "label3";
            label3.Size = new Size(14, 21);
            label3.TabIndex = 2;
            label3.Text = "l";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(89, 26);
            label2.Name = "label2";
            label2.Size = new Size(27, 21);
            label2.TabIndex = 1;
            label2.Text = "y0";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(13, 26);
            label1.Name = "label1";
            label1.Size = new Size(27, 21);
            label1.TabIndex = 0;
            label1.Text = "x0";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(numM_2);
            groupBox2.Controls.Add(numL_2);
            groupBox2.Controls.Add(numY0_2);
            groupBox2.Controls.Add(numX0_2);
            groupBox2.Controls.Add(label5);
            groupBox2.Controls.Add(label6);
            groupBox2.Controls.Add(label7);
            groupBox2.Controls.Add(label8);
            groupBox2.Location = new Point(12, 112);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(985, 94);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Пряма 2";
            // 
            // numM_2
            // 
            numM_2.Location = new Point(207, 55);
            numM_2.Maximum = new decimal(new int[] { 132, 0, 0, 0 });
            numM_2.Minimum = new decimal(new int[] { 132, 0, 0, int.MinValue });
            numM_2.Name = "numM_2";
            numM_2.Size = new Size(59, 28);
            numM_2.TabIndex = 7;
            // 
            // numL_2
            // 
            numL_2.Location = new Point(142, 55);
            numL_2.Maximum = new decimal(new int[] { 132, 0, 0, 0 });
            numL_2.Minimum = new decimal(new int[] { 132, 0, 0, int.MinValue });
            numL_2.Name = "numL_2";
            numL_2.Size = new Size(59, 28);
            numL_2.TabIndex = 6;
            // 
            // numY0_2
            // 
            numY0_2.Location = new Point(77, 55);
            numY0_2.Maximum = new decimal(new int[] { 132, 0, 0, 0 });
            numY0_2.Minimum = new decimal(new int[] { 132, 0, 0, int.MinValue });
            numY0_2.Name = "numY0_2";
            numY0_2.Size = new Size(59, 28);
            numY0_2.TabIndex = 5;
            // 
            // numX0_2
            // 
            numX0_2.Location = new Point(12, 55);
            numX0_2.Maximum = new decimal(new int[] { 132, 0, 0, 0 });
            numX0_2.Minimum = new decimal(new int[] { 132, 0, 0, int.MinValue });
            numX0_2.Name = "numX0_2";
            numX0_2.Size = new Size(59, 28);
            numX0_2.TabIndex = 4;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(207, 24);
            label5.Name = "label5";
            label5.RightToLeft = RightToLeft.No;
            label5.Size = new Size(24, 21);
            label5.TabIndex = 3;
            label5.Text = "m";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(142, 26);
            label6.Name = "label6";
            label6.Size = new Size(14, 21);
            label6.TabIndex = 2;
            label6.Text = "l";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(89, 26);
            label7.Name = "label7";
            label7.Size = new Size(27, 21);
            label7.TabIndex = 1;
            label7.Text = "y0";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(13, 26);
            label8.Name = "label8";
            label8.Size = new Size(27, 21);
            label8.TabIndex = 0;
            label8.Text = "x0";
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(numM_3);
            groupBox3.Controls.Add(numL_3);
            groupBox3.Controls.Add(numY0_3);
            groupBox3.Controls.Add(numX0_3);
            groupBox3.Controls.Add(label9);
            groupBox3.Controls.Add(label10);
            groupBox3.Controls.Add(label11);
            groupBox3.Controls.Add(label12);
            groupBox3.Location = new Point(12, 212);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(985, 93);
            groupBox3.TabIndex = 8;
            groupBox3.TabStop = false;
            groupBox3.Text = "Пряма 3";
            // 
            // numM_3
            // 
            numM_3.Location = new Point(207, 55);
            numM_3.Maximum = new decimal(new int[] { 132, 0, 0, 0 });
            numM_3.Minimum = new decimal(new int[] { 132, 0, 0, int.MinValue });
            numM_3.Name = "numM_3";
            numM_3.Size = new Size(59, 28);
            numM_3.TabIndex = 7;
            // 
            // numL_3
            // 
            numL_3.Location = new Point(142, 55);
            numL_3.Maximum = new decimal(new int[] { 132, 0, 0, 0 });
            numL_3.Minimum = new decimal(new int[] { 132, 0, 0, int.MinValue });
            numL_3.Name = "numL_3";
            numL_3.Size = new Size(59, 28);
            numL_3.TabIndex = 6;
            // 
            // numY0_3
            // 
            numY0_3.Location = new Point(77, 55);
            numY0_3.Maximum = new decimal(new int[] { 132, 0, 0, 0 });
            numY0_3.Minimum = new decimal(new int[] { 132, 0, 0, int.MinValue });
            numY0_3.Name = "numY0_3";
            numY0_3.Size = new Size(59, 28);
            numY0_3.TabIndex = 5;
            // 
            // numX0_3
            // 
            numX0_3.Location = new Point(12, 55);
            numX0_3.Maximum = new decimal(new int[] { 132, 0, 0, 0 });
            numX0_3.Minimum = new decimal(new int[] { 132, 0, 0, int.MinValue });
            numX0_3.Name = "numX0_3";
            numX0_3.Size = new Size(59, 28);
            numX0_3.TabIndex = 4;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(207, 24);
            label9.Name = "label9";
            label9.RightToLeft = RightToLeft.No;
            label9.Size = new Size(24, 21);
            label9.TabIndex = 3;
            label9.Text = "m";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(142, 26);
            label10.Name = "label10";
            label10.Size = new Size(14, 21);
            label10.TabIndex = 2;
            label10.Text = "l";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(89, 26);
            label11.Name = "label11";
            label11.Size = new Size(27, 21);
            label11.TabIndex = 1;
            label11.Text = "y0";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(13, 26);
            label12.Name = "label12";
            label12.Size = new Size(27, 21);
            label12.TabIndex = 0;
            label12.Text = "x0";
            // 
            // btnCalculate
            // 
            btnCalculate.Font = new Font("Tahoma", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnCalculate.Location = new Point(824, 697);
            btnCalculate.Name = "btnCalculate";
            btnCalculate.Size = new Size(173, 44);
            btnCalculate.TabIndex = 9;
            btnCalculate.Text = "РОЗРАХУВАТИ";
            btnCalculate.UseVisualStyleBackColor = true;
            btnCalculate.Click += btnCalculate_Click;
            // 
            // rtbResult
            // 
            rtbResult.Location = new Point(12, 697);
            rtbResult.Name = "rtbResult";
            rtbResult.Size = new Size(773, 44);
            rtbResult.TabIndex = 10;
            rtbResult.Text = "";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1182, 753);
            Controls.Add(rtbResult);
            Controls.Add(btnCalculate);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Font = new Font("Tahoma", 10F);
            Margin = new Padding(3, 4, 3, 4);
            Name = "Form1";
            Text = "Form1";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numM_1).EndInit();
            ((System.ComponentModel.ISupportInitialize)numL_1).EndInit();
            ((System.ComponentModel.ISupportInitialize)numY0_1).EndInit();
            ((System.ComponentModel.ISupportInitialize)numX0_1).EndInit();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numM_2).EndInit();
            ((System.ComponentModel.ISupportInitialize)numL_2).EndInit();
            ((System.ComponentModel.ISupportInitialize)numY0_2).EndInit();
            ((System.ComponentModel.ISupportInitialize)numX0_2).EndInit();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numM_3).EndInit();
            ((System.ComponentModel.ISupportInitialize)numL_3).EndInit();
            ((System.ComponentModel.ISupportInitialize)numY0_3).EndInit();
            ((System.ComponentModel.ISupportInitialize)numX0_3).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private NumericUpDown numM_1;
        private NumericUpDown numL_1;
        private NumericUpDown numY0_1;
        private NumericUpDown numX0_1;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private GroupBox groupBox2;
        private NumericUpDown numM_2;
        private NumericUpDown numL_2;
        private NumericUpDown numY0_2;
        private NumericUpDown numX0_2;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private GroupBox groupBox3;
        private NumericUpDown numM_3;
        private NumericUpDown numL_3;
        private NumericUpDown numY0_3;
        private NumericUpDown numX0_3;
        private Label label9;
        private Label label10;
        private Label label11;
        private Label label12;
        private Button btnCalculate;
        private RichTextBox rtbResult;
    }
}
