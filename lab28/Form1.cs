using Microsoft.VisualBasic;
using System;
using System.Drawing;
using System.IO;
using System.IO.Compression;
using System.Security.AccessControl;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace lab28
{   
    public partial class Form1 : Form
    {
            private string currentPath = "";
            private string selectedPath = "";

            public Form1()
            {
                InitializeComponent();
            }

            // ===== ЗАВАНТАЖЕННЯ ДИСКІВ ПРИ СТАРТІ =====
            private void Form1_Load(object sender, EventArgs e)
            {
                LoadDrives();
            }

            private void LoadDrives()
            {
                treeView1.Nodes.Clear();
                DriveInfo[] drives = DriveInfo.GetDrives();

                foreach (DriveInfo drive in drives)
                {
                    TreeNode node = new TreeNode();
                    node.Text = drive.Name;
                    node.Tag = drive.Name;

                    if (drive.IsReady)
                        node.Nodes.Add("...");

                    treeView1.Nodes.Add(node);
                }
            }

            // ===== РОЗГОРТАННЯ ПАПКИ У ДЕРЕВІ =====
            private void treeView1_BeforeExpand(object sender, TreeViewCancelEventArgs e)
            {
                TreeNode node = e.Node;
                string path = node.Tag.ToString();
                node.Nodes.Clear();

                try
                {
                    string[] dirs = Directory.GetDirectories(path);
                    foreach (string dir in dirs)
                    {
                        TreeNode child = new TreeNode();
                        child.Text = Path.GetFileName(dir);
                        child.Tag = dir;
                        child.Nodes.Add("...");
                        node.Nodes.Add(child);
                    }
                }
                catch { }
            }

            // ===== КЛІК НА ВУЗОЛ ДЕРЕВА =====
            private void treeView1_AfterSelect(object sender, TreeViewEventArgs e)
            {
                currentPath = e.Node.Tag.ToString();
                ShowProperties(currentPath);
                LoadFilesAndFolders(currentPath, txtFilter.Text);
            }

            // ===== ЗАВАНТАЖЕННЯ ФАЙЛІВ І ПАПОК У LISTVIEW =====
            private void LoadFilesAndFolders(string path, string filter = "")
            {
                listView1.Items.Clear();
                listView1.View = View.Details;

                if (listView1.Columns.Count == 0)
                {
                    listView1.Columns.Add("Ім'я", 250);
                    listView1.Columns.Add("Тип", 80);
                    listView1.Columns.Add("Розмір", 100);
                    listView1.Columns.Add("Змінено", 150);
                }

                try
                {
                    // Папки
                    string[] dirs = Directory.GetDirectories(path);
                    foreach (string dir in dirs)
                    {
                        string dirName = Path.GetFileName(dir);

                        if (!string.IsNullOrEmpty(filter) &&
                            !dirName.ToLower().Contains(filter.Replace("*", "").ToLower()))
                            continue;

                        ListViewItem item = new ListViewItem(dirName);
                        item.SubItems.Add("Папка");
                        item.SubItems.Add("");
                        item.SubItems.Add(Directory.GetLastWriteTime(dir).ToString("dd.MM.yyyy HH:mm"));
                        item.Tag = dir;
                        item.ForeColor = Color.DarkOrange;
                        listView1.Items.Add(item);
                    }

                    // Файли
                    string[] files = Directory.GetFiles(path);
                    foreach (string file in files)
                    {
                        string fileName = Path.GetFileName(file);

                        if (!string.IsNullOrEmpty(filter))
                        {
                            string f = filter.Replace("*", "").ToLower();
                            if (!fileName.ToLower().Contains(f))
                                continue;
                        }

                        FileInfo fi = new FileInfo(file);
                        ListViewItem item = new ListViewItem(fileName);
                        item.SubItems.Add(fi.Extension.TrimStart('.').ToUpper());
                        item.SubItems.Add(FormatSize(fi.Length));
                        item.SubItems.Add(fi.LastWriteTime.ToString("dd.MM.yyyy HH:mm"));
                        item.Tag = file;
                        listView1.Items.Add(item);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Помилка доступу: " + ex.Message);
                }
            }

            // ===== КЛІК НА ФАЙЛ/ПАПКУ У LISTVIEW =====
            private void listView1_SelectedIndexChanged(object sender, EventArgs e)
            {
                if (listView1.SelectedItems.Count == 0) return;

                selectedPath = listView1.SelectedItems[0].Tag.ToString();
                ShowProperties(selectedPath);
            }

            // ===== ПОКАЗ ВЛАСТИВОСТЕЙ =====
            private void ShowProperties(string path)
            {
                pictureBox1.Image = null;
                richTextBox1.Text = "";

                // Диск
                if (path.Length <= 3 && path.Contains(":"))
                {
                    try
                    {
                        DriveInfo di = new DriveInfo(path);
                        lblProps.Text =
                            $"ДИСК: {di.Name}\n" +
                            $"Мітка: {(di.IsReady ? di.VolumeLabel : "—")}\n" +
                            $"Тип: {di.DriveType}\n" +
                            $"Файлова система: {(di.IsReady ? di.DriveFormat : "—")}\n" +
                            $"Загальний розмір: {FormatSize(di.TotalSize)}\n" +
                            $"Вільно: {FormatSize(di.TotalFreeSpace)}\n" +
                            $"Зайнято: {FormatSize(di.TotalSize - di.TotalFreeSpace)}";
                    }
                    catch { lblProps.Text = "Диск недоступний"; }
                    return;
                }

                // Папка
                if (Directory.Exists(path))
                {
                    DirectoryInfo di = new DirectoryInfo(path);
                    lblProps.Text =
                        $"ПАПКА: {di.Name}\n" +
                        $"Повний шлях: {di.FullName}\n" +
                        $"Батьківська: {di.Parent?.FullName ?? "—"}\n" +
                        $"Створено: {di.CreationTime:dd.MM.yyyy HH:mm}\n" +
                        $"Змінено: {di.LastWriteTime:dd.MM.yyyy HH:mm}\n" +
                        $"Останній доступ: {di.LastAccessTime:dd.MM.yyyy HH:mm}";

                    ShowSecurity(path, false);
                    return;
                }

                // Файл
                if (File.Exists(path))
                {
                    FileInfo fi = new FileInfo(path);
                    lblProps.Text =
                        $"ФАЙЛ: {fi.Name}\n" +
                        $"Розширення: {fi.Extension}\n" +
                        $"Розмір: {FormatSize(fi.Length)}\n" +
                        $"Повний шлях: {fi.FullName}\n" +
                        $"Папка: {fi.DirectoryName}\n" +
                        $"Створено: {fi.CreationTime:dd.MM.yyyy HH:mm}\n" +
                        $"Змінено: {fi.LastWriteTime:dd.MM.yyyy HH:mm}";

                    string ext = fi.Extension.ToLower();

                    // Прев'ю картинки
                    if (ext == ".jpg" || ext == ".jpeg" ||
                        ext == ".png" || ext == ".bmp" || ext == ".gif")
                    {
                        try
                        {
                            pictureBox1.Image = Image.FromFile(path);
                            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
                        }
                        catch { }
                    }

                    // Вміст текстового файлу
                    if (ext == ".txt" || ext == ".log" || ext == ".cs" ||
                        ext == ".xml" || ext == ".json" || ext == ".ini")
                    {
                        try
                        {
                            richTextBox1.Text = File.ReadAllText(path);
                        }
                        catch { richTextBox1.Text = "Не вдалося прочитати файл."; }
                    }

                    ShowSecurity(path, true);
                }
            }

            // ===== АТРИБУТИ БЕЗПЕКИ =====
            private void ShowSecurity(string path, bool isFile)
            {
                try
                {
                    string info = "";
                    if (isFile)
                    {
                        FileSecurity fs = File.GetAccessControl(path);
                        var rules = fs.GetAccessRules(true, true,
                            typeof(System.Security.Principal.NTAccount));
                        foreach (FileSystemAccessRule rule in rules)
                            info += $"\n  {rule.IdentityReference}: {rule.FileSystemRights}";
                    }
                    else
                    {
                        DirectorySecurity ds = Directory.GetAccessControl(path);
                        var rules = ds.GetAccessRules(true, true,
                            typeof(System.Security.Principal.NTAccount));
                        foreach (FileSystemAccessRule rule in rules)
                            info += $"\n  {rule.IdentityReference}: {rule.FileSystemRights}";
                    }
                    if (!string.IsNullOrEmpty(info))
                        lblProps.Text += "\n\nАТРИБУТИ БЕЗПЕКИ:" + info;
                }
                catch { }
            }

            // ===== ФІЛЬТР =====
            private void btnFilter_Click(object sender, EventArgs e)
            {
                if (!string.IsNullOrEmpty(currentPath))
                    LoadFilesAndFolders(currentPath, txtFilter.Text);
            }

            // ===== СТВОРЕННЯ ПАПКИ =====
            private void btnNewFolder_Click(object sender, EventArgs e)
            {
                if (string.IsNullOrEmpty(currentPath))
                {
                    MessageBox.Show("Спочатку виберіть папку в дереві!");
                    return;
                }

                string name = Interaction.InputBox(
                    "Введіть назву нової папки:", "Нова папка", "Нова папка");

                if (string.IsNullOrWhiteSpace(name)) return;

                string newPath = Path.Combine(currentPath, name);

                try
                {
                    Directory.CreateDirectory(newPath);
                    LoadFilesAndFolders(currentPath, txtFilter.Text);
                    MessageBox.Show($"Папку '{name}' створено!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Помилка: " + ex.Message);
                }
            }

            // ===== СТВОРЕННЯ ФАЙЛУ =====
            private void btnNewFile_Click(object sender, EventArgs e)
            {
                if (string.IsNullOrEmpty(currentPath))
                {
                    MessageBox.Show("Спочатку виберіть папку в дереві!");
                    return;
                }

                string name = Interaction.InputBox(
                    "Введіть назву нового файлу (з розширенням):",
                    "Новий файл", "новий_файл.txt");

                if (string.IsNullOrWhiteSpace(name)) return;

                string newPath = Path.Combine(currentPath, name);

                try
                {
                    using (File.Create(newPath)) { }
                    LoadFilesAndFolders(currentPath, txtFilter.Text);
                    MessageBox.Show($"Файл '{name}' створено!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Помилка: " + ex.Message);
                }
            }

            // ===== ВИДАЛЕННЯ =====
            private void btnDelete_Click(object sender, EventArgs e)
            {
                if (listView1.SelectedItems.Count == 0)
                {
                    MessageBox.Show("Виберіть файл або папку для видалення!");
                    return;
                }

                string path = listView1.SelectedItems[0].Tag.ToString();
                string name = listView1.SelectedItems[0].Text;

                var result = MessageBox.Show(
                    $"Видалити '{name}'?", "Підтвердження",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (result != DialogResult.Yes) return;

                try
                {
                    if (Directory.Exists(path))
                    {
                        Directory.Delete(path, true);
                        MessageBox.Show("Папку видалено!");
                    }
                    else if (File.Exists(path))
                    {
                        File.Delete(path);
                        MessageBox.Show("Файл видалено!");
                    }

                    LoadFilesAndFolders(currentPath, txtFilter.Text);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Помилка: " + ex.Message);
                }
            }

            // ===== КОПІЮВАННЯ =====
            private void btnCopy_Click(object sender, EventArgs e)
            {
                if (listView1.SelectedItems.Count == 0)
                {
                    MessageBox.Show("Виберіть файл або папку для копіювання!");
                    return;
                }

                string sourcePath = listView1.SelectedItems[0].Tag.ToString();

                using (FolderBrowserDialog fbd = new FolderBrowserDialog())
                {
                    fbd.Description = "Виберіть папку призначення";
                    if (fbd.ShowDialog() != DialogResult.OK) return;

                    string destFolder = fbd.SelectedPath;
                    string name = Path.GetFileName(sourcePath);
                    string destPath = Path.Combine(destFolder, name);

                    try
                    {
                        if (Directory.Exists(sourcePath))
                        {
                            CopyDirectory(sourcePath, destPath);
                            MessageBox.Show("Папку скопійовано!");
                        }
                        else if (File.Exists(sourcePath))
                        {
                            File.Copy(sourcePath, destPath, true);
                            MessageBox.Show("Файл скопійовано!");
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Помилка: " + ex.Message);
                    }
                }
            }

            // Рекурсивне копіювання папки
            private void CopyDirectory(string source, string dest)
            {
                Directory.CreateDirectory(dest);

                foreach (string file in Directory.GetFiles(source))
                {
                    string destFile = Path.Combine(dest, Path.GetFileName(file));
                    File.Copy(file, destFile, true);
                }

                foreach (string dir in Directory.GetDirectories(source))
                {
                    string destDir = Path.Combine(dest, Path.GetFileName(dir));
                    CopyDirectory(dir, destDir);
                }
            }

            // ===== ПЕРЕНЕСЕННЯ =====
            private void btnMove_Click(object sender, EventArgs e)
            {
                if (listView1.SelectedItems.Count == 0)
                {
                    MessageBox.Show("Виберіть файл або папку для перенесення!");
                    return;
                }

                string sourcePath = listView1.SelectedItems[0].Tag.ToString();

                using (FolderBrowserDialog fbd = new FolderBrowserDialog())
                {
                    fbd.Description = "Виберіть папку призначення";
                    if (fbd.ShowDialog() != DialogResult.OK) return;

                    string destFolder = fbd.SelectedPath;
                    string name = Path.GetFileName(sourcePath);
                    string destPath = Path.Combine(destFolder, name);

                    try
                    {
                        if (Directory.Exists(sourcePath))
                        {
                            if (Directory.Exists(destPath))
                            {
                                MessageBox.Show("Папка з такою назвою вже існує в місці призначення!");
                                return;
                            }
                            Directory.Move(sourcePath, destPath);
                            MessageBox.Show("Папку перенесено!");
                        }
                        else if (File.Exists(sourcePath))
                        {
                        if (File.Exists(destPath)) File.Delete(destPath);
                        File.Move(sourcePath, destPath);
                        MessageBox.Show("Файл перенесено!");
                        }

                        LoadFilesAndFolders(currentPath, txtFilter.Text);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Помилка: " + ex.Message);
                    }
                }
            }

            // ===== РЕДАГУВАННЯ АТРИБУТІВ =====
            private void btnAttribs_Click(object sender, EventArgs e)
            {
                if (listView1.SelectedItems.Count == 0)
                {
                    MessageBox.Show("Виберіть файл або папку!");
                    return;
                }

                string path = listView1.SelectedItems[0].Tag.ToString();
                FileAttributes attrs = File.GetAttributes(path);

                bool isReadOnly = (attrs & FileAttributes.ReadOnly) != 0;
                bool isHidden = (attrs & FileAttributes.Hidden) != 0;
                bool isSystem = (attrs & FileAttributes.System) != 0;
                bool isArchive = (attrs & FileAttributes.Archive) != 0;

                string current =
                    $"Поточні атрибути:\n" +
                    $"  R - ReadOnly (тільки читання): {isReadOnly}\n" +
                    $"  H - Hidden (прихований): {isHidden}\n" +
                    $"  S - System (системний): {isSystem}\n" +
                    $"  A - Archive (архівний): {isArchive}\n\n" +
                    $"Введіть нові атрибути через кому.\n" +
                    $"Наприклад: R,H  або  A  або  N (зняти всі)";

                string input = Interaction.InputBox(current, "Редагування атрибутів", "A");

                if (string.IsNullOrWhiteSpace(input)) return;

                try
                {
                    FileAttributes newAttrs = 0;
                    foreach (string part in input.ToUpper().Split(','))
                    {
                        switch (part.Trim())
                        {
                            case "R": newAttrs |= FileAttributes.ReadOnly; break;
                            case "H": newAttrs |= FileAttributes.Hidden; break;
                            case "S": newAttrs |= FileAttributes.System; break;
                            case "A": newAttrs |= FileAttributes.Archive; break;
                            case "N": newAttrs = FileAttributes.Normal; break;
                        }
                    }

                    if (newAttrs == 0) newAttrs = FileAttributes.Normal;

                    File.SetAttributes(path, newAttrs);
                    MessageBox.Show("Атрибути змінено!");
                    ShowProperties(path);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Помилка: " + ex.Message);
                }
            }

            // ===== РЕДАГУВАННЯ ТЕКСТОВОГО ФАЙЛУ =====
            private void btnEditText_Click(object sender, EventArgs e)
            {
                if (listView1.SelectedItems.Count == 0)
                {
                    MessageBox.Show("Виберіть текстовий файл!");
                    return;
                }

                string path = listView1.SelectedItems[0].Tag.ToString();
                string ext = Path.GetExtension(path).ToLower();

                string[] textExts = { ".txt", ".log", ".cs", ".xml", ".json", ".ini", ".md" };
                bool isText = Array.Exists(textExts, ex => ex == ext);

                if (!isText)
                {
                    MessageBox.Show("Редагування доступне тільки для текстових файлів!");
                    return;
                }

                FormTextEditor editor = new FormTextEditor(path);
                editor.ShowDialog();
                ShowProperties(path);
            }

            // ===== ZIP АРХІВАЦІЯ / РОЗПАКУВАННЯ =====
            private void btnZip_Click(object sender, EventArgs e)
            {
                if (listView1.SelectedItems.Count == 0)
                {
                    MessageBox.Show("Виберіть файл або папку!");
                    return;
                }

                string path = listView1.SelectedItems[0].Tag.ToString();
                string ext = Path.GetExtension(path).ToLower();

                // Якщо вибрано ZIP — розпаковуємо
                if (ext == ".zip")
                {
                    using (FolderBrowserDialog fbd = new FolderBrowserDialog())
                    {
                        fbd.Description = "Куди розпакувати?";
                        if (fbd.ShowDialog() != DialogResult.OK) return;

                        try
                        {
                            ZipFile.ExtractToDirectory(path, fbd.SelectedPath);
                            MessageBox.Show("Розпаковано успішно!");
                            LoadFilesAndFolders(currentPath, txtFilter.Text);
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("Помилка розпакування: " + ex.Message);
                        }
                    }
                }
                else
                {
                    // Архівуємо
                    string zipName = Path.GetFileNameWithoutExtension(path) + ".zip";
                    string zipPath = Path.Combine(currentPath, zipName);

                    try
                    {
                        if (File.Exists(zipPath)) File.Delete(zipPath);

                        if (Directory.Exists(path))
                        {
                            ZipFile.CreateFromDirectory(path, zipPath);
                        }
                        else
                        {
                            using (var zip = ZipFile.Open(zipPath, ZipArchiveMode.Create))
                            {
                                zip.CreateEntryFromFile(path, Path.GetFileName(path));
                            }
                        }

                        MessageBox.Show($"Архів '{zipName}' створено!");
                        LoadFilesAndFolders(currentPath, txtFilter.Text);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Помилка архівації: " + ex.Message);
                    }
                }
            }

            // ===== ДОПОМІЖНА ФУНКЦІЯ ФОРМАТУВАННЯ РОЗМІРУ =====
            private string FormatSize(long bytes)
            {
                if (bytes < 1024) return bytes + " Б";
                if (bytes < 1024 * 1024) return (bytes / 1024.0).ToString("F1") + " КБ";
                if (bytes < 1024L * 1024 * 1024) return (bytes / 1024.0 / 1024).ToString("F1") + " МБ";
                return (bytes / 1024.0 / 1024 / 1024).ToString("F2") + " ГБ";
            }
        }
    }
    