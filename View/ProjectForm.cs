using System;
using System.Windows.Forms;
using System.Linq;
using potter.Classes;
using potter.View;
using System.Collections.Generic;
using System.Drawing;

namespace potter
{
    public partial class ProjectForm : Form
    {
        private Project _project;
        private DbContext _dbContext = new DbContext();
        private Timer autoSaveTimer;

        public ProjectForm(Project project)
        {
            InitializeComponent();

            _project = project ?? throw new ArgumentNullException(nameof(project));
            this.Text = $"Проект: {_project.Title}";

            LoadChaptersTree();
            LoadCharacters();
            LoadLocations();
            LoadRelations();
            LoadNotes();

            treeChapters.AfterSelect += TreeChapters_AfterSelect;

            autoSaveTimer = new Timer();
            autoSaveTimer.Interval = 30000;
            autoSaveTimer.Tick += AutoSaveTimer_Tick;
            autoSaveTimer.Start();
        }

        private void AutoSaveTimer_Tick(object sender, EventArgs e)
        {
            if (treeChapters.SelectedNode?.Tag is Chapter chapter)
            {
                if (chapter.Content != textEditor.Text)
                {
                    chapter.Content = textEditor.Text;
                    _dbContext.UpdateChapterContent(chapter.Id, chapter.Content);
                }
            }
        }

