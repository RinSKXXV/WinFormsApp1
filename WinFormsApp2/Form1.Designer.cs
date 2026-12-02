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
            LVsp = new ListView();
            lastname = new ColumnHeader();
            firstname = new ColumnHeader();
            phone = new ColumnHeader();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            txtHo = new TextBox();
            txtTen = new TextBox();
            txtSDT = new TextBox();
            button1 = new Button();
            button2 = new Button();
            btnDelete = new Button();
            SuspendLayout();
            // 
            // LVsp
            // 
            LVsp.Columns.AddRange(new ColumnHeader[] { lastname, firstname, phone });
            LVsp.Location = new Point(11, 21);
            LVsp.Name = "LVsp";
            LVsp.Size = new Size(400, 351);
            LVsp.TabIndex = 0;
            LVsp.UseCompatibleStateImageBehavior = false;
            LVsp.View = View.Details;
            LVsp.SelectedIndexChanged += LVsp_SelectedIndexChanged;
            // 
            // lastname
            // 
            lastname.Text = "lastname";
            lastname.Width = 100;
            // 
            // firstname
            // 
            firstname.Text = "firstname";
            firstname.Width = 100;
            // 
            // phone
            // 
            phone.Text = "phone";
            phone.Width = 200;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(450, 21);
            label1.Name = "label1";
            label1.Size = new Size(86, 25);
            label1.TabIndex = 1;
            label1.Text = "firstname";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(450, 112);
            label2.Name = "label2";
            label2.Size = new Size(83, 25);
            label2.TabIndex = 2;
            label2.Text = "lastname";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(450, 205);
            label3.Name = "label3";
            label3.Size = new Size(63, 25);
            label3.TabIndex = 3;
            label3.Text = "phone";
            // 
            // txtHo
            // 
            txtHo.Location = new Point(450, 49);
            txtHo.Name = "txtHo";
            txtHo.Size = new Size(254, 31);
            txtHo.TabIndex = 4;
            // 
            // txtTen
            // 
            txtTen.Location = new Point(450, 140);
            txtTen.Name = "txtTen";
            txtTen.Size = new Size(254, 31);
            txtTen.TabIndex = 5;
            // 
            // txtSDT
            // 
            txtSDT.Location = new Point(450, 233);
            txtSDT.Name = "txtSDT";
            txtSDT.Size = new Size(254, 31);
            txtSDT.TabIndex = 6;
            // 
            // button1
            // 
            button1.Location = new Point(450, 317);
            button1.Name = "button1";
            button1.Size = new Size(79, 34);
            button1.TabIndex = 7;
            button1.Text = "add";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.Location = new Point(535, 317);
            button2.Name = "button2";
            button2.Size = new Size(79, 34);
            button2.TabIndex = 8;
            button2.Text = "fix";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(620, 317);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(79, 34);
            btnDelete.TabIndex = 9;
            btnDelete.Text = "del";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnDelete);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(txtSDT);
            Controls.Add(txtTen);
            Controls.Add(txtHo);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(LVsp);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListView LVsp;
        private ColumnHeader lastname;
        private ColumnHeader firstname;
        private ColumnHeader phone;
        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox txtHo;
        private TextBox txtTen;
        private TextBox txtSDT;
        private Button button1;
        private Button button2;
        private Button btnDelete;
    }
}
