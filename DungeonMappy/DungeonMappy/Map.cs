namespace DungeonMappy;

public class Map
{
    private int width = 13;
    private int heigth = 13;

    private int playerX = 5;
    private int playerY = 1;
    
    private int cursorX = 5;
    private int cursorY = 1;
    private int numUnitPerHex;

    private Player[] players;

    private bool clickOn = false;

    public void SetPlayer(Player[] players)
    {
        this.players = players;
    }
    public void DrawMap()
    {
        while (true)
        {
            Console.Clear();
            for (int y = heigth - 1; y >= 0; y--)
            {
                for (int x = 0; x < width; x++)
                {
                    Console.Write("+-------");
                }
                Console.WriteLine("+");

                for (int row = 0; row < 3; row++)
                {
                    Console.Write("|");
                    for (int x = 0; x < width; x++)
                    {
                        Console.BackgroundColor = GetColorHex(x,y);
                        
                        if (row == 1 && playerX == x && playerY == y)
                        {
                            Console.Write("   P   ");
                        }
                        else if (row == 1 && clickOn && cursorX == x && cursorY == y)
                        {
                            Console.Write("       ");
                        }
                        else if (row == 2 && numUnitPerHex > 0)
                        {
                            if (numUnitPerHex == 1) Console.Write("   I   ");
                            else if (numUnitPerHex == 2) Console.Write("  I I  ");
                            else if (numUnitPerHex == 3) Console.Write("I  I  I");
                        }
                        else Console.Write("       ");
                        
                        Console.ResetColor();
                        Console.Write("|");
                    }
                    Console.WriteLine("");
                }
            }
            for (int x = 0; x < width; x++)
            {
                Console.Write("+-------");
            }
            Console.WriteLine("+");
            
            Console.WriteLine("\nДля передвижения используйте WASD");
            Console.WriteLine("\nДля выбора используйте E");
            Console.WriteLine($"cursorX={cursorX}, cursorY={cursorY}, юнитов={UnitInHex()}");
            ConsoleKeyInfo key = Console.ReadKey(true);

            switch (key.Key)
            {
                case ConsoleKey.W:
                    if (!clickOn && ((playerY < heigth - 2) && !((playerX == 1 && playerY == 10)) && !((playerX == 11 && playerY == 10))) ||
                                    ((playerX == 6) && (playerY == 11))) playerY++;
                    else if ((cursorY < playerY + 1) ||
                             ((playerX == 6) && (playerY == 11)))
                    {
                        Unit unit = GetUnit();
                        cursorY++;
                        if (unit != null)
                        {
                            unit.SetPosition(cursorX, cursorY);
                        }
                    }

                    break;
                case ConsoleKey.A:
                    if (!clickOn && ((playerX > 1 && !((playerX == 2 && playerY == 1)) && !((playerX == 2 && playerY == 11))) || 
                                     ((playerX == 1) && (playerY == 6)))) playerX--;
                    else if ((cursorX > playerX - 1) ||
                             ((playerX == 1) && (playerY == 6)))
                    {
                        Unit unit = GetUnit();
                        cursorX--;
                        if (unit != null)
                        {
                            unit.SetPosition(cursorX, cursorY);
                        }
                    }
                    break;
                case ConsoleKey.S:
                    if (!clickOn && ((playerY > 1 && !((playerX == 1 && playerY == 2)) && !((playerX == 11 && playerY == 2))) ||
                                     ((playerX == 6) && (playerY == 1))))  playerY--;
                    else if ((cursorY > playerY - 1) ||
                             ((playerX == 6) && (playerY == 1)))
                    {
                        Unit unit = GetUnit();
                        cursorY--;
                        if (unit != null)
                        {
                            unit.SetPosition(cursorX, cursorY);
                        }
                    }
                    break;
                case ConsoleKey.D:
                    if (!clickOn && ((playerX < width - 2 && !((playerX == 10 && playerY == 11)) && !((playerX == 10 && playerY == 1))) ||
                            ((playerX == 11) && (playerY == 6)))) playerX++;
                    else if ((cursorX < playerX + 1) || 
                             ((playerX == 11) && (playerY == 6)))
                    {
                        Unit unit = GetUnit();
                        cursorX++;
                        if (unit != null)
                        {
                            unit.SetPosition(cursorX, cursorY);
                        }
                    }
                    break;
                case ConsoleKey.Q:
                    return;
                case ConsoleKey.E:
                    if (clickOn)
                    {
                        playerX = cursorX;
                        playerY = cursorY;
                        clickOn = false;
                    }
                    else
                    {
                        cursorX = playerX;
                        cursorY = playerY;
                        clickOn = true;
                    }
                    continue;
            }
        }
    }
    private int UnitInHex()
    {
        int unitInHexCounter = 0;
        for (int i = 0; i < players.Length; i++)
        {
            for (int j = 0; j < players[i].Units.Length; j++)
            {
                if (players[i].Units[j].playerX == cursorX && players[i].Units[j].playerY == cursorY)
                {
                    unitInHexCounter++;
                }
            }
        }
        return unitInHexCounter;
    }
    
