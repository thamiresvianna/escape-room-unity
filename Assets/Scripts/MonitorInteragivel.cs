using UnityEngine;

public class MonitorInteragivel : Interactable
{
    void Start()
    {
        textoDica = "Pressione E para trocar de câmera";
    }

    public override void Interagir()
    {
        SecurityCameraSystem s = SecurityCameraSystem.Instancia;

        if (!s.Ligado)
        {
            InventoryManager.Instancia.Avisar("O monitor está desligado.");
            return;
        }

        s.ProximaCamera();
        InventoryManager.Instancia.Avisar("CAM " + s.CameraAtual);
    }
}
