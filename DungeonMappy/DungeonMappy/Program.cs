namespace DungeonMappy;

using System;

class Program
{
    static void Main()
    {
        Map game = new Map();
        Player black = new Player("Black", 0,6);
        Player red = new Player("Red", 6,12);
        Player magenta = new Player("Magenta", 12,6);
        Player yellow = new Player("Yellow", 6,0);

        Player[] players = { black, red, magenta, yellow };
        game.SetPlayer(players);
        game.DrawMap();
    }
}

