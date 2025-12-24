using System;
//using System.Data.SqlClient;
using Microsoft.Data.SqlClient;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using System.ComponentModel;
using System.Security.Cryptography;
using ЛР__2_TreeView.Models;

namespace ЛР__2_TreeView
{
    public partial class MainForm : Form
    {
        public string ConnectionString = @"Data Source=SERPL;Initial Catalog=Optimizer;User ID=user1;Password=sa;Connect Timeout=30;Encrypt=True;Trust Server Certificate=True;Application Intent=ReadWrite;Multi Subnet Failover=False";

        public MainForm()
        {
            InitializeComponent();
            treeView.AllowDrop = true;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            обновитьДеревоToolStripMenuItem.Enabled = false;
            удалитьДеревоToolStripMenuItem.Enabled = false;
            добавитьПреподавателяToolStripMenuItem.Enabled = false;

        }
        private void удалитьДеревоToolStripMenuItem_Click(object sender, EventArgs e)
        {
            treeView.Nodes.Clear();
            вывестиДеревоToolStripMenuItem.Enabled = true;
            обновитьДеревоToolStripMenuItem.Enabled = false;
            удалитьДеревоToolStripMenuItem.Enabled = false;
            добавитьПреподавателяToolStripMenuItem.Enabled = false;
        }

        private void обновитьДеревоToolStripMenuItem_Click(object sender, EventArgs e)
        {
            удалитьДеревоToolStripMenuItem_Click(sender, e);
            вывестиToolStripMenuItem_Click(sender, e);
        }


        private void treeView_NodeMouseClick(object sender, TreeNodeMouseClickEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                treeView.SelectedNode = e.Node;

                // Проверяем, были ли дочерние узлы уже загружены
                if (e.Node.Parent == null && e.Node.Nodes.Count == 0)
                {
                    LoadSubject(e.Node, e.Node.Tag.ToString());
                }
                else if (e.Node.ContextMenuStrip == subjectContextMenu && e.Node.Nodes.Count == 0)
                {
                    LoadClass(e.Node, e.Node.Tag.ToString());
                }
            }
        }

