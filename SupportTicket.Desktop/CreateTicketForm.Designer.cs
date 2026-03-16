namespace SupportTicket.Desktop
{
    partial class CreateTicketForm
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
            lblSubject = new Label();
            txtSubject = new TextBox();
            lblDescription = new Label();
            txtDescription = new TextBox();
            lblPriority = new Label();
            cmbPriority = new ComboBox();
            btnSubmit = new Button();
            SuspendLayout();
            // 
            // lblSubject
            // 
            lblSubject.AutoSize = true;
            lblSubject.Location = new Point(12, 21);
            lblSubject.Name = "lblSubject";
            lblSubject.Size = new Size(58, 20);
            lblSubject.TabIndex = 0;
            lblSubject.Text = "Subject";
            // 
            // txtSubject
            // 
            txtSubject.Location = new Point(102, 21);
            txtSubject.Name = "txtSubject";
            txtSubject.Size = new Size(125, 27);
            txtSubject.TabIndex = 1;
            txtSubject.TextChanged += txtSubject_TextChanged;
            // 
            // lblDescription
            // 
            lblDescription.AutoSize = true;
            lblDescription.Location = new Point(12, 63);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(85, 20);
            lblDescription.TabIndex = 2;
            lblDescription.Text = "Description";
            // 
            // txtDescription
            // 
            txtDescription.Location = new Point(102, 60);
            txtDescription.Name = "txtDescription";
            txtDescription.Size = new Size(125, 27);
            txtDescription.TabIndex = 3;
            // 
            // lblPriority
            // 
            lblPriority.AutoSize = true;
            lblPriority.Location = new Point(12, 106);
            lblPriority.Name = "lblPriority";
            lblPriority.Size = new Size(56, 20);
            lblPriority.TabIndex = 4;
            lblPriority.Text = "Priority";
            // 
            // cmbPriority
            // 
            cmbPriority.FormattingEnabled = true;
            cmbPriority.Location = new Point(102, 104);
            cmbPriority.Name = "cmbPriority";
            cmbPriority.Size = new Size(151, 28);
            cmbPriority.TabIndex = 5;
            // 
            // btnSubmit
            // 
            btnSubmit.Location = new Point(102, 153);
            btnSubmit.Name = "btnSubmit";
            btnSubmit.Size = new Size(94, 29);
            btnSubmit.TabIndex = 6;
            btnSubmit.Text = "Submit";
            btnSubmit.UseVisualStyleBackColor = true;
            btnSubmit.Click += btnSubmit_Click;
            // 
            // CreateTicketForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnSubmit);
            Controls.Add(cmbPriority);
            Controls.Add(lblPriority);
            Controls.Add(txtDescription);
            Controls.Add(lblDescription);
            Controls.Add(txtSubject);
            Controls.Add(lblSubject);
            Name = "CreateTicketForm";
            Text = "CreateTicketForm";
            Load += CreateTicketForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblSubject;
        private TextBox txtSubject;
        private Label lblDescription;
        private TextBox txtDescription;
        private Label lblPriority;
        private ComboBox cmbPriority;
        private Button btnSubmit;
    }
}