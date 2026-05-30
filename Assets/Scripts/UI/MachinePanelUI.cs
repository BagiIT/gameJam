using UnityEngine;

public class MachinePanelUI : MonoBehaviour
{
    [SerializeField] private GameObject root;

    private Factory selectedMachine;

    public void Show(Factory machine)
    {
        selectedMachine = machine;
        root.SetActive(true);
        Debug.Log(selectedMachine);
        Refresh();
    }

    public void Hide()
    {
        selectedMachine = null;
        root.SetActive(false);
    }

    public void Queue1()  => selectedMachine?.TryEnqueue(1);
    public void Queue2()  => selectedMachine?.TryEnqueue(2);
    public void Queue5()  => selectedMachine?.TryEnqueue(5);
    public void Queue10() => selectedMachine?.TryEnqueue(10);

    public void QueueMax()
    {
        if (selectedMachine == null) return;
        int max = selectedMachine.GetMaxQueueAmount();
        selectedMachine.TryEnqueue(max);
    }

    private void Refresh()
    {
    }
}
