using System.Collections.Generic;

public class WorldRegistry : IWorldRegistry
{
    private readonly List<WorkerBugView> _workers = new();
    private readonly List<PredatorBugView> _predators = new();
    private readonly List<ResourceView> _resources = new();

    public IReadOnlyList<WorkerBugView> Workers => _workers;
    public IReadOnlyList<PredatorBugView> Predators => _predators;
    public IReadOnlyList<ResourceView> Resources => _resources;

    public void RegisterWorker(WorkerBugView w) => _workers.Add(w);
    public void UnregisterWorker(WorkerBugView w) => _workers.Remove(w);

    public void RegisterPredator(PredatorBugView p) => _predators.Add(p);
    public void UnregisterPredator(PredatorBugView p) => _predators.Remove(p);

    public void RegisterResource(ResourceView r) => _resources.Add(r);
    public void UnregisterResource(ResourceView r) => _resources.Remove(r);
}