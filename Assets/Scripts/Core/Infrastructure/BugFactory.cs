public class BugFactory
{
    private int _id;

    private readonly WorkerBugConfig _workerConfig;
    private readonly PredatorBugConfig _predatorConfig;

    private readonly MonoPool<WorkerBugView> _workerPool;
    private readonly MonoPool<PredatorBugView> _predatorPool;

    private readonly IWorldRegistry _registry;

    public BugFactory(
        WorkerBugConfig workerConfig,
        PredatorBugConfig predatorConfig,
        MonoPool<WorkerBugView> workerPool,
        MonoPool<PredatorBugView> predatorPool,
        IWorldRegistry registry)
    {
        _workerConfig = workerConfig;
        _predatorConfig = predatorConfig;
        _workerPool = workerPool;
        _predatorPool = predatorPool;
        _registry = registry;
    }

    public WorkerBug CreateWorker()
    {
        var bug = new WorkerBug(_id++, _workerConfig);

        var view = _workerPool.Get();

        view.transform.position = Utils.GetRandomPointOnPlane();

        var movement = new MoveToTargetStrategy(_workerConfig.MoveSpeed);
        var target = new WorkerTargetProvider(_registry, view.transform);

        view.Bind(
            bug,
            () =>
            {
                _workerPool.Release(view);
            },
            movement,
            target,
            _workerConfig.RetargetInterval
        );

        return bug;
    }

    public PredatorBug CreatePredator()
    {
        var bug = new PredatorBug(_id++, _predatorConfig);

        var view = _predatorPool.Get();

        view.transform.position = Utils.GetRandomPointOnPlane();

        var movement = new MoveToTargetStrategy(_predatorConfig.MoveSpeed);
        var target = new PredatorTargetProvider(_registry, view.transform);

        view.Bind(
            bug,
            () =>
            {
                _predatorPool.Release(view);
            },
            movement,
            target,
            _predatorConfig.RetargetInterval
        );

        return bug;
    }
}