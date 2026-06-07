using System;
using System.IO;
using System.Windows.Forms;

namespace lab28
{
    public partial class FormTextEditor : Form
    {
        private string filePath;
        private RichTextBox editor;
        private Button btnSave;

        public FormTextEditor(string path)
        {
            filePath = path;
            this.Text = "Редактор: " + Path.GetFileName(path);
            this.Size = new System.Drawing.Size(700, 500);

            btnSave = new Button();
            btnSave.Text = "Зберегти";
            btnSave.Dock = DockStyle.Top;
            btnSave.Height = 32;
            btnSave.Click += BtnSave_Click;

            editor = new RichTextBox();
            editor.Dock = DockStyle.Fill;
            editor.Font = new System.Drawing.Font("Consolas", 11f);

            this.Controls.Add(editor);
            this.Controls.Add(btnSave);

            try
            {
                editor.Text = File.ReadAllText(path, System.Text.Encoding.UTF8);
            }
            catch
            {
                editor.Text = File.ReadAllText(path);
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            try
            {
                File.WriteAllText(filePath, editor.Text, System.Text.Encoding.UTF8);
                MessageBox.Show("Збережено!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка: " + ex.Message);
            }
        }
    }
}