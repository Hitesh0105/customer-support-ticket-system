namespace SupportTicket.Desktop
{
    partial class TicketDetailsForm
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
            lblTicketNumber = new Label();
            lblSubject = new Label();
            lblPriority = new Label();
            lblStatus = new Label();
            lblCreatedDate = new Label();
            lblAssignedTo = new Label();
            txtDescription = new TextBox();
            dgvComments = new DataGridView();
            dgvHistory = new DataGridView();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            label9 = new Label();
            cmbAssignTo = new ComboBox();
            btnAssign = new Button();
            cmbStatus = new ComboBox();
            btnUpdateStatus = new Button();
            txtComment = new TextBox();
            btnAddComment = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvComments).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvHistory).BeginInit();
            SuspendLayout();
            // 
            // lblTicketNumber
            // 
            lblTicketNumber.AutoSize = true;
            lblTicketNumber.Location = new Point(123, 9);
            lblTicketNumber.Name = "lblTicketNumber";
            lblTicketNumber.Size = new Size(102, 20);
            lblTicketNumber.TabIndex = 0;
            lblTicketNumber.Text = "TicketNumber";
            // 
            // lblSubject
            // 
            lblSubject.AutoSize = true;
            lblSubject.Location = new Point(95, 42);
            lblSubject.Name = "lblSubject";
            lblSubject.Size = new Size(58, 20);
            lblSubject.TabIndex = 1;
            lblSubject.Text = "Subject";
            // 
            // lblPriority
            // 
            lblPriority.AutoSize = true;
            lblPriority.Location = new Point(97, 76);
            lblPriority.Name = "lblPriority";
            lblPriority.Size = new Size(56, 20);
            lblPriority.TabIndex = 2;
            lblPriority.Text = "Priority";
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(97, 115);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(49, 20);
            lblStatus.TabIndex = 3;
            lblStatus.Text = "Status";
            // 
            // lblCreatedDate
            // 
            lblCreatedDate.AutoSize = true;
            lblCreatedDate.Location = new Point(116, 155);
            lblCreatedDate.Name = "lblCreatedDate";
            lblCreatedDate.Size = new Size(93, 20);
            lblCreatedDate.TabIndex = 4;
            lblCreatedDate.Text = "CreatedDate";
            // 
            // lblAssignedTo
            // 
            lblAssignedTo.AutoSize = true;
            lblAssignedTo.Location = new Point(116, 188);
            lblAssignedTo.Name = "lblAssignedTo";
            lblAssignedTo.Size = new Size(85, 20);
            lblAssignedTo.TabIndex = 5;
            lblAssignedTo.Text = "AssignedTo";
            // 
            // txtDescription
            // 
            txtDescription.Location = new Point(14, 274);
            txtDescription.Multiline = true;
            txtDescription.Name = "txtDescription";
            txtDescription.ReadOnly = true;
            txtDescription.Size = new Size(400, 45);
            txtDescription.TabIndex = 6;
            // 
            // dgvComments
            // 
            dgvComments.AllowUserToAddRows = false;
            dgvComments.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvComments.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvComments.Location = new Point(14, 364);
            dgvComments.Name = "dgvComments";
            dgvComments.ReadOnly = true;
            dgvComments.RowHeadersWidth = 51;
            dgvComments.Size = new Size(766, 64);
            dgvComments.TabIndex = 7;
            dgvComments.CellContentClick += dgvComments_CellContentClick;
            // 
            // dgvHistory
            // 
            dgvHistory.AllowUserToAddRows = false;
            dgvHistory.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvHistory.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvHistory.Location = new Point(12, 491);
            dgvHistory.Name = "dgvHistory";
            dgvHistory.ReadOnly = true;
            dgvHistory.RowHeadersWidth = 51;
            dgvHistory.Size = new Size(768, 123);
            dgvHistory.TabIndex = 8;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(114, 20);
            label1.TabIndex = 9;
            label1.Text = "TicketNumber:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(12, 42);
            label2.Name = "label2";
            label2.Size = new Size(64, 20);
            label2.TabIndex = 10;
            label2.Text = "Subject:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(12, 76);
            label3.Name = "label3";
            label3.Size = new Size(65, 20);
            label3.TabIndex = 11;
            label3.Text = "Priority:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(12, 115);
            label4.Name = "label4";
            label4.Size = new Size(57, 20);
            label4.TabIndex = 12;
            label4.Text = "Status:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(14, 155);
            label5.Name = "label5";
            label5.Size = new Size(100, 20);
            label5.TabIndex = 13;
            label5.Text = "CreatedDate:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(14, 188);
            label6.Name = "label6";
            label6.Size = new Size(94, 20);
            label6.TabIndex = 14;
            label6.Text = "AssignedTo:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(12, 239);
            label7.Name = "label7";
            label7.Size = new Size(89, 20);
            label7.TabIndex = 15;
            label7.Text = "Description";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.Location = new Point(14, 331);
            label8.Name = "label8";
            label8.Size = new Size(85, 20);
            label8.TabIndex = 16;
            label8.Text = "Comments";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label9.Location = new Point(14, 468);
            label9.Name = "label9";
            label9.Size = new Size(105, 20);
            label9.TabIndex = 17;
            label9.Text = "StatusHistory";
            // 
            // cmbAssignTo
            // 
            cmbAssignTo.FormattingEnabled = true;
            cmbAssignTo.Location = new Point(14, 630);
            cmbAssignTo.Name = "cmbAssignTo";
            cmbAssignTo.Size = new Size(151, 28);
            cmbAssignTo.TabIndex = 18;
            // 
            // btnAssign
            // 
            btnAssign.Location = new Point(208, 629);
            btnAssign.Name = "btnAssign";
            btnAssign.Size = new Size(126, 29);
            btnAssign.TabIndex = 19;
            btnAssign.Text = "AssignTicket";
            btnAssign.UseVisualStyleBackColor = true;
            btnAssign.Click += btnAssign_Click;
            // 
            // cmbStatus
            // 
            cmbStatus.FormattingEnabled = true;
            cmbStatus.Location = new Point(12, 697);
            cmbStatus.Name = "cmbStatus";
            cmbStatus.Size = new Size(151, 28);
            cmbStatus.TabIndex = 20;
            // 
            // btnUpdateStatus
            // 
            btnUpdateStatus.Location = new Point(208, 697);
            btnUpdateStatus.Name = "btnUpdateStatus";
            btnUpdateStatus.Size = new Size(126, 29);
            btnUpdateStatus.TabIndex = 21;
            btnUpdateStatus.Text = "UpdateStatus";
            btnUpdateStatus.UseVisualStyleBackColor = true;
            btnUpdateStatus.Click += btnUpdateStatus_Click;
            // 
            // txtComment
            // 
            txtComment.Location = new Point(14, 761);
            txtComment.Multiline = true;
            txtComment.Name = "txtComment";
            txtComment.Size = new Size(151, 60);
            txtComment.TabIndex = 22;
            // 
            // btnAddComment
            // 
            btnAddComment.Location = new Point(208, 770);
            btnAddComment.Name = "btnAddComment";
            btnAddComment.Size = new Size(126, 29);
            btnAddComment.TabIndex = 23;
            btnAddComment.Text = "AddComment";
            btnAddComment.UseVisualStyleBackColor = true;
            btnAddComment.Click += btnAddComment_Click;
            // 
            // TicketDetailsForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1240, 853);
            Controls.Add(btnAddComment);
            Controls.Add(txtComment);
            Controls.Add(btnUpdateStatus);
            Controls.Add(cmbStatus);
            Controls.Add(btnAssign);
            Controls.Add(cmbAssignTo);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(dgvHistory);
            Controls.Add(dgvComments);
            Controls.Add(txtDescription);
            Controls.Add(lblAssignedTo);
            Controls.Add(lblCreatedDate);
            Controls.Add(lblStatus);
            Controls.Add(lblPriority);
            Controls.Add(lblSubject);
            Controls.Add(lblTicketNumber);
            Name = "TicketDetailsForm";
            Text = "TicketDetailsForm";
            Load += TicketDetailsForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvComments).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvHistory).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTicketNumber;
        private Label lblSubject;
        private Label lblPriority;
        private Label lblStatus;
        private Label lblCreatedDate;
        private Label lblAssignedTo;
        private TextBox txtDescription;
        private DataGridView dgvComments;
        private DataGridView dgvHistory;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private Label label9;
        private ComboBox cmbAssignTo;
        private Button btnAssign;
        private ComboBox cmbStatus;
        private Button btnUpdateStatus;
        private TextBox txtComment;
        private Button btnAddComment;
    }
}