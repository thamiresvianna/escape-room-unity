using UnityEngine;

public class LuzMonitor : MonoBehaviour
{
    Light luz;

    void Start()
    {
        luz = GetComponent<Light>();
        luz.enabled = false;
    }

    void Update()
    {
        if(TerminalPuzzle.SistemaLigado) luz.enabled = true;
    }
}
