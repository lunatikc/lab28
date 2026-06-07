using System;
using System.IO;
using System.Windows.Forms;
namespace lab28
{   
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.splitMain = new System.Windows.Forms.SplitContainer();
            this.treeView1 = new System.Windows.Forms.TreeView();
            this.splitRight = new System.Windows.Forms.SplitContainer();
            this.panelTop = new System.Windows.Forms.Panel();
            this.txtFilter = new System.Windows.Forms.TextBox();
            this.btnFilter = new System.Windows.Forms.Button();
            this.btnNewFolder = new System.Windows.Forms.Button();
            this.btnNewFile = new System.Windows.Forms.Button();
            this.btnCopy = new System.Windows.Forms.Button();
            this.btnMove = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnAttribs = new System.Windows.Forms.Button();
            this.btnEditText = new System.Windows.Forms.Button();
            this.btnZip = new System.Windows.Forms.Button();
            this.listView1 = new System.Windows.Forms.ListView();
            this.panelProps = new System.Windows.Forms.Panel();
            this.lblProps = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.richTextBox1 = new System.Windows.Forms.RichTextBox();

            ((System.ComponentModel.ISupportInitialize)(this.splitMain)).BeginInit();
            this.splitMain.Panel1.SuspendLayout();
            this.splitMain.Panel2.SuspendLayout();
            this.splitMain.SuspendLayout();

            ((System.ComponentModel.ISupportInitialize)(this.splitRight)).BeginInit();
            this.splitRight.Panel1.SuspendLayout();
            this.splitRight.Panel2.SuspendLayout();
            this.splitRight.SuspendLayout();

            this.panelTop.SuspendLayout();
            this.panelProps.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();

            // splitMain
            this.splitMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitMain.Location = new System.Drawing.Point(0, 0);
            this.splitMain.SplitterDistance = 250;
            this.splitMain.Size = new System.Drawing.Size(1100, 650);
            this.splitMain.Name = "splitMain";

            // treeView1
            this.treeView1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.treeView1.Name = "treeView1";
            this.treeView1.Font = new System.Drawing.Font("Segoe UI", 9.5f);
            this.treeView1.BeforeExpand += new System.Windows.Forms.TreeViewCancelEventHandler(this.treeView1_BeforeExpand);
            this.treeView1.AfterSelect += new System.Windows.Forms.TreeViewEventHandler(this.treeView1_AfterSelect);
            this.splitMain.Panel1.Controls.Add(this.treeView1);

            // splitRight
            this.splitRight.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitRight.Orientation = System.Windows.Forms.Orientation.Horizontal;
            this.splitRight.SplitterDistance = 380;
            this.splitRight.Name = "splitRight";
            this.splitMain.Panel2.Controls.Add(this.splitRight);

            // panelTop
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Height = 70;
            this.panelTop.Padding = new System.Windows.Forms.Padding(4);

            // txtFilter
            this.txtFilter.Location = new System.Drawing.Point(4, 6);
            this.txtFilter.Size = new System.Drawing.Size(180, 23);
            this.txtFilter.Font = new System.Drawing.Font("Segoe UI", 9.5f);
            this.txtFilter.Name = "txtFilter";

            // btnFilter
            this.btnFilter.Location = new System.Drawing.Point(190, 5);
            this.btnFilter.Size = new System.Drawing.Size(90, 26);
            this.btnFilter.Text = "Фільтр";
            this.btnFilter.Font = new System.Drawing.Font("Segoe UI", 9f);
            this.btnFilter.Name = "btnFilter";
            this.btnFilter.Click += new System.EventHandler(this.btnFilter_Click);

            // btnNewFolder
            this.btnNewFolder.Location = new System.Drawing.Point(4, 38);
            this.btnNewFolder.Size = new System.Drawing.Size(100, 26);
            this.btnNewFolder.Text = "Нова папка";
            this.btnNewFolder.Font = new System.Drawing.Font("Segoe UI", 9f);
            this.btnNewFolder.Name = "btnNewFolder";
            this.btnNewFolder.Click += new System.EventHandler(this.btnNewFolder_Click);

            // btnNewFile
            this.btnNewFile.Location = new System.Drawing.Point(110, 38);
            this.btnNewFile.Size = new System.Drawing.Size(100, 26);
            this.btnNewFile.Text = "Новий файл";
            this.btnNewFile.Font = new System.Drawing.Font("Segoe UI", 9f);
            this.btnNewFile.Name = "btnNewFile";
            this.btnNewFile.Click += new System.EventHandler(this.btnNewFile_Click);

            // btnCopy
            this.btnCopy.Location = new System.Drawing.Point(216, 38);
            this.btnCopy.Size = new System.Drawing.Size(90, 26);
            this.btnCopy.Text = "Копіювати";
            this.btnCopy.Font = new System.Drawing.Font("Segoe UI", 9f);
            this.btnCopy.Name = "btnCopy";
            this.btnCopy.Click += new System.EventHandler(this.btnCopy_Click);

            // btnMove
            this.btnMove.Location = new System.Drawing.Point(312, 38);
            this.btnMove.Size = new System.Drawing.Size(90, 26);
            this.btnMove.Text = "Перенести";
            this.btnMove.Font = new System.Drawing.Font("Segoe UI", 9f);
            this.btnMove.Name = "btnMove";
            this.btnMove.Click += new System.EventHandler(this.btnMove_Click);

