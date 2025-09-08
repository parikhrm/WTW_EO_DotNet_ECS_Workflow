namespace ECSWorkflow
{
    partial class Form5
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
            this.button2 = new System.Windows.Forms.Button();
            this.button4 = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.excelsheetname = new System.Windows.Forms.TextBox();
            this.excelfilepath = new System.Windows.Forms.TextBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.button1 = new System.Windows.Forms.Button();
            this.reset = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.txtProjectType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtAssociateName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtRequestedDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtRequestedDateIST = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtOriginalRequestorEmailAddress = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtECSAdminTeamEmailAddress = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtGCIDCISID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtCompanyName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtRequestID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtAttribute = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtQueryRaisedDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtQueryResolvedDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtApprovalRaisedDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtApprovalReceivedDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtECSApproverName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtUIBulkChange = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtCompletionDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtNoOfRequests = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtComments = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.button8 = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.Color.Purple;
            this.button2.ForeColor = System.Drawing.Color.White;
            this.button2.Location = new System.Drawing.Point(21, 12);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(117, 35);
            this.button2.TabIndex = 6;
            this.button2.Text = "Home Page";
            this.button2.UseVisualStyleBackColor = false;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // button4
            // 
            this.button4.Location = new System.Drawing.Point(180, 35);
            this.button4.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(123, 32);
            this.button4.TabIndex = 20;
            this.button4.Text = "Select File";
            this.button4.UseVisualStyleBackColor = true;
            this.button4.Click += new System.EventHandler(this.button4_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(842, 35);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(124, 20);
            this.label2.TabIndex = 22;
            this.label2.Text = "Excel Tab Name";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(512, 10);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(113, 20);
            this.label1.TabIndex = 24;
            this.label1.Text = "Excel File Path";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // excelsheetname
            // 
            this.excelsheetname.Location = new System.Drawing.Point(1015, 35);
            this.excelsheetname.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.excelsheetname.Name = "excelsheetname";
            this.excelsheetname.Size = new System.Drawing.Size(224, 26);
            this.excelsheetname.TabIndex = 23;
            this.excelsheetname.TextChanged += new System.EventHandler(this.excelsheetname_TextChanged);
            // 
            // excelfilepath
            // 
            this.excelfilepath.Location = new System.Drawing.Point(360, 35);
            this.excelfilepath.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.excelfilepath.Name = "excelfilepath";
            this.excelfilepath.Size = new System.Drawing.Size(414, 26);
            this.excelfilepath.TabIndex = 21;
            this.excelfilepath.TextChanged += new System.EventHandler(this.excelfilepath_TextChanged);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.button1);
            this.groupBox1.Controls.Add(this.reset);
            this.groupBox1.Controls.Add(this.button3);
            this.groupBox1.Location = new System.Drawing.Point(495, 81);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.groupBox1.Size = new System.Drawing.Size(664, 108);
            this.groupBox1.TabIndex = 25;
            this.groupBox1.TabStop = false;
            // 
            // button1
            // 
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.Location = new System.Drawing.Point(7, 25);
            this.button1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(172, 58);
            this.button1.TabIndex = 0;
            this.button1.Text = "Load the records below";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // reset
            // 
            this.reset.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.reset.Location = new System.Drawing.Point(416, 25);
            this.reset.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.reset.Name = "reset";
            this.reset.Size = new System.Drawing.Size(195, 58);
            this.reset.TabIndex = 2;
            this.reset.Text = "Reset";
            this.reset.UseVisualStyleBackColor = true;
            this.reset.Click += new System.EventHandler(this.reset_Click);
            // 
            // button3
            // 
            this.button3.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button3.Location = new System.Drawing.Point(199, 25);
            this.button3.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(195, 58);
            this.button3.TabIndex = 1;
            this.button3.Text = "Upload Final";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.txtProjectType,
            this.txtAssociateName,
            this.txtRequestedDate,
            this.txtRequestedDateIST,
            this.txtOriginalRequestorEmailAddress,
            this.txtECSAdminTeamEmailAddress,
            this.txtGCIDCISID,
            this.txtCompanyName,
            this.txtRequestID,
            this.txtAttribute,
            this.txtQueryRaisedDate,
            this.txtQueryResolvedDate,
            this.txtApprovalRaisedDate,
            this.txtApprovalReceivedDate,
            this.txtStatus,
            this.txtECSApproverName,
            this.txtUIBulkChange,
            this.txtCompletionDate,
            this.txtNoOfRequests,
            this.txtComments});
            this.dataGridView1.Location = new System.Drawing.Point(21, 235);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.RowTemplate.Height = 28;
            this.dataGridView1.Size = new System.Drawing.Size(1773, 705);
            this.dataGridView1.TabIndex = 26;
            // 
            // txtProjectType
            // 
            this.txtProjectType.DataPropertyName = "ProjectType";
            this.txtProjectType.HeaderText = "ProjectType";
            this.txtProjectType.Name = "txtProjectType";
            this.txtProjectType.ReadOnly = true;
            // 
            // txtAssociateName
            // 
            this.txtAssociateName.DataPropertyName = "AssociateName";
            this.txtAssociateName.HeaderText = "AssociateName";
            this.txtAssociateName.Name = "txtAssociateName";
            this.txtAssociateName.ReadOnly = true;
            // 
            // txtRequestedDate
            // 
            this.txtRequestedDate.DataPropertyName = "RequestedDate";
            this.txtRequestedDate.HeaderText = "RequestedDate";
            this.txtRequestedDate.Name = "txtRequestedDate";
            this.txtRequestedDate.ReadOnly = true;
            // 
            // txtRequestedDateIST
            // 
            this.txtRequestedDateIST.DataPropertyName = "RequestedDateIST_NotToBeUpdatedByECS";
            this.txtRequestedDateIST.HeaderText = "RequestedDateIST";
            this.txtRequestedDateIST.Name = "txtRequestedDateIST";
            this.txtRequestedDateIST.ReadOnly = true;
            // 
            // txtOriginalRequestorEmailAddress
            // 
            this.txtOriginalRequestorEmailAddress.DataPropertyName = "OriginalRequestorEmailAddress";
            this.txtOriginalRequestorEmailAddress.HeaderText = "OriginalRequestorEmailAddress";
            this.txtOriginalRequestorEmailAddress.Name = "txtOriginalRequestorEmailAddress";
            this.txtOriginalRequestorEmailAddress.ReadOnly = true;
            // 
            // txtECSAdminTeamEmailAddress
            // 
            this.txtECSAdminTeamEmailAddress.DataPropertyName = "ECSAdminTeamEmailAddress";
            this.txtECSAdminTeamEmailAddress.HeaderText = "ECSAdminTeamEmailAddress";
            this.txtECSAdminTeamEmailAddress.Name = "txtECSAdminTeamEmailAddress";
            this.txtECSAdminTeamEmailAddress.ReadOnly = true;
            // 
            // txtGCIDCISID
            // 
            this.txtGCIDCISID.DataPropertyName = "GCIDCISID";
            this.txtGCIDCISID.HeaderText = "GCIDCISID";
            this.txtGCIDCISID.Name = "txtGCIDCISID";
            this.txtGCIDCISID.ReadOnly = true;
            // 
            // txtCompanyName
            // 
            this.txtCompanyName.DataPropertyName = "CompanyName";
            this.txtCompanyName.HeaderText = "CompanyName";
            this.txtCompanyName.Name = "txtCompanyName";
            this.txtCompanyName.ReadOnly = true;
            // 
            // txtRequestID
            // 
            this.txtRequestID.DataPropertyName = "RequestID";
            this.txtRequestID.HeaderText = "RequestID";
            this.txtRequestID.Name = "txtRequestID";
            this.txtRequestID.ReadOnly = true;
            // 
            // txtAttribute
            // 
            this.txtAttribute.DataPropertyName = "Attribute";
            this.txtAttribute.HeaderText = "Attribute";
            this.txtAttribute.Name = "txtAttribute";
            this.txtAttribute.ReadOnly = true;
            // 
            // txtQueryRaisedDate
            // 
            this.txtQueryRaisedDate.DataPropertyName = "QueryRaisedDate";
            this.txtQueryRaisedDate.HeaderText = "QueryRaisedDate";
            this.txtQueryRaisedDate.Name = "txtQueryRaisedDate";
            this.txtQueryRaisedDate.ReadOnly = true;
            // 
            // txtQueryResolvedDate
            // 
            this.txtQueryResolvedDate.DataPropertyName = "QueryResolvedDate";
            this.txtQueryResolvedDate.HeaderText = "QueryResolvedDate";
            this.txtQueryResolvedDate.Name = "txtQueryResolvedDate";
            this.txtQueryResolvedDate.ReadOnly = true;
            // 
            // txtApprovalRaisedDate
            // 
            this.txtApprovalRaisedDate.DataPropertyName = "ApprovalRaisedDate";
            this.txtApprovalRaisedDate.HeaderText = "ApprovalRaisedDate";
            this.txtApprovalRaisedDate.Name = "txtApprovalRaisedDate";
            this.txtApprovalRaisedDate.ReadOnly = true;
            // 
            // txtApprovalReceivedDate
            // 
            this.txtApprovalReceivedDate.DataPropertyName = "ApprovalReceivedDate";
            this.txtApprovalReceivedDate.HeaderText = "ApprovalReceivedDate";
            this.txtApprovalReceivedDate.Name = "txtApprovalReceivedDate";
            this.txtApprovalReceivedDate.ReadOnly = true;
            // 
            // txtStatus
            // 
            this.txtStatus.DataPropertyName = "Status";
            this.txtStatus.HeaderText = "Status";
            this.txtStatus.Name = "txtStatus";
            this.txtStatus.ReadOnly = true;
            // 
            // txtECSApproverName
            // 
            this.txtECSApproverName.DataPropertyName = "ECSApproverName";
            this.txtECSApproverName.HeaderText = "ECSApproverName";
            this.txtECSApproverName.Name = "txtECSApproverName";
            this.txtECSApproverName.ReadOnly = true;
            // 
            // txtUIBulkChange
            // 
            this.txtUIBulkChange.DataPropertyName = "UIBulkChange";
            this.txtUIBulkChange.HeaderText = "UIBulkChange";
            this.txtUIBulkChange.Name = "txtUIBulkChange";
            this.txtUIBulkChange.ReadOnly = true;
            // 
            // txtCompletionDate
            // 
            this.txtCompletionDate.DataPropertyName = "CompletionDate";
            this.txtCompletionDate.HeaderText = "CompletionDate";
            this.txtCompletionDate.Name = "txtCompletionDate";
            this.txtCompletionDate.ReadOnly = true;
            // 
            // txtNoOfRequests
            // 
            this.txtNoOfRequests.DataPropertyName = "NoOfRequests";
            this.txtNoOfRequests.HeaderText = "NoOfRequests";
            this.txtNoOfRequests.Name = "txtNoOfRequests";
            this.txtNoOfRequests.ReadOnly = true;
            // 
            // txtComments
            // 
            this.txtComments.DataPropertyName = "Comments";
            this.txtComments.HeaderText = "Comments";
            this.txtComments.Name = "txtComments";
            this.txtComments.ReadOnly = true;
            // 
            // button8
            // 
            this.button8.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.button8.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button8.Location = new System.Drawing.Point(21, 81);
            this.button8.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button8.Name = "button8";
            this.button8.Size = new System.Drawing.Size(356, 66);
            this.button8.TabIndex = 131;
            this.button8.Text = "Click here to download the template";
            this.button8.UseVisualStyleBackColor = false;
            this.button8.Click += new System.EventHandler(this.button8_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label3.Location = new System.Drawing.Point(21, 160);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(453, 62);
            this.label3.TabIndex = 132;
            this.label3.Text = "Update dates in \'dd/mm/yyyy hh:mm\' format in the template file.\r\nRemove single qu" +
    "otes (\') from the data (all the columns).\r\nRemove commas (,) from the data (all " +
    "the columns).";
            // 
            // Form5
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(1825, 962);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.button8);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.button4);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.excelsheetname);
            this.Controls.Add(this.excelfilepath);
            this.Controls.Add(this.button2);
            this.Name = "Form5";
            this.Text = "Bulk Upload";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.Form5_Load);
            this.groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox excelsheetname;
        private System.Windows.Forms.TextBox excelfilepath;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button reset;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button button8;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DataGridViewTextBoxColumn txtProjectType;
        private System.Windows.Forms.DataGridViewTextBoxColumn txtAssociateName;
        private System.Windows.Forms.DataGridViewTextBoxColumn txtRequestedDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn txtRequestedDateIST;
        private System.Windows.Forms.DataGridViewTextBoxColumn txtOriginalRequestorEmailAddress;
        private System.Windows.Forms.DataGridViewTextBoxColumn txtECSAdminTeamEmailAddress;
        private System.Windows.Forms.DataGridViewTextBoxColumn txtGCIDCISID;
        private System.Windows.Forms.DataGridViewTextBoxColumn txtCompanyName;
        private System.Windows.Forms.DataGridViewTextBoxColumn txtRequestID;
        private System.Windows.Forms.DataGridViewTextBoxColumn txtAttribute;
        private System.Windows.Forms.DataGridViewTextBoxColumn txtQueryRaisedDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn txtQueryResolvedDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn txtApprovalRaisedDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn txtApprovalReceivedDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn txtStatus;
        private System.Windows.Forms.DataGridViewTextBoxColumn txtECSApproverName;
        private System.Windows.Forms.DataGridViewTextBoxColumn txtUIBulkChange;
        private System.Windows.Forms.DataGridViewTextBoxColumn txtCompletionDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn txtNoOfRequests;
        private System.Windows.Forms.DataGridViewTextBoxColumn txtComments;
    }
}