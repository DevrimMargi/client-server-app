namespace ChatClient
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            label1 = new Label();
            txtMesaj = new TextBox();
            btnGonder = new Button();
            label2 = new Label();
            listBox1 = new ListBox();
            btnDosyaGonder = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(20, 20);
            label1.Name = "label1";
            label1.Size = new Size(56, 20);
            label1.Text = "İstemci";
            // 
            // txtMesaj
            // 
            txtMesaj.Location = new Point(100, 20);
            txtMesaj.Size = new Size(400, 27);
            txtMesaj.Name = "txtMesaj";
            // 
            // btnGonder
            // 
            btnGonder.Location = new Point(520, 20);
            btnGonder.Size = new Size(120, 30);
            btnGonder.Name = "btnGonder";
            btnGonder.Text = "Mesajı Gönder";
            btnGonder.Click += btnGonder_Click;
            // 
            // btnDosyaGonder
            // 
            btnDosyaGonder.Location = new Point(660, 20);
            btnDosyaGonder.Size = new Size(120, 30);
            btnDosyaGonder.Name = "btnDosyaGonder";
            btnDosyaGonder.Text = "Dosya Gönder";
            btnDosyaGonder.Click += btnDosyaGonder_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(20, 70);
            label2.Text = "Sohbet Geçmişi";
            label2.Name = "label2";
            // 
            // listBox1
            // 
            listBox1.Location = new Point(20, 100);
            listBox1.Size = new Size(760, 300);
            listBox1.Name = "listBox1";
            // 
            // Form1
            // 
            ClientSize = new Size(800, 450);
            Controls.Add(label1);
            Controls.Add(txtMesaj);
            Controls.Add(btnGonder);
            Controls.Add(btnDosyaGonder);
            Controls.Add(label2);
            Controls.Add(listBox1);
            Name = "Form1";
            Text = "ChatClient";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtMesaj;
        private Button btnGonder;
        private Button btnDosyaGonder;
        private Label label2;
        private ListBox listBox1;
    }
}
