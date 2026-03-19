namespace zad5_2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void buttonShow_Click(object sender, EventArgs e)
        {
            // Создаем студентов разными способами
            Student s1 = new Student(); // Иван, 18
            Student s2 = new Student("Алексей"); // Алексей, 18
            Student s3 = new Student("Мария", 20); // Мария, 20

            listBox1.Items.Clear();
            listBox1.Items.Add(s1.PrintInfo());
            listBox1.Items.Add(s2.PrintInfo());
            listBox1.Items.Add(s3.PrintInfo());
        }
    }
}
