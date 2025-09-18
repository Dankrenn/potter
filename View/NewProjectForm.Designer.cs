using System.Drawing;
using System.Windows.Forms;
using System;

namespace potter
{
    partial class NewProjectForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblGenre;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.TextBox txtTitle;
        private System.Windows.Forms.TextBox txtGenre;
        private System.Windows.Forms.TextBox txtDescription;
        private System.Windows.Forms.Button btnCreate;
        private System.Windows.Forms.Button btnBack;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTitle = new Label();
            this.lblGenre = new Label();
            this.lblDescription = new Label();
            this.txtTitle = new TextBox();
            this.txtGenre = new TextBox();
            this.txtDescription = new TextBox();
            this.btnCreate = new Button();
            this.btnBack = new Button();

            // Form settings
            this.Text = "Создание нового проекта";
            this.Size = new Size(600, 420);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.White;

            Font defaultFont = new Font("Segoe UI", 10);

            // Title Label
            lblTitle.Text = "Название проекта:";
            lblTitle.Location = new Point(40, 30);
            lblTitle.Size = new Size(140, 25);
            lblTitle.Font = defaultFont;

            // Title TextBox
            txtTitle.Location = new Point(200, 30);
            txtTitle.Size = new Size(330, 25);
            txtTitle.Font = defaultFont;

            // Genre Label
            lblGenre.Text = "Жанр:";
            lblGenre.Location = new Point(40, 80);
            lblGenre.Size = new Size(140, 25);
            lblGenre.Font = defaultFont;

            // Genre TextBox
            txtGenre.Location = new Point(200, 80);
            txtGenre.Size = new Size(330, 25);
            txtGenre.Font = defaultFont;

            // Description Label
            lblDescription.Text = "Краткое описание:";
            lblDescription.Location = new Point(40, 130);
            lblDescription.Size = new Size(140, 25);
            lblDescription.Font = defaultFont;

            // Description TextBox
            txtDescription.Location = new Point(200, 130);
            txtDescription.Size = new Size(330, 120);
            txtDescription.Font = defaultFont;
            txtDescription.Multiline = true;
            txtDescription.ScrollBars = ScrollBars.Vertical;

            // Create Button
            btnCreate.Text = "Создать проект";
            btnCreate.BackColor = Color.FromArgb(68, 114, 196);
            btnCreate.ForeColor = Color.White;
            btnCreate.Font = defaultFont;
            btnCreate.FlatStyle = FlatStyle.Flat;
            btnCreate.FlatAppearance.BorderSize = 0;
            btnCreate.Size = new Size(140, 40);
            btnCreate.Location = new Point(200, 280);
            btnCreate.Cursor = Cursors.Hand;
            btnCreate.Click += new EventHandler(this.btnCreate_Click);

            // Back Button
            btnBack.Text = "Назад";
            btnBack.BackColor = Color.LightGray;
            btnBack.ForeColor = Color.Black;
            btnBack.Font = defaultFont;
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.FlatAppearance.BorderSize = 0;
            btnBack.Size = new Size(100, 40);
            btnBack.Location = new Point(360, 280);
            btnBack.Cursor = Cursors.Hand;
            btnBack.Click += new EventHandler(this.btnBack_Click);

            // Add controls
            this.Controls.Add(lblTitle);
            this.Controls.Add(txtTitle);
            this.Controls.Add(lblGenre);
            this.Controls.Add(txtGenre);
            this.Controls.Add(lblDescription);
            this.Controls.Add(txtDescription);
            this.Controls.Add(btnCreate);
            this.Controls.Add(btnBack);
        }

    }
}
