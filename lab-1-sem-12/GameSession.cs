using System.Collections.Generic;
using System.IO;
using System.Text;

namespace GameReplay;

public sealed class GameSession : IReplaySession
{
    private const string LogPath = "game.log";

    private readonly World _world;
    private readonly IReadOnlyList<ReplayCell> _targets;
    private readonly StringBuilder _log = new StringBuilder();

    private int _completedSteps;
    private ReplayCell? _lastTarget;

    public GameSession(World world, IReadOnlyList<ReplayCell> targets)
    {
        _world = world;
        _targets = targets;
    }

    public ReplayFrame GetFrame()
    {
        return new ReplayFrame(
            _world.GetMapRows(),
            _world.Player.Health,
            _completedSteps,
            _targets.Count,
            _lastTarget,
            _log.ToString());
    }

    public void Step()
    {
        if (_completedSteps >= _targets.Count)
        {
            return;
        }

        ReplayCell target = _targets[_completedSteps];
        _completedSteps++;
        _lastTarget = target;

        GameObject? obj = _world.FindAt(target.X, target.Y);
        string result = obj?.Interact(_world.Player) ?? "Объект для взаимодействия отсутствует.";
        _log.AppendGameEvent(_completedSteps, target.X, target.Y, result);

        if (_completedSteps == _targets.Count)
        {
            _log.AppendLine($"Итоговое здоровье: {_world.Player.Health}.");
            File.WriteAllText(LogPath, _log.ToString());
        }
    }
}