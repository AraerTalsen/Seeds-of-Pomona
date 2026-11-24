using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GeneEditor : BasicMenu
{
    public int machineId;
    [SerializeField] private Image stdProgressBar;
    [SerializeField] private GeneEditorManager manager;

    protected void Start()
    {
        manager.Initialize(this);
    }

    private void FixedUpdate()
    {
        manager.ToggleProcessCheck();

        if (manager.IsProcessing)
        {
            manager.Tick();
            DisplayProgress();
        }
    }

    private void DisplayProgress()
    {
        manager.TimePassed += Time.deltaTime;
        float ratio = manager.TimePassed / manager.ProcessTime % 1;
        stdProgressBar.fillAmount = ratio;
    }

    public void ResetProgress()
    {
        manager.TimePassed = 0;
        stdProgressBar.fillAmount = 0;
    }

    private void OnDisable() => manager.OnDisable();
}