            // btnDelete
            this.btnDelete.Location = new System.Drawing.Point(408, 38);
            this.btnDelete.Size = new System.Drawing.Size(90, 26);
            this.btnDelete.Text = "Видалити";
            this.btnDelete.Font = new System.Drawing.Font("Segoe UI", 9f);
            this.btnDelete.ForeColor = System.Drawing.Color.DarkRed;
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);

            // btnAttribs
            this.btnAttribs.Location = new System.Drawing.Point(504, 38);
            this.btnAttribs.Size = new System.Drawing.Size(90, 26);
            this.btnAttribs.Text = "Атрибути";
            this.btnAttribs.Font = new System.Drawing.Font("Segoe UI", 9f);
            this.btnAttribs.Name = "btnAttribs";
            this.btnAttribs.Click += new System.EventHandler(this.btnAttribs_Click);

            // btnEditText
            this.btnEditText.Location = new System.Drawing.Point(600, 38);
            this.btnEditText.Size = new System.Drawing.Size(110, 26);
            this.btnEditText.Text = "Редагувати txt";
            this.btnEditText.Font = new System.Drawing.Font("Segoe UI", 9f);
            this.btnEditText.Name = "btnEditText";
            this.btnEditText.Click += new System.EventHandler(this.btnEditText_Click);

            // btnZip
            this.btnZip.Location = new System.Drawing.Point(716, 38);
            this.btnZip.Size = new System.Drawing.Size(90, 26);
            this.btnZip.Text = "ZIP";
            this.btnZip.Font = new System.Drawing.Font("Segoe UI", 9f);
            this.btnZip.Name = "btnZip";
            this.btnZip.Click += new System.EventHandler(this.btnZip_Click);

            this.panelTop.Controls.Add(this.txtFilter);
            this.panelTop.Controls.Add(this.btnFilter);
            this.panelTop.Controls.Add(this.btnNewFolder);
            this.panelTop.Controls.Add(this.btnNewFile);
            this.panelTop.Controls.Add(this.btnCopy);
            this.panelTop.Controls.Add(this.btnMove);
            this.panelTop.Controls.Add(this.btnDelete);
            this.panelTop.Controls.Add(this.btnAttribs);
            this.panelTop.Controls.Add(this.btnEditText);
            this.panelTop.Controls.Add(this.btnZip);

            // listView1
            this.listView1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.listView1.Name = "listView1";
            this.listView1.Font = new System.Drawing.Font("Segoe UI", 9.5f);
            this.listView1.FullRowSelect = true;
            this.listView1.GridLines = true;
            this.listView1.View = System.Windows.Forms.View.Details;
            this.listView1.SelectedIndexChanged += new System.EventHandler(this.listView1_SelectedIndexChanged);

            // panelFiles (контейнер для listView + panelTop)
            System.Windows.Forms.Panel panelFiles = new System.Windows.Forms.Panel();
            panelFiles.Dock = System.Windows.Forms.DockStyle.Fill;
            panelFiles.Controls.Add(this.listView1);
            panelFiles.Controls.Add(this.panelTop);
            this.splitRight.Panel1.Controls.Add(panelFiles);

            // panelProps
            this.panelProps.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelProps.Name = "panelProps";

            // lblProps
            this.lblProps.Location = new System.Drawing.Point(4, 4);
            this.lblProps.Size = new System.Drawing.Size(380, 220);
            this.lblProps.Font = new System.Drawing.Font("Segoe UI", 9.5f);
            this.lblProps.Name = "lblProps";
            this.lblProps.Text = "Виберіть файл або папку...";

            // pictureBox1
            this.pictureBox1.Location = new System.Drawing.Point(390, 4);
            this.pictureBox1.Size = new System.Drawing.Size(220, 200);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pictureBox1.Name = "pictureBox1";

            // richTextBox1
            this.richTextBox1.Location = new System.Drawing.Point(620, 4);
            this.richTextBox1.Size = new System.Drawing.Size(300, 200);
            this.richTextBox1.Font = new System.Drawing.Font("Consolas", 9f);
            this.richTextBox1.ReadOnly = true;
            this.richTextBox1.Name = "richTextBox1";

            this.panelProps.Controls.Add(this.lblProps);
            this.panelProps.Controls.Add(this.pictureBox1);
            this.panelProps.Controls.Add(this.richTextBox1);
            this.splitRight.Panel2.Controls.Add(this.panelProps);

            // Form1
            this.ClientSize = new System.Drawing.Size(1100, 650);
            this.Controls.Add(this.splitMain);
            this.Name = "Form1";
            this.Text = "Файловий менеджер — Лаб. №27/28";
            this.Load += new System.EventHandler(this.Form1_Load);

            ((System.ComponentModel.ISupportInitialize)(this.splitMain)).EndInit();
            this.splitMain.Panel1.ResumeLayout(false);
            this.splitMain.Panel2.ResumeLayout(false);
            this.splitMain.ResumeLayout(false);

            ((System.ComponentModel.ISupportInitialize)(this.splitRight)).EndInit();
            this.splitRight.Panel1.ResumeLayout(false);
            this.splitRight.Panel2.ResumeLayout(false);
            this.splitRight.ResumeLayout(false);

            this.panelTop.ResumeLayout(false);
            this.panelTop.PerformLayout();
            this.panelProps.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
        }

        // Оголошення всіх полів
        private System.Windows.Forms.SplitContainer splitMain;
        private System.Windows.Forms.SplitContainer splitRight;
        private System.Windows.Forms.TreeView treeView1;
        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.TextBox txtFilter;
        private System.Windows.Forms.Button btnFilter;
        private System.Windows.Forms.Button btnNewFolder;
        private System.Windows.Forms.Button btnNewFile;
        private System.Windows.Forms.Button btnCopy;
        private System.Windows.Forms.Button btnMove;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnAttribs;
        private System.Windows.Forms.Button btnEditText;
        private System.Windows.Forms.Button btnZip;
        private System.Windows.Forms.ListView listView1;
        private System.Windows.Forms.Panel panelProps;
        private System.Windows.Forms.Label lblProps;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.RichTextBox richTextBox1;
    }
}