namespace potter
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.btnNewProject = new System.Windows.Forms.Button();
            this.btnOpenProject = new System.Windows.Forms.Button();
            this.listProjects = new System.Windows.Forms.ListBox();
            this.panelSidebar = new System.Windows.Forms.Panel();
            this.btnDelProject = new System.Windows.Forms.Button();
            this.pictureBoxLogo = new System.Windows.Forms.PictureBox();
            this.labelTitle = new System.Windows.Forms.Label();
            this.panelMain = new System.Windows.Forms.Panel();
            this.panelSidebar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxLogo)).BeginInit();
            this.panelMain.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnNewProject
            // 
            this.btnNewProject.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(114)))), ((int)(((byte)(196)))));
            this.btnNewProject.FlatAppearance.BorderSize = 0;
            this.btnNewProject.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNewProject.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnNewProject.ForeColor = System.Drawing.Color.White;
            this.btnNewProject.Location = new System.Drawing.Point(15, 120);
            this.btnNewProject.Name = "btnNewProject";
            this.btnNewProject.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.btnNewProject.Size = new System.Drawing.Size(200, 45);
            this.btnNewProject.TabIndex = 0;
            this.btnNewProject.Text = "  Новый проект";
            this.btnNewProject.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnNewProject.UseVisualStyleBackColor = false;
            this.btnNewProject.Click += new System.EventHandler(this.btnNewProject_Click);
            this.btnNewProject.MouseEnter += new System.EventHandler(this.Button_MouseEnter);
            this.btnNewProject.MouseLeave += new System.EventHandler(this.Button_MouseLeave);
            // 
            // btnOpenProject
            // 
            this.btnOpenProject.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(114)))), ((int)(((byte)(196)))));
            this.btnOpenProject.FlatAppearance.BorderSize = 0;
            this.btnOpenProject.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOpenProject.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnOpenProject.ForeColor = System.Drawing.Color.White;
            this.btnOpenProject.Location = new System.Drawing.Point(15, 180);
            this.btnOpenProject.Name = "btnOpenProject";
            this.btnOpenProject.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.btnOpenProject.Size = new System.Drawing.Size(200, 45);
            this.btnOpenProject.TabIndex = 1;
            this.btnOpenProject.Text = "  Открыть проект";
            this.btnOpenProject.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnOpenProject.UseVisualStyleBackColor = false;
            this.btnOpenProject.Click += new System.EventHandler(this.btnOpenProject_Click);
            this.btnOpenProject.MouseEnter += new System.EventHandler(this.Button_MouseEnter);
            this.btnOpenProject.MouseLeave += new System.EventHandler(this.Button_MouseLeave);
            // 
            // listProjects
            // 
            this.listProjects.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.listProjects.BackColor = System.Drawing.Color.White;
            this.listProjects.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.listProjects.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.listProjects.FormattingEnabled = true;
            this.listProjects.ItemHeight = 17;
            this.listProjects.Location = new System.Drawing.Point(20, 20);
            this.listProjects.Name = "listProjects";
            this.listProjects.Size = new System.Drawing.Size(520, 391);
            this.listProjects.TabIndex = 2;
            // 
            // panelSidebar
            // 
            this.panelSidebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(66)))), ((int)(((byte)(91)))));
            this.panelSidebar.Controls.Add(this.btnDelProject);
            this.panelSidebar.Controls.Add(this.pictureBoxLogo);
            this.panelSidebar.Controls.Add(this.labelTitle);
            this.panelSidebar.Controls.Add(this.btnNewProject);
            this.panelSidebar.Controls.Add(this.btnOpenProject);
            this.panelSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelSidebar.Location = new System.Drawing.Point(0, 0);
            this.panelSidebar.Name = "panelSidebar";
            this.panelSidebar.Size = new System.Drawing.Size(230, 500);
            this.panelSidebar.TabIndex = 3;
            // 
            // btnDelProject
            // 
            this.btnDelProject.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(114)))), ((int)(((byte)(196)))));
            this.btnDelProject.FlatAppearance.BorderSize = 0;
            this.btnDelProject.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDelProject.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnDelProject.ForeColor = System.Drawing.Color.White;
            this.btnDelProject.Location = new System.Drawing.Point(15, 242);
            this.btnDelProject.Name = "btnDelProject";
            this.btnDelProject.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.btnDelProject.Size = new System.Drawing.Size(200, 45);
            this.btnDelProject.TabIndex = 4;
            this.btnDelProject.Text = "  Удалить проект";
            this.btnDelProject.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnDelProject.UseVisualStyleBackColor = false;
            this.btnDelProject.Click += new System.EventHandler(this.btnDelProject_Click);
            // 
            // pictureBoxLogo
            // 
            this.pictureBoxLogo.Image = global::potter.Properties.Resources.logo;
            this.pictureBoxLogo.Location = new System.Drawing.Point(15, 40);
            this.pictureBoxLogo.Name = "pictureBoxLogo";
            this.pictureBoxLogo.Size = new System.Drawing.Size(40, 40);
            this.pictureBoxLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBoxLogo.TabIndex = 0;
            this.pictureBoxLogo.TabStop = false;
            // 
            // labelTitle
            // 
            this.labelTitle.AutoSize = true;
            this.labelTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 14F, System.Drawing.FontStyle.Bold);
            this.labelTitle.ForeColor = System.Drawing.Color.White;
            this.labelTitle.Location = new System.Drawing.Point(60, 50);
            this.labelTitle.Name = "labelTitle";
            this.labelTitle.Size = new System.Drawing.Size(115, 50);
            this.labelTitle.TabIndex = 3;
            this.labelTitle.Text = "Помощник \r\nписателя";
            // 
            // panelMain
            // 
            this.panelMain.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panelMain.BackColor = System.Drawing.Color.White;
            this.panelMain.Controls.Add(this.listProjects);
            this.panelMain.Location = new System.Drawing.Point(230, 0);
            this.panelMain.Name = "panelMain";
            this.panelMain.Padding = new System.Windows.Forms.Padding(20);
            this.panelMain.Size = new System.Drawing.Size(570, 500);
            this.panelMain.TabIndex = 4;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(244)))), ((int)(((byte)(247)))));
            this.ClientSize = new System.Drawing.Size(800, 500);
            this.Controls.Add(this.panelMain);
            this.Controls.Add(this.panelSidebar);
            this.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.MinimumSize = new System.Drawing.Size(816, 539);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Помощник писателя";
            this.Load += new System.EventHandler(this.Form1_Load_1);
            this.panelSidebar.ResumeLayout(false);
            this.panelSidebar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxLogo)).EndInit();
            this.panelMain.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnNewProject;
        private System.Windows.Forms.Button btnOpenProject;
        private System.Windows.Forms.ListBox listProjects;
        private System.Windows.Forms.Panel panelSidebar;
        private System.Windows.Forms.Panel panelMain;
        private System.Windows.Forms.Label labelTitle;
        private System.Windows.Forms.PictureBox pictureBoxLogo;
        private System.Windows.Forms.Button btnDelProject;
    }
}
