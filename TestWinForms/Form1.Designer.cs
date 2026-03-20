namespace TestWinForms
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
            txtTemperatura = new TextBox();
            btnTemperatura = new Button();
            lblTemperatura = new Label();
            btnMenu = new Button();
            SuspendLayout();
            // 
            // txtTemperatura
            // 
            txtTemperatura.Location = new Point(324, 143);
            txtTemperatura.Name = "txtTemperatura";
            txtTemperatura.PlaceholderText = "Temperatura";
            txtTemperatura.Size = new Size(125, 27);
            txtTemperatura.TabIndex = 0;
            txtTemperatura.Text = "Temperatura";
            // 
            // btnTemperatura
            // 
            btnTemperatura.Location = new Point(289, 197);
            btnTemperatura.Name = "btnTemperatura";
            btnTemperatura.Size = new Size(190, 29);
            btnTemperatura.TabIndex = 1;
            btnTemperatura.Text = "Introducir temperatura";
            btnTemperatura.UseVisualStyleBackColor = true;
            btnTemperatura.Click += btnTemperatura_Click;
            // 
            // lblTemperatura
            // 
            lblTemperatura.AutoSize = true;
            lblTemperatura.Location = new Point(324, 295);
            lblTemperatura.Name = "lblTemperatura";
            lblTemperatura.Size = new Size(110, 20);
            lblTemperatura.TabIndex = 2;
            lblTemperatura.Text = "lblTemperatura";
            lblTemperatura.Click += label1_Click;
            // 
            // btnMenu
            // 
            btnMenu.BackColor = Color.FloralWhite;
            btnMenu.Location = new Point(34, 393);
            btnMenu.Name = "btnMenu";
            btnMenu.Size = new Size(94, 29);
            btnMenu.TabIndex = 3;
            btnMenu.Text = "Menú";
            btnMenu.UseVisualStyleBackColor = false;
            btnMenu.Click += button1_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Moccasin;
            ClientSize = new Size(800, 450);
            Controls.Add(btnMenu);
            Controls.Add(lblTemperatura);
            Controls.Add(btnTemperatura);
            Controls.Add(txtTemperatura);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtTemperatura;
        private Button btnTemperatura;
        private Label lblTemperatura;
        private Button btnMenu;
    }
}
