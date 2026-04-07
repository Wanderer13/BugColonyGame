using Zenject;

public class PoolInitializer : IInitializable
{
    private readonly MonoPool<WorkerBugView> _workerPool;
    private readonly MonoPool<PredatorBugView> _predatorPool;
    private readonly MonoPool<ResourceView> _resourcePool;

    public PoolInitializer(
        MonoPool<WorkerBugView> workerPool,
        MonoPool<PredatorBugView> predatorPool,
        MonoPool<ResourceView> resourcePool)
    {
        _workerPool = workerPool;
        _predatorPool = predatorPool;
        _resourcePool = resourcePool;
    }

    public void Initialize()
    {
        _workerPool.Prewarm(10);
        _predatorPool.Prewarm(5);
        _resourcePool.Prewarm(20);
    }
}