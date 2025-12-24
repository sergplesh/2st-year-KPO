namespace ЛР__2_TreeView
{
    partial class EditClass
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
            label1 = new Label();
            textBox1 = new TextBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 116);
            label1.Name = "label1";
            label1.Size = new Size(64, 25);
            label1.TabIndex = 2;
            label1.Text = "Room:";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(116, 116);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(417, 31);
            textBox1.TabIndex = 3;
            // 
            // EditClass
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(548, 315);
            Controls.Add(textBox1);
            Controls.Add(label1);
            Name = "EditClass";
            Text = "EditClass";
            Load += EditClass_Load;
            Controls.SetChildIndex(label1, 0);
            Controls.SetChildIndex(textBox1, 0);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox textBox1;
    }
}