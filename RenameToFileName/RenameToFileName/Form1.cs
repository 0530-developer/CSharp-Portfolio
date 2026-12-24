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
using Microsoft.VisualBasic;

namespace RenameToFileName
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            changeFontBox.Appearance = Appearance.Button;
            changeFontBox.Text = "連番：ON";
            renameFileList.Dock = DockStyle.None;
            renameFileList.View = View.Details;
            renameFileList.FullRowSelect = true;
            renameFileList.AllowDrop = true;
            renameFileList.Columns.Add("変更前", 250);
            renameFileList.Columns.Add("変更後", 250);
            renameFileList.DragEnter += renameFileList_DragEnter;
            renameFileList.DragDrop += renameFileList_Dragdrop;
        }

        private void renameFileList_DragEnter(object sender, DragEventArgs e)
        {
            if (e.Data?.GetDataPresent(DataFormats.FileDrop) == true)
            {
                e.Effect = DragDropEffects.Copy;
            }
            else
            {
                e.Effect = DragDropEffects.None;
            }
        }

        private void renameFileList_Dragdrop(object sender, DragEventArgs e)
        {
            string[] files = e.Data?.GetData(DataFormats.FileDrop) as string[];
            if (files == null || files.Length == 0)
            {
                return;
            }
            foreach (string path in files)
            {
                string fileName = Path.GetFileName(path);
                var item = new ListViewItem(fileName);
                item.SubItems.Add(fileName);
                item.Tag = path;
                renameFileList.Items.Add(item);
            }
        }

        private void previewBtn_Click(object sender, EventArgs e)
        {
            RenameToFileName.INotifier notifier = new ConsoleNotifier();
            string target = notifier.Send(txtSerch.Text);
            string replacement = notifier.Send(txtReplace.Text);

            if (string.IsNullOrEmpty(target)) return;

            foreach (ListViewItem item in renameFileList.Items)
            {
                string beforeName = item.Text;
                if (!beforeName.Contains(target))
                {
                    MessageBox.Show("検索する文字列がファイル名に存在しません。");
                    return;
                }
                else
                {
                    string afterName = beforeName.Contains(target)
                    ? beforeName.Replace(target, replacement) : beforeName;
                    string result = notifier.Send(afterName);
                    item.SubItems[1].Text = result;
                }
            }
        }

        private void RenameActionBtn_Click_1(object sender, EventArgs e)
        {
            if (changeFontBox.Checked)
            {
                int i = 1;
                foreach (ListViewItem item in renameFileList.Items)
                {
                    string oldPath = item.Tag.ToString();
                    string directory = Path.GetDirectoryName(oldPath);
                    string newFileName = item.SubItems[1].Text;
                    string ext = Path.GetExtension(newFileName);
                    string notExtFileName = Path.GetFileNameWithoutExtension(newFileName);
                    notExtFileName = $"{notExtFileName} ({i++})";
                    newFileName = notExtFileName + ext;
                    string newPath = Path.Combine(directory, newFileName);

                    if (oldPath != newPath && !File.Exists(newPath))
                    {
                        try
                        {
                            File.Move(oldPath, newPath);
                            item.Text = newFileName;
                            item.Tag = newPath;
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show($"エラー ({item.Text}): {ex.Message}");
                        }
                    }
                }
                MessageBox.Show("リネームが完了しました。");
            }
            else
            {
                foreach (ListViewItem item in renameFileList.Items)
                {
                    string oldPath = item.Tag.ToString();
                    string directory = Path.GetDirectoryName(oldPath);
                    string newFileName = item.SubItems[1].Text;
                    string newPath = Path.Combine(directory, newFileName);

                    if (oldPath != newPath && !File.Exists(newPath))
                    {
                        try
                        {
                            File.Move(oldPath, newPath);
                            item.Text = newFileName;
                            item.Tag = newPath;
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show($"エラー ({item.Text}): {ex.Message}");
                        }
                    }
                }
                MessageBox.Show("リネームが完了しました。");
            }
        }
    }
}
