using System;
using System.Windows.Forms;
using potter.Classes;
using System.Xml.Linq;

namespace potter.View
{
    public partial class LocationForm : Form
    {
        private readonly Location _location;
        private readonly DbContext _dbContext;
        private readonly bool _isNew;

        public LocationForm(Location location, DbContext dbContext, bool isNew = false)
        {
            InitializeComponent();

            _location = location ?? throw new ArgumentNullException(nameof(location));
            _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
            _isNew = isNew;

            this.Text = _isNew ? "Добавить локацию" : "Редактировать локацию";
            LoadLocationData();
        }

        private void LoadLocationData()
        {
            txtName.Text = _location.Name;

            if (!string.IsNullOrEmpty(_location.Type))
                cmbType.SelectedItem = _location.Type;
            else
                cmbType.SelectedIndex = 0;

            txtDescription.Text = _location.Description;
            txtClimate.Text = _location.Climate;
            txtImportantObjects.Text = _location.ImportantObjects;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Название локации не может быть пустым", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _location.Name = txtName.Text.Trim();
            _location.Type = cmbType.SelectedItem?.ToString();
            _location.Description = txtDescription.Text;
            _location.Climate = txtClimate.Text;
            _location.ImportantObjects = txtImportantObjects.Text;

            try
            {
                if (_isNew)
                    _dbContext.AddLocation(_location);
                else
                    _dbContext.UpdateLocation(_location);

                this.DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }
    }
}