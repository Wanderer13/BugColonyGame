using UnityEngine;
using Zenject;

public class ResourceService : ITickable
{
    private readonly ResourceFactory _factory;
    private readonly ResourceConfig _config;

    private float _timer;

    public ResourceService(ResourceFactory factory, ResourceConfig config)
    {
        _factory = factory;
        _config = config;
    }

    public void Tick()
    {
        _timer += Time.deltaTime;

        if (_timer >= _config.SpawnInterval)
        {
            _timer = 0;
            _factory.Spawn();
        }
    }
}