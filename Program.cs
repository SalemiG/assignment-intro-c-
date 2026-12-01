namespace RogueMap;

class Program
{
    static void Main(string[] args)
    {
        // Room size, walls included
        const int Rows = 8;
        const int Columns = 20;

        // Top-left corner of the room on the screen
        const int RoomRow = 1;
        const int RoomColumn = 1;

        const int MaxHp = 20;

        // The HUD is wider than the room; the last row used is the cursor's on exit
        const int MinWidth = 40;
        const int MinHeight = RoomRow + Rows + 3;

        if (Console.WindowWidth < MinWidth || Console.WindowHeight < MinHeight)
        {
            Console.WriteLine($"Terminal too small: {Console.WindowWidth}x{Console.WindowHeight}, at least {MinWidth}x{MinHeight} required.");
            return;
        }

        // The map holds only walls and floor, never the player
        char[,] map = new char[Rows, Columns];

        int playerRow = Rows / 2;
        int playerColumn = Columns / 2;
        int hp = MaxHp;
        int armor = 0;
        int gold = 0;
        int turn = 0;
        bool running = true;

        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.CursorVisible = false;
        Console.Clear();

        // Build and draw the room
        for (int row = 0; row < Rows; row++)
        {
            Console.SetCursorPosition(RoomColumn, RoomRow + row);

            for (int column = 0; column < Columns; column++)
            {
                bool top = row == 0;
                bool bottom = row == Rows - 1;
                bool left = column == 0;
                bool right = column == Columns - 1;

                // Corners first, because they are also sides
                if (top && left)
                    map[row, column] = '┌';
                else if (top && right)
                    map[row, column] = '┐';
                else if (bottom && left)
                    map[row, column] = '└';
                else if (bottom && right)
                    map[row, column] = '┘';
                else if (top || bottom)
                    map[row, column] = '─';
                else if (left || right)
                    map[row, column] = '│';
                else
                    map[row, column] = '·';

                Console.Write(map[row, column]);
            }
        }

        while (running)
        {
            // Draw the player and the HUD
            Console.SetCursorPosition(RoomColumn + playerColumn, RoomRow + playerRow);
            Console.Write('@');
            Console.SetCursorPosition(0, RoomRow + Rows + 1);
            Console.Write($"HP {hp}/{MaxHp}   Armor {armor}   Gold {gold}   Turn {turn}");

            // Read a key and compute the destination
            int newRow = playerRow;
            int newColumn = playerColumn;

            switch (Console.ReadKey(true).Key)
            {
                case ConsoleKey.W:
                    newRow--;
                    break;
                case ConsoleKey.S:
                    newRow++;
                    break;
                case ConsoleKey.A:
                    newColumn--;
                    break;
                case ConsoleKey.D:
                    newColumn++;
                    break;
                case ConsoleKey.Q:
                    running = false;
                    break;
            }

            // Move only if the destination is a new cell inside the walls
            bool moved = newRow != playerRow || newColumn != playerColumn;
            bool inside = newRow > 0 && newRow < Rows - 1
                       && newColumn > 0 && newColumn < Columns - 1;

            if (moved && inside)
            {
                // Put back what was under the player
                Console.SetCursorPosition(RoomColumn + playerColumn, RoomRow + playerRow);
                Console.Write(map[playerRow, playerColumn]);

                playerRow = newRow;
                playerColumn = newColumn;
                turn++;
            }
        }

        Console.CursorVisible = true;
        Console.SetCursorPosition(0, RoomRow + Rows + 2);
    }
}
