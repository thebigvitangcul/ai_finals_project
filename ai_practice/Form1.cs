using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.Remoting.Metadata.W3cXsd2001;
using System.Speech.Recognition;
using System.Speech.Synthesis;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ai_practice
{
    public partial class Form1 : Form
    {
        SpeechRecognitionEngine recognizer = new SpeechRecognitionEngine();
        SpeechRecognitionEngine _recognizer = new SpeechRecognitionEngine();
        SpeechRecognitionEngine startListening = new SpeechRecognitionEngine();

        double stopTime = 0;
        public Form1()
        {
            InitializeComponent();
            InitializeSpeechRecognizer();
        }

        private void InitializeSpeechRecognizer()
        {
            // Configure input to default audio device
            recognizer.SetInputToDefaultAudioDevice();

            // Subscribe to the SpeechRecognized event
            recognizer.SpeechRecognized += new EventHandler<SpeechRecognizedEventArgs>(Recognizer_SpeechRecognized);

            // Load grammars (see Step 3)
            LoadSpeechGrammar();

            // Start recognition asynchronously (continuous recognition)
            recognizer.RecognizeAsync(RecognizeMode.Multiple);
        }

        private void LoadSpeechGrammar()
        {
            // Create a list of commands
            Choices commands = new Choices();
            commands.Add(new string[] { "red", "blue", "green" });

            // Create a GrammarBuilder and append the choices
            GrammarBuilder gb = new GrammarBuilder();
            gb.Append(commands);

            // Create the Grammar object and load it into the recognizer
            Grammar grammar = new Grammar(gb);
            recognizer.LoadGrammar(grammar);
        }

        private void Recognizer_SpeechRecognized(object sender, SpeechRecognizedEventArgs e)
        {
            string speech = e.Result.Text;

            switch (speech)
            {
                case "red":
                    PlayVideoSegment(0, 5);
                    timer1.Start();
                    break;
                case "blue":
                    PlayVideoSegment(6, 10);
                    timer2.Start();
                    break;
                case "green":
                    PlayVideoSegment(11, 15);
                    timer3.Start();
                    break;
            }
        }

        private void axWindowsMediaPlayer1_Enter(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            PlayVideoSegment(0, 5);
            timer1.Start();
        }
        private void PlayVideoSegment(double start, double stop)
        {
            stopTime = stop;
            axWindowsMediaPlayer1.Ctlcontrols.currentPosition = start;
            axWindowsMediaPlayer1.Ctlcontrols.play();
            if (axWindowsMediaPlayer1.Ctlcontrols.currentPosition >= stop)
            {
                axWindowsMediaPlayer1.Ctlcontrols.pause();
            }
        }
        private void CenterPlayer() //(NEW)
        {
            axWindowsMediaPlayer1.Left = (this.ClientSize.Width - axWindowsMediaPlayer1.Width) / 2;
            axWindowsMediaPlayer1.Top = (this.ClientSize.Height - axWindowsMediaPlayer1.Height) / 2;
        }

        private void Form1Resize(object sender, EventArgs e) //(NEW)
        {
            CenterPlayer();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            PlayVideoSegment(6, 10);
            timer2.Start();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            // Define the time in seconds where you want to pause
            double pauseTimeInSeconds = 5.0;

            // Check if the current position is greater than or equal to the pause time
            // and ensure the player is actually playing (PlayState == WMPLib.WMPPlayState.wmppsPlaying)
            if (axWindowsMediaPlayer1.Ctlcontrols.currentPosition >= pauseTimeInSeconds &&
                axWindowsMediaPlayer1.playState == WMPLib.WMPPlayState.wmppsPlaying)
            {
                axWindowsMediaPlayer1.Ctlcontrols.pause();
                timer1.Stop(); // Stop the timer after pausing
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // 1. Define the path where the video will be temporarily saved
            string appStartupPath = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
            string mp4Path = Path.Combine(appStartupPath, "vidtest.mp4"); // Use your desired temporary filename

            // 2. Check if the file already exists on disk, otherwise extract it
            if (!File.Exists(mp4Path))
            {
                // Access the embedded resource as a byte array
                // Replace 'YourProjectNamespace' and 'MyVideo' with your actual namespace and resource name
                byte[] videoBytes = ai_practice.Properties.Resources.vidtest;

                // Write the bytes to a physical file
                File.WriteAllBytes(mp4Path, videoBytes);
            }

            axWindowsMediaPlayer1.URL = mp4Path;
            CenterPlayer(); //(NEW)
            axWindowsMediaPlayer1.uiMode = "none";
            timer4.Start();
        }

        private void timer2_Tick(object sender, EventArgs e)
        {
            double pauseTimeInSeconds = 10.0;

            // Check if the current position is greater than or equal to the pause time
            // and ensure the player is actually playing (PlayState == WMPLib.WMPPlayState.wmppsPlaying)
            if (axWindowsMediaPlayer1.Ctlcontrols.currentPosition >= pauseTimeInSeconds &&
                axWindowsMediaPlayer1.playState == WMPLib.WMPPlayState.wmppsPlaying)
            {
                axWindowsMediaPlayer1.Ctlcontrols.pause();
                timer2.Stop(); // Stop the timer after pausing
            }
        }

        private void timer3_Tick(object sender, EventArgs e)
        {
            double pauseTimeInSeconds = 15.0;

            // Check if the current position is greater than or equal to the pause time
            // and ensure the player is actually playing (PlayState == WMPLib.WMPPlayState.wmppsPlaying)
            if (axWindowsMediaPlayer1.Ctlcontrols.currentPosition >= pauseTimeInSeconds &&
                axWindowsMediaPlayer1.playState == WMPLib.WMPPlayState.wmppsPlaying)
            {
                axWindowsMediaPlayer1.Ctlcontrols.pause();
                timer3.Stop(); // Stop the timer after pausing
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }

        private void timer4_Tick(object sender, EventArgs e)
        {
            double pauseTimeInSeconds = 0.1;

            // Check if the current position is greater than or equal to the pause time
            // and ensure the player is actually playing (PlayState == WMPLib.WMPPlayState.wmppsPlaying)
            if (axWindowsMediaPlayer1.Ctlcontrols.currentPosition >= pauseTimeInSeconds &&
                axWindowsMediaPlayer1.playState == WMPLib.WMPPlayState.wmppsPlaying)
            {
                axWindowsMediaPlayer1.Ctlcontrols.pause();
                timer4.Stop(); // Stop the timer after pausing
            }
        }
    }
}
