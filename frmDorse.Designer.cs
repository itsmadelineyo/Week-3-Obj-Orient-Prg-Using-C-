using System.Windows.Forms;

namespace Dorse_Project
{
    partial class frmDorse
    {
        private const bool V = true;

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
            tableLayoutPanel1 = new TableLayoutPanel();
            lblTheDominator = new Label();
            tableLayoutPanel2 = new TableLayoutPanel();
            btnRed = new Button();
            btnBlue = new Button();
            btnYellow = new Button();
            btnGreen = new Button();
            btnOrange = new Button();
            btnPurple = new Button();
            btnBlack = new Button();
            btnWhite = new Button();
            btnGray = new Button();
            tableLayoutPanel3 = new TableLayoutPanel();
            btnDigit1 = new Button();
            btnDigit4 = new Button();
            btnDigit7 = new Button();
            btnDigit2 = new Button();
            btnDigit5 = new Button();
            btnDigit8 = new Button();
            btnDigit3 = new Button();
            btnDigit6 = new Button();
            btnDigit9 = new Button();
            btnClear = new Button();
            btnExit = new Button();
            tableLayoutPanel1.SuspendLayout();
            tableLayoutPanel2.SuspendLayout();
            tableLayoutPanel3.SuspendLayout();
            SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 3;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.08824F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.5294151F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.38235F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 20F));
            tableLayoutPanel1.Controls.Add(lblTheDominator, 0, 1);
            tableLayoutPanel1.Controls.Add(tableLayoutPanel2, 0, 0);
            tableLayoutPanel1.Controls.Add(tableLayoutPanel3, 0, 2);
            tableLayoutPanel1.Controls.Add(btnClear, 0, 3);
            tableLayoutPanel1.Controls.Add(btnExit, 2, 3);
            tableLayoutPanel1.Location = new Point(28, 40);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 4;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 25.5691776F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 24.1681271F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 25.13135F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 25.13135F));
            tableLayoutPanel1.Size = new Size(346, 430);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // lblTheDominator
            // 
            lblTheDominator.BackColor = Color.White;
            tableLayoutPanel1.SetColumnSpan(lblTheDominator, 3);
            lblTheDominator.Font = new Font("Segoe UI", 28F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTheDominator.Location = new Point(3, 109);
            lblTheDominator.Name = "lblTheDominator";
            lblTheDominator.Size = new Size(340, 103);
            lblTheDominator.TabIndex = 0;
            lblTheDominator.Click += this.label1_Click;
            // 
            // tableLayoutPanel2
            // 
            tableLayoutPanel2.BackColor = Color.White;
            tableLayoutPanel2.ColumnCount = 3;
            tableLayoutPanel1.SetColumnSpan(tableLayoutPanel2, 3);
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            tableLayoutPanel2.Controls.Add(btnRed, 0, 0);
            tableLayoutPanel2.Controls.Add(btnBlue, 0, 1);
            tableLayoutPanel2.Controls.Add(btnYellow, 0, 2);
            tableLayoutPanel2.Controls.Add(btnPurple, 1, 2);
            tableLayoutPanel2.Controls.Add(btnBlack, 2, 0);
            tableLayoutPanel2.Controls.Add(btnWhite, 2, 1);
            tableLayoutPanel2.Controls.Add(btnGray, 2, 2);
            tableLayoutPanel2.Controls.Add(btnOrange, 1, 1);
            tableLayoutPanel2.Controls.Add(btnGreen, 1, 0);
            tableLayoutPanel2.Location = new Point(3, 3);
            tableLayoutPanel2.Name = "tableLayoutPanel2";
            tableLayoutPanel2.RowCount = 3;
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 33.3333321F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 33.3333321F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 33.3333321F));
            tableLayoutPanel2.Size = new Size(340, 103);
            tableLayoutPanel2.TabIndex = 1;
            // 
            // btnRed
            // 
            btnRed.BackColor = Color.Red;
            btnRed.ForeColor = Color.Transparent;
            btnRed.Location = new Point(3, 3);
            btnRed.Name = "btnRed";
            btnRed.Size = new Size(107, 28);
            btnRed.TabIndex = 0;
            btnRed.UseVisualStyleBackColor = false;
            btnRed.Click += this.btnRed_Click;
            // 
            // btnBlue
            // 
            btnBlue.BackColor = Color.Blue;
            btnBlue.Location = new Point(3, 37);
            btnBlue.Name = "btnBlue";
            btnBlue.Size = new Size(107, 28);
            btnBlue.TabIndex = 1;
            btnBlue.UseVisualStyleBackColor = false;
            btnBlue.Click += btnBlue_Click;
            // 
            // btnYellow
            // 
            btnYellow.BackColor = Color.Yellow;
            btnYellow.Location = new Point(3, 71);
            btnYellow.Name = "btnYellow";
            btnYellow.Size = new Size(107, 29);
            btnYellow.TabIndex = 2;
            btnYellow.UseVisualStyleBackColor = false;
            btnYellow.Click += this.btnYellow_Click;
            // 
            // btnGreen
            // 
            btnGreen.BackColor = Color.Lime;
            btnGreen.Location = new Point(116, 3);
            btnGreen.Name = "btnGreen";
            btnGreen.Size = new Size(107, 28);
            btnGreen.TabIndex = 3;
            btnGreen.UseVisualStyleBackColor = false;
            btnGreen.Click += this.btnGreen_Click;
            // 
            // btnOrange
            // 
            btnOrange.BackColor = Color.FromArgb(255, 128, 0);
            btnOrange.Location = new Point(116, 37);
            btnOrange.Name = "btnOrange";
            btnOrange.Size = new Size(107, 28);
            btnOrange.TabIndex = 4;
            btnOrange.UseVisualStyleBackColor = false;
            btnOrange.Click += this.btnOrange_Click;
            // 
            // btnPurple
            // 
            btnPurple.BackColor = Color.DarkOrchid;
            btnPurple.Location = new Point(116, 71);
            btnPurple.Name = "btnPurple";
            btnPurple.Size = new Size(107, 29);
            btnPurple.TabIndex = 5;
            btnPurple.UseVisualStyleBackColor = false;
            btnPurple.Click += this.btnPurple_Click;
            // 
            // btnBlack
            // 
            btnBlack.BackColor = Color.Black;
            btnBlack.Location = new Point(229, 3);
            btnBlack.Name = "btnBlack";
            btnBlack.Size = new Size(108, 28);
            btnBlack.TabIndex = 6;
            btnBlack.UseVisualStyleBackColor = false;
            btnBlack.Click += this.btnBlack_Click;
            // 
            // btnWhite
            // 
            btnWhite.Location = new Point(229, 37);
            btnWhite.Name = "btnWhite";
            btnWhite.Size = new Size(108, 28);
            btnWhite.TabIndex = 7;
            btnWhite.UseVisualStyleBackColor = true;
            btnWhite.Click += this.btnWhite_Click;
            // 
            // btnGray
            // 
            btnGray.BackColor = Color.Gray;
            btnGray.Location = new Point(229, 71);
            btnGray.Name = "btnGray";
            btnGray.Size = new Size(108, 29);
            btnGray.TabIndex = 8;
            btnGray.UseVisualStyleBackColor = false;
            btnGray.Click += this.btnGray_Click;
            // 
            // tableLayoutPanel3
            // 
            tableLayoutPanel3.BackColor = Color.White;
            tableLayoutPanel3.ColumnCount = 3;
            tableLayoutPanel1.SetColumnSpan(tableLayoutPanel3, 3);
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            tableLayoutPanel3.Controls.Add(btnDigit1, 0, 0);
            tableLayoutPanel3.Controls.Add(btnDigit4, 0, 1);
            tableLayoutPanel3.Controls.Add(btnDigit7, 0, 2);
            tableLayoutPanel3.Controls.Add(btnDigit2, 1, 0);
            tableLayoutPanel3.Controls.Add(btnDigit5, 1, 1);
            tableLayoutPanel3.Controls.Add(btnDigit8, 1, 2);
            tableLayoutPanel3.Controls.Add(btnDigit3, 2, 0);
            tableLayoutPanel3.Controls.Add(btnDigit6, 2, 1);
            tableLayoutPanel3.Controls.Add(btnDigit9, 2, 2);
            tableLayoutPanel3.Location = new Point(3, 215);
            tableLayoutPanel3.Name = "tableLayoutPanel3";
            tableLayoutPanel3.RowCount = 3;
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Percent, 33.3333321F));
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Percent, 33.3333321F));
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Percent, 33.3333321F));
            tableLayoutPanel3.Size = new Size(340, 102);
            tableLayoutPanel3.TabIndex = 2;
            // 
            // btnDigit1
            // 
            btnDigit1.Font = new Font("Segoe UI", 6F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnDigit1.Location = new Point(3, 3);
            btnDigit1.Name = "btnDigit1";
            btnDigit1.Size = new Size(107, 27);
            btnDigit1.TabIndex = 0;
            btnDigit1.Text = "1";
            btnDigit1.UseVisualStyleBackColor = V;
            btnDigit1.Click += new System.EventHandler(this.btnDigit1_Click);
            // 
            // btnDigit4
            // 
            btnDigit4.Font = new Font("Segoe UI", 6F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnDigit4.Location = new Point(3, 36);
            btnDigit4.Name = "btnDigit4";
            btnDigit4.Size = new Size(107, 27);
            btnDigit4.TabIndex = 1;
            btnDigit4.Text = "4";
            btnDigit4.UseVisualStyleBackColor = true;
            btnDigit4.Click += new System.EventHandler(this.btnDigit4_Click);
            // 
            // btnDigit7
            // 
            btnDigit7.Font = new Font("Segoe UI", 6F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnDigit7.Location = new Point(3, 69);
            btnDigit7.Name = "btnDigit7";
            btnDigit7.Size = new Size(107, 30);
            btnDigit7.TabIndex = 2;
            btnDigit7.Text = "7";
            btnDigit7.UseVisualStyleBackColor = true;
            btnDigit7.Click += new System.EventHandler(this.btnDigit7_Click);
            // 
            // btnDigit2
            // 
            btnDigit2.Font = new Font("Segoe UI", 6F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnDigit2.Location = new Point(116, 3);
            btnDigit2.Name = "btnDigit2";
            btnDigit2.Size = new Size(107, 27);
            btnDigit2.TabIndex = 3;
            btnDigit2.Text = "2";
            btnDigit2.UseVisualStyleBackColor = true;
            btnDigit2.Click += new System.EventHandler(this.btnDigit2_Click);
            // 
            // btnDigit5
            // 
            btnDigit5.Font = new Font("Segoe UI", 6F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnDigit5.Location = new Point(116, 36);
            btnDigit5.Name = "btnDigit5";
            btnDigit5.Size = new Size(107, 27);
            btnDigit5.TabIndex = 4;
            btnDigit5.Text = "5";
            btnDigit5.UseVisualStyleBackColor = true;
            btnDigit5.Click += new System.EventHandler(this.btnDigit5_Click);
            // 
            // btnDigit8
            // 
            btnDigit8.Font = new Font("Segoe UI", 6F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnDigit8.Location = new Point(116, 69);
            btnDigit8.Name = "btnDigit8";
            btnDigit8.Size = new Size(107, 30);
            btnDigit8.TabIndex = 5;
            btnDigit8.Text = "8";
            btnDigit8.UseVisualStyleBackColor = true;
            btnDigit8.Click += new System.EventHandler(this.btnDigit8_Click);
            // 
            // btnDigit3
            // 
            btnDigit3.Font = new Font("Segoe UI", 6F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnDigit3.Location = new Point(229, 3);
            btnDigit3.Name = "btnDigit3";
            btnDigit3.Size = new Size(108, 27);
            btnDigit3.TabIndex = 6;
            btnDigit3.Text = "3";
            btnDigit3.UseVisualStyleBackColor = true;
            btnDigit3.Click += new System.EventHandler(this.btnDigit3_Click);
            // 
            // btnDigit6
            // 
            btnDigit6.Font = new Font("Segoe UI", 6F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnDigit6.Location = new Point(229, 36);
            btnDigit6.Name = "btnDigit6";
            btnDigit6.Size = new Size(108, 27);
            btnDigit6.TabIndex = 7;
            btnDigit6.Text = "6";
            btnDigit6.UseVisualStyleBackColor = true;
            btnDigit6.Click += new System.EventHandler(this.btnDigit6_Click);
            // 
            // btnDigit9
            // 
            btnDigit9.Font = new Font("Segoe UI", 6F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnDigit9.Location = new Point(229, 69);
            btnDigit9.Name = "btnDigit9";
            btnDigit9.Size = new Size(108, 30);
            btnDigit9.TabIndex = 8;
            btnDigit9.Text = "9";
            btnDigit9.UseVisualStyleBackColor = true;
            btnDigit9.Click += new System.EventHandler(this.btnDigit9_Click);
            // 
            // btnClear
            // 
            btnClear.Font = new Font("Segoe UI", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnClear.Location = new Point(3, 323);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(108, 104);
            btnClear.TabIndex = 3;
            btnClear.Text = "&Clear";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // btnExit
            // 
            btnExit.Font = new Font("Segoe UI", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnExit.Location = new Point(233, 323);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(110, 104);
            btnExit.TabIndex = 4;
            btnExit.Text = "E&xit";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += new System.EventHandler(this.btnClear_Click);
        // 
        // frmDorse
        // 
        AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.DimGray;
            ClientSize = new Size(1206, 733);
            Controls.Add(tableLayoutPanel1);
            Name = "frmDorse";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "lblTheDominator";
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel2.ResumeLayout(false);
            tableLayoutPanel3.ResumeLayout(false);
            ResumeLayout(false);
        }

        private void label1_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        #endregion

        private TableLayoutPanel tableLayoutPanel1;
        private Label lblTheDominator;
        private TableLayoutPanel tableLayoutPanel2;
        private Button btnRed;
        private Button btnBlue;
        private Button btnYellow;
        private Button btnGreen;
        private Button btnOrange;
        private Button btnPurple;
        private Button btnBlack;
        private Button btnWhite;
        private Button btnGray;
        private TableLayoutPanel tableLayoutPanel3;
        private Button btnDigit1;
        private Button btnDigit4;
        private Button btnDigit7;
        private Button btnDigit2;
        private Button btnDigit5;
        private Button btnDigit8;
        private Button btnDigit3;
        private Button btnDigit6;
        private Button btnDigit9;
        private Button btnClear;
        private Button btnExit;
        private EventHandler btnRed_Click;
        private EventHandler button1_Click;
        private TableLayoutPanel TableLayoutPanel3;
        private TableLayoutPanel tableLayoutPanel;

        private void btnBlue_Click(object sender, EventArgs e)
        {
            // This button sets the label background to Blue
            lblTheDominator.BackColor = Color.Blue;
        }

        private void btnYellow_Click(object sender, EventArgs e)
        {
            // This button sets the label background to Yellow
            lblTheDominator.BackColor = Color.Yellow;
        }

        private void btnGreen_Click(object sender, EventArgs e)
        {
            // This button sets the label background to Lime
            lblTheDominator.BackColor = Color.Lime;
        }

        private void btnOrange_Click(object sender, EventArgs e) =>
            // This button sets the label background to Orange
            lblTheDominator.BackColor = Color.Orange;

        private void btnPurple_Click(object sender, EventArgs e)
        {
            // This button sets the label background to Purple
            lblTheDominator.BackColor = Color.DarkOrchid;
        }

        private void btnBlack_Click(object sender, EventArgs e)
        {
            // This button sets the label background to Black
            lblTheDominator.BackColor = Color.Black;
        }

        private void btnWhite_Click(object sender, EventArgs e)
        {
            // This button sets the label background to White
            lblTheDominator.BackColor = Color.White;
        }

        private void btnGray_Click(object sender, EventArgs e)
        {
            // This button sets the label background to Gray
            lblTheDominator.BackColor = Color.Gray;
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            // Close the form/application
            this.Close();
        }

        private void btnDigit1_Click(object sender, EventArgs e)
        {
            lblTheDominator.Text = "1";
        }

        private void btnDigit2_Click(object sender, EventArgs e)
        {
            lblTheDominator.Text = "2";
        }

        private void btnDigit3_Click(object sender, EventArgs e)
        {
            lblTheDominator.Text = "3";
        }

        private void btnDigit4_Click(object sender, EventArgs e)
        {
            lblTheDominator.Text = "4";
        }

        private void btnDigit5_Click(object sender, EventArgs e)
        {
            lblTheDominator.Text = "5";
        }

        private void btnDigit6_Click(object sender, EventArgs e)
        {
            lblTheDominator.Text = "6";
        }

        private void btnDigit7_Click(object sender, EventArgs e)
        {
            lblTheDominator.Text = "7";
        }

        private void btnDigit8_Click(object sender, EventArgs e)
        {
            lblTheDominator.Text = "8";
        }

        private void btnDigit9_Click(object sender, EventArgs e)
        {
            lblTheDominator.Text = "9";
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            lblTheDominator.Text = "";
            lblTheDominator.BackColor = Color.White;
        }
    }
}