        private void btnSaveText_Click(object sender, EventArgs e)
        {
            if (treeChapters.SelectedNode?.Tag is Chapter chapter)
            {
                chapter.Content = textEditor.Text;
                _dbContext.UpdateChapterContent(chapter.Id, chapter.Content);
                MessageBox.Show("Текст сохранён.", "Сохранение", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void TreeChapters_AfterSelect(object sender, TreeViewEventArgs e)
        {
            if (e.Node?.Tag is Chapter chapter)
            {
                textEditor.Text = chapter.Content ?? "";
            }
            else
            {
                textEditor.Clear();
            }
        }


        private void LoadChaptersTree()
        {
            treeChapters.Nodes.Clear();

            var chapters = _dbContext.GetChaptersByProjectId(_project.Id);

            var lookup = chapters.ToLookup(c => c.ParentId);

            void AddNodes(TreeNodeCollection nodes, int? parentId)
            {
                foreach (var chapter in lookup[parentId].OrderBy(c => c.OrderNum))
                {
                    var node = new TreeNode(chapter.Title)
                    {
                        Tag = chapter
                    };

                    nodes.Add(node);
                    AddNodes(node.Nodes, chapter.Id);
                }
            }

            AddNodes(treeChapters.Nodes, null);
            treeChapters.ExpandAll();
        }

        private void AddChapterMenuItem_Click(object sender, EventArgs e)
        {
            string title = Prompt.ShowDialog("Введите название главы:", "Новая глава");
            if (!string.IsNullOrWhiteSpace(title))
            {
                var chapter = new Chapter
                {
                    Title = title,
                    ProjectId = _project.Id,
                    ParentId = null,
                    OrderNum = _dbContext.GetNextOrderNum(_project.Id, null)
                };

                _dbContext.AddChapter(chapter);
                LoadChaptersTree();
            }
        }

        private void AddSubChapterMenuItem_Click(object sender, EventArgs e)
        {
            if (treeChapters.SelectedNode?.Tag is Chapter parentChapter)
            {
                string title = Prompt.ShowDialog("Введите название подглавы:", "Новая подглава");
                if (!string.IsNullOrWhiteSpace(title))
                {
                    var chapter = new Chapter
                    {
                        Title = title,
                        ProjectId = _project.Id,
                        ParentId = parentChapter.Id,
                        OrderNum = _dbContext.GetNextOrderNum(_project.Id, parentChapter.Id)
                    };

                    _dbContext.AddChapter(chapter);
                    LoadChaptersTree();
                }
            }
        }

        private void EditChapterMenuItem_Click(object sender, EventArgs e)
        {
            if (treeChapters.SelectedNode?.Tag is Chapter chapter)
            {
                string newTitle = Prompt.ShowDialog("Введите новое название главы:", "Редактирование названия", chapter.Title);
                if (!string.IsNullOrWhiteSpace(newTitle))
                {
                    chapter.Title = newTitle;
                    _dbContext.UpdateChapterTitle(chapter.Id, newTitle);
                    treeChapters.SelectedNode.Text = newTitle;
                }
            }
            else
            {
                MessageBox.Show("Выберите главу для редактирования.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void DeleteChapterMenuItem_Click(object sender, EventArgs e)
        {
            if (treeChapters.SelectedNode?.Tag is Chapter chapter)
            {
                var result = MessageBox.Show($"Вы уверены, что хотите удалить главу \"{chapter.Title}\" и все её подглавы?",
                                         "Подтверждение удаления", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (result == DialogResult.Yes)
                {
                    _dbContext.DeleteChapterRecursive(chapter.Id);
                    LoadChaptersTree();
                    textEditor.Clear();
                }
            }
            else
            {
                MessageBox.Show("Выберите главу для удаления.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void LoadCharacters(string roleFilter = null)
        {
            characterListView.Items.Clear();
            var characters = _dbContext.GetCharactersByProjectId(_project.Id);

            foreach (var character in characters)
            {
                if (roleFilter == null || roleFilter == "Все" || character.Role == roleFilter)
                {
                    var item = new ListViewItem(character.Name);
                    item.SubItems.Add(character.Role);
                    item.SubItems.Add(character.Age.ToString());
                    item.Tag = character;
                    characterListView.Items.Add(item);
                }
            }
        }

        private void btnAddCharacter_Click(object sender, EventArgs e)
        {
            var newCharacter = new Character { ProjectId = _project.Id };
            var form = new CharacterForm(newCharacter, _dbContext, true);

            if (form.ShowDialog() == DialogResult.OK)
            {
                LoadCharacters(cmbCharacterFilter.SelectedItem?.ToString());
            }
        }

        private void btnEditCharacter_Click(object sender, EventArgs e)
        {
            if (characterListView.SelectedItems.Count > 0 &&
                characterListView.SelectedItems[0].Tag is Character character)
            {
                var form = new CharacterForm(character, _dbContext);

                if (form.ShowDialog() == DialogResult.OK)
                {
                    LoadCharacters(cmbCharacterFilter.SelectedItem?.ToString());
                }
            }
            else
            {
                MessageBox.Show("Выберите персонажа для редактирования", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnDeleteCharacter_Click(object sender, EventArgs e)
        {
            if (characterListView.SelectedItems.Count > 0 &&
                characterListView.SelectedItems[0].Tag is Character character)
            {
                if (MessageBox.Show($"Удалить персонажа {character.Name}?", "Подтверждение",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    _dbContext.DeleteCharacter(character.Id);
                    LoadCharacters(cmbCharacterFilter.SelectedItem?.ToString());
                }
            }
        }

        private void characterListView_DoubleClick(object sender, EventArgs e)
        {
            btnEditCharacter_Click(sender, e);
        }

        private void cmbCharacterFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadCharacters(cmbCharacterFilter.SelectedItem?.ToString());
        }


        private void LoadLocations(string typeFilter = null)
        {
            locationListView.Items.Clear();
            var locations = _dbContext.GetLocationsByProjectId(_project.Id);

            foreach (var location in locations)
            {
                if (typeFilter == null || typeFilter == "Все" || location.Type == typeFilter)
                {
                    var item = new ListViewItem(location.Name);
                    item.SubItems.Add(location.Type ?? "Не указан");
                    item.SubItems.Add(location.Climate ?? "Не указан");
                    item.Tag = location;
                    locationListView.Items.Add(item);
                }
            }
        }

        private void ShowLocationDetails(Location location)
        {
            var details = $"Название: {location.Name}\n\n" +
                          $"Тип: {location.Type ?? "Не указан"}\n\n" +
                          $"Климат: {location.Climate ?? "Не указан"}\n\n" +
                          $"Описание:\n{location.Description ?? "Нет описания"}\n\n" +
                          $"Важные объекты:\n{location.ImportantObjects ?? "Не указаны"}";

            MessageBox.Show(details, "Подробности локации",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnAddLocation_Click(object sender, EventArgs e)
        {
            var newLocation = new Location { ProjectId = _project.Id };
            var form = new LocationForm(newLocation, _dbContext, true);

            if (form.ShowDialog() == DialogResult.OK)
            {
                LoadLocations(cmbLocationFilter.SelectedItem?.ToString());
            }
        }

        private void btnEditLocation_Click(object sender, EventArgs e)
        {
            if (locationListView.SelectedItems.Count > 0 &&
                locationListView.SelectedItems[0].Tag is Location location)
            {
                var form = new LocationForm(location, _dbContext);

                if (form.ShowDialog() == DialogResult.OK)
                {
                    LoadLocations(cmbLocationFilter.SelectedItem?.ToString());
                }
            }
            else
            {
                MessageBox.Show("Выберите локацию для редактирования", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnDeleteLocation_Click(object sender, EventArgs e)
        {
            if (locationListView.SelectedItems.Count > 0 &&
                locationListView.SelectedItems[0].Tag is Location location)
            {
                if (MessageBox.Show($"Удалить локацию \"{location.Name}\"?", "Подтверждение",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    _dbContext.DeleteLocation(location.Id);
                    LoadLocations(cmbLocationFilter.SelectedItem?.ToString());
                }
            }
        }

        private void locationListView_DoubleClick(object sender, EventArgs e)
        {
            if (locationListView.SelectedItems.Count > 0 &&
                locationListView.SelectedItems[0].Tag is Location location)
            {
                ShowLocationDetails(location);
            }
        }

        private void cmbLocationFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadLocations(cmbLocationFilter.SelectedItem?.ToString());
        }


        private void LoadRelations()
        {
            relationsListView.Items.Clear();
            var relations = _dbContext.GetCharacterRelations(_project.Id);

            foreach (var relation in relations)
            {
                var item = new ListViewItem(relation.Character1Name);
                item.SubItems.Add(relation.Character2Name);
                item.SubItems.Add(relation.RelationType);
                item.Tag = relation;
                relationsListView.Items.Add(item);
            }

            graphPanel.Invalidate(); // Перерисовываем граф
        }

        private void btnAddRelation_Click(object sender, EventArgs e)
        {
            var characters = _dbContext.GetCharactersByProjectId(_project.Id);
            if (characters.Count < 2)
            {
                MessageBox.Show("Для создания связи нужно минимум 2 персонажа", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var form = new RelationForm(_project.Id, _dbContext, characters);
            if (form.ShowDialog() == DialogResult.OK)
            {
                LoadRelations();
            }
        }

        private void btnEditRelation_Click(object sender, EventArgs e)
        {
            if (relationsListView.SelectedItems.Count > 0 &&
                relationsListView.SelectedItems[0].Tag is CharacterRelation relation)
            {
                var characters = _dbContext.GetCharactersByProjectId(_project.Id);
                var form = new RelationForm(relation, _dbContext, characters);
                if (form.ShowDialog() == DialogResult.OK)
                {
                    LoadRelations();
                }
            }
            else
            {
                MessageBox.Show("Выберите связь для редактирования", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnDeleteRelation_Click(object sender, EventArgs e)
        {
            if (relationsListView.SelectedItems.Count > 0 &&
                relationsListView.SelectedItems[0].Tag is CharacterRelation relation)
            {
                if (MessageBox.Show($"Удалить связь между {relation.Character1Name} и {relation.Character2Name}?",
                    "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    _dbContext.DeleteCharacterRelation(relation.Id);
                    LoadRelations();
                }
            }
        }

        private void relationsListView_DoubleClick(object sender, EventArgs e)
        {
            btnEditRelation_Click(sender, e);
        }

        private void graphPanel_Paint(object sender, PaintEventArgs e)
        {
            var relations = _dbContext.GetCharacterRelations(_project.Id);
            var characters = _dbContext.GetCharactersByProjectId(_project.Id);

            if (characters.Count == 0 || relations.Count == 0)
                return;

            var g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            // Создаем кисти и шрифты
            var nodeBrush = new SolidBrush(Color.LightBlue);
            var edgePen = new Pen(Color.Gray, 2);
            var textBrush = new SolidBrush(Color.Black);
            var font = new Font("Arial", 10);

            // Создаем словарь позиций персонажей
            var positions = new Dictionary<int, Point>();
            int centerX = graphPanel.Width / 2;
            int centerY = graphPanel.Height / 2;
            int radius = Math.Min(centerX, centerY) - 50;

            // Располагаем персонажей по кругу
            double angleStep = 2 * Math.PI / characters.Count;
            for (int i = 0; i < characters.Count; i++)
            {
                double angle = i * angleStep;
                int x = centerX + (int)(radius * Math.Cos(angle));
                int y = centerY + (int)(radius * Math.Sin(angle));
                positions[characters[i].Id] = new Point(x, y);
            }

            // Рисуем связи
            foreach (var relation in relations)
            {
                if (positions.TryGetValue(relation.Character1Id, out var pos1) &&
                    positions.TryGetValue(relation.Character2Id, out var pos2))
                {
                    g.DrawLine(edgePen, pos1, pos2);

                    // Подпись связи
                    var midPoint = new Point((pos1.X + pos2.X) / 2, (pos1.Y + pos2.Y) / 2);
                    g.DrawString(relation.RelationType, font, textBrush, midPoint);
                }
            }

            // Рисуем узлы (персонажей)
            foreach (var character in characters)
            {
                if (positions.TryGetValue(character.Id, out var pos))
                {
                    g.FillEllipse(nodeBrush, pos.X - 20, pos.Y - 20, 40, 40);
                    var nameSize = g.MeasureString(character.Name, font);
                    g.DrawString(character.Name, font, textBrush,
                        pos.X - nameSize.Width / 2, pos.Y - 30 - nameSize.Height);
                }
            }
        }

        private void LoadNotes()
        {
            notesListView.Items.Clear();
            var notes = _dbContext.GetNotesByProjectId(_project.Id);

            foreach (var note in notes)
            {
                var item = new ListViewItem(note.Title);
                item.SubItems.Add(note.ChapterTitle ?? "Общая");
                item.SubItems.Add(note.CreatedAt.ToString("dd.MM.yyyy"));
                item.Tag = note;
                notesListView.Items.Add(item);
            }

            if (notesListView.Items.Count > 0)
            {
                notesListView.Items[0].Selected = true;
            }
            else
            {
                noteEditor.Clear();
            }
        }

        private void notesListView_DoubleClick(object sender, EventArgs e)
        {
            btnEditNote_Click(sender, e);
        }

        private void notesListView_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (notesListView.SelectedItems.Count > 0 &&
                notesListView.SelectedItems[0].Tag is Note note)
            {
                noteEditor.Text = note.Content ?? "";
            }
            else
            {
                noteEditor.Clear();
            }
        }

        private void btnAddNote_Click(object sender, EventArgs e)
        {
            var chapters = _dbContext.GetChaptersByProjectId(_project.Id);
            var newNote = new Note { ProjectId = _project.Id };
            var form = new NoteForm(newNote, _dbContext, chapters, true);

            if (form.ShowDialog() == DialogResult.OK)
            {
                LoadNotes();
            }
        }

        private void btnEditNote_Click(object sender, EventArgs e)
        {
            if (notesListView.SelectedItems.Count > 0 &&
                notesListView.SelectedItems[0].Tag is Note note)
            {
                var chapters = _dbContext.GetChaptersByProjectId(_project.Id);
                var form = new NoteForm(note, _dbContext, chapters);

                if (form.ShowDialog() == DialogResult.OK)
                {
                    LoadNotes();
                }
            }
            else
            {
                MessageBox.Show("Выберите заметку для редактирования", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnDeleteNote_Click(object sender, EventArgs e)
        {
            if (notesListView.SelectedItems.Count > 0 &&
                notesListView.SelectedItems[0].Tag is Note note)
            {
                if (MessageBox.Show($"Удалить заметку \"{note.Title}\"?", "Подтверждение",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    _dbContext.DeleteNote(note.Id);
                    LoadNotes();
                }
            }
        }
    }
}