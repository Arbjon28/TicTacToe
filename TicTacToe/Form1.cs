using System;
using System.Drawing;
using System.Windows.Forms;

namespace TicTacToe
{
    public partial class Form1 : Form
    {
        Button[] butonat = new Button[9];
        Label lblRadha = new Label();
        string lojtari = "X";

        // Aleks: Ndërtimi i tabelës
        public Form1()
        {
            Text = "X dhe O";
            Size = new Size(300, 340);

            lblRadha.Text = "Radha e lojtarit: X";
            lblRadha.Dock = DockStyle.Top;
            lblRadha.Height = 40;
            lblRadha.TextAlign = ContentAlignment.MiddleCenter;

            TableLayoutPanel tabela = new TableLayoutPanel();
            tabela.RowCount = 3;
            tabela.ColumnCount = 3;
            tabela.Dock = DockStyle.Fill;

            for (int i = 0; i < 3; i++)
            {
                tabela.RowStyles.Add(new RowStyle(SizeType.Percent, 33));
                tabela.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33));
            }

            for (int i = 0; i < 9; i++)
            {
                butonat[i] = new Button();
                butonat[i].Dock = DockStyle.Fill;
                butonat[i].Font = new Font("Arial", 25);
                butonat[i].Click += Butoni_Click;

                tabela.Controls.Add(butonat[i], i % 3, i / 3);
            }

            Controls.Add(tabela);
            Controls.Add(lblRadha);
        }

        // Arbjon: Logjika e lojës
        private void Butoni_Click(object sender, EventArgs e)
        {
            Button butoni = (Button)sender;

            if (butoni.Text != "")
            {
                MessageBox.Show("Kjo fushë është e zënë!");
                return;
            }

            butoni.Text = lojtari;

            if (KaFitues())
            {
                MessageBox.Show("Fitoi lojtari " + lojtari);
                RifilloLojen();
                return;
            }

            if (EshteBarazim())
            {
                MessageBox.Show("Loja përfundoi në barazim!");
                RifilloLojen();
                return;
            }

            if (lojtari == "X")
            {
                lojtari = "O";
            }
            else
            {
                lojtari = "X";
            }

            lblRadha.Text = "Radha e lojtarit: " + lojtari;
        }

        // Stivi: Kontrolli i rezultatit
        private bool KaFitues()
        {
            if (butonat[0].Text == lojtari &&
                butonat[1].Text == lojtari &&
                butonat[2].Text == lojtari)
                return true;

            if (butonat[3].Text == lojtari &&
                butonat[4].Text == lojtari &&
                butonat[5].Text == lojtari)
                return true;

            if (butonat[6].Text == lojtari &&
                butonat[7].Text == lojtari &&
                butonat[8].Text == lojtari)
                return true;

            if (butonat[0].Text == lojtari &&
                butonat[3].Text == lojtari &&
                butonat[6].Text == lojtari)
                return true;

            if (butonat[1].Text == lojtari &&
                butonat[4].Text == lojtari &&
                butonat[7].Text == lojtari)
                return true;

            if (butonat[2].Text == lojtari &&
                butonat[5].Text == lojtari &&
                butonat[8].Text == lojtari)
                return true;

            if (butonat[0].Text == lojtari &&
                butonat[4].Text == lojtari &&
                butonat[8].Text == lojtari)
                return true;

            if (butonat[2].Text == lojtari &&
                butonat[4].Text == lojtari &&
                butonat[6].Text == lojtari)
                return true;

            return false;
        }

        // Stivi: Kontrolli i rezultatit
        private bool EshteBarazim()
        {
            for (int i = 0; i < 9; i++)
            {
                if (butonat[i].Text == "")
                {
                    return false;
                }
            }

            return true;
        }

        // Ani: Rifillimi dhe testimi
        private void RifilloLojen()
        {
            for (int i = 0; i < 9; i++)
            {
                butonat[i].Text = "";
            }

            lojtari = "X";
            lblRadha.Text = "Radha e lojtarit: X";
        }
    }
}