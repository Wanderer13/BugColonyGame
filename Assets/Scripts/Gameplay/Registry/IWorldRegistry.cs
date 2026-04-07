using System.Collections.Generic;

public interface IWorldRegistry
{
    IReadOnlyList<WorkerBugView> Workers { get; }
    IReadOnlyList<PredatorBugView> Predators { get; }
    IReadOnlyList<ResourceView> Resources { get; }

    void RegisterWorker(WorkerBugView worker);
    void UnregisterWorker(WorkerBugView worker);

    void RegisterPredator(PredatorBugView predator);
    void UnregisterPredator(PredatorBugView predator);

    void RegisterResource(ResourceView resource);
    void UnregisterResource(ResourceView resource);
}