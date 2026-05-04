namespace DungeonMappy;

public class Player
{
    private string _Color;
    private int _playerX;
    private int _playerY;
    public Unit[] Units { get; private set; }
    
    public Player(string _Color, int _playerX, int _playerY)
    {
        this._Color = _Color;
        this._playerX = _playerX;
        this._playerY = _playerY;

        Units = new Unit[3];
        for (int i = 0; i < Units.Length; i++)
        {
            Units[i] = new Unit(_Color, _playerX, _playerY);
        }
    }
    
    public int playerX => _playerX;
    public int playerY => _playerY;
    public string Color => _Color;
    
}