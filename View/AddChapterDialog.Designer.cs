using System.Drawing;
using System.Windows.Forms;

namespace potter
{
    partial class AddChapterDialog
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
        /// 
        private Label labelPrompt;
        private TextBox textBoxTitle;
        private Button buttonOK;
        private Button buttonCancel;

        private void InitializeComponent()
        {
            labelPrompt = new Label();
            textBoxTitle = new TextBox();
            buttonOK = new Button();
            buttonCancel = new Button();
            SuspendLayout();

            labelPrompt.Text = "Введите название:";
            labelPrompt.Location = new Point(12, 15);
            labelPrompt.Size = new Size(200, 20);

            textBoxTitle.Location = new Point(12, 40);
            textBoxTitle.Size = new Size(250, 23);

            buttonOK.Text = "ОК";
            buttonOK.Location = new Point(50, 80);
            buttonOK.Click += buttonOK_Click;

            buttonCancel.Text = "Отмена";
            buttonCancel.Location = new Point(150, 80);
            buttonCancel.Click += buttonCancel_Click;

            ClientSize = new Size(280, 130);
            Controls.Add(labelPrompt);
            Controls.Add(textBoxTitle);
            Controls.Add(buttonOK);
            Controls.Add(buttonCancel);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Новая глава";
            ResumeLayout(false);
            PerformLayout();
        }


        #endregion
    }
}