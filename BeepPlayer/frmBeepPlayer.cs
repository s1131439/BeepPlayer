using System;
using System.Collections.Generic;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace BeepPlayer
{
    public partial class frmBeepPlayer : Form
    {
        [DllImport("kernel32.dll")]
        public static extern bool Beep(int frequency, int duration);

        // 音符頻率
        int[] freq = { 523, 554, 587, 622, 659, 698, 740, 784, 831, 880, 932, 988, 1046 };

        int iniwidth = 0;
        int iniHeight = 0;

        Dictionary<string, Rectangle> initControl = new Dictionary<string, Rectangle>();

        bool isInitialized = false;

        public frmBeepPlayer()
        {
            InitializeComponent();
            InitializeButton();
        }

        private void InitializeButton()
        {
            //白鍵
            btn2.Click += btn1_Click;
            btn3.Click += btn1_Click;
            btn4.Click += btn1_Click;
            btn5.Click += btn1_Click;
            btn6.Click += btn1_Click;
            btn7.Click += btn1_Click;
            btn8.Click += btn1_Click;
            //黑鍵
            btnCsharp.Click += btn1_Click;
            btnDsharp.Click += btn1_Click;
            btnFsharp.Click += btn1_Click;
            btnGsharp.Click += btn1_Click;
            btnAsharp.Click += btn1_Click;
            //黑鍵顯示在最上層
            btnCsharp.BringToFront();
            btnDsharp.BringToFront();
            btnFsharp.BringToFront();
            btnGsharp.BringToFront();
            btnAsharp.BringToFront();
        }

        private void btn1_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            btn.Enabled = false;
            Beep(freq[btn.TabIndex], 300);
            btn.Enabled = true;
        }

        private void frmBeepPlayer_Load(object sender, EventArgs e)
        {
            // 初始化尺寸
            iniwidth = palMain.Width;
            iniHeight = palMain.Height;

            initControl.Clear();

            foreach (Control ctrl in palMain.Controls)
            {
                initControl[ctrl.Name] = new Rectangle(ctrl.Left, ctrl.Top, ctrl.Width, ctrl.Height);
            }

            isInitialized = true;
        }

        private void frmBeepPlayer_SizeChanged(object sender, EventArgs e)
        {
            if (!isInitialized) return;

            double width = palMain.Width;
            double height = palMain.Height;

            double ratioW = width / iniwidth;
            double ratioH = height / iniHeight;

            foreach (Control ctl in palMain.Controls)
            {
                if (initControl.TryGetValue(ctl.Name, out Rectangle r))
                {
                    ctl.Left = (int)(r.Left * ratioW);
                    ctl.Top = (int)(r.Top * ratioH);
                    ctl.Width = (int)(r.Width * ratioW);
                    ctl.Height = (int)(r.Height * ratioH);
                }
            }
        }

        private void frmBeepPlayer_FormClosing(object sender, FormClosingEventArgs e)
        {
            var result = MessageBox.Show("確定要關閉應用程式嗎?", "關閉確認",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.No)
            {
                e.Cancel = true;
            }
        }
    }
}