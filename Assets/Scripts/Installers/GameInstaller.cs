using Zenject;
using UnityEngine;

public class GameInstaller : MonoInstaller
{
    [SerializeField] private WorkerBugConfig _workerConfig;
    [SerializeField] private PredatorBugConfig _predatorConfig;
    [SerializeField] private ResourceConfig _resourceConfig;

    [SerializeField] private WorkerBugView _workerPrefab;
    [SerializeField] private PredatorBugView _predatorPrefab;
    [SerializeField] private ResourceView _resourcePrefab;

    [SerializeField] private Transform _bugsRoot;
    [SerializeField] private Transform _resourcesRoot;

    public override void InstallBindings()
    {
        Container.BindInstance(_workerConfig);
        Container.BindInstance(_predatorConfig);
        Container.BindInstance(_resourceConfig);

        Container.BindInterfacesAndSelfTo<WorldRegistry>().AsSingle();

        var workerPool = new MonoPool<WorkerBugView>(Container, _workerPrefab, _bugsRoot);
        var predatorPool = new MonoPool<PredatorBugView>(Container, _predatorPrefab, _bugsRoot);
        var resourcePool = new MonoPool<ResourceView>(Container, _resourcePrefab, _resourcesRoot);

        Container.BindInstance(workerPool);
        Container.BindInstance(predatorPool);
        Container.BindInstance(resourcePool);

        Container.Bind<ColonyState>().AsSingle();
        Container.Bind<BugFactory>().AsSingle();
        Container.Bind<ResourceFactory>().AsSingle();

        Container.BindInterfacesAndSelfTo<ColonyService>().AsSingle();
        Container.BindInterfacesAndSelfTo<ResourceService>().AsSingle();

        Container.BindInterfacesTo<PoolInitializer>().AsSingle().NonLazy();

        Container.Bind<ColonyUI>().FromComponentInHierarchy().AsSingle();
    }
}