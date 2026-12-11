namespace lab_1_sem_10;

public class PlayerRegistry
{
    private readonly List<Player> _all = new();
    private readonly Dictionary<string, Player> _byLogin = new();

    public int Count => _all.Count;

    public IReadOnlyList<Player> GetAllPlayers() => _all.AsReadOnly();

    public bool AddPlayer(Player player)
    {
        if (!_byLogin.TryAdd(player.Login, player)) return false;
        _all.Add(player);
        return true;
    }

    public Player? GetPlayerByLogin(string login) =>
        _byLogin.TryGetValue(login, out var player) ? player : null;

    public Player? FindInList(string login)
    {
        foreach (var player in _all)
        {
            if (player.Login == login) return player;
        }
        return null;
    }

    public bool RenamePlayer(string oldLogin, string newLogin)
    {
        if (!Player.IsValidLogin(newLogin)) return false;
        if (_byLogin.ContainsKey(newLogin)) return false;
        if (!_byLogin.Remove(oldLogin, out var player)) return false;

        player.Rename(newLogin);
        _byLogin.Add(newLogin, player);
        return true;
    }
}