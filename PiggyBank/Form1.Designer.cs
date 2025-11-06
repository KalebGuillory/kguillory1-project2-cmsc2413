namespace PiggyBank
{
    partial class PiggyBank
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(PiggyBank));
            txtBxCoins = new TextBox();
            lblCoinstoAdd = new Label();
            rdBtnQuarter = new RadioButton();
            rdBtnDime = new RadioButton();
            rdBtnNickel = new RadioButton();
            rdBtnPenny = new RadioButton();
            btnEmpty = new Button();
            lblMoney = new Label();
            btnAddCoins = new Button();
            lblCoins = new Label();
            lblCoinsLabel = new Label();
            picBxPig = new PictureBox();
            picBxPigCracked = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)picBxPig).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picBxPigCracked).BeginInit();
            SuspendLayout();
            // 
            // txtBxCoins
            // 
            txtBxCoins.Location = new Point(27, 194);
            txtBxCoins.Name = "txtBxCoins";
            txtBxCoins.Size = new Size(125, 27);
            txtBxCoins.TabIndex = 0;
            // 
            // lblCoinstoAdd
            // 
            lblCoinstoAdd.AutoSize = true;
            lblCoinstoAdd.Location = new Point(27, 171);
            lblCoinstoAdd.Name = "lblCoinstoAdd";
            lblCoinstoAdd.Size = new Size(95, 20);
            lblCoinstoAdd.TabIndex = 1;
            lblCoinstoAdd.Text = "Coins to Add";
            // 
            // rdBtnQuarter
            // 
            rdBtnQuarter.AutoSize = true;
            rdBtnQuarter.Checked = true;
            rdBtnQuarter.Location = new Point(27, 239);
            rdBtnQuarter.Name = "rdBtnQuarter";
            rdBtnQuarter.Size = new Size(80, 24);
            rdBtnQuarter.TabIndex = 2;
            rdBtnQuarter.TabStop = true;
            rdBtnQuarter.Text = "Quarter";
            rdBtnQuarter.UseVisualStyleBackColor = true;
            // 
            // rdBtnDime
            // 
            rdBtnDime.AutoSize = true;
            rdBtnDime.Location = new Point(113, 239);
            rdBtnDime.Name = "rdBtnDime";
            rdBtnDime.Size = new Size(66, 24);
            rdBtnDime.TabIndex = 3;
            rdBtnDime.Text = "Dime";
            rdBtnDime.UseVisualStyleBackColor = true;
            // 
            // rdBtnNickel
            // 
            rdBtnNickel.AutoSize = true;
            rdBtnNickel.Location = new Point(27, 269);
            rdBtnNickel.Name = "rdBtnNickel";
            rdBtnNickel.Size = new Size(71, 24);
            rdBtnNickel.TabIndex = 4;
            rdBtnNickel.Text = "Nickel";
            rdBtnNickel.UseVisualStyleBackColor = true;
            // 
            // rdBtnPenny
            // 
            rdBtnPenny.AutoSize = true;
            rdBtnPenny.Location = new Point(113, 269);
            rdBtnPenny.Name = "rdBtnPenny";
            rdBtnPenny.Size = new Size(68, 24);
            rdBtnPenny.TabIndex = 5;
            rdBtnPenny.Text = "Penny";
            rdBtnPenny.UseVisualStyleBackColor = true;
            // 
            // btnEmpty
            // 
            btnEmpty.Location = new Point(341, 280);
            btnEmpty.Name = "btnEmpty";
            btnEmpty.Size = new Size(94, 29);
            btnEmpty.TabIndex = 6;
            btnEmpty.Text = "Empty Piggy Bank";
            btnEmpty.UseVisualStyleBackColor = true;
            btnEmpty.Click += btnEmpty_Click;
            // 
            // lblMoney
            // 
            lblMoney.AutoSize = true;
            lblMoney.Location = new Point(247, 234);
            lblMoney.Name = "lblMoney";
            lblMoney.Size = new Size(44, 20);
            lblMoney.TabIndex = 7;
            lblMoney.Text = "$0.00";
            // 
            // btnAddCoins
            // 
            btnAddCoins.Location = new Point(218, 280);
            btnAddCoins.Name = "btnAddCoins";
            btnAddCoins.Size = new Size(94, 29);
            btnAddCoins.TabIndex = 9;
            btnAddCoins.Text = "Add Coins";
            btnAddCoins.UseVisualStyleBackColor = true;
            btnAddCoins.Click += btnAddCoins_Click;
            // 
            // lblCoins
            // 
            lblCoins.AutoSize = true;
            lblCoins.Location = new Point(364, 236);
            lblCoins.Name = "lblCoins";
            lblCoins.Size = new Size(17, 20);
            lblCoins.TabIndex = 10;
            lblCoins.Text = "0";
            // 
            // lblCoinsLabel
            // 
            lblCoinsLabel.AutoSize = true;
            lblCoinsLabel.Location = new Point(320, 236);
            lblCoinsLabel.Name = "lblCoinsLabel";
            lblCoinsLabel.Size = new Size(48, 20);
            lblCoinsLabel.TabIndex = 11;
            lblCoinsLabel.Text = "Coins:";
            // 
            // picBxPig
            // 
            picBxPig.Image = (Image)resources.GetObject("picBxPig.Image");
            picBxPig.Location = new Point(187, 9);
            picBxPig.Name = "picBxPig";
            picBxPig.Size = new Size(225, 212);
            picBxPig.TabIndex = 12;
            picBxPig.TabStop = false;
            // 
            // picBxPigCracked
            // 
            picBxPigCracked.Image = (Image)resources.GetObject("picBxPigCracked.Image");
            picBxPigCracked.Location = new Point(192, 9);
            picBxPigCracked.Name = "picBxPigCracked";
            picBxPigCracked.Size = new Size(276, 208);
            picBxPigCracked.TabIndex = 13;
            picBxPigCracked.TabStop = false;
            picBxPigCracked.Visible = false;
            // 
            // PiggyBank
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(480, 336);
            Controls.Add(picBxPigCracked);
            Controls.Add(picBxPig);
            Controls.Add(lblCoinsLabel);
            Controls.Add(lblCoins);
            Controls.Add(btnAddCoins);
            Controls.Add(lblMoney);
            Controls.Add(btnEmpty);
            Controls.Add(rdBtnPenny);
            Controls.Add(rdBtnNickel);
            Controls.Add(rdBtnDime);
            Controls.Add(rdBtnQuarter);
            Controls.Add(lblCoinstoAdd);
            Controls.Add(txtBxCoins);
            Name = "PiggyBank";
            Text = "PiggyBank";
            Load += PiggyBank_Load;
            ((System.ComponentModel.ISupportInitialize)picBxPig).EndInit();
            ((System.ComponentModel.ISupportInitialize)picBxPigCracked).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtBxCoins;
        private Label lblCoinstoAdd;
        private RadioButton rdBtnQuarter;
        private RadioButton rdBtnDime;
        private RadioButton rdBtnNickel;
        private RadioButton rdBtnPenny;
        private Button btnEmpty;
        private Label lblMoney;
        private Button btnAddCoins;
        private Label lblCoins;
        private Label lblCoinsLabel;
        private PictureBox picBxPig;
        private PictureBox picBxPigCracked;
    }
}
