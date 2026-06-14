namespace TicTacToeSimulator
{
    partial class Form1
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
            btnNewGame = new Button();
            btnExit = new Button();
            lblWinner = new Label();
            lbl00 = new Label();
            lbl01 = new Label();
            lbl02 = new Label();
            lbl10 = new Label();
            lbl11 = new Label();
            lbl12 = new Label();
            lbl20 = new Label();
            lbl21 = new Label();
            lbl22 = new Label();
            SuspendLayout();
            // 
            // btnNewGame
            // 
            btnNewGame.Location = new Point(58, 371);
            btnNewGame.Name = "btnNewGame";
            btnNewGame.Size = new Size(99, 23);
            btnNewGame.TabIndex = 10;
            btnNewGame.Text = "New Game";
            btnNewGame.UseVisualStyleBackColor = true;
            btnNewGame.Click += btnNewGame_Click;
            // 
            // btnExit
            // 
            btnExit.Location = new Point(163, 371);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(97, 23);
            btnExit.TabIndex = 11;
            btnExit.Text = "Exit";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;
            // 
            // lblWinner
            // 
            lblWinner.BorderStyle = BorderStyle.FixedSingle;
            lblWinner.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblWinner.Location = new Point(12, 332);
            lblWinner.Name = "lblWinner";
            lblWinner.Size = new Size(285, 27);
            lblWinner.TabIndex = 12;
            lblWinner.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lbl00
            // 
            lbl00.BorderStyle = BorderStyle.FixedSingle;
            lbl00.Font = new Font("Segoe UI", 26.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbl00.Location = new Point(12, 9);
            lbl00.Name = "lbl00";
            lbl00.Size = new Size(77, 93);
            lbl00.TabIndex = 13;
            lbl00.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lbl01
            // 
            lbl01.BorderStyle = BorderStyle.FixedSingle;
            lbl01.Font = new Font("Segoe UI", 26.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbl01.Location = new Point(110, 9);
            lbl01.Name = "lbl01";
            lbl01.Size = new Size(80, 93);
            lbl01.TabIndex = 14;
            lbl01.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lbl02
            // 
            lbl02.BorderStyle = BorderStyle.FixedSingle;
            lbl02.Font = new Font("Segoe UI", 26.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbl02.Location = new Point(214, 9);
            lbl02.Name = "lbl02";
            lbl02.Size = new Size(77, 93);
            lbl02.TabIndex = 15;
            lbl02.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lbl10
            // 
            lbl10.BorderStyle = BorderStyle.FixedSingle;
            lbl10.Font = new Font("Segoe UI", 26.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbl10.Location = new Point(12, 116);
            lbl10.Name = "lbl10";
            lbl10.Size = new Size(77, 98);
            lbl10.TabIndex = 16;
            lbl10.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lbl11
            // 
            lbl11.BorderStyle = BorderStyle.FixedSingle;
            lbl11.Font = new Font("Segoe UI", 26.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbl11.Location = new Point(112, 116);
            lbl11.Name = "lbl11";
            lbl11.Size = new Size(78, 98);
            lbl11.TabIndex = 17;
            lbl11.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lbl12
            // 
            lbl12.BorderStyle = BorderStyle.FixedSingle;
            lbl12.Font = new Font("Segoe UI", 26.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbl12.Location = new Point(214, 116);
            lbl12.Name = "lbl12";
            lbl12.Size = new Size(77, 98);
            lbl12.TabIndex = 18;
            lbl12.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lbl20
            // 
            lbl20.BorderStyle = BorderStyle.FixedSingle;
            lbl20.Font = new Font("Segoe UI", 26.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbl20.Location = new Point(12, 225);
            lbl20.Name = "lbl20";
            lbl20.Size = new Size(77, 98);
            lbl20.TabIndex = 19;
            lbl20.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lbl21
            // 
            lbl21.BorderStyle = BorderStyle.FixedSingle;
            lbl21.Font = new Font("Segoe UI", 26.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbl21.Location = new Point(113, 225);
            lbl21.Name = "lbl21";
            lbl21.Size = new Size(77, 98);
            lbl21.TabIndex = 20;
            lbl21.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lbl22
            // 
            lbl22.BorderStyle = BorderStyle.FixedSingle;
            lbl22.Font = new Font("Segoe UI", 26.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbl22.Location = new Point(214, 225);
            lbl22.Name = "lbl22";
            lbl22.Size = new Size(77, 98);
            lbl22.TabIndex = 21;
            lbl22.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(311, 414);
            Controls.Add(lbl22);
            Controls.Add(lbl21);
            Controls.Add(lbl20);
            Controls.Add(lbl12);
            Controls.Add(lbl11);
            Controls.Add(lbl10);
            Controls.Add(lbl02);
            Controls.Add(lbl01);
            Controls.Add(lbl00);
            Controls.Add(lblWinner);
            Controls.Add(btnExit);
            Controls.Add(btnNewGame);
            Name = "Form1";
            Text = "Tic-Tac-Toe";
            ResumeLayout(false);
        }

        #endregion

        private Button btnNewGame;
        private Button btnExit;
        private Label lblWinner;
        private Label lbl00;
        private Label lbl01;
        private Label lbl02;
        private Label lbl10;
        private Label lbl11;
        private Label lbl12;
        private Label lbl20;
        private Label lbl21;
        private Label lbl22;
    }
}
