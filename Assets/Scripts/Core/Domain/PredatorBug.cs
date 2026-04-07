using System;

public class PredatorBug : Bug
{
    public event Action<PredatorBug> RequestSplit;

    private readonly PredatorBugConfig _config;

    private float _timeLeft;

    public PredatorBug(int id, PredatorBugConfig config)
        : base(id, BugType.Predator)
    {
        _config = config;
        _timeLeft = config.Lifetime;
    }

    public override void Tick(float dt)
    {
        _timeLeft -= dt;

        if (_timeLeft <= 0)
        {
            Die();
        }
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