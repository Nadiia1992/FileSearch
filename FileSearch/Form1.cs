using System.Text.RegularExpressions;
using System;
using System.Text;
using System.IO;
using System.Windows.Forms;


namespace FileSearch
{
    public partial class Form1 : Form
    {
        ManualResetEvent event_for_suspend1 = new ManualResetEvent(true);
        private CancellationTokenSource cancelTokSrc;
        public SynchronizationContext uiContext;


        public Form1()
        {
            InitializeComponent();
            uiContext = SynchronizationContext.Current;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            listView1.View = View.Details;

            listView1.Columns.Add("Name", 200);
            listView1.Columns.Add("Folder", 350);
            listView1.Columns.Add("Size", 150);
            listView1.Columns.Add("Modification date", 300);

            string[] astrLogicalDrives = System.IO.Directory.GetLogicalDrives();
            disk.Items.Clear();

            foreach (string d in astrLogicalDrives)
                disk.Items.Add(d);
        }

        private void button1_Click(object sender, EventArgs e)
        {

            if (disk.SelectedItem == null)
            {
                MessageBox.Show("Виберіть диск!");
                return;
            }
            cancelTokSrc = new CancellationTokenSource();
            CancellationToken ct = cancelTokSrc.Token;

            string Path = disk.SelectedItem.ToString();
            string Mask = file.Text;
            string Text = wordInDisk.Text;
            bool recursive = checkBox1.Checked;

            event_for_suspend1.Set();

            Task.Run(() =>
            {
                try
                {
                    ct.ThrowIfCancellationRequested();

                    if (Path[Path.Length - 1] != '\\')
                        Path += '\\';
                    DirectoryInfo di = new DirectoryInfo(Path);

                    if (!di.Exists)
                    {
                        MessageBox.Show("Некоректний шлях!");
                        return;
                    }

                    uiContext.Send(d => listView1.Items.Clear(), null);

                    Mask = Mask.Replace(".", @"\.");
                    Mask = Mask.Replace("?", ".");
                    Mask = Mask.Replace("*", ".*");
                    Mask = "^" + Mask + "$";

                    Regex regMask = new Regex(Mask, RegexOptions.IgnoreCase);

                    Text = Regex.Escape(Text);

                    Regex regText = Text.Length == 0 ? null : new Regex(Text, RegexOptions.IgnoreCase);


                    ulong count = 0;

                    if (recursive)
                    {
                        count = SearchRecursive(di, regText, regMask);
                    }
                    else

                        count = FindTextInFiles(regText, di, regMask);
                    uiContext.Post(d => labelResult.Text = $"Усього оброблено файлів: {count}.", null);

                }
                catch (OperationCanceledException)
                {
  
                    uiContext.Post(d => labelResult.Text = "Пошук скасовано.", null);
                }

                catch (Exception ex)
                {
                    uiContext.Post(d => MessageBox.Show(ex.Message), null);
                }
            }, ct);
        }

        ulong FindTextInFiles(Regex regText, DirectoryInfo di, Regex regMask)
        {
            ulong processed = 0;
            FileInfo[] files = null;
            try
            {
                files = di.GetFiles();
            }
            catch
            {
                return 0;
            }

            foreach (FileInfo f in files)
            {
                event_for_suspend1.WaitOne();
                
                if (cancelTokSrc.Token.IsCancellationRequested)
                {
                    throw new OperationCanceledException();
                }

                processed++;
                uiContext.Post(d => labelResult.Text = $"Оброблено файлів: {processed}", null);

                if (regMask.IsMatch(f.Name))
                {
                    ListViewItem current = null;


                    uiContext.Send(d => {
                        current = new ListViewItem(f.Name);
                        current.SubItems.Add(f.DirectoryName);
                        current.SubItems.Add(f.Length.ToString());
                        current.SubItems.Add(f.LastWriteTime.ToString());
                        listView1.Items.Add(current);
                        current.EnsureVisible();
                    }, null);

                    bool found = false;


                    if (regText != null)
                    {
                        try
                        {
                            using (StreamReader sr = new StreamReader(f.FullName, Encoding.Default))
                            {
                                string content = sr.ReadToEnd();
                                if (regText.IsMatch(content)) found = true;
                            }
                        }
                        catch { found = false; }
                    }
                    else found = true;


                    if (!found)
                    {
                        uiContext.Post(d => listView1.Items.Remove(current), null);
                    }
                }
            }
            return processed;
        }



        ulong SearchRecursive(DirectoryInfo di, Regex regText, Regex regMask)
        {
            ulong count = FindTextInFiles(regText, di, regMask);
            DirectoryInfo[] dirs;

            try
            {
                dirs = di.GetDirectories();
            }
            catch
            {
                return count;
            }

            foreach (DirectoryInfo sub in dirs)
            {
                if (cancelTokSrc.Token.IsCancellationRequested)
                {
                    throw new OperationCanceledException();
                }
                count += SearchRecursive(sub, regText, regMask);
            }

            return count;
        }


        private void button2_Click(object sender, EventArgs e)
        {
            if (cancelTokSrc != null)
            {
                cancelTokSrc.Cancel();
                event_for_suspend1.Set();
                button3.Text = "Призупинити";
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (event_for_suspend1.WaitOne(0))
            {
                event_for_suspend1.Reset();
                button3.Text = "Поновити";
            }
            else
                event_for_suspend1.Set();

        }

        private void file_TextChanged(object sender, EventArgs e)
        {
        }
        private void wordInDisk_TextChanged(object sender, EventArgs e)
        {
        }
        private void label4_Click(object sender, EventArgs e)
        {

        }
        private void label1_Click(object sender, EventArgs e)
        {

        }
        private void label3_Click(object sender, EventArgs e)
        {

        }
        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
        }

        private void disk_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        private void labelResult_ForeColorChanged(object sender, EventArgs e)
        {

        }
    }
}