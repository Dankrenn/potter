using System.Drawing;
using System.Windows.Forms;
using System;

namespace potter.View
{
    partial class LocationForm
    {
        private Label lblName;
        private TextBox txtName;
        private Label lblType;
        private ComboBox cmbType;
        private Label lblDescription;
        private TextBox txtDescription;
        private Label lblClimate;
        private TextBox txtClimate;
        private Label lblImportantObjects;
        private TextBox txtImportantObjects;
        private Button btnSave;
        private Button btnCancel;

        private void InitializeComponent()
        {
            this.lblName = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.lblType = new System.Windows.Forms.Label();
            this.cmbType = new System.Windows.Forms.ComboBox();
            this.lblDescription = new System.Windows.Forms.Label();
            this.txtDescription = new System.Windows.Forms.TextBox();
            this.lblClimate = new System.Windows.Forms.Label();
            this.txtClimate = new System.Windows.Forms.TextBox();
            this.lblImportantObjects = new System.Windows.Forms.Label();
            this.txtImportantObjects = new System.Windows.Forms.TextBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblName
            // 
            this.lblName.Location = new System.Drawing.Point(15, 16);
            this.lblName.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(75, 16);
            this.lblName.TabIndex = 0;
            this.lblName.Text = "Название:";
            // 
            // txtName
            // 
            this.txtName.Location = new System.Drawing.Point(98, 16);
            this.txtName.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(226, 20);
            this.txtName.TabIndex = 1;
            // 
            // lblType
            // 
            this.lblType.Location = new System.Drawing.Point(15, 49);
            this.lblType.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblType.Name = "lblType";
            this.lblType.Size = new System.Drawing.Size(75, 16);
            this.lblType.TabIndex = 2;
            this.lblType.Text = "Тип:";
            // 
            // cmbType
            // 
            this.cmbType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbType.Items.AddRange(new object[] {
            "Город",
            "Деревня",
            "Здание",
            "Планета",
            "Континент",
            "Лес",
            "Гора",
            "Подземелье"});
            this.cmbType.Location = new System.Drawing.Point(98, 49);
            this.cmbType.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.cmbType.Name = "cmbType";
            this.cmbType.Size = new System.Drawing.Size(226, 21);
            this.cmbType.TabIndex = 3;
            // 
            // lblDescription
            // 
            this.lblDescription.Location = new System.Drawing.Point(15, 81);
            this.lblDescription.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Size = new System.Drawing.Size(75, 16);
            this.lblDescription.TabIndex = 4;
            this.lblDescription.Text = "Описание:";
            // 
            // txtDescription
            // 
            this.txtDescription.Location = new System.Drawing.Point(98, 81);
            this.txtDescription.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtDescription.Multiline = true;
            this.txtDescription.Name = "txtDescription";
            this.txtDescription.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtDescription.Size = new System.Drawing.Size(226, 66);
            this.txtDescription.TabIndex = 5;
            // 
            // lblClimate
            // 
            this.lblClimate.Location = new System.Drawing.Point(15, 162);
            this.lblClimate.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblClimate.Name = "lblClimate";
            this.lblClimate.Size = new System.Drawing.Size(75, 16);
            this.lblClimate.TabIndex = 6;
            this.lblClimate.Text = "Климат:";
            // 
            // txtClimate
            // 
            this.txtClimate.Location = new System.Drawing.Point(98, 162);
            this.txtClimate.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtClimate.Name = "txtClimate";
            this.txtClimate.Size = new System.Drawing.Size(226, 20);
            this.txtClimate.TabIndex = 7;
            // 
            // lblImportantObjects
            // 
            this.lblImportantObjects.Location = new System.Drawing.Point(15, 195);
            this.lblImportantObjects.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblImportantObjects.Name = "lblImportantObjects";
            this.lblImportantObjects.Size = new System.Drawing.Size(75, 16);
            this.lblImportantObjects.TabIndex = 8;
            this.lblImportantObjects.Text = "Важные объекты:";
            // 
            // txtImportantObjects
            // 
            this.txtImportantObjects.Location = new System.Drawing.Point(98, 195);
            this.txtImportantObjects.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtImportantObjects.Multiline = true;
            this.txtImportantObjects.Name = "txtImportantObjects";
            this.txtImportantObjects.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtImportantObjects.Size = new System.Drawing.Size(226, 66);
            this.txtImportantObjects.TabIndex = 9;
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(98, 284);
            this.btnSave.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(75, 24);
            this.btnSave.TabIndex = 10;
            this.btnSave.Text = "Сохранить";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(188, 284);
            this.btnCancel.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(75, 24);
            this.btnCancel.TabIndex = 11;
            this.btnCancel.Text = "Отмена";
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // LocationForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(393, 361);
            this.Controls.Add(this.lblName);
            this.Controls.Add(this.txtName);
            this.Controls.Add(this.lblType);
            this.Controls.Add(this.cmbType);
            this.Controls.Add(this.lblDescription);
            this.Controls.Add(this.txtDescription);
            this.Controls.Add(this.lblClimate);
            this.Controls.Add(this.txtClimate);
            this.Controls.Add(this.lblImportantObjects);
            this.Controls.Add(this.txtImportantObjects);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnCancel);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "LocationForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.ResumeLayout(false);
            this.PerformLayout();

        }
    }
}