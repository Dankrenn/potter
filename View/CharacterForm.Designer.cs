using System.Drawing;
using System.Windows.Forms;

namespace potter
{
    partial class CharacterForm
    {
        private System.ComponentModel.IContainer components = null;

        private Label lblName;
        private TextBox txtName;
        private Label lblRole;
        private ComboBox cmbRole;
        private Label lblAge;
        private NumericUpDown numAge;
        private Label lblGender;
        private ComboBox cmbGender;
        private Label lblAppearance;
        private TextBox txtAppearance;
        private Label lblPersonality;
        private TextBox txtPersonality;
        private Label lblBackground;
        private TextBox txtBackground;
        private Label lblMotivation;
        private TextBox txtMotivation;
        private Label lblGoals;
        private TextBox txtGoals;
        private Label lblNotes;
        private TextBox txtNotes;
        private Button btnSave;
        private Button btnCancel;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblName = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.lblRole = new System.Windows.Forms.Label();
            this.cmbRole = new System.Windows.Forms.ComboBox();
            this.lblAge = new System.Windows.Forms.Label();
            this.numAge = new System.Windows.Forms.NumericUpDown();
            this.lblGender = new System.Windows.Forms.Label();
            this.cmbGender = new System.Windows.Forms.ComboBox();
            this.lblAppearance = new System.Windows.Forms.Label();
            this.txtAppearance = new System.Windows.Forms.TextBox();
            this.lblPersonality = new System.Windows.Forms.Label();
            this.txtPersonality = new System.Windows.Forms.TextBox();
            this.lblBackground = new System.Windows.Forms.Label();
            this.txtBackground = new System.Windows.Forms.TextBox();
            this.lblMotivation = new System.Windows.Forms.Label();
            this.txtMotivation = new System.Windows.Forms.TextBox();
            this.lblGoals = new System.Windows.Forms.Label();
            this.txtGoals = new System.Windows.Forms.TextBox();
            this.lblNotes = new System.Windows.Forms.Label();
            this.txtNotes = new System.Windows.Forms.TextBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.numAge)).BeginInit();
            this.SuspendLayout();
            // 
            // lblName
            // 
            this.lblName.Location = new System.Drawing.Point(15, 16);
            this.lblName.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(75, 16);
            this.lblName.TabIndex = 0;
            this.lblName.Text = "Имя:";
            // 
            // txtName
            // 
            this.txtName.Location = new System.Drawing.Point(98, 16);
            this.txtName.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(226, 20);
            this.txtName.TabIndex = 1;
            // 
            // lblRole
            // 
            this.lblRole.Location = new System.Drawing.Point(15, 49);
            this.lblRole.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblRole.Name = "lblRole";
            this.lblRole.Size = new System.Drawing.Size(75, 16);
            this.lblRole.TabIndex = 2;
            this.lblRole.Text = "Роль:";
            // 
            // cmbRole
            // 
            this.cmbRole.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRole.Items.AddRange(new object[] {
            "Главный",
            "Второстепенный",
            "Антагонист",
            "Эпизодический"});
            this.cmbRole.Location = new System.Drawing.Point(98, 49);
            this.cmbRole.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.cmbRole.Name = "cmbRole";
            this.cmbRole.Size = new System.Drawing.Size(226, 21);
            this.cmbRole.TabIndex = 3;
            // 
            // lblAge
            // 
            this.lblAge.Location = new System.Drawing.Point(15, 81);
            this.lblAge.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblAge.Name = "lblAge";
            this.lblAge.Size = new System.Drawing.Size(75, 16);
            this.lblAge.TabIndex = 4;
            this.lblAge.Text = "Возраст:";
            // 
            // numAge
            // 
            this.numAge.Location = new System.Drawing.Point(98, 81);
            this.numAge.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.numAge.Maximum = new decimal(new int[] {
            150,
            0,
            0,
            0});
            this.numAge.Name = "numAge";
            this.numAge.Size = new System.Drawing.Size(75, 20);
            this.numAge.TabIndex = 5;
            // 
            // lblGender
            // 
            this.lblGender.Location = new System.Drawing.Point(15, 114);
            this.lblGender.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblGender.Name = "lblGender";
            this.lblGender.Size = new System.Drawing.Size(75, 16);
            this.lblGender.TabIndex = 6;
            this.lblGender.Text = "Пол:";
            // 
            // cmbGender
            // 
            this.cmbGender.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbGender.Items.AddRange(new object[] {
            "Мужской",
            "Женский",
            "Другой"});
            this.cmbGender.Location = new System.Drawing.Point(98, 114);
            this.cmbGender.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.cmbGender.Name = "cmbGender";
            this.cmbGender.Size = new System.Drawing.Size(226, 21);
            this.cmbGender.TabIndex = 7;
            // 
            // lblAppearance
            // 
            this.lblAppearance.Location = new System.Drawing.Point(15, 146);
            this.lblAppearance.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblAppearance.Name = "lblAppearance";
            this.lblAppearance.Size = new System.Drawing.Size(75, 16);
            this.lblAppearance.TabIndex = 8;
            this.lblAppearance.Text = "Внешность:";
            // 
            // txtAppearance
            // 
            this.txtAppearance.Location = new System.Drawing.Point(98, 146);
            this.txtAppearance.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtAppearance.Multiline = true;
            this.txtAppearance.Name = "txtAppearance";
            this.txtAppearance.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtAppearance.Size = new System.Drawing.Size(226, 50);
            this.txtAppearance.TabIndex = 9;
            // 
            // lblPersonality
            // 
            this.lblPersonality.Location = new System.Drawing.Point(15, 211);
            this.lblPersonality.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblPersonality.Name = "lblPersonality";
            this.lblPersonality.Size = new System.Drawing.Size(75, 16);
            this.lblPersonality.TabIndex = 10;
            this.lblPersonality.Text = "Характер:";
            // 
            // txtPersonality
            // 
            this.txtPersonality.Location = new System.Drawing.Point(98, 211);
            this.txtPersonality.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtPersonality.Multiline = true;
            this.txtPersonality.Name = "txtPersonality";
            this.txtPersonality.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtPersonality.Size = new System.Drawing.Size(226, 50);
            this.txtPersonality.TabIndex = 11;
            // 
            // lblBackground
            // 
            this.lblBackground.Location = new System.Drawing.Point(15, 276);
            this.lblBackground.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblBackground.Name = "lblBackground";
            this.lblBackground.Size = new System.Drawing.Size(75, 16);
            this.lblBackground.TabIndex = 12;
            this.lblBackground.Text = "Прошлое:";
            // 
            // txtBackground
            // 
            this.txtBackground.Location = new System.Drawing.Point(98, 276);
            this.txtBackground.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtBackground.Multiline = true;
            this.txtBackground.Name = "txtBackground";
            this.txtBackground.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtBackground.Size = new System.Drawing.Size(226, 50);
            this.txtBackground.TabIndex = 13;
            // 
            // lblMotivation
            // 
            this.lblMotivation.Location = new System.Drawing.Point(15, 341);
            this.lblMotivation.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblMotivation.Name = "lblMotivation";
            this.lblMotivation.Size = new System.Drawing.Size(75, 16);
            this.lblMotivation.TabIndex = 14;
            this.lblMotivation.Text = "Мотивация:";
            // 
            // txtMotivation
            // 
            this.txtMotivation.Location = new System.Drawing.Point(98, 341);
            this.txtMotivation.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtMotivation.Multiline = true;
            this.txtMotivation.Name = "txtMotivation";
            this.txtMotivation.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtMotivation.Size = new System.Drawing.Size(226, 50);
            this.txtMotivation.TabIndex = 15;
            // 
            // lblGoals
            // 
            this.lblGoals.Location = new System.Drawing.Point(15, 406);
            this.lblGoals.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblGoals.Name = "lblGoals";
            this.lblGoals.Size = new System.Drawing.Size(75, 16);
            this.lblGoals.TabIndex = 16;
            this.lblGoals.Text = "Цели:";
            // 
            // txtGoals
            // 
            this.txtGoals.Location = new System.Drawing.Point(98, 406);
            this.txtGoals.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtGoals.Multiline = true;
            this.txtGoals.Name = "txtGoals";
            this.txtGoals.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtGoals.Size = new System.Drawing.Size(226, 50);
            this.txtGoals.TabIndex = 17;
            // 
            // lblNotes
            // 
            this.lblNotes.Location = new System.Drawing.Point(15, 471);
            this.lblNotes.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblNotes.Name = "lblNotes";
            this.lblNotes.Size = new System.Drawing.Size(75, 16);
            this.lblNotes.TabIndex = 18;
            this.lblNotes.Text = "Заметки:";
            // 
            // txtNotes
            // 
            this.txtNotes.Location = new System.Drawing.Point(98, 471);
            this.txtNotes.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtNotes.Multiline = true;
            this.txtNotes.Name = "txtNotes";
            this.txtNotes.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtNotes.Size = new System.Drawing.Size(226, 50);
            this.txtNotes.TabIndex = 19;
            // 
            // btnSave
            // 
            this.btnSave.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.btnSave.Location = new System.Drawing.Point(98, 528);
            this.btnSave.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(75, 24);
            this.btnSave.TabIndex = 20;
            this.btnSave.Text = "Сохранить";
            // 
            // btnCancel
            // 
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Location = new System.Drawing.Point(188, 528);
            this.btnCancel.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(75, 24);
            this.btnCancel.TabIndex = 21;
            this.btnCancel.Text = "Отмена";
            // 
            // CharacterForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(419, 566);
            this.Controls.Add(this.lblName);
            this.Controls.Add(this.txtName);
            this.Controls.Add(this.lblRole);
            this.Controls.Add(this.cmbRole);
            this.Controls.Add(this.lblAge);
            this.Controls.Add(this.numAge);
            this.Controls.Add(this.lblGender);
            this.Controls.Add(this.cmbGender);
            this.Controls.Add(this.lblAppearance);
            this.Controls.Add(this.txtAppearance);
            this.Controls.Add(this.lblPersonality);
            this.Controls.Add(this.txtPersonality);
            this.Controls.Add(this.lblBackground);
            this.Controls.Add(this.txtBackground);
            this.Controls.Add(this.lblMotivation);
            this.Controls.Add(this.txtMotivation);
            this.Controls.Add(this.lblGoals);
            this.Controls.Add(this.txtGoals);
            this.Controls.Add(this.lblNotes);
            this.Controls.Add(this.txtNotes);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnCancel);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "CharacterForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            ((System.ComponentModel.ISupportInitialize)(this.numAge)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }
    }
}