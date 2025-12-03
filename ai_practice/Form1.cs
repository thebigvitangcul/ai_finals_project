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
using System.Timers;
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
            commands.Add(new string[] { "clinic", "registrar", "cafeteria", "employee", "lounge", "faculty",
            "auditorium", "library", "P.E.", "basketball","court", "restroom", "emergency", "drawing",
                "wet","dry", "dance", "green", "fashion", "sewing", "earthquake",
            "fire", "sound", "parking", "physics", "electronic", "I. Mac", "multi", "faith", "computer",
            "tech", "gallery", "counseling", "simulation", "M.M.A"});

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
                case "clinic":
                    PlayVideoSegment(20, 27);
                    timer1.Start();
                    break;
                case "registrar":
                    PlayVideoSegment(33, 40);
                    timer2.Start();
                    break;
                case "cafeteria":
                    PlayVideoSegment(45, 52);
                    timer3.Start();
                    break;
                case "employee":
                    PlayVideoSegment(55, 61);
                    timer5.Start();
                    break;
                case "lounge":
                    PlayVideoSegment(55, 61);
                    timer5.Start();
                    break;
                case "faculty":
                    PlayVideoSegment(68, 74);
                    timer6.Start();
                    break;
                case "auditorium":
                    PlayVideoSegment(77, 83);
                    timer7.Start();
                    break;
                case "library":
                    PlayVideoSegment(89, 99);
                    timer8.Start();
                    break;
                case "P.E.":
                    PlayVideoSegment(106, 114);
                    timer9.Start();
                    break;
                case "basketball":
                    PlayVideoSegment(121, 130);
                    timer10.Start();
                    break;
                case "court":
                    PlayVideoSegment(121, 130);
                    timer10.Start();
                    break;
                case "restroom":
                    PlayVideoSegment(138, 156);
                    timer11.Start();
                    break;
                case "emergency":
                    PlayVideoSegment(161, 168);
                    timer12.Start();
                    break;
                case "drawing":
                    PlayVideoSegment(174, 180);
                    timer13.Start();
                    break;
                case "wet":
                    PlayVideoSegment(187, 195);
                    timer14.Start();
                    break;
                case "dry":
                    PlayVideoSegment(199, 206);
                    timer15.Start();
                    break;
                case "dance":
                    PlayVideoSegment(215, 221);
                    timer16.Start();
                    break;
                case "green":
                    PlayVideoSegment(225, 231);
                    timer17.Start();
                    break;
                case "fashion":
                    PlayVideoSegment(235, 241);
                    timer18.Start();
                    break;
                case "sewing":
                    PlayVideoSegment(247, 254);
                    timer19.Start();
                    break;
                case "earthquake":
                    PlayVideoSegment(260, 289);
                    timer20.Start();
                    break;
                case "fire":
                    PlayVideoSegment(300, 315);
                    timer21.Start();
                    break;
                case "sound":
                    PlayVideoSegment(324, 330);
                    timer22.Start();
                    break;
                case "parking":
                    PlayVideoSegment(335, 346);
                    timer23.Start();
                    break;
                case "physics":
                    PlayVideoSegment(352, 359);
                    timer24.Start();
                    break;
                case "electronic":
                    PlayVideoSegment(352, 359);
                    timer24.Start();
                    break;
                case "I. Mac":
                    PlayVideoSegment(364, 371);
                    timer25.Start();
                    break;
                case "multi":
                    PlayVideoSegment(376, 381);
                    timer26.Start();
                    break;
                case "faith":
                    PlayVideoSegment(376, 381);
                    timer26.Start();
                    break;
                case "computer":
                    PlayVideoSegment(390, 397);
                    timer27.Start();
                    break;
                case "tech":
                    PlayVideoSegment(404, 409);
                    timer28.Start();
                    break;
                case "gallery":
                    PlayVideoSegment(416, 421);
                    timer29.Start();
                    break;
                case "counseling":
                    PlayVideoSegment(431, 437);
                    timer30.Start();
                    break;
                case "simulation":
                    PlayVideoSegment(431, 437);
                    timer30.Start();
                    break;
                case "M.M.A":
                    PlayVideoSegment(445, 451);
                    timer31.Start();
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
            double pauseTimeInSeconds = 27.0;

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
            string mp4Path = Path.Combine(appStartupPath, "aivideo.mp4"); // Use your desired temporary filename

            // 2. Check if the file already exists on disk, otherwise extract it
            if (!File.Exists(mp4Path))
            {
                // Access the embedded resource as a byte array
                // Replace 'YourProjectNamespace' and 'MyVideo' with your actual namespace and resource name
                byte[] videoBytes = ai_practice.Properties.Resources.aivideo;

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
            double pauseTimeInSeconds = 40.0;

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
            double pauseTimeInSeconds = 52.0;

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
            double pauseTimeInSeconds = 8.0;

            // Check if the current position is greater than or equal to the pause time
            // and ensure the player is actually playing (PlayState == WMPLib.WMPPlayState.wmppsPlaying)
            if (axWindowsMediaPlayer1.Ctlcontrols.currentPosition >= pauseTimeInSeconds &&
                axWindowsMediaPlayer1.playState == WMPLib.WMPPlayState.wmppsPlaying)
            {
                axWindowsMediaPlayer1.Ctlcontrols.pause();
                timer4.Stop(); // Stop the timer after pausing
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click_1(object sender, EventArgs e)
        {

        }

        private void timer5_Tick(object sender, EventArgs e)
        {
            double pauseTimeInSeconds = 61.0;

            // Check if the current position is greater than or equal to the pause time
            // and ensure the player is actually playing (PlayState == WMPLib.WMPPlayState.wmppsPlaying)
            if (axWindowsMediaPlayer1.Ctlcontrols.currentPosition >= pauseTimeInSeconds &&
                axWindowsMediaPlayer1.playState == WMPLib.WMPPlayState.wmppsPlaying)
            {
                axWindowsMediaPlayer1.Ctlcontrols.pause();
                timer5.Stop(); // Stop the timer after pausing
            }
        }

        private void timer6_Tick(object sender, EventArgs e)
        {
            double pauseTimeInSeconds = 74.0;

            // Check if the current position is greater than or equal to the pause time
            // and ensure the player is actually playing (PlayState == WMPLib.WMPPlayState.wmppsPlaying)
            if (axWindowsMediaPlayer1.Ctlcontrols.currentPosition >= pauseTimeInSeconds &&
                axWindowsMediaPlayer1.playState == WMPLib.WMPPlayState.wmppsPlaying)
            {
                axWindowsMediaPlayer1.Ctlcontrols.pause();
                timer6.Stop(); // Stop the timer after pausing
            }
        }

        private void timer7_Tick(object sender, EventArgs e)
        {
            double pauseTimeInSeconds = 83.0;

            // Check if the current position is greater than or equal to the pause time
            // and ensure the player is actually playing (PlayState == WMPLib.WMPPlayState.wmppsPlaying)
            if (axWindowsMediaPlayer1.Ctlcontrols.currentPosition >= pauseTimeInSeconds &&
                axWindowsMediaPlayer1.playState == WMPLib.WMPPlayState.wmppsPlaying)
            {
                axWindowsMediaPlayer1.Ctlcontrols.pause();
                timer7.Stop(); // Stop the timer after pausing
            }
        }

        private void timer8_Tick(object sender, EventArgs e)
        {
            double pauseTimeInSeconds = 99.0;

            // Check if the current position is greater than or equal to the pause time
            // and ensure the player is actually playing (PlayState == WMPLib.WMPPlayState.wmppsPlaying)
            if (axWindowsMediaPlayer1.Ctlcontrols.currentPosition >= pauseTimeInSeconds &&
                axWindowsMediaPlayer1.playState == WMPLib.WMPPlayState.wmppsPlaying)
            {
                axWindowsMediaPlayer1.Ctlcontrols.pause();
                timer8.Stop(); // Stop the timer after pausing
            }
        }

        private void timer9_Tick(object sender, EventArgs e)
        {
            double pauseTimeInSeconds = 114.0;

            // Check if the current position is greater than or equal to the pause time
            // and ensure the player is actually playing (PlayState == WMPLib.WMPPlayState.wmppsPlaying)
            if (axWindowsMediaPlayer1.Ctlcontrols.currentPosition >= pauseTimeInSeconds &&
                axWindowsMediaPlayer1.playState == WMPLib.WMPPlayState.wmppsPlaying)
            {
                axWindowsMediaPlayer1.Ctlcontrols.pause();
                timer9.Stop(); // Stop the timer after pausing
            }
        }

        private void timer10_Tick(object sender, EventArgs e)
        {
            double pauseTimeInSeconds = 130.0;

            // Check if the current position is greater than or equal to the pause time
            // and ensure the player is actually playing (PlayState == WMPLib.WMPPlayState.wmppsPlaying)
            if (axWindowsMediaPlayer1.Ctlcontrols.currentPosition >= pauseTimeInSeconds &&
                axWindowsMediaPlayer1.playState == WMPLib.WMPPlayState.wmppsPlaying)
            {
                axWindowsMediaPlayer1.Ctlcontrols.pause();
                timer10.Stop(); // Stop the timer after pausing
            }
        }

        private void timer11_Tick(object sender, EventArgs e)
        {
            double pauseTimeInSeconds = 156.0;

            // Check if the current position is greater than or equal to the pause time
            // and ensure the player is actually playing (PlayState == WMPLib.WMPPlayState.wmppsPlaying)
            if (axWindowsMediaPlayer1.Ctlcontrols.currentPosition >= pauseTimeInSeconds &&
                axWindowsMediaPlayer1.playState == WMPLib.WMPPlayState.wmppsPlaying)
            {
                axWindowsMediaPlayer1.Ctlcontrols.pause();
                timer11.Stop(); // Stop the timer after pausing
            }
        }

        private void timer12_Tick_1(object sender, EventArgs e)
        {
            double pauseTimeInSeconds = 168.0;

            // Check if the current position is greater than or equal to the pause time
            // and ensure the player is actually playing (PlayState == WMPLib.WMPPlayState.wmppsPlaying)
            if (axWindowsMediaPlayer1.Ctlcontrols.currentPosition >= pauseTimeInSeconds &&
                axWindowsMediaPlayer1.playState == WMPLib.WMPPlayState.wmppsPlaying)
            {
                axWindowsMediaPlayer1.Ctlcontrols.pause();
                timer12.Stop(); // Stop the timer after pausing
            }
        }

        private void timer13_Tick_1(object sender, EventArgs e)
        {
            double pauseTimeInSeconds = 180.0;

            // Check if the current position is greater than or equal to the pause time
            // and ensure the player is actually playing (PlayState == WMPLib.WMPPlayState.wmppsPlaying)
            if (axWindowsMediaPlayer1.Ctlcontrols.currentPosition >= pauseTimeInSeconds &&
                axWindowsMediaPlayer1.playState == WMPLib.WMPPlayState.wmppsPlaying)
            {
                axWindowsMediaPlayer1.Ctlcontrols.pause();
                timer13.Stop(); // Stop the timer after pausing
            }
        }

        private void timer14_Tick_1(object sender, EventArgs e)
        {
            double pauseTimeInSeconds = 195.0;

            // Check if the current position is greater than or equal to the pause time
            // and ensure the player is actually playing (PlayState == WMPLib.WMPPlayState.wmppsPlaying)
            if (axWindowsMediaPlayer1.Ctlcontrols.currentPosition >= pauseTimeInSeconds &&
                axWindowsMediaPlayer1.playState == WMPLib.WMPPlayState.wmppsPlaying)
            {
                axWindowsMediaPlayer1.Ctlcontrols.pause();
                timer14.Stop(); // Stop the timer after pausing
            }
        }

        private void timer15_Tick(object sender, EventArgs e)
        {
            double pauseTimeInSeconds = 206.0;

            // Check if the current position is greater than or equal to the pause time
            // and ensure the player is actually playing (PlayState == WMPLib.WMPPlayState.wmppsPlaying)
            if (axWindowsMediaPlayer1.Ctlcontrols.currentPosition >= pauseTimeInSeconds &&
                axWindowsMediaPlayer1.playState == WMPLib.WMPPlayState.wmppsPlaying)
            {
                axWindowsMediaPlayer1.Ctlcontrols.pause();
                timer15.Stop(); // Stop the timer after pausing
            }
        }

        private void timer16_Tick(object sender, EventArgs e)
        {
            double pauseTimeInSeconds = 221.0;

            // Check if the current position is greater than or equal to the pause time
            // and ensure the player is actually playing (PlayState == WMPLib.WMPPlayState.wmppsPlaying)
            if (axWindowsMediaPlayer1.Ctlcontrols.currentPosition >= pauseTimeInSeconds &&
                axWindowsMediaPlayer1.playState == WMPLib.WMPPlayState.wmppsPlaying)
            {
                axWindowsMediaPlayer1.Ctlcontrols.pause();
                timer16.Stop(); // Stop the timer after pausing
            }
        }

        private void timer17_Tick_1(object sender, EventArgs e)
        {
            double pauseTimeInSeconds = 231.0;

            // Check if the current position is greater than or equal to the pause time
            // and ensure the player is actually playing (PlayState == WMPLib.WMPPlayState.wmppsPlaying)
            if (axWindowsMediaPlayer1.Ctlcontrols.currentPosition >= pauseTimeInSeconds &&
                axWindowsMediaPlayer1.playState == WMPLib.WMPPlayState.wmppsPlaying)
            {
                axWindowsMediaPlayer1.Ctlcontrols.pause();
                timer17.Stop(); // Stop the timer after pausing
            }
        }

        private void timer18_Tick(object sender, EventArgs e)
        {
            double pauseTimeInSeconds = 241.0;

            // Check if the current position is greater than or equal to the pause time
            // and ensure the player is actually playing (PlayState == WMPLib.WMPPlayState.wmppsPlaying)
            if (axWindowsMediaPlayer1.Ctlcontrols.currentPosition >= pauseTimeInSeconds &&
                axWindowsMediaPlayer1.playState == WMPLib.WMPPlayState.wmppsPlaying)
            {
                axWindowsMediaPlayer1.Ctlcontrols.pause();
                timer18.Stop(); // Stop the timer after pausing
            }
        }

        private void timer19_Tick_1(object sender, EventArgs e)
        {
            double pauseTimeInSeconds = 254.0;

            // Check if the current position is greater than or equal to the pause time
            // and ensure the player is actually playing (PlayState == WMPLib.WMPPlayState.wmppsPlaying)
            if (axWindowsMediaPlayer1.Ctlcontrols.currentPosition >= pauseTimeInSeconds &&
                axWindowsMediaPlayer1.playState == WMPLib.WMPPlayState.wmppsPlaying)
            {
                axWindowsMediaPlayer1.Ctlcontrols.pause();
                timer19.Stop(); // Stop the timer after pausing
            }
        }

        private void timer20_Tick_1(object sender, EventArgs e)
        {
            double pauseTimeInSeconds = 289.0;

            // Check if the current position is greater than or equal to the pause time
            // and ensure the player is actually playing (PlayState == WMPLib.WMPPlayState.wmppsPlaying)
            if (axWindowsMediaPlayer1.Ctlcontrols.currentPosition >= pauseTimeInSeconds &&
                axWindowsMediaPlayer1.playState == WMPLib.WMPPlayState.wmppsPlaying)
            {
                axWindowsMediaPlayer1.Ctlcontrols.pause();
                timer20.Stop(); // Stop the timer after pausing
            }
        }

        private void timer21_Tick_1(object sender, EventArgs e)
        {
            double pauseTimeInSeconds = 315.0;

            // Check if the current position is greater than or equal to the pause time
            // and ensure the player is actually playing (PlayState == WMPLib.WMPPlayState.wmppsPlaying)
            if (axWindowsMediaPlayer1.Ctlcontrols.currentPosition >= pauseTimeInSeconds &&
                axWindowsMediaPlayer1.playState == WMPLib.WMPPlayState.wmppsPlaying)
            {
                axWindowsMediaPlayer1.Ctlcontrols.pause();
                timer21.Stop(); // Stop the timer after pausing
            }
        }

        private void timer22_Tick_1(object sender, EventArgs e)
        {
            double pauseTimeInSeconds = 330.0;

            // Check if the current position is greater than or equal to the pause time
            // and ensure the player is actually playing (PlayState == WMPLib.WMPPlayState.wmppsPlaying)
            if (axWindowsMediaPlayer1.Ctlcontrols.currentPosition >= pauseTimeInSeconds &&
                axWindowsMediaPlayer1.playState == WMPLib.WMPPlayState.wmppsPlaying)
            {
                axWindowsMediaPlayer1.Ctlcontrols.pause();
                timer22.Stop(); // Stop the timer after pausing
            }
        }

        private void timer23_Tick_1(object sender, EventArgs e)
        {
            double pauseTimeInSeconds = 346.0;

            // Check if the current position is greater than or equal to the pause time
            // and ensure the player is actually playing (PlayState == WMPLib.WMPPlayState.wmppsPlaying)
            if (axWindowsMediaPlayer1.Ctlcontrols.currentPosition >= pauseTimeInSeconds &&
                axWindowsMediaPlayer1.playState == WMPLib.WMPPlayState.wmppsPlaying)
            {
                axWindowsMediaPlayer1.Ctlcontrols.pause();
                timer23.Stop(); // Stop the timer after pausing
            }
        }

        private void timer24_Tick_1(object sender, EventArgs e)
        {
            double pauseTimeInSeconds = 359.0;

            // Check if the current position is greater than or equal to the pause time
            // and ensure the player is actually playing (PlayState == WMPLib.WMPPlayState.wmppsPlaying)
            if (axWindowsMediaPlayer1.Ctlcontrols.currentPosition >= pauseTimeInSeconds &&
                axWindowsMediaPlayer1.playState == WMPLib.WMPPlayState.wmppsPlaying)
            {
                axWindowsMediaPlayer1.Ctlcontrols.pause();
                timer24.Stop(); // Stop the timer after pausing
            }
        }

        private void timer25_Tick_1(object sender, EventArgs e)
        {
            double pauseTimeInSeconds = 371.0;

            // Check if the current position is greater than or equal to the pause time
            // and ensure the player is actually playing (PlayState == WMPLib.WMPPlayState.wmppsPlaying)
            if (axWindowsMediaPlayer1.Ctlcontrols.currentPosition >= pauseTimeInSeconds &&
                axWindowsMediaPlayer1.playState == WMPLib.WMPPlayState.wmppsPlaying)
            {
                axWindowsMediaPlayer1.Ctlcontrols.pause();
                timer25.Stop(); // Stop the timer after pausing
            }
        }

        private void timer26_Tick_1(object sender, EventArgs e)
        {
            double pauseTimeInSeconds = 381.0;

            // Check if the current position is greater than or equal to the pause time
            // and ensure the player is actually playing (PlayState == WMPLib.WMPPlayState.wmppsPlaying)
            if (axWindowsMediaPlayer1.Ctlcontrols.currentPosition >= pauseTimeInSeconds &&
                axWindowsMediaPlayer1.playState == WMPLib.WMPPlayState.wmppsPlaying)
            {
                axWindowsMediaPlayer1.Ctlcontrols.pause();
                timer26.Stop(); // Stop the timer after pausing
            }
        }

        private void timer27_Tick_1(object sender, EventArgs e)
        {
            double pauseTimeInSeconds = 397.0;

            // Check if the current position is greater than or equal to the pause time
            // and ensure the player is actually playing (PlayState == WMPLib.WMPPlayState.wmppsPlaying)
            if (axWindowsMediaPlayer1.Ctlcontrols.currentPosition >= pauseTimeInSeconds &&
                axWindowsMediaPlayer1.playState == WMPLib.WMPPlayState.wmppsPlaying)
            {
                axWindowsMediaPlayer1.Ctlcontrols.pause();
                timer27.Stop(); // Stop the timer after pausing
            }
        }

        private void timer28_Tick_1(object sender, EventArgs e)
        {
            double pauseTimeInSeconds = 409.0;

            // Check if the current position is greater than or equal to the pause time
            // and ensure the player is actually playing (PlayState == WMPLib.WMPPlayState.wmppsPlaying)
            if (axWindowsMediaPlayer1.Ctlcontrols.currentPosition >= pauseTimeInSeconds &&
                axWindowsMediaPlayer1.playState == WMPLib.WMPPlayState.wmppsPlaying)
            {
                axWindowsMediaPlayer1.Ctlcontrols.pause();
                timer28.Stop(); // Stop the timer after pausing
            }
        }

        private void timer29_Tick_1(object sender, EventArgs e)
        {
            double pauseTimeInSeconds = 421.0;

            // Check if the current position is greater than or equal to the pause time
            // and ensure the player is actually playing (PlayState == WMPLib.WMPPlayState.wmppsPlaying)
            if (axWindowsMediaPlayer1.Ctlcontrols.currentPosition >= pauseTimeInSeconds &&
                axWindowsMediaPlayer1.playState == WMPLib.WMPPlayState.wmppsPlaying)
            {
                axWindowsMediaPlayer1.Ctlcontrols.pause();
                timer29.Stop(); // Stop the timer after pausing
            }
        }

        private void timer30_Tick_1(object sender, EventArgs e)
        {
            double pauseTimeInSeconds = 437.0;

            // Check if the current position is greater than or equal to the pause time
            // and ensure the player is actually playing (PlayState == WMPLib.WMPPlayState.wmppsPlaying)
            if (axWindowsMediaPlayer1.Ctlcontrols.currentPosition >= pauseTimeInSeconds &&
                axWindowsMediaPlayer1.playState == WMPLib.WMPPlayState.wmppsPlaying)
            {
                axWindowsMediaPlayer1.Ctlcontrols.pause();
                timer30.Stop(); // Stop the timer after pausing
            }
        }

        private void timer31_Tick_1(object sender, EventArgs e)
        {
            double pauseTimeInSeconds = 451.0;

            // Check if the current position is greater than or equal to the pause time
            // and ensure the player is actually playing (PlayState == WMPLib.WMPPlayState.wmppsPlaying)
            if (axWindowsMediaPlayer1.Ctlcontrols.currentPosition >= pauseTimeInSeconds &&
                axWindowsMediaPlayer1.playState == WMPLib.WMPPlayState.wmppsPlaying)
            {
                axWindowsMediaPlayer1.Ctlcontrols.pause();
                timer31.Stop(); // Stop the timer after pausing
            }
        }
    }
}