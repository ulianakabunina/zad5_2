namespace zad5_2
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Button buttonShow;
        private System.Windows.Forms.ListBox listBox1;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.buttonShow = new System.Windows.Forms.Button();
            this.listBox1 = new System.Windows.Forms.ListBox();
            this.SuspendLayout();

            // buttonShow
            this.buttonShow.Location = new System.Drawing.Point(30, 20);
            this.buttonShow.Size = new System.Drawing.Size(220, 30);
            this.buttonShow.Text = "Показать студентов";
            this.buttonShow.Click += new System.EventHandler(this.buttonShow_Click);

            // listBox1
            this.listBox1.Location = new System.Drawing.Point(30, 70);
            this.listBox1.Size = new System.Drawing.Size(400, 150);

            // Form1
            this.ClientSize = new System.Drawing.Size(480, 250);
            this.Controls.Add(this.buttonShow);
            this.Controls.Add(this.listBox1);
            this.Text = "Студенты";

            this.ResumeLayout(false);
        }
    }
}
