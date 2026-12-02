namespace WinFormsApp1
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
            lblHoTen = new Label();
            label5 = new Label();
            txtHo = new TextBox();
            label6 = new Label();
            txtTen = new TextBox();
            btnHo = new Button();
            btnTen = new Button();
            btnHoTen = new Button();
            btnKetThuc = new Button();
            SuspendLayout();
            // 
            // lblHoTen
            // 
            lblHoTen.AutoSize = true;
            lblHoTen.BackColor = Color.Blue;
            lblHoTen.Font = new Font("Segoe UI", 28F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblHoTen.ForeColor = Color.Lavender;
            lblHoTen.Location = new Point(-1, -6);
            lblHoTen.MaximumSize = new Size(900, 0);
            lblHoTen.MinimumSize = new Size(900, 0);
            lblHoTen.Name = "lblHoTen";
            lblHoTen.Size = new Size(900, 74);
            lblHoTen.TabIndex = 1;
            lblHoTen.Text = " ";
            lblHoTen.DoubleClick += lblHoTen_DoubleClick;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(50, 94);
            label5.Name = "label5";
            label5.Size = new Size(66, 25);
            label5.TabIndex = 2;
            label5.Text = "Ho Lot";
            // 
            // txtHo
            // 
            txtHo.Location = new Point(139, 88);
            txtHo.Name = "txtHo";
            txtHo.Size = new Size(389, 31);
            txtHo.TabIndex = 3;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(50, 148);
            label6.Name = "label6";
            label6.Size = new Size(38, 25);
            label6.TabIndex = 4;
            label6.Text = "Ten";
            // 
            // txtTen
            // 
            txtTen.BackColor = Color.FromArgb(255, 128, 255);
            txtTen.ForeColor = SystemColors.WindowText;
            txtTen.Location = new Point(139, 148);
            txtTen.Name = "txtTen";
            txtTen.Size = new Size(389, 31);
            txtTen.TabIndex = 5;
            // 
            // btnHo
            // 
            btnHo.Location = new Point(71, 233);
            btnHo.Name = "btnHo";
            btnHo.Size = new Size(112, 34);
            btnHo.TabIndex = 6;
            btnHo.Text = "Ho Lot";
            btnHo.UseVisualStyleBackColor = true;
            btnHo.Click += btnHo_Click;
            // 
            // btnTen
            // 
            btnTen.Location = new Point(249, 233);
            btnTen.Name = "btnTen";
            btnTen.Size = new Size(112, 34);
            btnTen.TabIndex = 7;
            btnTen.Text = "Ten";
            btnTen.UseVisualStyleBackColor = true;
            btnTen.Click += btnTen_Click;
            // 
            // btnHoTen
            // 
            btnHoTen.Location = new Point(416, 233);
            btnHoTen.Name = "btnHoTen";
            btnHoTen.Size = new Size(112, 34);
            btnHoTen.TabIndex = 8;
            btnHoTen.Text = "Ho Ten";
            btnHoTen.UseVisualStyleBackColor = true;
            btnHoTen.Click += btnHoTen_Click;
            // 
            // btnKetThuc
            // 
            btnKetThuc.Location = new Point(207, 291);
            btnKetThuc.Name = "btnKetThuc";
            btnKetThuc.Size = new Size(212, 34);
            btnKetThuc.TabIndex = 9;
            btnKetThuc.Text = "Thoat Chuong Trinh";
            btnKetThuc.UseVisualStyleBackColor = true;
            btnKetThuc.Click += btnKetThuc_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(621, 355);
            Controls.Add(btnKetThuc);
            Controls.Add(btnHoTen);
            Controls.Add(btnTen);
            Controls.Add(btnHo);
            Controls.Add(txtTen);
            Controls.Add(label6);
            Controls.Add(txtHo);
            Controls.Add(label5);
            Controls.Add(lblHoTen);
            ForeColor = SystemColors.Highlight;
            Name = "Form1";
            Text = "Form1";
            FormClosing += Form1_FormClosing;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label lblHoTen;
        private Label label5;
        private TextBox txtHo;
        private Label label6;
        private TextBox txtTen;
        private Button btnHo;
        private Button btnTen;
        private Button btnHoTen;
        private Button btnKetThuc;
    }
}
