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
        }
    }
}
