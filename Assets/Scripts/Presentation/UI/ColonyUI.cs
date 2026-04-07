using TMPro;
using UnityEngine;
using Zenject;
using UniRx;

public class ColonyUI : MonoBehaviour
{
    [SerializeField]
    private TMP_Text _workersLabel;
    [SerializeField]
    private TMP_Text _predatorsLabel;

    private ColonyState _colonyState;

    [Inject]
    public void Construct(ColonyState colonyState)
    {
        _colonyState = colonyState;
        SetDeadWorkers(0);
        SetDeadPredators(0);
        _colonyState.DeadWorkers.Subscribe(SetDeadWorkers).AddTo(this);
        _colonyState.DeadPredators.Subscribe(SetDeadPredators).AddTo(this);
    }

    private void SetDeadWorkers(int count)
    {
        _workersLabel.text = $"Workers: {count}";
    }

    private void SetDeadPredators(int count)
    {
        _predatorsLabel.text = $"Predators: {count}";
    }
}