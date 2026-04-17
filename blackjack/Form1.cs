namespace blackjack
{
    public partial class Form1 : Form
    {
        Deck deck = new Deck();
        Hand dealer = new Hand();
        Hand speler = new Hand();

        public Form1()
        {
            InitializeComponent();
        }

        void UpdateScherm()
        {
            listBox1.Items.Clear();
            listBox1.Items.Add("SPELER");
            foreach (string c in speler.Cards) listBox1.Items.Add(c);

            listBox1.Items.Add("");
            listBox1.Items.Add("DEALER");
            foreach (string c in dealer.Cards) listBox1.Items.Add(c);

            textBox1.Text = dealer.GetScore().ToString();
        }

        // Knop: Start
        private void button1_Click(object sender, EventArgs e)
        {
            deck.Shuffle();
            speler.Clear();
            dealer.Clear();

            // Deel kaarten
            speler.Add(deck.DealCard());
            dealer.Add(deck.DealCard());
            speler.Add(deck.DealCard());
            dealer.Add(deck.DealCard());

            // Computer stopt automatisch bij 17
            while (speler.GetScore() < 17)
                speler.Add(deck.DealCard());

            UpdateScherm();
            
        }

        // Knop: Hit
        private void button2_Click(object sender, EventArgs e)
        {
            dealer.Add(deck.DealCard());
            UpdateScherm();

            if (dealer.GetScore() > 21)
                label1.Text = "Je bent over de 21 af! Speler wint.";
        }

        
      
    }
}