namespace OBJEKTNO_LV2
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
            this.rdbtnEllipse = new System.Windows.Forms.RadioButton();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.rdbtnPolygon = new System.Windows.Forms.RadioButton();
            this.rdbtnRectangle = new System.Windows.Forms.RadioButton();
            this.rdbtnLine = new System.Windows.Forms.RadioButton();
            this.rdbtnCircle = new System.Windows.Forms.RadioButton();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.rdbtnBlue = new System.Windows.Forms.RadioButton();
            this.rdbtnRed = new System.Windows.Forms.RadioButton();
            this.rdbtnBlack = new System.Windows.Forms.RadioButton();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // rdbtnEllipse
            // 
            this.rdbtnEllipse.AutoSize = true;
            this.rdbtnEllipse.Location = new System.Drawing.Point(8, 79);
            this.rdbtnEllipse.Margin = new System.Windows.Forms.Padding(4);
            this.rdbtnEllipse.Name = "rdbtnEllipse";
            this.rdbtnEllipse.Size = new System.Drawing.Size(66, 20);
            this.rdbtnEllipse.TabIndex = 2;
            this.rdbtnEllipse.Text = "Elipsa";
            this.rdbtnEllipse.UseVisualStyleBackColor = true;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.rdbtnPolygon);
            this.groupBox1.Controls.Add(this.rdbtnRectangle);
            this.groupBox1.Controls.Add(this.rdbtnEllipse);
            this.groupBox1.Controls.Add(this.rdbtnLine);
            this.groupBox1.Controls.Add(this.rdbtnCircle);
            this.groupBox1.Location = new System.Drawing.Point(841, 27);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(4);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(4);
            this.groupBox1.Size = new System.Drawing.Size(163, 173);
            this.groupBox1.TabIndex = 3;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Graf. objekti";
            // 
            // rdbtnPolygon
            // 
            this.rdbtnPolygon.AutoSize = true;
            this.rdbtnPolygon.Location = new System.Drawing.Point(8, 135);
            this.rdbtnPolygon.Margin = new System.Windows.Forms.Padding(4);
            this.rdbtnPolygon.Name = "rdbtnPolygon";
            this.rdbtnPolygon.Size = new System.Drawing.Size(74, 20);
            this.rdbtnPolygon.TabIndex = 6;
            this.rdbtnPolygon.Text = "Poligon";
            this.rdbtnPolygon.UseVisualStyleBackColor = true;
            // 
            // rdbtnRectangle
            // 
            this.rdbtnRectangle.AutoSize = true;
            this.rdbtnRectangle.Location = new System.Drawing.Point(8, 51);
            this.rdbtnRectangle.Margin = new System.Windows.Forms.Padding(4);
            this.rdbtnRectangle.Name = "rdbtnRectangle";
            this.rdbtnRectangle.Size = new System.Drawing.Size(74, 20);
            this.rdbtnRectangle.TabIndex = 5;
            this.rdbtnRectangle.Text = "Kvadrat";
            this.rdbtnRectangle.UseVisualStyleBackColor = true;
            // 
            // rdbtnLine
            // 
            this.rdbtnLine.AutoSize = true;
            this.rdbtnLine.Checked = true;
            this.rdbtnLine.Location = new System.Drawing.Point(8, 23);
            this.rdbtnLine.Margin = new System.Windows.Forms.Padding(4);
            this.rdbtnLine.Name = "rdbtnLine";
            this.rdbtnLine.Size = new System.Drawing.Size(59, 20);
            this.rdbtnLine.TabIndex = 4;
            this.rdbtnLine.TabStop = true;
            this.rdbtnLine.Text = "Linija";
            this.rdbtnLine.UseVisualStyleBackColor = true;
            // 
            // rdbtnCircle
            // 
            this.rdbtnCircle.AutoSize = true;
            this.rdbtnCircle.Location = new System.Drawing.Point(8, 107);
            this.rdbtnCircle.Margin = new System.Windows.Forms.Padding(4);
            this.rdbtnCircle.Name = "rdbtnCircle";
            this.rdbtnCircle.Size = new System.Drawing.Size(78, 20);
            this.rdbtnCircle.TabIndex = 3;
            this.rdbtnCircle.Text = "Kružnica";
            this.rdbtnCircle.UseVisualStyleBackColor = true;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.rdbtnBlue);
            this.groupBox2.Controls.Add(this.rdbtnRed);
            this.groupBox2.Controls.Add(this.rdbtnBlack);
            this.groupBox2.Location = new System.Drawing.Point(841, 247);
            this.groupBox2.Margin = new System.Windows.Forms.Padding(4);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Padding = new System.Windows.Forms.Padding(4);
            this.groupBox2.Size = new System.Drawing.Size(163, 116);
            this.groupBox2.TabIndex = 4;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Boja";
            // 
            // rdbtnBlue
            // 
            this.rdbtnBlue.AutoSize = true;
            this.rdbtnBlue.Location = new System.Drawing.Point(8, 79);
            this.rdbtnBlue.Margin = new System.Windows.Forms.Padding(4);
            this.rdbtnBlue.Name = "rdbtnBlue";
            this.rdbtnBlue.Size = new System.Drawing.Size(63, 20);
            this.rdbtnBlue.TabIndex = 5;
            this.rdbtnBlue.Text = "Plava";
            this.rdbtnBlue.UseVisualStyleBackColor = true;
            this.rdbtnBlue.CheckedChanged += new System.EventHandler(this.radioButton8_CheckedChanged);
            // 
            // rdbtnRed
            // 
            this.rdbtnRed.AutoSize = true;
            this.rdbtnRed.Checked = true;
            this.rdbtnRed.Location = new System.Drawing.Point(8, 23);
            this.rdbtnRed.Margin = new System.Windows.Forms.Padding(4);
            this.rdbtnRed.Name = "rdbtnRed";
            this.rdbtnRed.Size = new System.Drawing.Size(71, 20);
            this.rdbtnRed.TabIndex = 1;
            this.rdbtnRed.TabStop = true;
            this.rdbtnRed.Text = "Crvena";
            this.rdbtnRed.UseVisualStyleBackColor = true;
            this.rdbtnRed.CheckedChanged += new System.EventHandler(this.radioButton7_CheckedChanged);
            // 
            // rdbtnBlack
            // 
            this.rdbtnBlack.AutoSize = true;
            this.rdbtnBlack.Location = new System.Drawing.Point(8, 51);
            this.rdbtnBlack.Margin = new System.Windows.Forms.Padding(4);
            this.rdbtnBlack.Name = "rdbtnBlack";
            this.rdbtnBlack.Size = new System.Drawing.Size(56, 20);
            this.rdbtnBlack.TabIndex = 0;
            this.rdbtnBlack.Text = "Crna";
            this.rdbtnBlack.UseVisualStyleBackColor = true;
            this.rdbtnBlack.CheckedChanged += new System.EventHandler(this.rdbtnBlack_CheckedChanged);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1067, 554);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.Paint += new System.Windows.Forms.PaintEventHandler(this.Form1_Paint);
            this.MouseClick += new System.Windows.Forms.MouseEventHandler(this.Form1_MouseClick);
            this.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Form1_MouseDown);
            this.MouseMove += new System.Windows.Forms.MouseEventHandler(this.Form1_MouseMove);
            this.MouseUp += new System.Windows.Forms.MouseEventHandler(this.Form1_MouseUp);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.RadioButton rdbtnEllipse;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.RadioButton rdbtnCircle;
        private System.Windows.Forms.RadioButton rdbtnPolygon;
        private System.Windows.Forms.RadioButton rdbtnRectangle;
        private System.Windows.Forms.RadioButton rdbtnLine;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.RadioButton rdbtnRed;
        private System.Windows.Forms.RadioButton rdbtnBlack;
        private System.Windows.Forms.RadioButton rdbtnBlue;
    }
}