    private Unit GetUnit()
    {
        for (int i = 0; i < players.Length; i++)
        {
            for (int j = 0; j < players[i].Units.Length; j++)
            {
                if (players[i].Units[j].playerX == cursorX && players[i].Units[j].playerY == cursorY)
                {
                    return players[i].Units[j];
                }
            }
        }
        return null;
    }
    private ConsoleColor GetColorHex(int x, int y)
    {
        numUnitPerHex = 0;
        ConsoleColor? unitColor = null;
        for (int i = 0; i < players.Length; i++)
        {
            for (int j = 0; j < players[i].Units.Length; j++)
            {
                if (players[i].Units[j].playerX == x && players[i].Units[j].playerY == y)
                {
                    numUnitPerHex++;
                    if (unitColor == null)
                    {
                        unitColor = (ConsoleColor)Enum.Parse(typeof(ConsoleColor), players[i].Units[j].Color);
                    }
                }
            }
        }

        if (unitColor.HasValue)
        {
            return unitColor.Value;
        }
        if (numUnitPerHex == 0)
        {
            if (players[0].playerX == x && players[0].playerY == y)
            {
                return (ConsoleColor)Enum.Parse(typeof(ConsoleColor), players[0].Color);
            }
            if (players[1].playerX == x && players[1].playerY == y)
            {
                return (ConsoleColor)Enum.Parse(typeof(ConsoleColor), players[1].Color);
            }
            if (players[2].playerX == x && players[2].playerY == y)
            {
                return (ConsoleColor)Enum.Parse(typeof(ConsoleColor), players[2].Color);
            }
            if (players[3].playerX == x && players[3].playerY == y)
            {
                return (ConsoleColor)Enum.Parse(typeof(ConsoleColor), players[3].Color);
            }
        }
        
        if ((x == 0 || y == 0 || x == 12 || y == 12) ||
            (x == 1 && y == 1) || (x == 1 && y == 11) ||
            (x == 11 && y == 1) || (x == 11 && y == 11))
        {
            return ConsoleColor.Cyan;
        }
        
        if (clickOn && cursorX == x && cursorY == y)
        {
            return ConsoleColor.Black;
        }

        if (!clickOn && playerX == x && playerY == y)
        {
            return ConsoleColor.White;
        }
        
        if (clickOn && IsNeighbor(x, y))
        {
            return ConsoleColor.Yellow;
        }
        
        return ConsoleColor.DarkGreen;
    }

    private bool IsNeighbor(int x, int y)
    {
        int dx = Math.Abs(x - playerX);
        int dy = Math.Abs(y - playerY);
        return (dx <= 1 && dy <= 1); 
        return false;
    }
}

