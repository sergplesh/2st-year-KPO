using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace WindowsFormsApp1
{
    public partial class ProgressForm : Form
    {
        public event Action CancelRequested;

        public ProgressForm(string pluginName)
        {
            InitializeComponent();
            lblPluginName.Text = $"Выполнение: {pluginName}";
            btnCancel.Text = "Отмена";
            progressBar1.Minimum = 0;
            progressBar1.Maximum = 100;
        }

        public void UpdateProgress(int percent)
        {
            if (InvokeRequired)
            {
                Invoke(new Action<int>(UpdateProgress), percent);
                return;
            }

            progressBar1.Value = percent;
            lblProgress.Text = $"{percent}%";
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            btnCancel.Enabled = false;
            btnCancel.Text = "Отмена...";
            CancelRequested?.Invoke();
        }

        public void OperationCompleted()
        {
            if (InvokeRequired)
            {
                Invoke(new Action(OperationCompleted));
                return;
            }

            btnCancel.Enabled = false;
        }

        private void ProgressForm_Load(object sender, EventArgs e)
        {

        }
    }
}
