namespace lab_1_sem_10;

public class Room
{
    private readonly List<Player> _players = new();

    public string Name { get; }
    public IReadOnlyList<Player> Players => _players.AsReadOnly();

    public Room(string name) => Name = name;

    internal void Add(Player player) => _players.Add(player);
    internal void Remove(Player player) => _players.Remove(player);
}

public class RoomManager
{
    private readonly Dictionary<string, Room> _rooms = new();
    private readonly Dictionary<Player, Room> _roomOfPlayer = new();

    public IEnumerable<Room> Rooms => _rooms.Values;

    public bool CreateRoom(string name)
    {
        if (string.IsNullOrWhiteSpace(name)) return false;
        return _rooms.TryAdd(name, new Room(name));
    }

    public bool MovePlayer(Player player, string roomName)
    {
        if (!player.IsOnline) return false;
        if (!_rooms.TryGetValue(roomName, out var target)) return false;
        if (GetRoomOf(player) == target) return false;

        RemoveFromRoom(player);
        target.Add(player);
        _roomOfPlayer[player] = target;
        return true;
    }

    public void RemoveFromRoom(Player player)
    {
        if (_roomOfPlayer.Remove(player, out var room))
            room.Remove(player);
    }

    public Room? GetRoomOf(Player player) =>
        _roomOfPlayer.TryGetValue(player, out var room) ? room : null;
}