using potter.Classes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace potter.View
{
    public partial class NoteForm : Form
    {
        private Note _note;
        private DbContext _dbContext;
        private List<Chapter> _chapters;
        private bool _isNew;

        public NoteForm(Note note, DbContext dbContext, List<Chapter> chapters, bool isNew = false)
        {
            InitializeComponent();

            _note = note;
            _dbContext = dbContext;
            _chapters = chapters;
            _isNew = isNew;

            InitializeForm();
        }

        private void InitializeForm()
        {
            // Заполняем комбобокс главами
            cmbChapter.DisplayMember = "Title";
            cmbChapter.ValueMember = "Id";

            var chaptersForCombo = new List<Chapter> { new Chapter { Id = -1, Title = "Общая заметка" } };
            chaptersForCombo.AddRange(_chapters);
            cmbChapter.DataSource = chaptersForCombo;

            if (_note.ChapterId.HasValue)
            {
                cmbChapter.SelectedValue = _note.ChapterId.Value;
            }
            else
            {
                cmbChapter.SelectedValue = -1;
            }

            txtTitle.Text = _note.Title;
            txtContent.Text = _note.Content ?? "";
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                MessageBox.Show("Введите заголовок заметки", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _note.Title = txtTitle.Text;
            _note.Content = string.IsNullOrWhiteSpace(txtContent.Text) ? null : txtContent.Text;

            if (cmbChapter.SelectedValue is int chapterId && chapterId != -1)
            {
                _note.ChapterId = chapterId;
            }
            else
            {
                _note.ChapterId = null;
            }

            if (_isNew)
            {
                _dbContext.AddNote(_note);
            }
            else
            {
                _dbContext.UpdateNote(_note);
            }

            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
