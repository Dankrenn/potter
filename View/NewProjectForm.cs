using System;
using System.Windows.Forms;

namespace potter
{
    public partial class NewProjectForm : Form
    {
        public NewProjectForm()
        {
            InitializeComponent();
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            var project = new Project
            {
                Title = txtTitle.Text.Trim(),
                Genre = txtGenre.Text.Trim(),
                Description = txtDescription.Text.Trim(),
                Status = "В работе",
                WordCount = 0
            };

            if (string.IsNullOrWhiteSpace(project.Title))
            {
                MessageBox.Show("Название проекта обязательно!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var db = new DbContext();
                db.AddProject(project);
                MessageBox.Show("Проект успешно создан!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.DialogResult = DialogResult.OK; // <- сообщает родителю, что нужно обновить данные
                this.Close(); // <- просто закрывает форму, возвратится к Form1
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при добавлении проекта:\n" + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void btnBack_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel; 
            this.Close();
        }

    }
}
