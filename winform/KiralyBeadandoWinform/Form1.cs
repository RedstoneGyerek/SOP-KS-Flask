namespace KiralyBeadandoWinform
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            dataGridView1.DataSource = Program.Organizers;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.ReadOnly = true;

            dataGridView2.DataSource = Program.Events;
            dataGridView2.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView2.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            label1.Text = "";

            button2.Visible = Program.friss && Program.IsLoggedIn;
            button4.Visible = Program.friss && Program.IsLoggedIn;
            button5.Visible = Program.friss && Program.IsLoggedIn;
        }

        private async void button1_Click(object sender, EventArgs e)
        {
            button1.Enabled = false;
            label2.Visible = true;
            label1.Text = "";
            try
            {
                await Program.UpdateLists();

                dataGridView1.DataSource = null;
                dataGridView1.DataSource = Program.Organizers;
                dataGridView2.DataSource = null;
                dataGridView2.DataSource = Program.Events;
                label1.Text = "Listák frissítve.";

                Program.friss = true;
            }
            catch (Exception ex)
            {
                label1.Text = $"Hiba történt a listák frissítése közben: {ex.Message}";
            }
            finally
            {
                label2.Visible = false;
                button1.Enabled = true;
            }

            button2.Visible = Program.friss && Program.IsLoggedIn;
            button4.Visible = Program.friss && Program.IsLoggedIn;
            button5.Visible = Program.friss && Program.IsLoggedIn;
        }
        private void button2_Click(object sender, EventArgs e)
        {
            Program.friss = false;

            NewEvent asd = new();
            asd.ShowDialog();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Program.friss = false;

            UpdateEvent asd = new();
            asd.ShowDialog();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Program.friss = false;

            DeleteEvent asd = new();
            asd.ShowDialog();
        }

        private async void button3_Click(object sender, EventArgs e)
        {
            string token = textBox1.Text.Trim();
            if (string.IsNullOrWhiteSpace(token))
            {
                label1.Text = "Add meg az API-token értékét.";
                return;
            }

            button3.Enabled = false;
            label2.Text = "Bejelentkezés...";
            label2.Visible = true;
            label1.Text = "";

            try
            {
                await Program.LoginAsync(token);
                label1.Text = "Sikeres bejelentkezés.";
            }
            catch (HttpRequestException ex)
                when (ex.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            {
                label1.Text = "Érvénytelen API-token.";
            }
            catch (HttpRequestException ex)
                when (ex.StatusCode == System.Net.HttpStatusCode.ServiceUnavailable)
            {
                label1.Text = "A szerveren nincs beállítva az API_TOKEN.";
            }
            catch (HttpRequestException ex)
            {
                label1.Text = $"Hiba történt a bejelentkezés közben: {ex.Message}";
            }
            catch (TaskCanceledException ex)
            {
                label1.Text = $"A bejelentkezési kérés időtúllépés miatt megszakadt: {ex.Message}";
            }
            finally
            {
                label2.Visible = false;
                button3.Enabled = true;

                button2.Visible = Program.friss && Program.IsLoggedIn;
                button4.Visible = Program.friss && Program.IsLoggedIn;
                button5.Visible = Program.friss && Program.IsLoggedIn;
            }
        }
    }
}
