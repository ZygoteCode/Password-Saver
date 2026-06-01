using System;
using System.Windows.Forms;

namespace Password_Saver
{
    public partial class Form1 : Form
    {
        public string readFile1 = "";

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            RefreshList();
            readFile1 = System.IO.File.ReadAllText(Application.StartupPath + "\\passwords.txt");
        }

        public void RefreshList()
        {
            listBox1.Items.Clear();

            if (!System.IO.File.Exists(Application.StartupPath + "\\passwords.txt"))
            {
                System.IO.File.WriteAllText(Application.StartupPath + "\\passwords.txt", "");
                return;
            }

            string readFile = System.IO.File.ReadAllText(Application.StartupPath + "\\passwords.txt");

            foreach (string line in readFile.Split('\n'))
            {
                string[] parts = line.Split('(');
                string passwordName = parts[0];
                listBox1.Items.Add(passwordName);
            }

            label2.Text = "Password aggiunte in totale: " + (listBox1.Items.Count).ToString();
        }

        public void SaveList()
        {
            System.IO.File.WriteAllText(Application.StartupPath + "\\passwords.txt", readFile1);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text.Replace(" ", "").Replace("(", "") == "" || textBox2.Text.Replace(" ", "").Replace("(", "") == "" || textBox3.Text.Replace(" ", "").Replace("(", "") == "" || textBox4.Text.Replace(" ", "").Replace("(", "") == "")
            {
                label7.ForeColor = System.Drawing.Color.Red;
                label7.Text = "Per favore, riempi tutti i campi!";
                return;
            }

            bool alreadyExists = false;

            foreach (string line in readFile1.Split('\n'))
            {
                string[] parts = line.Split('(');
                string passwordName = parts[0];

                if (passwordName == textBox4.Text)
                {
                    alreadyExists = true;
                }
            }

            if (!alreadyExists)
            {
                string line = textBox4.Text + "(" + textBox1.Text + "(" + textBox2.Text + "(" + textBox3.Text;

                if (readFile1 == "")
                {
                    readFile1 = line;
                }
                else
                {
                    readFile1 += Environment.NewLine + line;
                }

                SaveList();
                RefreshList();
                label7.ForeColor = System.Drawing.Color.DarkGreen;
                label7.Text = "Hai aggiunto con successo questa nuova password!";
            }
            else
            {
                label7.ForeColor = System.Drawing.Color.Red;
                label7.Text = "Questa password esiste già!";
            }
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                foreach (string line in readFile1.Split('\n'))
                {
                    string[] parts = line.Split('(');
                    string passwordName = parts[0];

                    if (passwordName == listBox1.Items[listBox1.SelectedIndex].ToString())
                    {
                        string username = parts[1];
                        string email = parts[2];
                        string password = parts[3];

                        textBox4.Text = passwordName;
                        textBox1.Text = username;
                        textBox2.Text = email;
                        textBox3.Text = password;

                        label7.ForeColor = System.Drawing.Color.DarkOrange;
                        label7.Text = "Ecco a te la tua password ;)";
                    }
                }
            }
            catch (Exception ex)
            {
                label7.ForeColor = System.Drawing.Color.Red;
                label7.Text = "C'è stato un errore nel caricamento della password.";
            }
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            textBox3.UseSystemPasswordChar = !checkBox1.Checked;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                string newReadFile = "";

                foreach (string line in readFile1.Split('\n'))
                {
                    string[] parts = line.Split('(');
                    string passwordName = parts[0];

                    if (passwordName != listBox1.Items[listBox1.SelectedIndex].ToString())
                    {
                        if (newReadFile == "")
                        {
                            newReadFile = line;
                        }
                        else
                        {
                            newReadFile += Environment.NewLine + line;
                        }
                    }
                }

                readFile1 = newReadFile;
                SaveList();
                RefreshList();

                textBox1.Text = "";
                textBox2.Text = "";
                textBox3.Text = "";
                textBox4.Text = "";

                label7.ForeColor = System.Drawing.Color.DarkGreen;
                label7.Text = "Hai rimosso con successo questa password!";
            }
            catch (Exception ex)
            {
                label7.ForeColor = System.Drawing.Color.Red;
                label7.Text = "C'è stato un errore nella rimozione della password.";
            }
        }

        private void textBox3_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                button1.PerformClick();
            }
        }

        private void textBox4_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                button1.PerformClick();
            }
        }

        private void textBox1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                button1.PerformClick();
            }
        }

        private void textBox2_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                button1.PerformClick();
            }
        }
    }
}
