namespace PiggyBank
{
    public partial class PiggyBank : Form
    {
        public PiggyBank()
        {
            InitializeComponent();
        }

        private void PiggyBank_Load(object sender, EventArgs e) {}

        PiggyBankAccount piggyBankAccount = new PiggyBankAccount();

        // EMPTY BUTTON 
        private void btnEmpty_Click(object sender, EventArgs e)
        {
            lblMoney.Text = "$0.00";
            lblCoins.Text = "0";
            piggyBankAccount.Empty();

        }

        private void btnAddCoins_Click(object sender, EventArgs e)
        {
            // COINS TO ADD INPUT VALIDATION
            if (!int.TryParse(txtBxCoins.Text, out int numberOfCoins) || numberOfCoins < 0)
            {
                MessageBox.Show("ERROR: Invalid input in the Coins to Add text box.");
                return;
            }

            // CHECK IF ADDING COINS EXCEEDS CAPACITY
            if ( (int.Parse(txtBxCoins.Text) + piggyBankAccount.GetCoins()) > piggyBankAccount.GetCapacity() )
            {
                picBxPig.Visible = false;
                picBxPigCracked.Visible = true;
                piggyBankAccount.Empty();
                lblCoins.Text = "0";
                lblMoney.Text = "$0.00";

                MessageBox.Show("The piggy bank has exceeded its capacity and has been broken! All coins have been lost.");
                picBxPig.Visible = true;
                picBxPigCracked.Visible = false;
                return;
            }

            // ADD COINS BASED ON SELECTED RADIO BUTTON
            if (rdBtnQuarter.Checked)
            {
                for (int i = 0; i < int.Parse(txtBxCoins.Text); i++)
                {
                    piggyBankAccount.AddCoin(new Quarter());
                }
            }
            else if (rdBtnDime.Checked)
            {
                for (int i = 0; i < int.Parse(txtBxCoins.Text); i++)
                {
                    piggyBankAccount.AddCoin(new Dime());
                }
            }
            else if (rdBtnNickel.Checked)
            {
                for (int i = 0; i < int.Parse(txtBxCoins.Text); i++)
                {
                    piggyBankAccount.AddCoin(new Nickel());
                }
            }
            else if (rdBtnPenny.Checked)
            {
                for (int i = 0; i < int.Parse(txtBxCoins.Text); i++)
                {
                    piggyBankAccount.AddCoin(new Penny());
                }
            }

            // UPDATE LABELS
            lblCoins.Text = piggyBankAccount.GetCoins().ToString();
            lblMoney.Text = String.Format("{0:C}", piggyBankAccount.GetTotalAmount());
        }





        public class PiggyBankAccount
        {
            static int CAPACITY = 1000;
            private int coins;
            private decimal totalAmount;

            public PiggyBankAccount()
            {
                totalAmount = 0;
            }

            public void AddCoin(Coin coin)
            {
                if (coins > CAPACITY)
                {
                    totalAmount = 0;
                    coins = 0;
                    return;
                }
                totalAmount += coin.Value;
                coins++;
            }
            public void Empty()
            {
                totalAmount = 0;
                coins = 0;
            }

            public decimal GetTotalAmount()
            {
                return totalAmount;
            }
            public int GetCapacity()
            {
                return CAPACITY;
            }
            public int GetCoins()
            {
                return coins;
            }
        }
        public class Coin
        {
            public decimal Value;
            public Coin(decimal value)
            {
                Value = value;
            }
        }
        class Quarter : Coin
        {
            public Quarter() : base(0.25m) { }
        }
        class Dime : Coin
        {
            public Dime() : base(0.10m) { }
        }
        class Nickel : Coin
        {
            public Nickel() : base(0.05m) { }
        }
        class Penny : Coin
        {
            public Penny() : base(0.01m) { }
        }
    }
}
