using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Laborator_6_threads
{
    
    public partial class Form1 : Form
    {
        private uint handle;
        private uint handle_thread1;
        private uint handle_thread2;
       
        public Form1()
        {
            InitializeComponent();
            Control.CheckForIllegalCrossThreadCalls = false;
            progressBar1.Minimum = 0;
            progressBar1.Maximum = 10000;
            progressBar1.Step = 1;

            progressBar2.Minimum = 0;
            progressBar2.Maximum = 10000;
            progressBar2.Step = 1;

            progressBar3.Minimum = 0;
            progressBar3.Maximum = 10000;
            progressBar3.Step = 1;
        }
        public uint functie(IntPtr abcd)
        { for (int i = progressBar1.Minimum = 0; i < progressBar1.Maximum; i += progressBar1.Step)
            {
                progressBar1.PerformStep();
            }

            //MessageBox.Show("abcdefg");
            return 0;
        }


        public uint functie1(IntPtr abcde)
        {
            for (int i = progressBar2.Minimum = 0; i < progressBar2.Maximum; i += progressBar2.Step)
            {
                progressBar2.PerformStep();
            }

            //MessageBox.Show("abcdefg");
            return 0;
        }

        public uint functie2(IntPtr abcdef)
        {
            for (int i = progressBar3.Minimum = 0; i < progressBar3.Maximum; i += progressBar3.Step)
            {
                progressBar3.PerformStep();
            }

            //MessageBox.Show("abcdefg");
            return 0;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
           WinApiClass.LPTHREAD_START_ROUTINE startRoutine = new WinApiClass.LPTHREAD_START_ROUTINE(functie);
            handle = WinApiClass.CreateThread(

            IntPtr.Zero,
            0,
            startRoutine,
            IntPtr.Zero,
            WinApiClass.ThreadState.RUN,
            out uint threadId
            );
            WinApiClass.LPTHREAD_START_ROUTINE startRoutine1 = new WinApiClass.LPTHREAD_START_ROUTINE(functie1);

            handle_thread1 = WinApiClass.CreateThread(

            IntPtr.Zero,
            0,
            startRoutine1,
            IntPtr.Zero,
            WinApiClass.ThreadState.RUN,
            out uint threadId1
            );

            WinApiClass.LPTHREAD_START_ROUTINE startRoutine2 = new WinApiClass.LPTHREAD_START_ROUTINE(functie2);

            handle_thread2 = WinApiClass.CreateThread(

           IntPtr.Zero,
           0,
           startRoutine2,
           IntPtr.Zero,
           WinApiClass.ThreadState.RUN,
           out uint threadId2
           );
           // functie((IntPtr)handle_thread1);
            
           //thread1_resume.Text = "Suspended";
           WinApiClass.SuspendThread((IntPtr)handle_thread1);
           WinApiClass.SuspendThread((IntPtr)handle_thread2);
            thread3_btn.Text = "Suspended";
            thread2_btn.Text = "Suspended";


        }
        
        private void button1_Click(object sender, EventArgs e)
        {

            if (thread1_resume.Text == "Suspended")

            {
                WinApiClass.SuspendThread((IntPtr)handle);
                thread1_resume.Text = "Resume";
            }
            else
            
            {
                thread1_resume.Text = "Suspended";

                WinApiClass.ResumeThread((IntPtr)handle);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void progressBar1_Click(object sender, EventArgs e)
        {

        }

        private void thread3_btn_Click(object sender, EventArgs e)
        {
            if (thread3_btn.Text == "Resume")

            {
                WinApiClass.SuspendThread((IntPtr)handle_thread2);
                thread3_btn.Text = "Suspended";
            }
            else

            {
                thread3_btn.Text = "Resume";
                WinApiClass.ResumeThread((IntPtr)handle_thread2);
               // WinApiClass.SuspendThread((IntPtr)handle_thread1);
              //  WinApiClass.SuspendThread((IntPtr)handle);
            }

        }

        private void thread2_btn_Click(object sender, EventArgs e)
        {
            if (thread2_btn.Text == "Resume")

            {
                WinApiClass.SuspendThread((IntPtr)handle_thread1);
                thread2_btn.Text = "Suspended";
            }
            else

            {
                thread2_btn.Text = "Resume";
                WinApiClass.ResumeThread((IntPtr)handle_thread1);
               // WinApiClass.SuspendThread((IntPtr)handle_thread2);
               // WinApiClass.SuspendThread((IntPtr)handle);
            }
        }
    }
}
