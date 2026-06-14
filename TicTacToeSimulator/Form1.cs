// Name: Luciano Lucatorto
// Date: 6/14/2026

using System;
using System.Windows.Forms;

namespace TicTacToeSimulator
{
    public partial class Form1 : Form
    {
        int[,] board = new int[3, 3];
        Random rand = new Random();

        public Form1()
        {
            InitializeComponent();
            lblWinner.Text = ""; // clears the winner label
        }

        // starts a new game
        private void btnNewGame_Click(object sender, EventArgs e)
        {
            lblWinner.Text = "";
            ClearBoard();

            for (int r = 0; r < 3; r++)
            {
                for (int c = 0; c < 3; c++)
                {
                    board[r, c] = rand.Next(0, 2);
                    SetLabel(r, c);
                }
            }

            string winner = GetWinner();

            if (winner != "")
                lblWinner.Text = winner + " wins";
            else
                lblWinner.Text = "Tie";
        }

        private string GetWinner()
        {
            // check row
            for (int r = 0; r < 3; r++)
            {
                if (LineMatch(r, 0, r, 1, r, 2))
                    return board[r, 0] == 1 ? "X" : "O";
            }

            // check column
            for (int c = 0; c < 3; c++)
            {
                if (LineMatch(0, c, 1, c, 2, c))
                    return board[0, c] == 1 ? "X" : "O";
            }

            // check diagonal
            if (LineMatch(0, 0, 1, 1, 2, 2))
                return board[0, 0] == 1 ? "X" : "O";

            if (LineMatch(0, 2, 1, 1, 2, 0))
                return board[0, 2] == 1 ? "X" : "O";

            return "";
        }

        private bool LineMatch(int r1, int c1, int r2, int c2, int r3, int c3)
        {
            int a = board[r1, c1];
            int b = board[r2, c2];
            int c = board[r3, c3];

            return (a == b && b == c);
        }

        // updates board labels
        private void SetLabel(int r, int c)
        {
            string value = board[r, c] == 1 ? "X" : "O";

            if (r == 0 && c == 0) lbl00.Text = value;
            if (r == 0 && c == 1) lbl01.Text = value;
            if (r == 0 && c == 2) lbl02.Text = value;

            if (r == 1 && c == 0) lbl10.Text = value;
            if (r == 1 && c == 1) lbl11.Text = value;
            if (r == 1 && c == 2) lbl12.Text = value;

            if (r == 2 && c == 0) lbl20.Text = value;
            if (r == 2 && c == 1) lbl21.Text = value;
            if (r == 2 && c == 2) lbl22.Text = value;
        }

        // exit program
        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // clear board
        private void ClearBoard()
        {
            lbl00.Text = "";
            lbl01.Text = "";
            lbl02.Text = "";

            lbl10.Text = "";
            lbl11.Text = "";
            lbl12.Text = "";

            lbl20.Text = "";
            lbl21.Text = "";
            lbl22.Text = "";
        }
    }
}