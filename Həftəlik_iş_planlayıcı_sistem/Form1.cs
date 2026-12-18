using System.IO;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Həftəlik_iş_planlayıcı_sistem
{
    public partial class Form1 : Form
    {
        //Tapşırıqların saxlanacağı faylın yolu
        string path = "tasks.txt";

        // 1. TAPŞIRIQLARIN FAYLA YAZILMASI
        private void SaveTasks()
        {
            string melumat = "";

            for (int i = 0; i < titles.Count; i++)
            {
                melumat += titles[i] + "|" + days[i] + "|" + categories[i] + "|" + priorities[i] + "|" + times[i] + "|" +doneList[i] + "|" + weeks[i] + Environment.NewLine;
            }

            File.WriteAllText(path, melumat);
        }
        // 2. TAPŞIRIQLARIN FAYLDAN OXUNMASI
        private void LoadTasks()
        {
            if (File.Exists(path))
            {
                string melumat = File.ReadAllText(path);
                string[] setirler = melumat.Split('\n');

                for (int i = 0; i < setirler.Length; i++)
                {
                    if (setirler[i].Trim() != "")
                    {
                        string[] hisseler = setirler[i].TrimEnd('\r').Split('|');

                        if (hisseler.Length == 7)
                        {
                            titles.Add(hisseler[0]);
                            days.Add(hisseler[1]);
                            categories.Add(hisseler[2]);
                            priorities.Add(hisseler[3]);
                            times.Add(hisseler[4]);
                            doneList.Add(bool.Parse(hisseler[5]));

                            if (hisseler[6].Length < 5)
                                weeks.Add(GetBaseMonday(int.Parse(hisseler[6])));
                            else
                                weeks.Add(DateTime.Parse(hisseler[6]));
                        }
                    }
                }
            }
        }
        int weekOffset = 0;

        List<string> titles = new List<string>();
        List<string> days = new List<string>();
        List<string> categories = new List<string>();
        List<string> priorities = new List<string>();
        List<string> times = new List<string>();
        List<bool> doneList = new List<bool>();
        List<DateTime> weeks = new List<DateTime>();

        public Form1()
        {
            InitializeComponent();
        }
        // 3. HƏFTƏNİN BAZAR ERTƏSİNİN TAPILMASI
        private DateTime GetBaseMonday(int offset)
        {
            // Cari həftənin bazar ertəsini tapırıq
            // Offset vasitəsilə əvvəlki və sonrakı həftələri hesablayırıq
            return DateTime.Today.AddDays(-((int)DateTime.Today.DayOfWeek + 6) % 7).AddDays(offset * 7);
        }
        // 4. YENİ TAPŞIRIQ ƏLAVƏ EDİLMƏSİ
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text) || txtTitle.Text.Contains("|"))
            {
                MessageBox.Show("Tapşırıq adını yazın", "Bildiriş", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else if (cmbDay.SelectedIndex == -1)
            {
                MessageBox.Show("Günü seçin", "Bildiriş", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            } 
            else
            {
                string timeText;
                if (txtTime.MaskCompleted)
                {
                    timeText = txtTime.Text;
                }
                else
                {
                    timeText = "Bütün Gün";
                }

                titles.Add(txtTitle.Text);
                days.Add(cmbDay.Text);
                categories.Add(cmbCategory.Text);
                priorities.Add(cmbPriority.Text);
                times.Add(timeText);
                doneList.Add(false);
                weeks.Add(GetBaseMonday(weekOffset));

                SaveTasks();
                ShowWeek();

                txtTitle.Clear();
                txtTime.Clear();
                cmbDay.SelectedIndex = -1;
                cmbCategory.SelectedIndex = -1;
                cmbPriority.SelectedIndex = -1;
                txtTitle.Focus();
            }
        }
        // 5. HƏFTƏLİK GÖRÜNÜŞÜN YARADILMASI
        private void ShowWeek()
        {
            // Seçilmiş həftənin bazar ertəsi və bazar gününü tapırıq
            DateTime baseMonday = GetBaseMonday(weekOffset);
            DateTime sunday = baseMonday.AddDays(6);

            // Həftənin tarix aralığını göstəririk
            lblWeekRange.Text = baseMonday.ToString("dd MMMM") + " - " + sunday.ToString("dd MMMM yyyy");

            label12.Text = "B.E. " + baseMonday.ToString("dd");
            label13.Text = "Ç.A. " + baseMonday.AddDays(1).ToString("dd");
            label14.Text = "Ç. " + baseMonday.AddDays(2).ToString("dd");
            label15.Text = "C.A. " + baseMonday.AddDays(3).ToString("dd");
            label16.Text = " C. " + baseMonday.AddDays(4).ToString("dd");
            label17.Text = "Ş. " + baseMonday.AddDays(5).ToString("dd");
            label18.Text = "B. " + baseMonday.AddDays(6).ToString("dd");

            panel4.BackColor = Color.DarkGray;
            panel5.BackColor = Color.DarkGray;
            panel6.BackColor = Color.DarkGray;
            panel7.BackColor = Color.DarkGray;
            panel8.BackColor = Color.DarkGray;
            panel9.BackColor = Color.DarkGray;
            panel10.BackColor = Color.DarkGray;

            // Cari günü müəyyən edirik
            DateTime today = DateTime.Today;

            if (today == baseMonday) panel4.BackColor = Color.Navy;
            else if (today == baseMonday.AddDays(1)) panel5.BackColor = Color.Navy;
            else if (today == baseMonday.AddDays(2)) panel6.BackColor = Color.Navy;
            else if (today == baseMonday.AddDays(3)) panel7.BackColor = Color.Navy;
            else if (today == baseMonday.AddDays(4)) panel8.BackColor = Color.Navy;
            else if (today == baseMonday.AddDays(5)) panel9.BackColor = Color.Navy;
            else if (today == baseMonday.AddDays(6)) panel10.BackColor = Color.Navy;

            flpDay1.Controls.Clear();
            flpDay2.Controls.Clear();
            flpDay3.Controls.Clear();
            flpDay4.Controls.Clear();
            flpDay5.Controls.Clear();
            flpDay6.Controls.Clear();
            flpDay7.Controls.Clear();

            int total = 0;
            int completed = 0;

            // Bütün tapşırıqları yoxlayırıq
            for (int i = 0; i < titles.Count; i++)
            {
                // Yalnız seçilmiş həftəyə aid tapşırıqları göstəririk
                if (weeks[i] == baseMonday)
                {
                    total++;
                    if (doneList[i] == true)
                    {
                        completed++;
                    }
                    // Tapşırığın aid olduğu günün panelini tapırıq
                    FlowLayoutPanel target = GetDayPanel(days[i]);

                    if (target != null)
                    {
                        Panel card = new Panel();
                        card.Width = target.ClientSize.Width - 6;
                        card.Height = 110;
                        card.Margin = new Padding(2, 2, 2, 4);
                        card.BackColor = Color.White;
                        card.BorderStyle = BorderStyle.FixedSingle;

                        Panel bar = new Panel();
                        bar.Dock = DockStyle.Left;
                        bar.Width = 8;
                        if (priorities[i] == "Yüksək")
                        {
                            bar.BackColor = Color.Red;
                        }
                        else if (priorities[i] == "Orta")
                        {
                            bar.BackColor = Color.Orange;
                        }
                        else
                        {
                            bar.BackColor = Color.Green;
                        }

                        CheckBox chk = new CheckBox();
                        chk.Location = new Point(14, 8);
                        chk.AutoSize = true;
                        chk.Checked = doneList[i];
                        chk.Tag = i;
                        chk.CheckedChanged += CheckChanged;

                        Label lblName = new Label();
                        lblName.Text = titles[i];
                        lblName.Location = new Point(34, 8);
                        lblName.Size = new Size(card.Width - 70, 40);
                        lblName.AutoSize = false;
                        if (doneList[i] == true)
                        {
                            lblName.Font = new Font("Segoe UI", 9F, FontStyle.Bold | FontStyle.Strikeout);
                            lblName.ForeColor = Color.Gray;
                            card.BackColor = Color.Gainsboro;
                        }
                        else
                        {
                            lblName.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                            lblName.ForeColor = Color.Black;
                            card.BackColor = Color.White;
                        }

                        Label lblInfo = new Label();
                        lblInfo.Text = times[i] + "\n" + categories[i];
                        lblInfo.Location = new Point(34, 52);
                        lblInfo.MaximumSize = new Size(card.Width - 42, 36);
                        lblInfo.AutoSize = true;

                        Button btnDelete = new Button();
                        btnDelete.Text = "X";
                        btnDelete.Size = new Size(25, 23);
                        btnDelete.Location = new Point(card.Width - 30, 5);
                        btnDelete.Tag = i;
                        btnDelete.Click += DeleteTask;

                        card.Controls.Add(lblInfo);
                        card.Controls.Add(lblName);
                        card.Controls.Add(chk);
                        card.Controls.Add(bar);
                        card.Controls.Add(btnDelete);

                        target.Controls.Add(card);
                    }
                }
            }

            int open = total - completed;

            lblTotal.Text = total.ToString();
            lblCompleted.Text = completed.ToString();
            lblOpen.Text = open.ToString();
            lblStatus.Text = "Hazırdır. Ümumi Tapşırıqlar: " + total + " | Cəmi: " + completed + " Tamamlandı";

        }
        // 6. TAPŞIRIĞIN TAMAMLANMASI
        private void CheckChanged(object sender, EventArgs e)
        {
            CheckBox chk = (CheckBox)sender;
            int index = (int)chk.Tag;
            doneList[index] = chk.Checked;

            SaveTasks();
            ShowWeek();
        }
        // 7. TAPŞIRIĞIN SİLİNMƏSİ
        private void DeleteTask(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            int index = (int)btn.Tag;

            DialogResult result = MessageBox.Show("Bu tapşırığı silmək istəyirsiniz?", "Təsdiq", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                titles.RemoveAt(index);
                days.RemoveAt(index);
                categories.RemoveAt(index);
                priorities.RemoveAt(index);
                times.RemoveAt(index);
                doneList.RemoveAt(index);
                weeks.RemoveAt(index);

                SaveTasks();
                ShowWeek();
            }
        }
        // 8. GÜNƏ UYĞUN PANELİN SEÇİLMƏSİ
        private FlowLayoutPanel GetDayPanel(string day)
        {
            switch (day)
            {
                case "Bazar ertəsi":
                    return flpDay1;
                case "Çərşənbə axşamı":
                    return flpDay2;
                case "Çərşənbə":
                    return flpDay3;
                case "Cümə axşamı":
                    return flpDay4;
                case "Cümə":
                    return flpDay5;
                case "Şənbə":
                    return flpDay6;
                case "Bazar":
                    return flpDay7;
                default:
                    return null;
            }
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            cmbDay.SelectedIndex = -1;
            cmbCategory.SelectedIndex = -1;
            cmbPriority.SelectedIndex = -1;

            LoadTasks();
            ShowWeek();
        }
        // 9. ƏVVƏLKİ HƏFTƏYƏ KEÇİD
        private void btnPrevWeek_Click(object sender, EventArgs e)
        {
            weekOffset--;
            ShowWeek();
        }
        // 10. NÖVBƏTI HƏFTƏYƏ KEÇİD
        private void btnNextWeek_Click(object sender, EventArgs e)
        {
            weekOffset++;
            ShowWeek();
        }
        // 11. CARI HƏFTƏYƏ KEÇİD
        private void btnCurrentWeek_Click(object sender, EventArgs e)
        {
            weekOffset = 0;
            ShowWeek();
        }
    }
}