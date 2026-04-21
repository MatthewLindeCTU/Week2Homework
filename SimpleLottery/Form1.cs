namespace SimpleLottery
{
    public partial class Form1 : Form
    {
        string number;
        int counter = 0;

        Random rnd = new Random();

        int random;

        public Form1()
        {
            InitializeComponent();

            random = rnd.Next(1, 21);
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnPlay_Click(object sender, EventArgs e)
        {
            number = txtNumber.Text;

            int guess;

            try
            {
                guess = int.Parse(number);

                counter++;

                if (guess == random)
                {
                    lblResult.Text = "Jackpot Winner!";
                }
                else
                {
                    lblResult.Text = "Try Again!";
                }
            }
            catch
            {
                lblResult.Text = "Error! Enter a Number!";
            }

            if (counter == 3)
            {
                lblResult.Text = "You ran out of attempts";
                btnPlay.Enabled = false;
            }

            txtNumber.Text = "";
        }//Button
    }
}
