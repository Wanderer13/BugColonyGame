using System;

public abstract class Bug
{
    public int Id { get; }
    public BugType Type { get; }

    public int FoodEaten { get; private set; }

    public bool IsDead { get; protected set; }

    public event Action<Bug> Died;

    protected Bug(int id, BugType type)
    {
        Id = id;
        Type = type;
    }

    public abstract void Tick(float deltaTime);

    public void EatResource()
    {
        FoodEaten++;
        OnEat();
    }

    public void Die()
    {
        if (IsDead)
        {
            return;
        }
        IsDead = true;
        Died?.Invoke(this);
    }

    protected abstract void OnEat();
}