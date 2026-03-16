namespace SupportTicket.Desktop
{
    partial class TicketListForm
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
            dgvTickets = new DataGridView();
            btnRefresh = new Button();
            btnViewDetails = new Button();
            btnCreateTicket = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvTickets).BeginInit();
            SuspendLayout();
            // 
            // dgvTickets
            // 
            dgvTickets.AllowUserToAddRows = false;
            dgvTickets.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTickets.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTickets.Dock = DockStyle.Top;
            dgvTickets.Location = new Point(0, 0);
            dgvTickets.Name = "dgvTickets";
            dgvTickets.ReadOnly = true;
            dgvTickets.RowHeadersWidth = 51;
            dgvTickets.Size = new Size(800, 188);
            dgvTickets.TabIndex = 0;
            dgvTickets.CellContentClick += dgvTickets_CellContentClick;
            // 
            // btnRefresh
            // 
            btnRefresh.Location = new Point(12, 215);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(94, 29);
            btnRefresh.TabIndex = 1;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // btnViewDetails
            // 
            btnViewDetails.Location = new Point(133, 215);
            btnViewDetails.Name = "btnViewDetails";
            btnViewDetails.RightToLeft = RightToLeft.No;
            btnViewDetails.Size = new Size(94, 29);
            btnViewDetails.TabIndex = 2;
            btnViewDetails.Text = "ViewDetails";
            btnViewDetails.UseVisualStyleBackColor = true;
            btnViewDetails.Click += btnViewDetails_Click;
            // 
            // btnCreateTicket
            // 
            btnCreateTicket.Location = new Point(248, 215);
            btnCreateTicket.Name = "btnCreateTicket";
            btnCreateTicket.Size = new Size(131, 29);
            btnCreateTicket.TabIndex = 3;
            btnCreateTicket.Text = "CreateTicket";
            btnCreateTicket.UseVisualStyleBackColor = true;
            btnCreateTicket.Click += btnCreateTicket_Click;
            // 
            // TicketListForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnCreateTicket);
            Controls.Add(btnViewDetails);
            Controls.Add(btnRefresh);
            Controls.Add(dgvTickets);
            Name = "TicketListForm";
            Text = "TicketListForm";
            Load += TicketListForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvTickets).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvTickets;
        private Button btnRefresh;
        private Button btnViewDetails;
        private Button btnCreateTicket;
    }
}