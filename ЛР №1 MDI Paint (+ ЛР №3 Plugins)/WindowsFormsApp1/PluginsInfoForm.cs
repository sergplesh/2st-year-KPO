using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static WindowsFormsApp1.MainForm;

namespace WindowsFormsApp1
{
    public partial class PluginsInfoForm: Form
    {
        private List<PluginInfo> plugins;
        private string configPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "plugins.config");

        public PluginsInfoForm(List<PluginInfo> plugins)
        {
            InitializeComponent();
            this.plugins = plugins;
            LoadConfig();
            PopulateData(plugins);
        }
        private void PopulateData(List<PluginInfo> plugins)
        {
            dataGridView1.Rows.Clear();
            foreach (var plugin in plugins)
            {
                dataGridView1.Rows.Add(
                    plugin.Name ?? string.Empty,
                    plugin.Author ?? string.Empty,
                    plugin.Version ?? "1.0",
                    plugin.IsEnabled
                );
            }
        }

        private void LoadConfig()
        {
            if (File.Exists(configPath))
            {
                try
                {
                    var json = File.ReadAllText(configPath);
                    var config = JsonConvert.DeserializeObject<PluginConfig>(json);

                    autoLoadCheckBox.Checked = config.AutoLoadAll;

                    foreach (var plugin in plugins)
                    {
                        if (config.EnabledPlugins.TryGetValue(plugin.Name, out bool isEnabled))
                        {
                            plugin.IsEnabled = isEnabled;
                        }
                    }
                }
                catch { /* Если ошибка - используем настройки по умолчанию */ }
            }
        }
        private void saveButton_Click(object sender, EventArgs e)
        {
            var config = new PluginConfig
            {
                AutoLoadAll = autoLoadCheckBox.Checked
            };

            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                // Пропускаем пустые строки (если они есть)
                if (row.IsNewRow) continue;

                // Проверяем, что значения ячеек не null
                if (row.Cells[0].Value != null && row.Cells[3].Value != null)
                {
                    var pluginName = row.Cells[0].Value.ToString();
                    var isEnabled = (bool)row.Cells[3].Value;
                    config.EnabledPlugins[pluginName] = isEnabled;
                }
            }

            File.WriteAllText(configPath, JsonConvert.SerializeObject(config, Formatting.Indented));
            MessageBox.Show("Настройки сохранены!");
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void closeButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
