namespace ECSWorkflow
{
    partial class Form4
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
            this.ecs = new System.Windows.Forms.Button();
            this.cis = new System.Windows.Forms.Button();
            this.project = new System.Windows.Forms.Button();
            this.reports = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // ecs
            // 
            this.ecs.BackColor = System.Drawing.Color.Purple;
            this.ecs.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ecs.ForeColor = System.Drawing.Color.White;
            this.ecs.Location = new System.Drawing.Point(475, 173);
            this.ecs.Name = "ecs";
            this.ecs.Size = new System.Drawing.Size(318, 131);
            this.ecs.TabIndex = 0;
            this.ecs.Text = "ECS";
            this.ecs.UseVisualStyleBackColor = false;
            this.ecs.Click += new System.EventHandler(this.ecs_Click);
            // 
            // cis
            // 
            this.cis.BackColor = System.Drawing.Color.Purple;
            this.cis.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cis.ForeColor = System.Drawing.Color.White;
            this.cis.Location = new System.Drawing.Point(789, 173);
            this.cis.Name = "cis";
            this.cis.Size = new System.Drawing.Size(318, 131);
            this.cis.TabIndex = 1;
            this.cis.Text = "CIS";
            this.cis.UseVisualStyleBackColor = false;
            this.cis.Click += new System.EventHandler(this.cis_Click);
            // 
            // project
            // 
            this.project.BackColor = System.Drawing.Color.Purple;
            this.project.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.project.ForeColor = System.Drawing.Color.White;
            this.project.Location = new System.Drawing.Point(475, 301);
            this.project.Name = "project";
            this.project.Size = new System.Drawing.Size(318, 131);
            this.project.TabIndex = 2;
            this.project.Text = "Project";
            this.project.UseVisualStyleBackColor = false;
            this.project.Click += new System.EventHandler(this.project_Click);
            // 
            // reports
            // 
            this.reports.BackColor = System.Drawing.Color.Purple;
            this.reports.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.reports.ForeColor = System.Drawing.Color.White;
            this.reports.Location = new System.Drawing.Point(789, 301);
            this.reports.Name = "reports";
            this.reports.Size = new System.Drawing.Size(318, 131);
            this.reports.TabIndex = 3;
            this.reports.Text = "Reports";
            this.reports.UseVisualStyleBackColor = false;
            this.reports.Click += new System.EventHandler(this.reports_Click);
            // 
            // Form4
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(1763, 723);
            this.Controls.Add(this.reports);
            this.Controls.Add(this.project);
            this.Controls.Add(this.cis);
            this.Controls.Add(this.ecs);
            this.Name = "Form4";
            this.Text = "Home Page";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.Form4_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button ecs;
        private System.Windows.Forms.Button cis;
        private System.Windows.Forms.Button project;
        private System.Windows.Forms.Button reports;
    }
}