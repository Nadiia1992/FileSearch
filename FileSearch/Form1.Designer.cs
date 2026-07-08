namespace FileSearch
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            file = new TextBox();
            wordInDisk = new TextBox();
            disk = new ComboBox();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            labelResult = new Label();
            checkBox1 = new CheckBox();
            listView1 = new ListView();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 238);
            label1.ForeColor = Color.Snow;
            label1.Location = new Point(12, 25);
            label1.Name = "label1";
            label1.Size = new Size(49, 20);
            label1.TabIndex = 0;
            label1.Text = "Файл";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 238);
            label2.ForeColor = Color.Snow;
            label2.Location = new Point(165, 25);
            label2.Name = "label2";
            label2.Size = new Size(197, 20);
            label2.TabIndex = 1;
            label2.Text = "Слово або фраза у файлі";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 238);
            label3.ForeColor = SystemColors.ButtonHighlight;
            label3.Location = new Point(466, 25);
            label3.Name = "label3";
            label3.Size = new Size(54, 20);
            label3.TabIndex = 2;
            label3.Text = "Диски";
            label3.Click += label3_Click;
            // 
            // file
            // 
            file.Location = new Point(12, 51);
            file.Name = "file";
            file.Size = new Size(135, 27);
            file.TabIndex = 3;
            file.TextChanged += file_TextChanged;
            // 
            // wordInDisk
            // 
            wordInDisk.Location = new Point(165, 52);
            wordInDisk.Name = "wordInDisk";
            wordInDisk.Size = new Size(280, 27);
            wordInDisk.TabIndex = 0;
            wordInDisk.TextChanged += wordInDisk_TextChanged;
            // 
            // disk
            // 
            disk.FormattingEnabled = true;
            disk.Location = new Point(466, 49);
            disk.Name = "disk";
            disk.Size = new Size(111, 28);
            disk.TabIndex = 4;
            disk.SelectedIndexChanged += disk_SelectedIndexChanged;
            // 
            // button1
            // 
            button1.Location = new Point(604, 51);
            button1.Name = "button1";
            button1.Size = new Size(94, 29);
            button1.TabIndex = 5;
            button1.Text = "Знайти";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.Location = new Point(704, 51);
            button2.Name = "button2";
            button2.Size = new Size(94, 29);
            button2.TabIndex = 6;
            button2.Text = "Зупинити";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.Location = new Point(804, 51);
            button3.Name = "button3";
            button3.Size = new Size(117, 29);
            button3.TabIndex = 7;
            button3.Text = "Призупинити";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // labelResult
            // 
            labelResult.AutoSize = true;
            labelResult.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 238);
            labelResult.ForeColor = Color.Navy;
            labelResult.Location = new Point(33, 107);
            labelResult.Name = "labelResult";
            labelResult.Size = new Size(0, 20);
            labelResult.TabIndex = 8;
            labelResult.ForeColorChanged += labelResult_ForeColorChanged;
            labelResult.Click += label4_Click;
            // 
            // checkBox1
            // 
            checkBox1.AutoSize = true;
            checkBox1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 238);
            checkBox1.ForeColor = Color.MidnightBlue;
            checkBox1.Location = new Point(606, 103);
            checkBox1.Name = "checkBox1";
            checkBox1.Size = new Size(120, 24);
            checkBox1.TabIndex = 9;
            checkBox1.Text = "Підкатологи";
            checkBox1.UseVisualStyleBackColor = true;
            checkBox1.CheckedChanged += checkBox1_CheckedChanged;
            // 
            // listView1
            // 
            listView1.BackColor = SystemColors.MenuBar;
            listView1.Location = new Point(12, 139);
            listView1.Name = "listView1";
            listView1.Size = new Size(909, 329);
            listView1.TabIndex = 10;
            listView1.UseCompatibleStateImageBehavior = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.SlateGray;
            ClientSize = new Size(933, 480);
            Controls.Add(listView1);
            Controls.Add(checkBox1);
            Controls.Add(labelResult);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(disk);
            Controls.Add(wordInDisk);
            Controls.Add(file);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            MaximizeBox = false;
            Name = "Form1";
            Text = "Пошук файлів";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox file;
        private TextBox wordInDisk;
        private ComboBox disk;
        private Button button1;
        private Button button2;
        private Button button3;
        private Label labelResult;
        private CheckBox checkBox1;
        private ListView listView1;
    }
}
