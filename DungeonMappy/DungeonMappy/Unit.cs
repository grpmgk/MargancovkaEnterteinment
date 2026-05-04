namespace DungeonMappy;

public class Unit
{
    private string _Color;
    private int _playerX;
    private int _playerY;
    
    public Unit(string _Color, int _playerX, int _playerY)
    {
        this._Color = _Color;
        this._playerX = _playerX;
        this._playerY = _playerY;
    }

    public int playerX
    {
        get => _playerX;
        set => _playerX = value;
    }
    
    public int playerY
    {
        get => _playerY;
        set => _playerY = value;
    }
    public string Color => _Color;

    public void Move(int x, int y)
    {
        _playerX += x;
        _playerY += y;
    }

    public void SetPosition(int x, int y)
    {
        _playerX = x;
        _playerY = y;
    }
}