namespace lab_1_sem_10;

public class Player
{
    public string Login { get; private set; }
    public int Level { get; private set; }
    public int Health { get; private set; }
    public bool IsOnline { get; private set; }

    public Player(string login, int level, int health, bool isOnline)
    {
        if (!IsValidLogin(login))
            throw new ArgumentException("Invalid login", nameof(login));
        if (level < 0)
            throw new ArgumentOutOfRangeException(nameof(level), "Invalid level");
        if (health < 0)
            throw new ArgumentOutOfRangeException(nameof(health), "Invalid health");

        Login = login;
        Level = level;
        Health = health;
        IsOnline = isOnline;
    }

    public static bool IsValidLogin(string? login) =>
        !string.IsNullOrWhiteSpace(login) && !login.Contains('|');

    internal void Rename(string newLogin) => Login = newLogin;

    public bool ChangeLevel(int newLevel)
    {
        if (newLevel < 0) return false;
        Level = newLevel;
        return true;
    }

    public bool ChangeHealth(int newHealth)
    {
        if (newHealth < 0) return false;
        Health = newHealth;
        return true;
    }

    public bool Connect()
    {
        if (IsOnline) return false;
        IsOnline = true;
        return true;
    }

    public bool Disconnect()
    {
        if (!IsOnline) return false;
        IsOnline = false;
        return true;
    }

    public override string ToString() =>
        $"{Login} | уровень: {Level} | здоровье: {Health} | {(IsOnline ? "online" : "offline")}";
}