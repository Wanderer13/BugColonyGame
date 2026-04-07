public class ResourceFactory
{
    private readonly MonoPool<ResourceView> _pool;

    public ResourceFactory(MonoPool<ResourceView> pool)
    {
        _pool = pool;
    }

    public ResourceView Spawn()
    {
        var resource = _pool.Get();

        resource.transform.position = Utils.GetRandomPointOnPlane();

        resource.Bind(
            () =>
            {
                _pool.Release(resource);
            });

        return resource;
    }
}