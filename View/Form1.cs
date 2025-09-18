using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace potter
{
    public partial class Form1 : Form
    {
        private readonly DbContext _dbContext = new DbContext();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load_1(object sender, EventArgs e)
        {
            LoadProjects();
        }

        private void LoadProjects()
        {
            listProjects.Items.Clear();
            var projects = _dbContext.GetProjects();

            foreach (var project in projects)
            {
                listProjects.Items.Add($"{project.Title} — {project.Status}");
            }
        }

        private void Button_MouseEnter(object sender, EventArgs e)
        {
            var button = sender as Button;
            button.BackColor = Color.FromArgb(40, 96, 170);
            button.Cursor = Cursors.Hand;
        }

        private void Button_MouseLeave(object sender, EventArgs e)
        {
            var button = sender as Button;
            button.BackColor = Color.FromArgb(68, 114, 196);
        }

        private void btnOpenProject_Click(object sender, EventArgs e)
        {
            if (listProjects.SelectedIndex == -1)
            {
                MessageBox.Show("Выберите проект для открытия!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var selectedItem = listProjects.SelectedItem.ToString();
            var selectedProjectTitle = selectedItem.Split('—')[0].Trim();

            var selectedProject = _dbContext.GetProjects().Find(p => p.Title == selectedProjectTitle);

            if (selectedProject == null)
            {
                MessageBox.Show("Проект не найден в базе!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            this.Hide();
            using (var projectForm = new ProjectForm(selectedProject))
            {
                projectForm.ShowDialog();
            }
            this.Show();
        }




        private void btnNewProject_Click(object sender, EventArgs e)
        {
            using (var newProjectForm = new NewProjectForm())
            {
                this.Hide();
                var result = newProjectForm.ShowDialog();

                if (result == DialogResult.OK)
                {
                    LoadProjects();
                }

                this.Show();
            }
        }

        private void btnDelProject_Click(object sender, EventArgs e)
        {
            if (listProjects.SelectedIndex == -1)
            {
                MessageBox.Show("Пожалуйста, выберите проект для удаления.", "Удаление", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var selectedText = listProjects.SelectedItem.ToString();
            var title = selectedText.Split('—')[0].Trim();

            var confirm = MessageBox.Show($"Вы уверены, что хотите удалить проект \"{title}\"?\nЭто удалит все связанные данные!", "Подтверждение удаления", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm == DialogResult.Yes)
            {
                try
                {
                    var projects = _dbContext.GetProjects();
                    var selectedProject = projects.Find(p => p.Title == title);

                    if (selectedProject != null)
                    {
                        _dbContext.DeleteProject(selectedProject.Id);
                        MessageBox.Show("Проект успешно удалён.", "Удаление", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadProjects();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при удалении проекта:\n" + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

    }
}
