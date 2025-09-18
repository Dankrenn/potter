namespace potter
{
    partial class ProjectForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.contextMenuChapters = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.addChapterMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.addSubChapterMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.editChapterMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.deleteChapterMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tabNotes = new System.Windows.Forms.TabPage();
            this.splitContainerNotes = new System.Windows.Forms.SplitContainer();
            this.notesListView = new System.Windows.Forms.ListView();
            this.columnHeaderNoteTitle = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeaderNoteChapter = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeaderNoteDate = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.panelNotesControls = new System.Windows.Forms.Panel();
            this.btnDeleteNote = new System.Windows.Forms.Button();
            this.btnEditNote = new System.Windows.Forms.Button();
            this.btnAddNote = new System.Windows.Forms.Button();
            this.noteEditor = new System.Windows.Forms.RichTextBox();
            this.tabStructure = new System.Windows.Forms.TabPage();
            this.splitContainerStructure = new System.Windows.Forms.SplitContainer();
            this.graphPanel = new System.Windows.Forms.Panel();
            this.relationsListView = new System.Windows.Forms.ListView();
            this.columnHeaderCharacter1 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeaderCharacter2 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeaderRelationType = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.panelStructureControls = new System.Windows.Forms.Panel();
            this.btnDeleteRelation = new System.Windows.Forms.Button();
            this.btnEditRelation = new System.Windows.Forms.Button();
            this.btnAddRelation = new System.Windows.Forms.Button();
            this.tabLocations = new System.Windows.Forms.TabPage();
            this.splitContainerLocations = new System.Windows.Forms.SplitContainer();
            this.locationListView = new System.Windows.Forms.ListView();
            this.columnHeaderLocationName = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeaderLocationType = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeaderLocationClimate = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.panelLocationControls = new System.Windows.Forms.Panel();
            this.label2 = new System.Windows.Forms.Label();
            this.cmbLocationFilter = new System.Windows.Forms.ComboBox();
            this.btnDeleteLocation = new System.Windows.Forms.Button();
            this.btnEditLocation = new System.Windows.Forms.Button();
            this.btnAddLocation = new System.Windows.Forms.Button();
            this.tabCharacters = new System.Windows.Forms.TabPage();
            this.splitContainerCharacters = new System.Windows.Forms.SplitContainer();
            this.characterListView = new System.Windows.Forms.ListView();
            this.columnHeaderName = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeaderRole = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeaderAge = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.panelCharacterControls = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.cmbCharacterFilter = new System.Windows.Forms.ComboBox();
            this.btnDeleteCharacter = new System.Windows.Forms.Button();
            this.btnEditCharacter = new System.Windows.Forms.Button();
            this.btnAddCharacter = new System.Windows.Forms.Button();
            this.tabText = new System.Windows.Forms.TabPage();
            this.splitText = new System.Windows.Forms.SplitContainer();
            this.treeChapters = new System.Windows.Forms.TreeView();
            this.textEditor = new System.Windows.Forms.RichTextBox();
            this.btnSaveText = new System.Windows.Forms.Button();
            this.tabControl = new System.Windows.Forms.TabControl();
            this.contextMenuChapters.SuspendLayout();
            this.tabNotes.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerNotes)).BeginInit();
            this.splitContainerNotes.Panel1.SuspendLayout();
            this.splitContainerNotes.Panel2.SuspendLayout();
            this.splitContainerNotes.SuspendLayout();
            this.panelNotesControls.SuspendLayout();
            this.tabStructure.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerStructure)).BeginInit();
            this.splitContainerStructure.Panel1.SuspendLayout();
            this.splitContainerStructure.Panel2.SuspendLayout();
            this.splitContainerStructure.SuspendLayout();
            this.panelStructureControls.SuspendLayout();
            this.tabLocations.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerLocations)).BeginInit();
            this.splitContainerLocations.Panel1.SuspendLayout();
            this.splitContainerLocations.Panel2.SuspendLayout();
            this.splitContainerLocations.SuspendLayout();
            this.panelLocationControls.SuspendLayout();
            this.tabCharacters.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerCharacters)).BeginInit();
            this.splitContainerCharacters.Panel1.SuspendLayout();
            this.splitContainerCharacters.Panel2.SuspendLayout();
            this.splitContainerCharacters.SuspendLayout();
            this.panelCharacterControls.SuspendLayout();
            this.tabText.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitText)).BeginInit();
            this.splitText.Panel1.SuspendLayout();
            this.splitText.Panel2.SuspendLayout();
            this.splitText.SuspendLayout();
            this.tabControl.SuspendLayout();
            this.SuspendLayout();
            // 
            // contextMenuChapters
            // 
            this.contextMenuChapters.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.addChapterMenuItem,
            this.addSubChapterMenuItem,
            this.editChapterMenuItem,
            this.deleteChapterMenuItem});
            this.contextMenuChapters.Name = "contextMenuChapters";
            this.contextMenuChapters.Size = new System.Drawing.Size(208, 92);
            // 
            // addChapterMenuItem
            // 
            this.addChapterMenuItem.Name = "addChapterMenuItem";
            this.addChapterMenuItem.Size = new System.Drawing.Size(207, 22);
            this.addChapterMenuItem.Text = "Добавить главу";
            this.addChapterMenuItem.Click += new System.EventHandler(this.AddChapterMenuItem_Click);
            // 
            // addSubChapterMenuItem
            // 
            this.addSubChapterMenuItem.Name = "addSubChapterMenuItem";
            this.addSubChapterMenuItem.Size = new System.Drawing.Size(207, 22);
            this.addSubChapterMenuItem.Text = "Добавить подглаву";
            this.addSubChapterMenuItem.Click += new System.EventHandler(this.AddSubChapterMenuItem_Click);
            // 
            // editChapterMenuItem
            // 
            this.editChapterMenuItem.Name = "editChapterMenuItem";
            this.editChapterMenuItem.Size = new System.Drawing.Size(207, 22);
            this.editChapterMenuItem.Text = "Редактировать название";
            this.editChapterMenuItem.Click += new System.EventHandler(this.EditChapterMenuItem_Click);
            // 
            // deleteChapterMenuItem
            // 
            this.deleteChapterMenuItem.Name = "deleteChapterMenuItem";
            this.deleteChapterMenuItem.Size = new System.Drawing.Size(207, 22);
            this.deleteChapterMenuItem.Text = "Удалить главу";
            this.deleteChapterMenuItem.Click += new System.EventHandler(this.DeleteChapterMenuItem_Click);
            // 
            // tabNotes
            // 
            this.tabNotes.Controls.Add(this.splitContainerNotes);
            this.tabNotes.Location = new System.Drawing.Point(4, 26);
            this.tabNotes.Name = "tabNotes";
            this.tabNotes.Padding = new System.Windows.Forms.Padding(3);
            this.tabNotes.Size = new System.Drawing.Size(892, 570);
            this.tabNotes.TabIndex = 4;
            this.tabNotes.Text = "Заметки";
            this.tabNotes.UseVisualStyleBackColor = true;
            // 
            // splitContainerNotes
            // 
            this.splitContainerNotes.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainerNotes.Location = new System.Drawing.Point(3, 3);
            this.splitContainerNotes.Name = "splitContainerNotes";
            // 
            // splitContainerNotes.Panel1
            // 
            this.splitContainerNotes.Panel1.Controls.Add(this.notesListView);
            this.splitContainerNotes.Panel1.Controls.Add(this.panelNotesControls);
            // 
            // splitContainerNotes.Panel2
            // 
            this.splitContainerNotes.Panel2.Controls.Add(this.noteEditor);
            this.splitContainerNotes.Size = new System.Drawing.Size(886, 564);
            this.splitContainerNotes.SplitterDistance = 400;
            this.splitContainerNotes.TabIndex = 0;
            // 
            // notesListView
            // 
            this.notesListView.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeaderNoteTitle,
            this.columnHeaderNoteChapter,
            this.columnHeaderNoteDate});
            this.notesListView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.notesListView.FullRowSelect = true;
            this.notesListView.GridLines = true;
            this.notesListView.HideSelection = false;
            this.notesListView.Location = new System.Drawing.Point(0, 0);
            this.notesListView.MultiSelect = false;
            this.notesListView.Name = "notesListView";
            this.notesListView.Size = new System.Drawing.Size(400, 464);
            this.notesListView.TabIndex = 0;
            this.notesListView.UseCompatibleStateImageBehavior = false;
            this.notesListView.View = System.Windows.Forms.View.Details;
            this.notesListView.DoubleClick += new System.EventHandler(this.notesListView_DoubleClick);
            // 
            // columnHeaderNoteTitle
            // 
            this.columnHeaderNoteTitle.Text = "Заголовок";
            this.columnHeaderNoteTitle.Width = 150;
            // 
            // columnHeaderNoteChapter
            // 
            this.columnHeaderNoteChapter.Text = "Глава";
            this.columnHeaderNoteChapter.Width = 120;
            // 
            // columnHeaderNoteDate
            // 
            this.columnHeaderNoteDate.Text = "Дата создания";
            this.columnHeaderNoteDate.Width = 120;
            // 
            // panelNotesControls
            // 
            this.panelNotesControls.Controls.Add(this.btnDeleteNote);
            this.panelNotesControls.Controls.Add(this.btnEditNote);
            this.panelNotesControls.Controls.Add(this.btnAddNote);
            this.panelNotesControls.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelNotesControls.Location = new System.Drawing.Point(0, 464);
            this.panelNotesControls.Name = "panelNotesControls";
            this.panelNotesControls.Size = new System.Drawing.Size(400, 100);
            this.panelNotesControls.TabIndex = 1;
            // 
            // btnDeleteNote
            // 
            this.btnDeleteNote.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnDeleteNote.Location = new System.Drawing.Point(20, 70);
            this.btnDeleteNote.Name = "btnDeleteNote";
            this.btnDeleteNote.Size = new System.Drawing.Size(360, 25);
            this.btnDeleteNote.TabIndex = 2;
            this.btnDeleteNote.Text = "Удалить заметку";
            this.btnDeleteNote.UseVisualStyleBackColor = true;
            this.btnDeleteNote.Click += new System.EventHandler(this.btnDeleteNote_Click);
            // 
            // btnEditNote
            // 
            this.btnEditNote.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnEditNote.Location = new System.Drawing.Point(20, 40);
            this.btnEditNote.Name = "btnEditNote";
            this.btnEditNote.Size = new System.Drawing.Size(360, 25);
            this.btnEditNote.TabIndex = 1;
            this.btnEditNote.Text = "Редактировать заметку";
            this.btnEditNote.UseVisualStyleBackColor = true;
            this.btnEditNote.Click += new System.EventHandler(this.btnEditNote_Click);
            // 
            // btnAddNote
            // 
            this.btnAddNote.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnAddNote.Location = new System.Drawing.Point(20, 10);
            this.btnAddNote.Name = "btnAddNote";
            this.btnAddNote.Size = new System.Drawing.Size(360, 25);
            this.btnAddNote.TabIndex = 0;
            this.btnAddNote.Text = "Добавить заметку";
            this.btnAddNote.UseVisualStyleBackColor = true;
            this.btnAddNote.Click += new System.EventHandler(this.btnAddNote_Click);
            // 
            // noteEditor
            // 
            this.noteEditor.Dock = System.Windows.Forms.DockStyle.Fill;
            this.noteEditor.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.noteEditor.Location = new System.Drawing.Point(0, 0);
            this.noteEditor.Name = "noteEditor";
            this.noteEditor.Size = new System.Drawing.Size(482, 564);
            this.noteEditor.TabIndex = 0;
            this.noteEditor.Text = "";
            // 
            // tabStructure
            // 
            this.tabStructure.Controls.Add(this.splitContainerStructure);
            this.tabStructure.Location = new System.Drawing.Point(4, 26);
            this.tabStructure.Name = "tabStructure";
            this.tabStructure.Padding = new System.Windows.Forms.Padding(3);
            this.tabStructure.Size = new System.Drawing.Size(892, 570);
            this.tabStructure.TabIndex = 3;
            this.tabStructure.Text = "Структура";
            this.tabStructure.UseVisualStyleBackColor = true;
            // 
            // splitContainerStructure
            // 
            this.splitContainerStructure.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainerStructure.Location = new System.Drawing.Point(3, 3);
            this.splitContainerStructure.Name = "splitContainerStructure";
            // 
            // splitContainerStructure.Panel1
            // 
            this.splitContainerStructure.Panel1.Controls.Add(this.graphPanel);
            // 
            // splitContainerStructure.Panel2
            // 
            this.splitContainerStructure.Panel2.Controls.Add(this.relationsListView);
            this.splitContainerStructure.Panel2.Controls.Add(this.panelStructureControls);
            this.splitContainerStructure.Size = new System.Drawing.Size(886, 564);
            this.splitContainerStructure.SplitterDistance = 600;
            this.splitContainerStructure.TabIndex = 0;
            // 
            // graphPanel
            // 
            this.graphPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.graphPanel.Location = new System.Drawing.Point(0, 0);
            this.graphPanel.Name = "graphPanel";
            this.graphPanel.Size = new System.Drawing.Size(600, 564);
            this.graphPanel.TabIndex = 0;
            this.graphPanel.Paint += new System.Windows.Forms.PaintEventHandler(this.graphPanel_Paint);
            // 
            // relationsListView
            // 
            this.relationsListView.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeaderCharacter1,
            this.columnHeaderCharacter2,
            this.columnHeaderRelationType});
            this.relationsListView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.relationsListView.FullRowSelect = true;
            this.relationsListView.GridLines = true;
            this.relationsListView.HideSelection = false;
            this.relationsListView.Location = new System.Drawing.Point(0, 0);
            this.relationsListView.MultiSelect = false;
            this.relationsListView.Name = "relationsListView";
            this.relationsListView.Size = new System.Drawing.Size(282, 464);
            this.relationsListView.TabIndex = 0;
            this.relationsListView.UseCompatibleStateImageBehavior = false;
            this.relationsListView.View = System.Windows.Forms.View.Details;
            this.relationsListView.DoubleClick += new System.EventHandler(this.relationsListView_DoubleClick);
            // 
            // columnHeaderCharacter1
            // 
            this.columnHeaderCharacter1.Text = "Персонаж 1";
            this.columnHeaderCharacter1.Width = 120;
            // 
            // columnHeaderCharacter2
            // 
            this.columnHeaderCharacter2.Text = "Персонаж 2";
            this.columnHeaderCharacter2.Width = 120;
            // 
            // columnHeaderRelationType
            // 
            this.columnHeaderRelationType.Text = "Тип связи";
            this.columnHeaderRelationType.Width = 150;
            // 
            // panelStructureControls
            // 
            this.panelStructureControls.Controls.Add(this.btnDeleteRelation);
            this.panelStructureControls.Controls.Add(this.btnEditRelation);
            this.panelStructureControls.Controls.Add(this.btnAddRelation);
            this.panelStructureControls.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelStructureControls.Location = new System.Drawing.Point(0, 464);
            this.panelStructureControls.Name = "panelStructureControls";
            this.panelStructureControls.Size = new System.Drawing.Size(282, 100);
            this.panelStructureControls.TabIndex = 1;
            // 
            // btnDeleteRelation
            // 
            this.btnDeleteRelation.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnDeleteRelation.Location = new System.Drawing.Point(20, 60);
            this.btnDeleteRelation.Name = "btnDeleteRelation";
            this.btnDeleteRelation.Size = new System.Drawing.Size(240, 30);
            this.btnDeleteRelation.TabIndex = 2;
            this.btnDeleteRelation.Text = "Удалить связь";
            this.btnDeleteRelation.UseVisualStyleBackColor = true;
            this.btnDeleteRelation.Click += new System.EventHandler(this.btnDeleteRelation_Click);
            // 
            // btnEditRelation
            // 
            this.btnEditRelation.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnEditRelation.Location = new System.Drawing.Point(20, 30);
            this.btnEditRelation.Name = "btnEditRelation";
            this.btnEditRelation.Size = new System.Drawing.Size(240, 30);
            this.btnEditRelation.TabIndex = 1;
            this.btnEditRelation.Text = "Редактировать связь";
            this.btnEditRelation.UseVisualStyleBackColor = true;
            this.btnEditRelation.Click += new System.EventHandler(this.btnEditRelation_Click);
            // 
            // btnAddRelation
            // 
            this.btnAddRelation.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnAddRelation.Location = new System.Drawing.Point(20, 0);
            this.btnAddRelation.Name = "btnAddRelation";
            this.btnAddRelation.Size = new System.Drawing.Size(240, 30);
            this.btnAddRelation.TabIndex = 0;
            this.btnAddRelation.Text = "Добавить связь";
            this.btnAddRelation.UseVisualStyleBackColor = true;
            this.btnAddRelation.Click += new System.EventHandler(this.btnAddRelation_Click);
            // 
            // tabLocations
            // 
            this.tabLocations.Controls.Add(this.splitContainerLocations);
            this.tabLocations.Location = new System.Drawing.Point(4, 26);
            this.tabLocations.Name = "tabLocations";
            this.tabLocations.Padding = new System.Windows.Forms.Padding(3);
            this.tabLocations.Size = new System.Drawing.Size(892, 570);
            this.tabLocations.TabIndex = 2;
            this.tabLocations.Text = "Локации";
            this.tabLocations.UseVisualStyleBackColor = true;
            // 
            // splitContainerLocations
            // 
            this.splitContainerLocations.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainerLocations.Location = new System.Drawing.Point(3, 3);
            this.splitContainerLocations.Name = "splitContainerLocations";
            // 
            // splitContainerLocations.Panel1
            // 
            this.splitContainerLocations.Panel1.Controls.Add(this.locationListView);
            // 
            // splitContainerLocations.Panel2
            // 
            this.splitContainerLocations.Panel2.Controls.Add(this.panelLocationControls);
            this.splitContainerLocations.Size = new System.Drawing.Size(886, 564);
            this.splitContainerLocations.SplitterDistance = 600;
            this.splitContainerLocations.TabIndex = 0;
            // 
            // locationListView
            // 
            this.locationListView.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeaderLocationName,
            this.columnHeaderLocationType,
            this.columnHeaderLocationClimate});
            this.locationListView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.locationListView.FullRowSelect = true;
            this.locationListView.GridLines = true;
            this.locationListView.HideSelection = false;
            this.locationListView.Location = new System.Drawing.Point(0, 0);
            this.locationListView.MultiSelect = false;
            this.locationListView.Name = "locationListView";
            this.locationListView.Size = new System.Drawing.Size(600, 564);
            this.locationListView.TabIndex = 0;
            this.locationListView.UseCompatibleStateImageBehavior = false;
            this.locationListView.View = System.Windows.Forms.View.Details;
            this.locationListView.DoubleClick += new System.EventHandler(this.locationListView_DoubleClick);
            // 
            // columnHeaderLocationName
            // 
            this.columnHeaderLocationName.Text = "Название";
            this.columnHeaderLocationName.Width = 200;
            // 
            // columnHeaderLocationType
            // 
            this.columnHeaderLocationType.Text = "Тип";
            this.columnHeaderLocationType.Width = 150;
            // 
            // columnHeaderLocationClimate
            // 
            this.columnHeaderLocationClimate.Text = "Климат";
            this.columnHeaderLocationClimate.Width = 150;
            // 
            // panelLocationControls
            // 
            this.panelLocationControls.Controls.Add(this.label2);
            this.panelLocationControls.Controls.Add(this.cmbLocationFilter);
            this.panelLocationControls.Controls.Add(this.btnDeleteLocation);
            this.panelLocationControls.Controls.Add(this.btnEditLocation);
            this.panelLocationControls.Controls.Add(this.btnAddLocation);
            this.panelLocationControls.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelLocationControls.Location = new System.Drawing.Point(0, 0);
            this.panelLocationControls.Name = "panelLocationControls";
            this.panelLocationControls.Size = new System.Drawing.Size(282, 564);
            this.panelLocationControls.TabIndex = 0;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.label2.Location = new System.Drawing.Point(20, 230);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(58, 19);
            this.label2.TabIndex = 6;
            this.label2.Text = "Фильтр:";
            // 
            // cmbLocationFilter
            // 
            this.cmbLocationFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbLocationFilter.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbLocationFilter.FormattingEnabled = true;
            this.cmbLocationFilter.Items.AddRange(new object[] {
            "Все",
            "Город",
            "Деревня",
            "Здание",
            "Природа",
            "Планета"});
            this.cmbLocationFilter.Location = new System.Drawing.Point(20, 250);
            this.cmbLocationFilter.Name = "cmbLocationFilter";
            this.cmbLocationFilter.Size = new System.Drawing.Size(240, 25);
            this.cmbLocationFilter.TabIndex = 5;
            this.cmbLocationFilter.SelectedIndexChanged += new System.EventHandler(this.cmbLocationFilter_SelectedIndexChanged);
            // 
            // btnDeleteLocation
            // 
            this.btnDeleteLocation.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnDeleteLocation.Location = new System.Drawing.Point(20, 180);
            this.btnDeleteLocation.Name = "btnDeleteLocation";
            this.btnDeleteLocation.Size = new System.Drawing.Size(240, 35);
            this.btnDeleteLocation.TabIndex = 4;
            this.btnDeleteLocation.Text = "Удалить";
            this.btnDeleteLocation.UseVisualStyleBackColor = true;
            this.btnDeleteLocation.Click += new System.EventHandler(this.btnDeleteLocation_Click);
            // 
            // btnEditLocation
            // 
            this.btnEditLocation.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnEditLocation.Location = new System.Drawing.Point(20, 130);
            this.btnEditLocation.Name = "btnEditLocation";
            this.btnEditLocation.Size = new System.Drawing.Size(240, 35);
            this.btnEditLocation.TabIndex = 3;
            this.btnEditLocation.Text = "Редактировать";
            this.btnEditLocation.UseVisualStyleBackColor = true;
            this.btnEditLocation.Click += new System.EventHandler(this.btnEditLocation_Click);
            // 
            // btnAddLocation
            // 
            this.btnAddLocation.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnAddLocation.Location = new System.Drawing.Point(20, 80);
            this.btnAddLocation.Name = "btnAddLocation";
            this.btnAddLocation.Size = new System.Drawing.Size(240, 35);
            this.btnAddLocation.TabIndex = 2;
            this.btnAddLocation.Text = "Добавить";
            this.btnAddLocation.UseVisualStyleBackColor = true;
            this.btnAddLocation.Click += new System.EventHandler(this.btnAddLocation_Click);
            // 
            // tabCharacters
            // 
            this.tabCharacters.Controls.Add(this.splitContainerCharacters);
            this.tabCharacters.Location = new System.Drawing.Point(4, 26);
            this.tabCharacters.Name = "tabCharacters";
            this.tabCharacters.Padding = new System.Windows.Forms.Padding(3);
            this.tabCharacters.Size = new System.Drawing.Size(892, 570);
            this.tabCharacters.TabIndex = 1;
            this.tabCharacters.Text = "Персонажи";
            this.tabCharacters.UseVisualStyleBackColor = true;
            // 
            // splitContainerCharacters
            // 
            this.splitContainerCharacters.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainerCharacters.Location = new System.Drawing.Point(3, 3);
            this.splitContainerCharacters.Name = "splitContainerCharacters";
            // 
            // splitContainerCharacters.Panel1
            // 
            this.splitContainerCharacters.Panel1.Controls.Add(this.characterListView);
            // 
            // splitContainerCharacters.Panel2
            // 
            this.splitContainerCharacters.Panel2.Controls.Add(this.panelCharacterControls);
            this.splitContainerCharacters.Size = new System.Drawing.Size(886, 564);
            this.splitContainerCharacters.SplitterDistance = 600;
            this.splitContainerCharacters.TabIndex = 0;
            // 
            // characterListView
            // 
            this.characterListView.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeaderName,
            this.columnHeaderRole,
            this.columnHeaderAge});
            this.characterListView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.characterListView.FullRowSelect = true;
            this.characterListView.GridLines = true;
            this.characterListView.HideSelection = false;
            this.characterListView.Location = new System.Drawing.Point(0, 0);
            this.characterListView.MultiSelect = false;
            this.characterListView.Name = "characterListView";
            this.characterListView.Size = new System.Drawing.Size(600, 564);
            this.characterListView.TabIndex = 0;
            this.characterListView.UseCompatibleStateImageBehavior = false;
            this.characterListView.View = System.Windows.Forms.View.Details;
            this.characterListView.DoubleClick += new System.EventHandler(this.characterListView_DoubleClick);
            // 
            // columnHeaderName
            // 
            this.columnHeaderName.Text = "Имя";
            this.columnHeaderName.Width = 200;
            // 
            // columnHeaderRole
            // 
            this.columnHeaderRole.Text = "Роль";
            this.columnHeaderRole.Width = 150;
            // 
            // columnHeaderAge
            // 
            this.columnHeaderAge.Text = "Возраст";
            this.columnHeaderAge.Width = 80;
            // 
            // panelCharacterControls
            // 
            this.panelCharacterControls.Controls.Add(this.label1);
            this.panelCharacterControls.Controls.Add(this.cmbCharacterFilter);
            this.panelCharacterControls.Controls.Add(this.btnDeleteCharacter);
            this.panelCharacterControls.Controls.Add(this.btnEditCharacter);
            this.panelCharacterControls.Controls.Add(this.btnAddCharacter);
            this.panelCharacterControls.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelCharacterControls.Location = new System.Drawing.Point(0, 0);
            this.panelCharacterControls.Name = "panelCharacterControls";
            this.panelCharacterControls.Size = new System.Drawing.Size(282, 564);
            this.panelCharacterControls.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.label1.Location = new System.Drawing.Point(20, 230);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(58, 19);
            this.label1.TabIndex = 6;
            this.label1.Text = "Фильтр:";
            // 
            // cmbCharacterFilter
            // 
            this.cmbCharacterFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCharacterFilter.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbCharacterFilter.FormattingEnabled = true;
            this.cmbCharacterFilter.Items.AddRange(new object[] {
            "Все",
            "Главный",
            "Второстепенный",
            "Антагонист",
            "Эпизодический"});
            this.cmbCharacterFilter.Location = new System.Drawing.Point(20, 250);
            this.cmbCharacterFilter.Name = "cmbCharacterFilter";
            this.cmbCharacterFilter.Size = new System.Drawing.Size(240, 25);
            this.cmbCharacterFilter.TabIndex = 5;
            this.cmbCharacterFilter.SelectedIndexChanged += new System.EventHandler(this.cmbCharacterFilter_SelectedIndexChanged);
            // 
            // btnDeleteCharacter
            // 
            this.btnDeleteCharacter.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnDeleteCharacter.Location = new System.Drawing.Point(20, 180);
            this.btnDeleteCharacter.Name = "btnDeleteCharacter";
            this.btnDeleteCharacter.Size = new System.Drawing.Size(240, 35);
            this.btnDeleteCharacter.TabIndex = 4;
            this.btnDeleteCharacter.Text = "Удалить";
            this.btnDeleteCharacter.UseVisualStyleBackColor = true;
            this.btnDeleteCharacter.Click += new System.EventHandler(this.btnDeleteCharacter_Click);
            // 
            // btnEditCharacter
            // 
            this.btnEditCharacter.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnEditCharacter.Location = new System.Drawing.Point(20, 130);
            this.btnEditCharacter.Name = "btnEditCharacter";
            this.btnEditCharacter.Size = new System.Drawing.Size(240, 35);
            this.btnEditCharacter.TabIndex = 3;
            this.btnEditCharacter.Text = "Редактировать";
            this.btnEditCharacter.UseVisualStyleBackColor = true;
            this.btnEditCharacter.Click += new System.EventHandler(this.btnEditCharacter_Click);
            // 
            // btnAddCharacter
            // 
            this.btnAddCharacter.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnAddCharacter.Location = new System.Drawing.Point(20, 80);
            this.btnAddCharacter.Name = "btnAddCharacter";
            this.btnAddCharacter.Size = new System.Drawing.Size(240, 35);
            this.btnAddCharacter.TabIndex = 2;
            this.btnAddCharacter.Text = "Добавить";
            this.btnAddCharacter.UseVisualStyleBackColor = true;
            this.btnAddCharacter.Click += new System.EventHandler(this.btnAddCharacter_Click);
            // 
            // tabText
            // 
            this.tabText.Controls.Add(this.splitText);
            this.tabText.Location = new System.Drawing.Point(4, 26);
            this.tabText.Name = "tabText";
            this.tabText.Padding = new System.Windows.Forms.Padding(3);
            this.tabText.Size = new System.Drawing.Size(892, 570);
            this.tabText.TabIndex = 0;
            this.tabText.Text = "Текст";
            this.tabText.UseVisualStyleBackColor = true;
            // 
            // splitText
            // 
            this.splitText.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitText.Location = new System.Drawing.Point(3, 3);
            this.splitText.Name = "splitText";
            // 
            // splitText.Panel1
            // 
            this.splitText.Panel1.Controls.Add(this.treeChapters);
            // 
            // splitText.Panel2
            // 
            this.splitText.Panel2.Controls.Add(this.textEditor);
            this.splitText.Panel2.Controls.Add(this.btnSaveText);
            this.splitText.Size = new System.Drawing.Size(886, 564);
            this.splitText.SplitterDistance = 250;
            this.splitText.TabIndex = 0;
            // 
            // treeChapters
            // 
            this.treeChapters.ContextMenuStrip = this.contextMenuChapters;
            this.treeChapters.Dock = System.Windows.Forms.DockStyle.Fill;
            this.treeChapters.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.treeChapters.Location = new System.Drawing.Point(0, 0);
            this.treeChapters.Name = "treeChapters";
            this.treeChapters.Size = new System.Drawing.Size(250, 564);
            this.treeChapters.TabIndex = 0;
            // 
            // textEditor
            // 
            this.textEditor.Dock = System.Windows.Forms.DockStyle.Fill;
            this.textEditor.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.textEditor.Location = new System.Drawing.Point(0, 0);
            this.textEditor.Name = "textEditor";
            this.textEditor.Size = new System.Drawing.Size(632, 534);
            this.textEditor.TabIndex = 0;
            this.textEditor.Text = "";
            // 
            // btnSaveText
            // 
            this.btnSaveText.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btnSaveText.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnSaveText.Location = new System.Drawing.Point(0, 534);
            this.btnSaveText.Name = "btnSaveText";
            this.btnSaveText.Size = new System.Drawing.Size(632, 30);
            this.btnSaveText.TabIndex = 1;
            this.btnSaveText.Text = "Сохранить";
            this.btnSaveText.UseVisualStyleBackColor = true;
            this.btnSaveText.Click += new System.EventHandler(this.btnSaveText_Click);
            // 
            // tabControl
            // 
            this.tabControl.Controls.Add(this.tabText);
            this.tabControl.Controls.Add(this.tabCharacters);
            this.tabControl.Controls.Add(this.tabLocations);
            this.tabControl.Controls.Add(this.tabStructure);
            this.tabControl.Controls.Add(this.tabNotes);
            this.tabControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.tabControl.Location = new System.Drawing.Point(0, 0);
            this.tabControl.Name = "tabControl";
            this.tabControl.SelectedIndex = 0;
            this.tabControl.Size = new System.Drawing.Size(900, 600);
            this.tabControl.TabIndex = 0;
            // 
            // ProjectForm
            // 
            this.ClientSize = new System.Drawing.Size(900, 600);
            this.Controls.Add(this.tabControl);
            this.Name = "ProjectForm";
            this.Text = "Проект";
            this.contextMenuChapters.ResumeLayout(false);
            this.tabNotes.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerNotes)).EndInit();
            this.splitContainerNotes.Panel1.ResumeLayout(false);
            this.splitContainerNotes.Panel2.ResumeLayout(false);
            this.splitContainerNotes.ResumeLayout(false);
            this.panelNotesControls.ResumeLayout(false);
            this.tabStructure.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerStructure)).EndInit();
            this.splitContainerStructure.Panel1.ResumeLayout(false);
            this.splitContainerStructure.Panel2.ResumeLayout(false);
            this.splitContainerStructure.ResumeLayout(false);
            this.panelStructureControls.ResumeLayout(false);
            this.tabLocations.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerLocations)).EndInit();
            this.splitContainerLocations.Panel1.ResumeLayout(false);
            this.splitContainerLocations.Panel2.ResumeLayout(false);
            this.splitContainerLocations.ResumeLayout(false);
            this.panelLocationControls.ResumeLayout(false);
            this.panelLocationControls.PerformLayout();
            this.tabCharacters.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerCharacters)).EndInit();
            this.splitContainerCharacters.Panel1.ResumeLayout(false);
            this.splitContainerCharacters.Panel2.ResumeLayout(false);
            this.splitContainerCharacters.ResumeLayout(false);
            this.panelCharacterControls.ResumeLayout(false);
            this.panelCharacterControls.PerformLayout();
            this.tabText.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitText)).EndInit();
            this.splitText.Panel1.ResumeLayout(false);
            this.splitText.Panel2.ResumeLayout(false);
            this.splitText.ResumeLayout(false);
            this.tabControl.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.ContextMenuStrip contextMenuChapters;
        private System.Windows.Forms.ToolStripMenuItem addChapterMenuItem;
        private System.Windows.Forms.ToolStripMenuItem addSubChapterMenuItem;
        private System.Windows.Forms.ToolStripMenuItem editChapterMenuItem;
        private System.Windows.Forms.ToolStripMenuItem deleteChapterMenuItem;
        private System.Windows.Forms.TabPage tabNotes;
        private System.Windows.Forms.SplitContainer splitContainerNotes;
        private System.Windows.Forms.ListView notesListView;
        private System.Windows.Forms.ColumnHeader columnHeaderNoteTitle;
        private System.Windows.Forms.ColumnHeader columnHeaderNoteChapter;
        private System.Windows.Forms.ColumnHeader columnHeaderNoteDate;
        private System.Windows.Forms.Panel panelNotesControls;
        private System.Windows.Forms.Button btnDeleteNote;
        private System.Windows.Forms.Button btnEditNote;
        private System.Windows.Forms.Button btnAddNote;
        private System.Windows.Forms.RichTextBox noteEditor;
        private System.Windows.Forms.TabPage tabStructure;
        private System.Windows.Forms.SplitContainer splitContainerStructure;
        private System.Windows.Forms.Panel graphPanel;
        private System.Windows.Forms.ListView relationsListView;
        private System.Windows.Forms.ColumnHeader columnHeaderCharacter1;
        private System.Windows.Forms.ColumnHeader columnHeaderCharacter2;
        private System.Windows.Forms.ColumnHeader columnHeaderRelationType;
        private System.Windows.Forms.Panel panelStructureControls;
        private System.Windows.Forms.Button btnDeleteRelation;
        private System.Windows.Forms.Button btnEditRelation;
        private System.Windows.Forms.Button btnAddRelation;
        private System.Windows.Forms.TabPage tabLocations;
        private System.Windows.Forms.SplitContainer splitContainerLocations;
        private System.Windows.Forms.ListView locationListView;
        private System.Windows.Forms.ColumnHeader columnHeaderLocationName;
        private System.Windows.Forms.ColumnHeader columnHeaderLocationType;
        private System.Windows.Forms.ColumnHeader columnHeaderLocationClimate;
        private System.Windows.Forms.Panel panelLocationControls;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cmbLocationFilter;
        private System.Windows.Forms.Button btnDeleteLocation;
        private System.Windows.Forms.Button btnEditLocation;
        private System.Windows.Forms.Button btnAddLocation;
        private System.Windows.Forms.TabPage tabCharacters;
        private System.Windows.Forms.SplitContainer splitContainerCharacters;
        private System.Windows.Forms.ListView characterListView;
        private System.Windows.Forms.ColumnHeader columnHeaderName;
        private System.Windows.Forms.ColumnHeader columnHeaderRole;
        private System.Windows.Forms.ColumnHeader columnHeaderAge;
        private System.Windows.Forms.Panel panelCharacterControls;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cmbCharacterFilter;
        private System.Windows.Forms.Button btnDeleteCharacter;
        private System.Windows.Forms.Button btnEditCharacter;
        private System.Windows.Forms.Button btnAddCharacter;
        private System.Windows.Forms.TabPage tabText;
        private System.Windows.Forms.SplitContainer splitText;
        private System.Windows.Forms.TreeView treeChapters;
        private System.Windows.Forms.RichTextBox textEditor;
        private System.Windows.Forms.Button btnSaveText;
        private System.Windows.Forms.TabControl tabControl;
    }
}