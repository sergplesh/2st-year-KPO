namespace ЛР__2_TreeView
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            treeView = new TreeView();
            treeContextMenu = new ContextMenuStrip(components);
            вывестиДеревоToolStripMenuItem = new ToolStripMenuItem();
            обновитьДеревоToolStripMenuItem = new ToolStripMenuItem();
            удалитьДеревоToolStripMenuItem = new ToolStripMenuItem();
            добавитьПреподавателяToolStripMenuItem = new ToolStripMenuItem();
            imageList1 = new ImageList(components);
            teacherContextMenu = new ContextMenuStrip(components);
            добавитьToolStripMenuItem = new ToolStripMenuItem();
            изменитьToolStripMenuItem = new ToolStripMenuItem();
            toolStripMenuItem1 = new ToolStripSeparator();
            удалитьToolStripMenuItem = new ToolStripMenuItem();
            subjectContextMenu = new ContextMenuStrip(components);
            добавитьToolStripMenuItem1 = new ToolStripMenuItem();
            изменитьToolStripMenuItem1 = new ToolStripMenuItem();
            удалитьToolStripMenuItem1 = new ToolStripMenuItem();
            classesContextMenu = new ContextMenuStrip(components);
            изменитьToolStripMenuItem2 = new ToolStripMenuItem();
            удалитьToolStripMenuItem2 = new ToolStripMenuItem();
            BtnLoadAll = new Button();
            BtnLoadTeachers = new Button();
            btnExit = new Button();
            lblDataCount = new Label();
            label1 = new Label();
            treeContextMenu.SuspendLayout();
            teacherContextMenu.SuspendLayout();
            subjectContextMenu.SuspendLayout();
            classesContextMenu.SuspendLayout();
            SuspendLayout();
            // 
            // treeView
            // 
            treeView.ContextMenuStrip = treeContextMenu;
            treeView.ImageIndex = 0;
            treeView.ImageList = imageList1;
            treeView.Location = new Point(12, 49);
            treeView.Name = "treeView";
            treeView.SelectedImageIndex = 0;
            treeView.Size = new Size(776, 501);
            treeView.TabIndex = 1;
            treeView.BeforeExpand += treeView_BeforeExpand;
            treeView.ItemDrag += treeView_ItemDrag;
            treeView.AfterSelect += treeView_AfterSelect;
            treeView.NodeMouseClick += treeView_NodeMouseClick;
            treeView.DragDrop += treeView_DragDrop;
            treeView.DragEnter += treeView_DragEnter;
            treeView.DragOver += treeView_DragOver;
            treeView.DragLeave += treeView_DragLeave;
            // 
            // treeContextMenu
            // 
            treeContextMenu.ImageScalingSize = new Size(24, 24);
            treeContextMenu.Items.AddRange(new ToolStripItem[] { вывестиДеревоToolStripMenuItem, обновитьДеревоToolStripMenuItem, удалитьДеревоToolStripMenuItem, добавитьПреподавателяToolStripMenuItem });
            treeContextMenu.Name = "treeContextMenu";
            treeContextMenu.Size = new Size(291, 132);
            // 
            // вывестиДеревоToolStripMenuItem
            // 
            вывестиДеревоToolStripMenuItem.Name = "вывестиДеревоToolStripMenuItem";
            вывестиДеревоToolStripMenuItem.Size = new Size(290, 32);
            вывестиДеревоToolStripMenuItem.Text = "Вывести дерево";
            вывестиДеревоToolStripMenuItem.Click += вывестиToolStripMenuItem_Click;
            // 
            // обновитьДеревоToolStripMenuItem
            // 
            обновитьДеревоToolStripMenuItem.Name = "обновитьДеревоToolStripMenuItem";
            обновитьДеревоToolStripMenuItem.Size = new Size(290, 32);
            обновитьДеревоToolStripMenuItem.Text = "Обновить дерево";
            обновитьДеревоToolStripMenuItem.Click += обновитьДеревоToolStripMenuItem_Click;
            // 
            // удалитьДеревоToolStripMenuItem
            // 
            удалитьДеревоToolStripMenuItem.Name = "удалитьДеревоToolStripMenuItem";
            удалитьДеревоToolStripMenuItem.Size = new Size(290, 32);
            удалитьДеревоToolStripMenuItem.Text = "Удалить дерево";
            удалитьДеревоToolStripMenuItem.Click += удалитьДеревоToolStripMenuItem_Click;
            // 
            // добавитьПреподавателяToolStripMenuItem
            // 
            добавитьПреподавателяToolStripMenuItem.Name = "добавитьПреподавателяToolStripMenuItem";
            добавитьПреподавателяToolStripMenuItem.Size = new Size(290, 32);
            добавитьПреподавателяToolStripMenuItem.Text = "Добавить преподавателя";
            добавитьПреподавателяToolStripMenuItem.Click += добавитьПреподавателяToolStripMenuItem_Click;
            // 
            // imageList1
            // 
            imageList1.ColorDepth = ColorDepth.Depth32Bit;
            imageList1.ImageStream = (ImageListStreamer)resources.GetObject("imageList1.ImageStream");
            imageList1.TransparentColor = Color.Transparent;
            imageList1.Images.SetKeyName(0, "3069198_cap_education_hat_school_icon.png");
            imageList1.Images.SetKeyName(1, "3069185_book_education_learn_school_icon.png");
            imageList1.Images.SetKeyName(2, "6570709_class_education_learning_online_student_icon.png");
            // 
            // teacherContextMenu
            // 
            teacherContextMenu.ImageScalingSize = new Size(24, 24);
            teacherContextMenu.Items.AddRange(new ToolStripItem[] { добавитьToolStripMenuItem, изменитьToolStripMenuItem, toolStripMenuItem1, удалитьToolStripMenuItem });
            teacherContextMenu.Name = "contextMenuStrip1";
            teacherContextMenu.Size = new Size(249, 106);
            teacherContextMenu.Opening += contextMenuStripNodeTeacher_Opening;
            // 
            // добавитьToolStripMenuItem
            // 
            добавитьToolStripMenuItem.Name = "добавитьToolStripMenuItem";
            добавитьToolStripMenuItem.Size = new Size(248, 32);
            добавитьToolStripMenuItem.Text = "Добавить предмет...";
            добавитьToolStripMenuItem.Click += добавитьToolStripMenuItem_Click;
            // 
            // изменитьToolStripMenuItem
            // 
            изменитьToolStripMenuItem.Name = "изменитьToolStripMenuItem";
            изменитьToolStripMenuItem.Size = new Size(248, 32);
            изменитьToolStripMenuItem.Text = "Изменить...";
            изменитьToolStripMenuItem.Click += изменитьToolStripMenuItem_Click;
            // 
            // toolStripMenuItem1
            // 
            toolStripMenuItem1.Name = "toolStripMenuItem1";
            toolStripMenuItem1.Size = new Size(245, 6);
            // 
            // удалитьToolStripMenuItem
            // 
            удалитьToolStripMenuItem.Name = "удалитьToolStripMenuItem";
            удалитьToolStripMenuItem.Size = new Size(248, 32);
            удалитьToolStripMenuItem.Text = "Удалить";
            удалитьToolStripMenuItem.Click += удалитьToolStripMenuItem_Click_1;
            // 
            // subjectContextMenu
            // 
            subjectContextMenu.ImageScalingSize = new Size(24, 24);
            subjectContextMenu.Items.AddRange(new ToolStripItem[] { добавитьToolStripMenuItem1, изменитьToolStripMenuItem1, удалитьToolStripMenuItem1 });
            subjectContextMenu.Name = "subjectContextMenu";
            subjectContextMenu.Size = new Size(272, 100);
            subjectContextMenu.Opening += contextMenuStripNodeSubject_Opening;
            // 
            // добавитьToolStripMenuItem1
            // 
            добавитьToolStripMenuItem1.Name = "добавитьToolStripMenuItem1";
            добавитьToolStripMenuItem1.Size = new Size(271, 32);
            добавитьToolStripMenuItem1.Text = "Добавить аудиторию...";
            добавитьToolStripMenuItem1.Click += добавитьToolStripMenuItem1_Click;
            // 
            // изменитьToolStripMenuItem1
            // 
            изменитьToolStripMenuItem1.Name = "изменитьToolStripMenuItem1";
            изменитьToolStripMenuItem1.Size = new Size(271, 32);
            изменитьToolStripMenuItem1.Text = "Изменить";
            изменитьToolStripMenuItem1.Click += изменитьToolStripMenuItem1_Click;
            // 
            // удалитьToolStripMenuItem1
            // 
            удалитьToolStripMenuItem1.Name = "удалитьToolStripMenuItem1";
            удалитьToolStripMenuItem1.Size = new Size(271, 32);
            удалитьToolStripMenuItem1.Text = "Удалить";
            удалитьToolStripMenuItem1.Click += удалитьToolStripMenuItem1_Click_1;
            // 
            // classesContextMenu
            // 
            classesContextMenu.ImageScalingSize = new Size(24, 24);
            classesContextMenu.Items.AddRange(new ToolStripItem[] { изменитьToolStripMenuItem2, удалитьToolStripMenuItem2 });
            classesContextMenu.Name = "classesContextMenu";
            classesContextMenu.Size = new Size(164, 68);
            classesContextMenu.Opening += contextMenuStripNodeClass_Opening;
            // 
            // изменитьToolStripMenuItem2
            // 
            изменитьToolStripMenuItem2.Name = "изменитьToolStripMenuItem2";
            изменитьToolStripMenuItem2.Size = new Size(163, 32);
            изменитьToolStripMenuItem2.Text = "Изменить";
            изменитьToolStripMenuItem2.Click += изменитьToolStripMenuItem2_Click;
            // 
            // удалитьToolStripMenuItem2
            // 
            удалитьToolStripMenuItem2.Name = "удалитьToolStripMenuItem2";
            удалитьToolStripMenuItem2.Size = new Size(163, 32);
            удалитьToolStripMenuItem2.Text = "Удалить";
            удалитьToolStripMenuItem2.Click += удалитьToolStripMenuItem2_Click_1;
            // 
            // BtnLoadAll
            // 
            BtnLoadAll.Location = new Point(607, 609);
            BtnLoadAll.Name = "BtnLoadAll";
            BtnLoadAll.Size = new Size(181, 40);
            BtnLoadAll.TabIndex = 4;
            BtnLoadAll.Text = "Загрузить всё";
            BtnLoadAll.UseVisualStyleBackColor = true;
            BtnLoadAll.Click += BtnLoadAll_Click;
            // 
            // BtnLoadTeachers
            // 
            BtnLoadTeachers.Location = new Point(345, 609);
            BtnLoadTeachers.Name = "BtnLoadTeachers";
            BtnLoadTeachers.Size = new Size(247, 40);
            BtnLoadTeachers.TabIndex = 5;
            BtnLoadTeachers.Text = "Только преподавателей";
            BtnLoadTeachers.UseVisualStyleBackColor = true;
            BtnLoadTeachers.Click += BtnLoadTeachers_Click;
            // 
            // btnExit
            // 
            btnExit.Location = new Point(592, 6);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(196, 37);
            btnExit.TabIndex = 6;
            btnExit.Text = "Выход";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;
            // 
            // lblDataCount
            // 
            lblDataCount.AutoSize = true;
            lblDataCount.Location = new Point(21, 563);
            lblDataCount.Name = "lblDataCount";
            lblDataCount.Size = new Size(16, 25);
            lblDataCount.TabIndex = 7;
            lblDataCount.Text = ":";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 12);
            label1.Name = "label1";
            label1.Size = new Size(295, 25);
            label1.TabIndex = 8;
            label1.Text = "Добро пожаловать, пользователь!";
            // 
            // MainForm
            // 
            AllowDrop = true;
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 661);
            Controls.Add(label1);
            Controls.Add(lblDataCount);
            Controls.Add(btnExit);
            Controls.Add(BtnLoadTeachers);
            Controls.Add(BtnLoadAll);
            Controls.Add(treeView);
            Name = "MainForm";
            Text = "ИС \"Расписания занятий\"";
            Load += Form1_Load;
            treeContextMenu.ResumeLayout(false);
            teacherContextMenu.ResumeLayout(false);
            subjectContextMenu.ResumeLayout(false);
            classesContextMenu.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private TreeView treeView;
        private ContextMenuStrip teacherContextMenu;
        private ToolStripMenuItem добавитьToolStripMenuItem;
        private ToolStripMenuItem изменитьToolStripMenuItem;
        private ToolStripSeparator toolStripMenuItem1;
        private ToolStripMenuItem удалитьToolStripMenuItem;
        private ContextMenuStrip treeContextMenu;
        private ToolStripMenuItem вывестиДеревоToolStripMenuItem;
        private ToolStripMenuItem обновитьДеревоToolStripMenuItem;
        private ToolStripMenuItem удалитьДеревоToolStripMenuItem;
        private ToolStripMenuItem добавитьПреподавателяToolStripMenuItem;
        private ContextMenuStrip subjectContextMenu;
        private ToolStripMenuItem добавитьToolStripMenuItem1;
        private ToolStripMenuItem изменитьToolStripMenuItem1;
        private ToolStripMenuItem удалитьToolStripMenuItem1;
        private ContextMenuStrip classesContextMenu;
        private ToolStripMenuItem изменитьToolStripMenuItem2;
        private ToolStripMenuItem удалитьToolStripMenuItem2;
        private ImageList imageList1;
        private Button BtnLoadAll;
        private Button BtnLoadTeachers;
        private Button btnExit;
        private Label lblDataCount;
        private Label label1;
    }
}