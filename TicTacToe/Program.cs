namespace TicTacToe;

class Program
{
    static void Main(string[] args)
    {
        const int Size = 3;

        // Top-left cell of the board on the screen
        const int BoardRow = 2;
        const int BoardColumn = 4;

        // Distance between two cells on the screen
        const int CellHeight = 2;
        const int CellWidth = 4;

        const int MessageRow = 9;

        char[,] board = new char[Size, Size];
        char player = 'X';
        int turn = 0;
        bool running = true;

        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.CursorVisible = false;
        Console.Clear();

        // Draw the empty board, with row and column numbers
        Console.SetCursorPosition(0, BoardRow - 1);
        Console.WriteLine("    1   2   3");
        Console.WriteLine(" 1    │   │   ");
        Console.WriteLine("   ───┼───┼───");
        Console.WriteLine(" 2    │   │   ");
        Console.WriteLine("   ───┼───┼───");
        Console.WriteLine(" 3    │   │   ");

        // Every cell starts empty
        for (int i = 0; i < Size; i++)
        {
            for (int j = 0; j < Size; j++)
            {
                board[i, j] = ' ';
            }
        }

        while (running)
        {
            // Ask for the row until the key is valid
            Console.SetCursorPosition(0, MessageRow);
            Console.Write($"Player {player}, row (1-3):    ");

            int row = -1;
            while (row == -1)
            {
                switch (Console.ReadKey(true).KeyChar)
                {
                    case '1':
                        row = 0;
                        break;
                    case '2':
                        row = 1;
                        break;
                    case '3':
                        row = 2;
                        break;
                }
            }

            // Ask for the column until the key is valid
            Console.SetCursorPosition(0, MessageRow);
            Console.Write($"Player {player}, column (1-3): ");

            int column = -1;
            while (column == -1)
            {
                switch (Console.ReadKey(true).KeyChar)
                {
                    case '1':
                        column = 0;
                        break;
                    case '2':
                        column = 1;
                        break;
                    case '3':
                        column = 2;
                        break;
                }
            }

            // Clear the old "taken" message
            Console.SetCursorPosition(0, MessageRow + 1);
            Console.Write("                              ");

            if (board[row, column] != ' ')
            {
                Console.SetCursorPosition(0, MessageRow + 1);
                Console.Write("That cell is already taken!");
                continue;
            }

            // Update the matrix, then draw only that cell
            board[row, column] = player;
            turn++;
            Console.SetCursorPosition(BoardColumn + column * CellWidth, BoardRow + row * CellHeight);
            Console.Write(player);

            // Check rows and columns
            bool won = false;
            for (int i = 0; i < Size; i++)
            {
                if (board[i, 0] == player && board[i, 1] == player && board[i, 2] == player)
                {
                    won = true;
                }

                if (board[0, i] == player && board[1, i] == player && board[2, i] == player)
                {
                    won = true;
                }
            }

            // Check the two diagonals
            if (board[0, 0] == player && board[1, 1] == player && board[2, 2] == player)
            {
                won = true;
            }

            if (board[0, 2] == player && board[1, 1] == player && board[2, 0] == player)
            {
                won = true;
            }

            // End the game or pass the turn
            Console.SetCursorPosition(0, MessageRow);
            if (won)
            {
                Console.WriteLine($"Player {player} wins!            ");
                running = false;
            }
            else if (turn == Size * Size)
            {
                Console.WriteLine("Draw!                         ");
                running = false;
            }
            else if (player == 'X')
            {
                player = 'O';
            }
            else
            {
                player = 'X';
            }
        }

        Console.CursorVisible = true;
    }
}
