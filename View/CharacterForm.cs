using System;
using System.Windows.Forms;

namespace potter
{
    public partial class CharacterForm : Form
    {
        private readonly Character _character;
        private readonly DbContext _dbContext;
        private readonly bool _isNew;

        public CharacterForm(Character character, DbContext dbContext, bool isNew = false)
        {
            InitializeComponent();

            _character = character ?? throw new ArgumentNullException(nameof(character));
            _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
            _isNew = isNew;

            // Настройка формы
            this.Text = _isNew ? "Добавить персонажа" : "Редактировать персонажа";

            // Загрузка данных
            LoadCharacterData();

            // Назначение обработчиков
            btnSave.Click += BtnSave_Click;
        }

        private void LoadCharacterData()
        {
            txtName.Text = _character.Name;

            if (!string.IsNullOrEmpty(_character.Role))
                cmbRole.SelectedItem = _character.Role;
            else
                cmbRole.SelectedIndex = 0;

            numAge.Value = _character.Age ?? 0;

            if (!string.IsNullOrEmpty(_character.Gender))
                cmbGender.SelectedItem = _character.Gender;
            else
                cmbGender.SelectedIndex = 0;

            txtAppearance.Text = _character.Appearance;
            txtPersonality.Text = _character.Personality;
            txtBackground.Text = _character.Background;
            txtMotivation.Text = _character.Motivation;
            txtGoals.Text = _character.Goals;
            txtNotes.Text = _character.Notes;
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Имя персонажа не может быть пустым", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Сохранение данных
            _character.Name = txtName.Text.Trim();
            _character.Role = cmbRole.SelectedItem?.ToString();
            _character.Age = numAge.Value > 0 ? (int)numAge.Value : (int?)null;
            _character.Gender = cmbGender.SelectedItem?.ToString();
            _character.Appearance = txtAppearance.Text;
            _character.Personality = txtPersonality.Text;
            _character.Background = txtBackground.Text;
            _character.Motivation = txtMotivation.Text;
            _character.Goals = txtGoals.Text;
            _character.Notes = txtNotes.Text;

            try
            {
                if (_isNew)
                {
                    _dbContext.AddCharacter(_character);
                }
                else
                {
                    _dbContext.UpdateCharacter(_character);
                }

                this.DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}