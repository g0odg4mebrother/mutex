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

using static System.Windows.Forms.VisualStyles.VisualStyleElement.Rebar;

namespace mutex
{
    public partial class Form1 : Form
    {

        private static Mutex mutex = new Mutex();
        private static int sharedResource = 0;
        int[] dataArray = { 1, 2, 3, 4, 5 }; 
        Mutex arrayMutex = new Mutex(); 
        ManualResetEvent resetEvent = new ManualResetEvent(false); 
        //Random rand = new Random();
        private static Semaphore semaphore = new Semaphore(3, 3);
        private static Random rand = new Random();
        public Form1()
        {
            InitializeComponent();
        }
        private void start_Click(object sender, EventArgs e)
        {
            Thread thread = new Thread(FirstThread);
            Thread thread1 = new Thread(SecondThread);
            thread.Start();
            thread1.Start();

        }
        private void potoc1_Click(object sender, EventArgs e)
        {
            Thread modifierThread = new Thread(ModifyArray);
            Thread maxFinderThread = new Thread(FindMaxAfterModification);

            modifierThread.Start();
            maxFinderThread.Start();
        }
        private void ModifyArray()
        {
            arrayMutex.WaitOne();
            try
            {
                AddToListBox("Модификация массива началась...");
                for (int i = 0; i < dataArray.Length; i++)
                {
                    int randomAdd;
                    lock (rand)
                    {
                        randomAdd = rand.Next(1, 10);
                    }
                    dataArray[i] += randomAdd;
                    AddToListBox($"Итоговый элемент {i}: {dataArray[i]}");
                    Thread.Sleep(300);
                }
                AddToListBox("Модификация завершена");
            }
            finally
            {
                arrayMutex.ReleaseMutex();
                resetEvent.Set();
            }
        }

        private void FindMaxAfterModification()
        {
            resetEvent.WaitOne();
            arrayMutex.WaitOne();
            try
            {
                int max = dataArray[0];
                foreach (var item in dataArray)
                {
                    if (item > max) max = item;
                }

                AddToListBox("Массив после изменения: " + string.Join(", ", dataArray));
                AddToListBox("Максимальный элемент: " + max);
            }
            finally
            {
                arrayMutex.ReleaseMutex();
            }
        }
        private void potoc2_Click(object sender, EventArgs e)
        {
            string mutexId = "MyUniqueAppMutexIdentifier_ForFPF";

            bool createdNew;
            mutex = new Mutex(false, mutexId, out createdNew);

            if (!createdNew)
            {
                MessageBox.Show("Другая копия приложения уже запущена.");
                
                return;
            }

            MessageBox.Show("Приложение запущено. Работайте дальше.");
        }
        private void AddToListBox(string text)
        {
            if (listBox1.InvokeRequired)
            {
                listBox1.Invoke(new Action<string>(AddToListBox), text);
            }
            else
            {
                listBox1.Items.Add(text);
            }
        }
        private void FirstThread()
        {
            mutex.WaitOne(); 
            try
            {
                for (int i = 0; i <= 20; i++)
                {
                    AddToListBox($"Первый поток: {i}");
                    Thread.Sleep(100);
                }
            }
            finally
            {
                mutex.ReleaseMutex(); 
            }
            AddToListBox("Первый поток завершил работу");
        }

        private void SecondThread()
        {
            mutex.WaitOne(); 
            try
            {
                for (int i = 10; i >= 0; i--)
                {
                    AddToListBox($"Второй поток: {i}");
                    Thread.Sleep(100);
                }
            }
            finally
            {
                mutex.ReleaseMutex();
            }
            AddToListBox("Второй поток завершил работу");
        }
        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (mutex != null)
            {
                mutex.ReleaseMutex();
                mutex.Dispose();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            listBox1.Items.Clear(); 

            Thread[] threads = new Thread[10];

            for (int i = 0; i < 10; i++)
            {
                int threadNumber = i + 1; 
                threads[i] = new Thread(() => ThreadWork(threadNumber));
                threads[i].Start();
            }

             
             foreach (var t in threads)
                 t.Join();
        }
        private void ThreadWork(int threadNumber)
        {
            semaphore.WaitOne();

            try
            {
                Invoke((Action)(() =>
                {
                    listBox1.Items.Add($"Поток {threadNumber} ({Thread.CurrentThread.ManagedThreadId}) начал работу.");
                }));

                string numbers = "";
                lock (rand)
                {
                    for (int i = 0; i < 5; i++)
                    {
                        int number = rand.Next(1, 101);
                        numbers += number + " ";
                    }
                }

                Invoke((Action)(() =>
                {
                    listBox1.Items.Add($"Поток {threadNumber} ({Thread.CurrentThread.ManagedThreadId}) числа: {numbers}");
                    listBox1.Items.Add($"Поток {threadNumber} завершил работу.");
                }));
            }
            finally
            {
                semaphore.Release();
            }
        }
    }
}
