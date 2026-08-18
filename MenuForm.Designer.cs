namespace WindowsFormsApp393
{
    partial class Login_or_Register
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
            this.button_log_nav = new System.Windows.Forms.Button();
            this.button_register_nav = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Arial Rounded MT Bold", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(156, 64);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(161, 27);
            this.label1.TabIndex = 0;
            this.label1.Text = "Please select";
            // 
            // button_log_nav
            // 
            this.button_log_nav.Location = new System.Drawing.Point(75, 155);
            this.button_log_nav.Name = "button_log_nav";
            this.button_log_nav.Size = new System.Drawing.Size(121, 63);
            this.button_log_nav.TabIndex = 1;
            this.button_log_nav.Text = "Login";
            this.button_log_nav.UseVisualStyleBackColor = true;
            this.button_log_nav.Click += new System.EventHandler(this.button_log_nav_Click);
            // 
            // button_register_nav
            // 
            this.button_register_nav.Location = new System.Drawing.Point(271, 155);
            this.button_register_nav.Name = "button_register_nav";
            this.button_register_nav.Size = new System.Drawing.Size(121, 63);
            this.button_register_nav.TabIndex = 2;
            this.button_register_nav.Text = "Register";
            this.button_register_nav.UseVisualStyleBackColor = true;
            this.button_register_nav.Click += new System.EventHandler(this.button_register_nav_Click_1);
            // 
            // Login_or_Register
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(473, 324);
            this.Controls.Add(this.button_register_nav);
            this.Controls.Add(this.button_log_nav);
            this.Controls.Add(this.label1);
            this.Name = "Login_or_Register";
            this.Text = "1-Login or Register";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button button_log_nav;
        private System.Windows.Forms.Button button_register_nav;
    }
}