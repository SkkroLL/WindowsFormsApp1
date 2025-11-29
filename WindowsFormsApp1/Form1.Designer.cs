using System.Drawing;
using System.Windows.Forms;
using System;

namespace WindowsFormsApp1
{
    partial class Form1
    {

        private System.ComponentModel.IContainer components = null;

   
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lstPrimes = new ListBox();
            this.lstFibonacci = new ListBox();
            this.btnStartPrimes = new Button();
            this.btnStopPrimes = new Button();
            this.btnStartFibonacci = new Button();
            this.btnStopFibonacci = new Button();
            this.btnPausePrimes = new Button();
            this.btnResumePrimes = new Button();
            this.btnPauseFibonacci = new Button();
            this.btnResumeFibonacci = new Button();
            this.btnRestartPrimes = new Button();
            this.btnRestartFibonacci = new Button();
            this.txtPrimeMin = new TextBox();
            this.txtPrimeMax = new TextBox();
            this.label1 = new Label();
            this.label2 = new Label();
            this.SuspendLayout();


            this.lstPrimes.FormattingEnabled = true;
            this.lstPrimes.Location = new Point(12, 40);
            this.lstPrimes.Size = new Size(200, 300);


            this.lstFibonacci.FormattingEnabled = true;
            this.lstFibonacci.Location = new Point(220, 40);
            this.lstFibonacci.Size = new Size(200, 300);


            this.btnStartPrimes.Location = new Point(12, 350);
            this.btnStartPrimes.Size = new Size(75, 23);
            this.btnStartPrimes.Text = "Старт";
            this.btnStartPrimes.Click += new EventHandler(this.btnStartPrimes_Click);

            this.btnStopPrimes.Location = new Point(93, 350);
            this.btnStopPrimes.Size = new Size(75, 23);
            this.btnStopPrimes.Text = "Стоп";
            this.btnStopPrimes.Enabled = false;
            this.btnStopPrimes.Click += new EventHandler(this.btnStopPrimes_Click);

            this.btnStartFibonacci.Location = new Point(220, 350);
            this.btnStartFibonacci.Size = new Size(75, 23);
            this.btnStartFibonacci.Text = "Старт";
            this.btnStartFibonacci.Click += new EventHandler(this.btnStartFibonacci_Click);


            this.btnStopFibonacci.Location = new Point(301, 350);
            this.btnStopFibonacci.Size = new Size(75, 23);
            this.btnStopFibonacci.Text = "Стоп";
            this.btnStopFibonacci.Enabled = false;
            this.btnStopFibonacci.Click += new EventHandler(this.btnStopFibonacci_Click);

            this.btnPausePrimes.Location = new Point(12, 380);
            this.btnPausePrimes.Size = new Size(75, 23);
            this.btnPausePrimes.Text = "Пауза";
            this.btnPausePrimes.Enabled = false;
            this.btnPausePrimes.Click += new EventHandler(this.btnPausePrimes_Click);

            this.btnResumePrimes.Location = new Point(93, 380);
            this.btnResumePrimes.Size = new Size(75, 23);
            this.btnResumePrimes.Text = "Продолжить";
            this.btnResumePrimes.Enabled = false;
            this.btnResumePrimes.Click += new EventHandler(this.btnResumePrimes_Click);


            this.btnPauseFibonacci.Location = new Point(220, 380);
            this.btnPauseFibonacci.Size = new Size(75, 23);
            this.btnPauseFibonacci.Text = "Пауза";
            this.btnPauseFibonacci.Enabled = false;
            this.btnPauseFibonacci.Click += new EventHandler(this.btnPauseFibonacci_Click);


            this.btnResumeFibonacci.Location = new Point(301, 380);
            this.btnResumeFibonacci.Size = new Size(75, 23);
            this.btnResumeFibonacci.Text = "Продолжить";
            this.btnResumeFibonacci.Enabled = false;
            this.btnResumeFibonacci.Click += new EventHandler(this.btnResumeFibonacci_Click);


            this.btnRestartPrimes.Location = new Point(12, 410);
            this.btnRestartPrimes.Size = new Size(156, 23);
            this.btnRestartPrimes.Text = "Рестарт";
            this.btnRestartPrimes.Click += new EventHandler(this.btnRestartPrimes_Click);


            this.btnRestartFibonacci.Location = new Point(220, 410);
            this.btnRestartFibonacci.Size = new Size(156, 23);
            this.btnRestartFibonacci.Text = "Рестарт";
            this.btnRestartFibonacci.Click += new EventHandler(this.btnRestartFibonacci_Click);


            this.txtPrimeMin.Location = new Point(35, 12);
            this.txtPrimeMin.Size = new Size(50, 20);
            this.txtPrimeMin.Text = "2";


            this.txtPrimeMax.Location = new Point(125, 12);
            this.txtPrimeMax.Size = new Size(50, 20);

            this.label1.Location = new Point(12, 15);
            this.label1.Size = new Size(20, 15);
            this.label1.Text = "От:";

            this.label2.Location = new Point(100, 15);
            this.label2.Size = new Size(25, 15);
            this.label2.Text = "До:";


            this.ClientSize = new Size(434, 441);
            this.Controls.AddRange(new Control[] {
            this.lstPrimes, this.lstFibonacci, this.btnStartPrimes,
            this.btnStopPrimes, this.btnStartFibonacci, this.btnStopFibonacci,
            this.btnPausePrimes, this.btnResumePrimes, this.btnPauseFibonacci,
            this.btnResumeFibonacci, this.btnRestartPrimes, this.btnRestartFibonacci,
            this.txtPrimeMin, this.txtPrimeMax, this.label1, this.label2
        });
            this.Text = "Генератор простых чисел и Фибоначчи";
            this.FormClosing += new FormClosingEventHandler(this.Form1_FormClosing);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private ListBox lstPrimes;
        private ListBox lstFibonacci;
        private Button btnStartPrimes;
        private Button btnStopPrimes;
        private Button btnStartFibonacci;
        private Button btnStopFibonacci;
        private Button btnPausePrimes;
        private Button btnResumePrimes;
        private Button btnPauseFibonacci;
        private Button btnResumeFibonacci;
        private Button btnRestartPrimes;
        private Button btnRestartFibonacci;
        private TextBox txtPrimeMin;
        private TextBox txtPrimeMax;
        private Label label1;
        private Label label2;

        #region Код, автоматически созданный конструктором форм Windows
        #endregion
    }
}

