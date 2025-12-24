namespace ЛР__2_TreeView
{
    partial class UserManagementForm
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
            listViewUsers = new ListView();
            columnHeader1 = new ColumnHeader();
            columnHeader2 = new ColumnHeader();
            columnHeader3 = new ColumnHeader();
            btnDeleteUser = new Button();
            btnEditUser = new Button();
            btnAddUser = new Button();
            label1 = new Label();
            button1 = new Button();
            button2 = new Button();
            SuspendLayout();
            // 
            // listViewUsers
            // 
            listViewUsers.Columns.AddRange(new ColumnHeader[] { columnHeader1, columnHeader2, columnHeader3 });
            listViewUsers.Location = new Point(12, 51);
            listViewUsers.Name = "listViewUsers";
            listViewUsers.Size = new Size(927, 399);
            listViewUsers.TabIndex = 0;
            listViewUsers.UseCompatibleStateImageBehavior = false;
            listViewUsers.View = View.Details;
            // 
            // columnHeader1
            // 
            columnHeader1.Text = "Имя";
            columnHeader1.Width = 240;
            // 
            // columnHeader2
            // 
            columnHeader2.Text = "Администратор";
            columnHeader2.Width = 200;
            // 
            // columnHeader3
            // 
            columnHeader3.Text = "Активен";
            columnHeader3.Width = 120;
            // 
            // btnDeleteUser
            // 
            btnDeleteUser.Location = new Point(753, 467);
            btnDeleteUser.Name = "btnDeleteUser";
            btnDeleteUser.Size = new Size(186, 46);
            btnDeleteUser.TabIndex = 1;
            btnDeleteUser.Text = "Удалить";
            btnDeleteUser.UseVisualStyleBackColor = true;
            btnDeleteUser.Click += btnDeleteUser_Click;
            // 
            // btnEditUser
            // 
            btnEditUser.Location = new Point(561, 467);
            btnEditUser.Name = "btnEditUser";
            btnEditUser.Size = new Size(186, 46);
            btnEditUser.TabIndex = 2;
            btnEditUser.Text = "Изменить";
            btnEditUser.UseVisualStyleBackColor = true;
            btnEditUser.Click += btnEditUser_Click;
            // 
            // btnAddUser
            // 
            btnAddUser.Location = new Point(369, 467);
            btnAddUser.Name = "btnAddUser";
            btnAddUser.Size = new Size(186, 46);
            btnAddUser.TabIndex = 3;
            btnAddUser.Text = "Добавить";
            btnAddUser.UseVisualStyleBackColor = true;
            btnAddUser.Click += btnAddUser_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(236, 25);
            label1.TabIndex = 4;
            label1.Text = "Добро пожаловать, админ!";
            // 
            // button1
            // 
            button1.Location = new Point(753, 9);
            button1.Name = "button1";
            button1.Size = new Size(186, 36);
            button1.TabIndex = 5;
            button1.Text = "Выход";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.Location = new Point(12, 467);
            button2.Name = "button2";
            button2.Size = new Size(211, 46);
            button2.TabIndex = 6;
            button2.Text = "Обновить";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // UserManagementForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(951, 525);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(label1);
            Controls.Add(btnAddUser);
            Controls.Add(btnEditUser);
            Controls.Add(btnDeleteUser);
            Controls.Add(listViewUsers);
            Name = "UserManagementForm";
            Text = "UserForm";
            Load += UserForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListView listViewUsers;
        private ColumnHeader columnHeader1;
        private ColumnHeader columnHeader2;
        private ColumnHeader columnHeader3;
        private Button btnDeleteUser;
        private Button btnEditUser;
        private Button btnAddUser;
        private Label label1;
        private Button button1;
        private Button button2;
    }
}