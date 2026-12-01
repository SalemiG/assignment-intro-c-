namespace TicTacToe;

class Program
{
    const int Size = 3;

    // Top-left cell of the board on the screen
    const int BoardRow = 2;
    const int BoardColumn = 4;

    const int MessageRow = BoardRow + Size * 2 + 1;
    const int MinWidth = 50;
    const int MinHeight = MessageRow + 3;

    static void Main(string[] args)
    {
        if (args.Contains("--test"))
        {
            Test();
            return;
        }

        if (Console.WindowWidth < MinWidth || Console.WindowHeight < MinHeight)
        {
            Console.WriteLine($"Terminal too small: {Console.WindowWidth}x{Console.WindowHeight}, at least {MinWidth}x{MinHeight} required.");
            return;
        }

        // '\0' is an empty cell
        char[,] board = new char[Size, Size];
        char player = 'X';
        int turn = 0;
        string error = "";
        string result = "";

        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.Clear();
        DrawGrid();

        while (result == "")
        {
            int row = ReadCoordinate($"{error}Player {player}, row (1-{Size}, Q quits): ");
            if (row < 0)
                break;

            int column = ReadCoordinate($"Player {player}, row {row + 1}, column (1-{Size}, Q quits): ");
            if (column < 0)
                break;

            if (board[row, column] != '\0')
            {
                error = "Cell taken! ";
                continue;
            }

            error = "";
            board[row, column] = player;
            turn++;

            // Update only the chosen cell
            Console.SetCursorPosition(BoardColumn + column * 4, BoardRow + row * 2);
            Console.Write(player);

            if (HasWon(board, player))
                result = $"Player {player} wins!";
            else if (turn == Size * Size)
                result = "Draw!";

            player = player == 'X' ? 'O' : 'X';
        }

        ShowMessage(result);
        Console.WriteLine();
    }

    static void DrawGrid()
    {
        for (int i = 0; i < Size; i++)
        {
            // Column and row numbers
            Console.SetCursorPosition(BoardColumn + i * 4, BoardRow - 1);
            Console.Write(i + 1);
            Console.SetCursorPosition(BoardColumn - 3, BoardRow + i * 2);
            Console.Write(i + 1);

            Console.SetCursorPosition(BoardColumn - 1, BoardRow + i * 2);
            Console.Write("   │   │   ");

            if (i < Size - 1)
            {
                Console.SetCursorPosition(BoardColumn - 1, BoardRow + i * 2 + 1);
                Console.Write("───┼───┼───");
            }
        }
    }

    // Returns a zero-based coordinate, or -1 to quit
    static int ReadCoordinate(string prompt)
    {
        ShowMessage(prompt);

        while (true)
        {
            char key = char.ToUpperInvariant(Console.ReadKey(true).KeyChar);

            if (key == 'Q')
                return -1;
            if (key >= '1' && key < '1' + Size)
                return key - '1';
        }
    }

    static void ShowMessage(string message)
    {
        // Padding erases the previous message
        Console.SetCursorPosition(0, MessageRow);
        Console.Write(message.PadRight(MinWidth - 1));
        Console.SetCursorPosition(message.Length, MessageRow);
    }

    static bool HasWon(char[,] board, char player)
    {
        bool diagonal = true;
        bool antiDiagonal = true;

        for (int i = 0; i < Size; i++)
        {
            bool row = true;
            bool column = true;

            for (int j = 0; j < Size; j++)
            {
                row &= board[i, j] == player;
                column &= board[j, i] == player;
            }

            if (row || column)
                return true;

            diagonal &= board[i, i] == player;
            antiDiagonal &= board[i, Size - 1 - i] == player;
        }

        return diagonal || antiDiagonal;
    }

    static void Test()
    {
        string[] wins = ["XXX......", "......XXX", "X..X..X..", "..X..X..X", "X...X...X", "..X.X.X.."];
        string[] others = [".........", "XX.......", "OOO......", "XOXXOOOXX"];

        foreach (string cells in wins.Concat(others))
        {
            char[,] board = new char[Size, Size];
            for (int i = 0; i < cells.Length; i++)
                board[i / Size, i % Size] = cells[i];

            if (HasWon(board, 'X') != wins.Contains(cells))
                throw new Exception($"HasWon is wrong for {cells}");
        }

        Console.WriteLine("OK");
    }
}
