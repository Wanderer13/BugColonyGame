using System;
using System.Collections.Generic;
using UniRx;

public class ColonyState
{
    private readonly List<Bug> _bugs = new();

    public IReadOnlyList<Bug> Bugs => _bugs;

    public ReactiveProperty<int> DeadWorkers { get; private set; } = new();
    public ReactiveProperty<int> DeadPredators { get; private set; } = new();

    public event Action<ColonyState> OnStateChanged;

    public int AliveCount => _bugs.Count;

    public void Add(Bug bug)
    {
        _bugs.Add(bug);
        bug.Died += OnBugDied;

        OnStateChanged?.Invoke(this);
    }

    private void OnBugDied(Bug bug)
    {
        bug.Died -= OnBugDied;
        _bugs.Remove(bug);

        switch (bug.Type)
        {
            case BugType.Worker:
                DeadWorkers.Value++;
                break;
            case BugType.Predator:
                DeadPredators.Value++;
                break;
        }

        OnStateChanged?.Invoke(this);
    }
}