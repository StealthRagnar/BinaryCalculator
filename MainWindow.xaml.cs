using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Binary_Calculator
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window // Main window class for the WPF application and inherits from Window, which is the base class for all WPF
    {

        Random rand = new Random(); // Random number generator instance
        int total;
        int randomInt;


        public MainWindow()
        {
            InitializeComponent(); // Initialize the components defined in XAML
            btnCheck.IsEnabled = false;
        }

        private void StartGame(object sender, RoutedEventArgs e) // Event handler for starting the game
        {
            randomInt = rand.Next(0, 2049); // Generate a random integer between 0 and 2048

            txtQuestion.Content = "What is " + randomInt + " in Binary"; // Display the random integer in a text box
            btnCheck.IsEnabled = true;

            txtAnswer.Content = ""; // Clear the answer text box
            foreach(var x in MainGrid.Children.OfType<TextBox>())
            {
                x.Text = "0";
            }

            txtRight.Content = string.Empty;

        }

        private void CheckGame(object sender, RoutedEventArgs e)
        {
            total = 0;
            txtAnswer.Content = "";
            foreach(var x in MainGrid.Children.OfType<TextBox>())
            {
                if (x.Text == "1")
                {
                    total += Convert.ToInt32(x.Tag); // Add the value of the bit to the total if the text box contains "1"
                }
                else if (x.Text != "0")
                {
                    MessageBox.Show("Please only enter 1 or 0", "Error");
                    return;
                }

                txtAnswer.Content += x.Text; // Display the total in the answer text box
            }

            if (total == randomInt)
            {
                btnCheck.IsEnabled = false;
                txtAnswer.Content += " is Corrent!";


            }
            else
            {
                txtAnswer.Content += " is Incorrect, try again!";
            }
        }

        private void ShowHelp(object sender, RoutedEventArgs e)
        {
            MessageBox.Show(

                "Click on the start button to Begin" + Environment.NewLine +
                "Enter 1 or 0 in the boxes to represent the binary value of the number shown" + Environment.NewLine +
                "If you enter 1 into the box, it represents that bit is on" + Environment.NewLine +
                "If you enter 0 into the box, it represents that bit is off" + Environment.NewLine +
                "Once satisfied, click on Check to see if you are correct" + Environment.NewLine +
                "You can retry as many times as you want" + Environment.NewLine +
                "Good luck and have fun!", "Help");
        }

        private void TryAgain(object sender, RoutedEventArgs e)
        {
            if (btnCheck.IsEnabled == true)
            {
                txtAnswer.Content = "";
                foreach (var x in MainGrid.Children.OfType<TextBox>())
                {
                    x.Text = "0";
                }
            }
            else
            {
                MessageBox.Show("Please click on Start to begin a new game", "Error");
            }

        }

        private void RightAnswer(object sender, RoutedEventArgs e) // if user click on Correct, right answer should be displayed in txtRight
        {

                string binanswers = Convert.ToString(randomInt, 2).PadLeft(12, '0'); // Convert the random integer to binary string
                txtRight.Content = $"{binanswers} + is the correct answer!";
                txtRight.Foreground = Brushes.Green;
            
        }
    }
}