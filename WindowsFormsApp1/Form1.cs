using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        private Thread primeThread;
        private Thread fibonacciThread;
        private bool primeRunning = false;
        private bool fibonacciRunning = false;
        private ManualResetEvent primePauseEvent = new ManualResetEvent(true);
        private ManualResetEvent fibonacciPauseEvent = new ManualResetEvent(true);

        private int primeMin = 2;
        private int primeMax = int.MaxValue;

        public Form1()
        {
            InitializeComponent();
        }

        // Задание 1: Генерация простых чисел
        private void GeneratePrimes()
        {
            int current = primeMin;
            while (primeRunning)
            {
                primePauseEvent.WaitOne(); // Пауза
                if (!primeRunning) break;

                if (IsPrime(current) && current <= primeMax)
                {
                    UpdateListBox(lstPrimes, current.ToString());
                }
                current++;
                Thread.Sleep(100); // Задержка для визуализации
            }
        }

        // Задание 2: Генерация чисел Фибоначчи
        private void GenerateFibonacci()
        {
            long a = 0, b = 1;
            UpdateListBox(lstFibonacci, a.ToString());
            if (!fibonacciRunning) return;

            while (fibonacciRunning)
            {
                fibonacciPauseEvent.WaitOne(); // Пауза
                if (!fibonacciRunning) break;

                long next = a + b;
                a = b;
                b = next;
                UpdateListBox(lstFibonacci, next.ToString());
                Thread.Sleep(100); // Задержка для визуализации
            }
        }

        private bool IsPrime(int number)
        {
            if (number < 2) return false;
            if (number == 2) return true;
            if (number % 2 == 0) return false;

            for (int i = 3; i * i <= number; i += 2)
            {
                if (number % i == 0) return false;
            }
            return true;
        }

        private void UpdateListBox(ListBox listBox, string item)
        {
            if (listBox.InvokeRequired)
            {
                listBox.Invoke(new Action(() =>
                {
                    listBox.Items.Add(item);
                    listBox.TopIndex = listBox.Items.Count - 1;
                }));
            }
            else
            {
                listBox.Items.Add(item);
                listBox.TopIndex = listBox.Items.Count - 1;
            }
        }

        // Задание 3: Запуск потоков
        private void btnStartPrimes_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtPrimeMin.Text, out primeMin) || primeMin < 2)
                primeMin = 2;

            if (!int.TryParse(txtPrimeMax.Text, out primeMax))
                primeMax = int.MaxValue;

            if (primeThread == null || !primeThread.IsAlive)
            {
                primeRunning = true;
                primeThread = new Thread(GeneratePrimes);
                primeThread.Start();
                btnStopPrimes.Enabled = true;
                btnPausePrimes.Enabled = true;
            }
        }

        private void btnStartFibonacci_Click(object sender, EventArgs e)
        {
            if (fibonacciThread == null || !fibonacciThread.IsAlive)
            {
                fibonacciRunning = true;
                fibonacciThread = new Thread(GenerateFibonacci);
                fibonacciThread.Start();
                btnStopFibonacci.Enabled = true;
                btnPauseFibonacci.Enabled = true;
                lstFibonacci.Items.Clear();
            }
        }

        // Задание 3: Остановка потоков
        private void btnStopPrimes_Click(object sender, EventArgs e)
        {
            primeRunning = false;
            primePauseEvent.Set();
            if (primeThread != null && primeThread.IsAlive)
            {
                primeThread.Join(500);
            }
            btnStopPrimes.Enabled = false;
            btnPausePrimes.Enabled = false;
            btnResumePrimes.Enabled = false;
        }

        private void btnStopFibonacci_Click(object sender, EventArgs e)
        {
            fibonacciRunning = false;
            fibonacciPauseEvent.Set();
            if (fibonacciThread != null && fibonacciThread.IsAlive)
            {
                fibonacciThread.Join(500);
            }
            btnStopFibonacci.Enabled = false;
            btnPauseFibonacci.Enabled = false;
            btnResumeFibonacci.Enabled = false;
        }

        // Задание 4: Приостановка и возобновление
        private void btnPausePrimes_Click(object sender, EventArgs e)
        {
            primePauseEvent.Reset();
            btnPausePrimes.Enabled = false;
            btnResumePrimes.Enabled = true;
        }

        private void btnResumePrimes_Click(object sender, EventArgs e)
        {
            primePauseEvent.Set();
            btnResumePrimes.Enabled = false;
            btnPausePrimes.Enabled = true;
        }

        private void btnPauseFibonacci_Click(object sender, EventArgs e)
        {
            fibonacciPauseEvent.Reset();
            btnPauseFibonacci.Enabled = false;
            btnResumeFibonacci.Enabled = true;
        }

        private void btnResumeFibonacci_Click(object sender, EventArgs e)
        {
            fibonacciPauseEvent.Set();
            btnResumeFibonacci.Enabled = false;
            btnPauseFibonacci.Enabled = true;
        }

        // Задание 5: Рестарт потоков
        private void btnRestartPrimes_Click(object sender, EventArgs e)
        {
            btnStopPrimes_Click(sender, e);
            lstPrimes.Items.Clear();
            btnStartPrimes_Click(sender, e);
        }

        private void btnRestartFibonacci_Click(object sender, EventArgs e)
        {
            btnStopFibonacci_Click(sender, e);
            lstFibonacci.Items.Clear();
            btnStartFibonacci_Click(sender, e);
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            primeRunning = false;
            fibonacciRunning = false;
            primePauseEvent.Set();
            fibonacciPauseEvent.Set();

            if (primeThread != null && primeThread.IsAlive)
                primeThread.Join(500);
            if (fibonacciThread != null && fibonacciThread.IsAlive)
                fibonacciThread.Join(500);
        }
    }
}