        private void вывестиToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SqlConnection conn = new SqlConnection(ConnectionString);
            conn.Open();
            var sqlq = "SELECT * FROM [Teachers]";
            var cmd = new SqlCommand(sqlq, conn);
            using (var dr = cmd.ExecuteReader())
            {
                while (dr.Read())
                {
                    TreeNode node = new TreeNode(dr["Name"].ToString(), 0, 0);
                    treeView.Nodes.Add(node);
                    node.Tag = dr["id"].ToString();
                    node.ContextMenuStrip = teacherContextMenu;
                    LoadSubject(node, dr["id"].ToString());
                }
            }
            conn.Close();
            вывестиДеревоToolStripMenuItem.Enabled = false;
            обновитьДеревоToolStripMenuItem.Enabled = true;
            удалитьДеревоToolStripMenuItem.Enabled = true;
            добавитьПреподавателяToolStripMenuItem.Enabled = true;
        }

        void LoadSubject(TreeNode parent, string teacherId)
        {
            if (string.IsNullOrEmpty(teacherId))
            {
                MessageBox.Show("Ошибка: teacherId не может быть null или пустым.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Очищаем дочерние узлы перед загрузкой
            parent.Nodes.Clear();

            using (var conn = new SqlConnection(ConnectionString))
            {
                conn.Open();
                var sqlq = $"SELECT * FROM [Subjects] WHERE [teacher_id] = {teacherId}";
                var cmd = new SqlCommand(sqlq, conn);
                TreeNode node = new TreeNode();
                using (var dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        node = new TreeNode(dr["Name"].ToString(), 1, 1);
                        parent.Nodes.Add(node);
                        node.Tag = dr["id"]?.ToString(); // Безопасное получение subjectId
                        node.ContextMenuStrip = subjectContextMenu;
                        LoadClass(node, dr["id"].ToString());
                    }
                }
            }
        }

        void LoadClass(TreeNode parent, string subjectId)
        {
            SqlConnection conn = new SqlConnection(ConnectionString);
            conn.Open();
            var sqlq = $"SELECT * FROM [Classes] WHERE [subject_id] = {subjectId}";
            var cmd = new SqlCommand(sqlq, conn);
            TreeNode node = new TreeNode();
            using (var dr = cmd.ExecuteReader())
            {
                while (dr.Read())
                {
                    node = new TreeNode(dr["room"].ToString(), 2, 2);
                    parent.Nodes.Add(node);
                    node.Tag = dr["id"].ToString();
                    node.ContextMenuStrip = classesContextMenu;
                }
            }
            conn.Close();
        }

        private void treeView_AfterSelect(object sender, TreeViewEventArgs e)
        {
            if (e.Node.Checked == false)
            {
                if (e.Node.Parent == null)
                {
                    // Проверяем, были ли дочерние узлы уже загружены
                    if (e.Node.Nodes.Count == 0)
                    {
                        LoadSubject(e.Node, e.Node.Tag.ToString());
                    }
                    e.Node.Checked = true;
                }
                else
                {
                    if (e.Node.ContextMenuStrip == subjectContextMenu)
                    {
                        // Проверяем, были ли дочерние узлы уже загружены
                        if (e.Node.Nodes.Count == 0)
                        {
                            LoadClass(e.Node, e.Node.Tag.ToString());
                        }
                        e.Node.Checked = true;
                    }
                }
            }
        }


        //////////////////////////////////////////////////////////////////////////////////////////
        // DRAG&DROP
        //////////////////////////////////////////////////////////////////////////////////////////

        private TreeNode _lastHighlightedNode = null; // Последний подсвеченный узел

        private void treeView_DragOver(object sender, DragEventArgs e)
        {
            // Получаем координаты курсора
            Point pt = treeView.PointToClient(new Point(e.X, e.Y));

            // Получаем узел, над которым находится курсор
            TreeNode targetNode = treeView.GetNodeAt(pt);

            // Если узел изменился, сбрасываем подсветку предыдущего узла
            if (_lastHighlightedNode != null && _lastHighlightedNode != targetNode)
            {
                _lastHighlightedNode.BackColor = treeView.BackColor; // Возвращаем исходный цвет
                _lastHighlightedNode.ForeColor = treeView.ForeColor;
            }

            // Подсвечиваем новый узел
            if (targetNode != null)
            {
                targetNode.BackColor = Color.LightBlue; // Подсветка цветом
                targetNode.ForeColor = Color.Black;
                _lastHighlightedNode = targetNode; // Запоминаем узел
            }

            // Разрешаем перетаскивание
            e.Effect = DragDropEffects.Move;
        }

        private void treeView_DragLeave(object sender, EventArgs e)
        {
            // Сбрасываем подсветку, если курсор покинул TreeView
            if (_lastHighlightedNode != null)
            {
                _lastHighlightedNode.BackColor = treeView.BackColor;
                _lastHighlightedNode.ForeColor = treeView.ForeColor;
                _lastHighlightedNode = null;
            }
        }

        private void treeView_ItemDrag(object sender, ItemDragEventArgs e)
        {
            // Начало перетаскивания
            DoDragDrop(e.Item, DragDropEffects.Move);
        }

        private void treeView_DragEnter(object sender, DragEventArgs e)
        {
            // Разрешаем перетаскивание только узлов TreeView
            if (e.Data.GetDataPresent(typeof(TreeNode)))
            {
                e.Effect = DragDropEffects.Move;
            }
            else
            {
                e.Effect = DragDropEffects.None;
            }
        }

        private void treeView_DragDrop(object sender, DragEventArgs e)
        {
            // Сбрасываем подсветку
            if (_lastHighlightedNode != null)
            {
                _lastHighlightedNode.BackColor = treeView.BackColor;
                _lastHighlightedNode.ForeColor = treeView.ForeColor;
                _lastHighlightedNode = null;
            }

            // Получаем перетаскиваемый узел
            TreeNode draggedNode = (TreeNode)e.Data.GetData(typeof(TreeNode));

            // Получаем координаты курсора
            Point pt = treeView.PointToClient(new Point(e.X, e.Y));

            // Получаем узел, на который был произведен дроп
            TreeNode targetNode = treeView.GetNodeAt(pt);

            // Если целевой узел не найден, попробуем найти его родителя
            if (targetNode == null)
            {
                // Ищем ближайший узел (преподавателя) по координатам
                foreach (TreeNode node in treeView.Nodes)
                {
                    if (node.Bounds.Contains(pt))
                    {
                        targetNode = node;
                        break;
                    }
                }
            }

            // Проверяем, что целевой узел не null и не является самим перетаскиваемым узлом
            if (targetNode != null && draggedNode != targetNode)
            {
                // Логика перемещения узла
                if (draggedNode.ContextMenuStrip == subjectContextMenu && targetNode.ContextMenuStrip == teacherContextMenu)
                {
                    // Перемещение предмета к другому преподавателю
                    MoveSubjectToTeacher(draggedNode, targetNode);
                }
                else if (draggedNode.ContextMenuStrip == classesContextMenu && targetNode.ContextMenuStrip == subjectContextMenu)
                {
                    // Перемещение занятия к другому предмету
                    MoveClassToSubject(draggedNode, targetNode);
                }
                else
                {
                    // Сообщение выводится только в случае, если перемещение невозможно
                    MessageBox.Show("Невозможно переместить узел в эту позицию.");
                }
            }
        }

        private void MoveSubjectToTeacher(TreeNode subjectNode, TreeNode teacherNode)
        {
            // Получаем ID предмета и нового преподавателя
            int subjectId = int.Parse(subjectNode.Tag.ToString());
            int newTeacherId = int.Parse(teacherNode.Tag.ToString());

            // Обновляем данные в базе данных
            using (var cn = new SqlConnection(ConnectionString))
            {
                cn.Open();
                string strSql = @"UPDATE Subjects SET teacher_id=@teacher_id WHERE id=@id";
                var cmd = new SqlCommand(strSql, cn);
                cmd.Parameters.AddWithValue(@"teacher_id", newTeacherId);
                cmd.Parameters.AddWithValue(@"id", subjectId);
                cmd.ExecuteNonQuery();
            }

            // Перемещаем узел в TreeView
            subjectNode.Remove();
            teacherNode.Nodes.Add(subjectNode);
            teacherNode.Expand(); // Раскрываем узел преподавателя, чтобы показать перемещенный предмет
        }

        private void MoveClassToSubject(TreeNode classNode, TreeNode subjectNode)
        {
            // Получаем ID занятия и нового предмета
            int classId = int.Parse(classNode.Tag.ToString());
            int newSubjectId = int.Parse(subjectNode.Tag.ToString());

            // Обновляем данные в базе данных
            using (var cn = new SqlConnection(ConnectionString))
            {
                cn.Open();
                string strSql = @"UPDATE Classes SET subject_id=@subject_id WHERE id=@id";
                var cmd = new SqlCommand(strSql, cn);
                cmd.Parameters.AddWithValue(@"subject_id", newSubjectId);
                cmd.Parameters.AddWithValue(@"id", classId);
                cmd.ExecuteNonQuery();
            }

            // Перемещаем узел в TreeView
            classNode.Remove();
            subjectNode.Nodes.Add(classNode);
            subjectNode.Expand();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show("Вы уверены, что хотите выйти?", "Подтверждение выхода",
        MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                // Закрываем текущую форму
                this.Close();

            }
        }


        //////////////////////////////////////////////////////////////////////////////////////////
        // КОНТЕКСТНОЕ МЕНЮ
        //////////////////////////////////////////////////////////////////////////////////////////

        private void contextMenuStripNodeTeacher_Opening(object sender, CancelEventArgs e)
        {
            if (treeView.SelectedNode != null)
            {
                if (treeView.SelectedNode.ContextMenuStrip != teacherContextMenu)
                {
                    удалитьToolStripMenuItem.Enabled = false;
                    изменитьToolStripMenuItem.Enabled = false;
                    добавитьToolStripMenuItem.Enabled = false;
                }
                else
                {
                    удалитьToolStripMenuItem.Enabled = true;
                    изменитьToolStripMenuItem.Enabled = true;
                    добавитьToolStripMenuItem.Enabled = true;
                }
            }
            else
            {
                удалитьToolStripMenuItem.Enabled = false;
                изменитьToolStripMenuItem.Enabled = false;
                добавитьToolStripMenuItem.Enabled = false;
            }
        }

        private void contextMenuStripNodeSubject_Opening(object sender, CancelEventArgs e)
        {
            if (treeView.SelectedNode != null)
            {
                if (treeView.SelectedNode.ContextMenuStrip != subjectContextMenu)
                {
                    удалитьToolStripMenuItem2.Enabled = false;
                    изменитьToolStripMenuItem2.Enabled = false;
                    добавитьToolStripMenuItem1.Enabled = false;
                }
                else
                {
                    удалитьToolStripMenuItem2.Enabled = true;
                    изменитьToolStripMenuItem2.Enabled = true;
                    добавитьToolStripMenuItem1.Enabled = true;
                }
            }
            else
            {
                удалитьToolStripMenuItem2.Enabled = false;
                изменитьToolStripMenuItem2.Enabled = false;
                добавитьToolStripMenuItem1.Enabled = false;
            }
        }

        private void contextMenuStripNodeClass_Opening(object sender, CancelEventArgs e)
        {
            if (treeView.SelectedNode != null)
            {
                if (treeView.SelectedNode.ContextMenuStrip != classesContextMenu)
                {
                    удалитьToolStripMenuItem1.Enabled = false;
                    изменитьToolStripMenuItem1.Enabled = false;
                }
                else
                {
                    удалитьToolStripMenuItem1.Enabled = true;
                    изменитьToolStripMenuItem1.Enabled = true;
                }
            }
            else
            {
                удалитьToolStripMenuItem1.Enabled = false;
                изменитьToolStripMenuItem1.Enabled = false;
            }
        }

        //////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        ///CRUD
        //////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        private void добавитьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (treeView.SelectedNode == null || treeView.SelectedNode.ContextMenuStrip != teacherContextMenu)
                return;

            var frm = new EditSubject();
            frm.isEditMode = false; // Режим добавления

            if (frm.ShowDialog() == DialogResult.OK)
            {
                using (var cn = new SqlConnection(ConnectionString))
                {
                    cn.Open();

                    // SQL-запрос для добавления предмета
                    string strSql = @"INSERT INTO Subjects (name, teacher_id) VALUES (@name, @teacher_id)";
                    var cmd = new SqlCommand(strSql, cn);
                    cmd.Parameters.AddWithValue(@"name", frm.NameSubject);
                    cmd.Parameters.AddWithValue(@"teacher_id", treeView.SelectedNode.Tag); // Id преподавателя

                    cmd.ExecuteNonQuery();
                }

                // Добавление нового узла в TreeView без перезагрузки данных
                var newNode = new TreeNode(frm.NameSubject, 1, 1);
                newNode.Tag = GetLastInsertedId("Subjects"); // Получаем ID новой записи
                newNode.ContextMenuStrip = subjectContextMenu;
                treeView.SelectedNode.Nodes.Add(newNode);
            }
        }

        private void добавитьПреподавателяToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var frm = new EditTeacher();
            frm.isEditMode = false; // Режим добавления

            if (frm.ShowDialog() == DialogResult.OK)
            {
                using (var cn = new SqlConnection(ConnectionString))
                {
                    cn.Open();

                    // SQL-запрос для добавления преподавателя
                    string strSql = @"INSERT INTO Teachers (name, email) VALUES (@name, @email)";
                    var cmd = new SqlCommand(strSql, cn);
                    cmd.Parameters.AddWithValue(@"name", frm.NameTeacher);
                    cmd.Parameters.AddWithValue(@"email", frm.EmailTeacher);

                    cmd.ExecuteNonQuery();
                }

                // Добавление нового узла в TreeView без перезагрузки данных
                var newNode = new TreeNode(frm.NameTeacher, 0, 0);
                newNode.Tag = GetLastInsertedId("Teachers"); // Получаем ID новой записи
                newNode.ContextMenuStrip = teacherContextMenu;
                treeView.Nodes.Add(newNode);
            }
        }

        private void добавитьToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            if (treeView.SelectedNode == null || treeView.SelectedNode.ContextMenuStrip != subjectContextMenu)
                return;

            var frm = new EditClass();
            frm.isEditMode = false; // Режим добавления

            if (frm.ShowDialog() == DialogResult.OK)
            {
                using (var cn = new SqlConnection(ConnectionString))
                {
                    cn.Open();

                    // SQL-запрос для добавления занятия
                    string strSql = @"INSERT INTO Classes (room, subject_id) VALUES (@room, @subject_id)";
                    var cmd = new SqlCommand(strSql, cn);
                    cmd.Parameters.AddWithValue(@"room", frm.RoomClass);
                    cmd.Parameters.AddWithValue(@"subject_id", treeView.SelectedNode.Tag); // Id предмета

                    cmd.ExecuteNonQuery();
                }

                // Добавление нового узла в TreeView без перезагрузки данных
                var newNode = new TreeNode(frm.RoomClass, 2, 2);
                newNode.Tag = GetLastInsertedId("Classes"); // Получаем ID новой записи
                newNode.ContextMenuStrip = classesContextMenu;
                treeView.SelectedNode.Nodes.Add(newNode);
            }
        }

        private int GetLastInsertedId(string tableName)
        {
            using (var cn = new SqlConnection(ConnectionString))
            {
                cn.Open();
                var cmd = new SqlCommand($"SELECT IDENT_CURRENT('{tableName}')", cn);
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        private void изменитьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (treeView.SelectedNode == null)
                return;

            // Загрузка текущего email преподавателя из базы данных
            string currentEmail = "";
            using (var cn = new SqlConnection())
            {
                cn.ConnectionString = ConnectionString;
                cn.Open();

                // SQL-запрос для получения email преподавателя
                string strSql = @"SELECT email FROM Teachers WHERE id=@id";
                var cmd = new SqlCommand(strSql, cn);
                cmd.Parameters.AddWithValue(@"id", treeView.SelectedNode.Tag);

                using (var dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        currentEmail = dr["email"]?.ToString() ?? string.Empty; // Исправлено
                    }
                }
            }

            var frm = new EditTeacher();
            frm.isEditMode = true; // Режим редактирования
            frm.NameTeacher = treeView.SelectedNode.Text;
            frm.EmailTeacher = currentEmail;

            if (frm.ShowDialog() == DialogResult.OK)
            {
                using (var cn = new SqlConnection())
                {
                    cn.ConnectionString = ConnectionString;
                    cn.Open();

                    // SQL-запрос для обновления преподавателя
                    string strSql = @"UPDATE Teachers SET name=@name, email=@email WHERE id=@id";
                    var cmd = new SqlCommand(strSql, cn);
                    cmd.Parameters.AddWithValue(@"name", frm.NameTeacher);
                    cmd.Parameters.AddWithValue(@"email", frm.EmailTeacher);
                    cmd.Parameters.AddWithValue(@"id", treeView.SelectedNode.Tag);

                    cmd.ExecuteNonQuery();
                }

                // Обновление текста узла в TreeView
                treeView.SelectedNode.Text = frm.NameTeacher;
            }
        }
        private void изменитьToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            if (treeView.SelectedNode == null || treeView.SelectedNode.ContextMenuStrip != subjectContextMenu)
                return;

            var frm = new EditSubject();
            frm.isEditMode = true; // Режим редактирования
            frm.NameSubject = treeView.SelectedNode.Text; // Передача текущего названия

            if (frm.ShowDialog() == DialogResult.OK)
            {
                using (var cn = new SqlConnection())
                {
                    cn.ConnectionString = ConnectionString;
                    cn.Open();

                    // SQL-запрос для обновления предмета
                    string strSql = @"UPDATE Subjects SET name=@name WHERE id=@id";
                    var cmd = new SqlCommand(strSql, cn);
                    cmd.Parameters.AddWithValue(@"name", frm.NameSubject);
                    cmd.Parameters.AddWithValue(@"id", treeView.SelectedNode.Tag);

                    cmd.ExecuteNonQuery();
                }

                // Обновление текста узла в TreeView
                treeView.SelectedNode.Text = frm.NameSubject;
            }
        }

        private void изменитьToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            if (treeView.SelectedNode == null || treeView.SelectedNode.ContextMenuStrip != classesContextMenu)
                return;

            var frm = new EditClass();
            frm.isEditMode = true; // Режим редактирования
            frm.RoomClass = treeView.SelectedNode.Text; // Передача текущих данных

            if (frm.ShowDialog() == DialogResult.OK)
            {
                using (var cn = new SqlConnection(ConnectionString))
                {
                    cn.Open();

                    // SQL-запрос для обновления занятия
                    string strSql = @"UPDATE Classes SET room=@room WHERE id=@id";
                    var cmd = new SqlCommand(strSql, cn);
                    cmd.Parameters.AddWithValue(@"room", frm.RoomClass);
                    cmd.Parameters.AddWithValue(@"id", treeView.SelectedNode.Tag);

                    cmd.ExecuteNonQuery();
                }

                // Обновление текста узла в TreeView
                treeView.SelectedNode.Text = frm.RoomClass;
            }
        }

        private void удалитьToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            if (treeView.SelectedNode == null || treeView.SelectedNode.ContextMenuStrip != teacherContextMenu)
                return;

            // Подтверждение удаления
            var result = MessageBox.Show("Вы уверены, что хотите удалить преподавателя?", "Подтверждение удаления", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result != DialogResult.Yes)
                return;

            using (var cn = new SqlConnection(ConnectionString))
            {
                cn.Open();

                // SQL-запрос для удаления преподавателя
                string strSql = @"DELETE FROM Teachers WHERE id=@id";
                var cmd = new SqlCommand(strSql, cn);
                cmd.Parameters.AddWithValue(@"id", treeView.SelectedNode.Tag);

                cmd.ExecuteNonQuery();
            }

            // Удаление узла из TreeView
            treeView.SelectedNode.Remove();
        }

        private void удалитьToolStripMenuItem1_Click_1(object sender, EventArgs e)
        {
            if (treeView.SelectedNode == null || treeView.SelectedNode.ContextMenuStrip != subjectContextMenu)
                return;

            // Подтверждение удаления
            var result = MessageBox.Show("Вы уверены, что хотите удалить предмет?", "Подтверждение удаления", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result != DialogResult.Yes)
                return;

            using (var cn = new SqlConnection(ConnectionString))
            {
                cn.Open();

                // SQL-запрос для удаления предмета
                string strSql = @"DELETE FROM Subjects WHERE id=@id";
                var cmd = new SqlCommand(strSql, cn);
                cmd.Parameters.AddWithValue(@"id", treeView.SelectedNode.Tag);

                cmd.ExecuteNonQuery();
            }

            // Удаление узла из TreeView
            treeView.SelectedNode.Remove();
        }

        private void удалитьToolStripMenuItem2_Click_1(object sender, EventArgs e)
        {
            if (treeView.SelectedNode == null || treeView.SelectedNode.ContextMenuStrip != classesContextMenu)
                return;

            // Подтверждение удаления
            var result = MessageBox.Show("Вы уверены, что хотите удалить занятие?", "Подтверждение удаления", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result != DialogResult.Yes)
                return;

            using (var cn = new SqlConnection(ConnectionString))
            {
                cn.Open();

                // SQL-запрос для удаления занятия
                string strSql = @"DELETE FROM Classes WHERE id=@id";
                var cmd = new SqlCommand(strSql, cn);
                cmd.Parameters.AddWithValue(@"id", treeView.SelectedNode.Tag);

                cmd.ExecuteNonQuery();
            }

            // Удаление узла из TreeView
            treeView.SelectedNode.Remove();
        }


        ///////////////////////////////////////////////////////////////
        // ЗАГРУЗИТЬ ВСЁ - ПО ТРЕБОВАНИЮ
        ///////////////////////////////////////////////////////////////

        private void BtnLoadAll_Click(object sender, EventArgs e)
        {
            treeView.Nodes.Clear();

            using (var db = new OptimizerContext())
            {
                var teachers = db.Teachers
                                 .Include(t => t.Subjects)
                                 .ThenInclude(s => s.Classes)
                                 .ToList();

                foreach (var teacher in teachers)
                {
                    var teacherNode = new TreeNode(teacher.Name,0,0) { Tag = teacher.Id };

                    foreach (var subject in teacher.Subjects)
                    {
                        var subjectNode = new TreeNode(subject.Name,1,1) { Tag = subject.Id };

                        foreach (var classItem in subject.Classes)
                        {
                            var classNode = new TreeNode($"Аудитория {classItem.Room}",2,2) { Tag = classItem.Id };
                            subjectNode.Nodes.Add(classNode);
                        }

                        if (subjectNode.Nodes.Count > 0) subjectNode.Expand();
                        teacherNode.Nodes.Add(subjectNode);
                    }

                    if (teacherNode.Nodes.Count > 0) teacherNode.Expand();
                    treeView.Nodes.Add(teacherNode);
                }

                UpdateDataCount();
            }
        }
        private void BtnLoadTeachers_Click(object sender, EventArgs e)
        {
            treeView.Nodes.Clear();

            using (var db = new OptimizerContext())
            {
                var teachers = db.Teachers.ToList();

                foreach (var teacher in teachers)
                {
                    var teacherNode = new TreeNode(teacher.Name,0,0) { Tag = teacher.Id };

                    // Проверяем, есть ли у преподавателя предметы, чтобы показать "+"
                    bool hasSubjects = db.Subjects.Any(s => s.TeacherId == teacher.Id);
                    if (hasSubjects) teacherNode.Nodes.Add(new TreeNode("Загрузка..."));

                    treeView.Nodes.Add(teacherNode);
                }

                UpdateDataCount();
            }
        }
        private void treeView_BeforeExpand(object sender, TreeViewCancelEventArgs e)
        {
            if (e.Node.Nodes.Count == 1 && e.Node.Nodes[0].Text == "Загрузка...")
            {
                e.Node.Nodes.Clear();

                if (e.Node.Level == 0) // Уровень преподавателей
                {
                    int teacherId = (int)e.Node.Tag;

                    using (var db = new OptimizerContext())
                    {
                        var subjects = db.Subjects.Where(s => s.TeacherId == teacherId).ToList();

                        foreach (var subject in subjects)
                        {
                            var subjectNode = new TreeNode(subject.Name,1,1) { Tag = subject.Id };

                            // Проверяем, есть ли у предмета занятия
                            bool hasClasses = db.Classes.Any(c => c.SubjectId == subject.Id);
                            if (hasClasses) subjectNode.Nodes.Add(new TreeNode("Загрузка..."));

                            e.Node.Nodes.Add(subjectNode);
                        }
                    }
                }
                else if (e.Node.Level == 1) // Уровень предметов
                {
                    int subjectId = (int)e.Node.Tag;

                    using (var db = new OptimizerContext())
                    {
                        var classes = db.Classes.Where(c => c.SubjectId == subjectId).ToList();

                        foreach (var classItem in classes)
                        {
                            var classNode = new TreeNode($"Аудитория {classItem.Room}",2,2) { Tag = classItem.Id };
                            e.Node.Nodes.Add(classNode);
                        }
                    }
                }

                UpdateDataCount();
            }
        }
        private void UpdateDataCount()
        {
            int teacherCount = 0;
            int subjectCount = 0;
            int classCount = 0;

            // Считаем загруженных преподавателей
            foreach (TreeNode teacherNode in treeView.Nodes)
            {
                teacherCount++;
                subjectCount += teacherNode.Nodes.Count;

                // Считаем загруженные занятия
                foreach (TreeNode subjectNode in teacherNode.Nodes)
                {
                    classCount += subjectNode.Nodes.Count;
                }
            }

            int totalCount = teacherCount + subjectCount + classCount;
            lblDataCount.Text = $"Загружено записей: {totalCount} (Преподаватели: {teacherCount}, Предметы: {subjectCount}, Занятия: {classCount})";
        }
    }
}