using System;

public class WorkerBug : Bug
{
    public event Action<WorkerBug> RequestSplit;

    private readonly WorkerBugConfig _config;

    public WorkerBug(int id, WorkerBugConfig config)
        : base(id, BugType.Worker)
    {
        _config = config;
    }

    public override void Tick(float dt)
    {
    }

    protected override void OnEat()
    {
        if (FoodEaten >= _config.FoodToSplit)
        {
            Die();
            RequestSplit?.Invoke(this);
        }
    }
}