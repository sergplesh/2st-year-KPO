namespace ЛР__2_TreeView
{
    partial class EditUserForm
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
            txtUsername = new TextBox();
            chkIsAdmin = new CheckBox();
            chkIsActive = new CheckBox();
            btnSave = new Button();
            btnCancel = new Button();
            label1 = new Label();
            txtPassword = new TextBox();
            label2 = new Label();
            lblRegistrationDate = new Label();
            label4 = new Label();
            label5 = new Label();
            SuspendLayout();
            // 
            // txtUsername
            // 
            txtUsername.Location = new Point(140, 36);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(320, 31);
            txtUsername.TabIndex = 0;
            // 
            // chkIsAdmin
            // 
            chkIsAdmin.AutoSize = true;
            chkIsAdmin.Location = new Point(140, 209);
            chkIsAdmin.Name = "chkIsAdmin";
            chkIsAdmin.Size = new Size(93, 29);
            chkIsAdmin.TabIndex = 1;
            chkIsAdmin.Text = "Админ";
            chkIsAdmin.UseVisualStyleBackColor = true;
            // 
            // chkIsActive
            // 
            chkIsActive.AutoSize = true;
            chkIsActive.Location = new Point(355, 209);
            chkIsActive.Name = "chkIsActive";
            chkIsActive.Size = new Size(105, 29);
            chkIsActive.TabIndex = 2;
            chkIsActive.Text = "Активен";
            chkIsActive.UseVisualStyleBackColor = true;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(116, 324);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(168, 53);
            btnSave.TabIndex = 3;
            btnSave.Text = "Сохранить";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(305, 324);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(168, 53);
            btnCancel.TabIndex = 4;
            btnCancel.Text = "Отмена";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(22, 36);
            label1.Name = "label1";
            label1.Size = new Size(60, 25);
            label1.TabIndex = 5;
            label1.Text = "Login:";
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(140, 109);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(320, 31);
            txtPassword.TabIndex = 6;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(22, 115);
            label2.Name = "label2";
            label2.Size = new Size(91, 25);
            label2.TabIndex = 7;
            label2.Text = "Password:";
            // 
            // lblRegistrationDate
            // 
            lblRegistrationDate.AutoSize = true;
            lblRegistrationDate.Location = new Point(22, 267);
            lblRegistrationDate.Name = "lblRegistrationDate";
            lblRegistrationDate.Size = new Size(59, 25);
            lblRegistrationDate.TabIndex = 8;
            lblRegistrationDate.Text = "label3";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(162, 143);
            label4.Name = "label4";
            label4.Size = new Size(272, 25);
            label4.TabIndex = 9;
            label4.Text = "Если не хотите менять пароль - ";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(198, 168);
            label5.Name = "label5";
            label5.Size = new Size(177, 25);
            label5.TabIndex = 10;
            label5.Text = "- ничего не вводите";
            // 
            // EditUserForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(485, 389);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(lblRegistrationDate);
            Controls.Add(label2);
            Controls.Add(txtPassword);
            Controls.Add(label1);
            Controls.Add(btnCancel);
            Controls.Add(btnSave);
            Controls.Add(chkIsActive);
            Controls.Add(chkIsAdmin);
            Controls.Add(txtUsername);
            Name = "EditUserForm";
            Text = "EditUserForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtUsername;
        private CheckBox chkIsAdmin;
        private CheckBox chkIsActive;
        private Button btnSave;
        private Button btnCancel;
        private Label label1;
        private TextBox txtPassword;
        private Label label2;
        private Label lblRegistrationDate;
        private Label label4;
        private Label label5;
    }
}