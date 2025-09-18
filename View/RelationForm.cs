using potter.Classes;
using System.Collections.Generic;
using System.Windows.Forms;
using System;
using System.Linq;

namespace potter.View
{
    public partial class RelationForm : Form
    {
        private CharacterRelation _relation;
        private DbContext _dbContext;
        private List<Character> _characters;
        private bool _isNew;

        public RelationForm(int projectId, DbContext dbContext, List<Character> characters)
        {
            InitializeComponent();

            _relation = new CharacterRelation { ProjectId = projectId };
            _dbContext = dbContext;
            _characters = characters;
            _isNew = true;

            InitializeForm();
        }

        public RelationForm(CharacterRelation relation, DbContext dbContext, List<Character> characters)
        {
            InitializeComponent();

            _relation = relation;
            _dbContext = dbContext;
            _characters = characters;
            _isNew = false;

            InitializeForm();
        }

        private void InitializeForm()
        {
            // Заполняем комбобоксы персонажами
            cmbCharacter1.DisplayMember = "Name";
            cmbCharacter1.ValueMember = "Id";
            cmbCharacter1.DataSource = _characters.ToList();

            cmbCharacter2.DisplayMember = "Name";
            cmbCharacter2.ValueMember = "Id";
            cmbCharacter2.DataSource = _characters.ToList();

            if (!_isNew)
            {
                cmbCharacter1.SelectedValue = _relation.Character1Id;
                cmbCharacter2.SelectedValue = _relation.Character2Id;
                txtRelationType.Text = _relation.RelationType;
                txtDescription.Text = _relation.Description ?? "";
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtRelationType.Text))
            {
                MessageBox.Show("Укажите тип связи", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _relation.Character1Id = (int)cmbCharacter1.SelectedValue;
            _relation.Character2Id = (int)cmbCharacter2.SelectedValue;
            _relation.RelationType = txtRelationType.Text;
            _relation.Description = string.IsNullOrWhiteSpace(txtDescription.Text) ? null : txtDescription.Text;

            if (_isNew)
            {
                _dbContext.AddCharacterRelation(_relation);
            }
            else
            {
                _dbContext.UpdateCharacterRelation(_relation);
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