using Zenject;
using System.Linq;
using UnityEngine;

public class ColonyService : ITickable
{
    private readonly ColonyState _state;
    private readonly BugFactory _factory;

    private readonly WorkerBugConfig _workerConfig;
    private readonly PredatorBugConfig _predatorConfig;

    public ColonyService(
        ColonyState state,
        BugFactory factory,
        WorkerBugConfig workerConfig,
        PredatorBugConfig predatorConfig)
    {
        _state = state;
        _factory = factory;
        _workerConfig = workerConfig;
        _predatorConfig = predatorConfig;
    }

    public void Tick()
    {
        if (_state.AliveCount == 0)
        {
            SpawnWorker();
        }

        foreach (var bug in _state.Bugs.ToList())
        {
            bug.Tick(Time.deltaTime);
        }
    }

    private void SpawnWorker()
    {
        var bug = _factory.CreateWorker();
        BindWorker(bug);
        _state.Add(bug);
    }

    private void BindWorker(WorkerBug bug)
    {
        bug.RequestSplit += _ =>
        {
            for (var i = 0; i < _workerConfig.SplitAmount; i++)
            {
                var shouldMutate =
                    _state.AliveCount >= _workerConfig.MinColonySizeForMutation &&
                    Random.value < _workerConfig.MutationChance;

                if (shouldMutate)
                {
                    SpawnPredator();
                }
                else
                {
                    SpawnWorker();
                }
            }
        };
    }

    private void SpawnPredator()
    {
        var bug = _factory.CreatePredator();
        BindPredator(bug);
        _state.Add(bug);
    }

    private void BindPredator(PredatorBug bug)
    {
        bug.RequestSplit += _ =>
        {
            for (var i = 0; i < _predatorConfig.SplitAmount; i++)
            {
                SpawnPredator();
            }
        };
    }
}