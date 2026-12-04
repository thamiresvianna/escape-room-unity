using UnityEngine;

public class BotaoIR : Interactable
{
    void Start()
    {
        textoDica = "Pressione E para alternar o infravermelho";
    }

    public override void Interagir()
    {
        SecurityCameraSystem s = SecurityCameraSystem.Instancia;

        if (!s.Ligado)
        {
            InventoryManager.Instancia.Avisar("O sistema está desligado.");
            return;
        }

        s.AlternarIR();
        InventoryManager.Instancia.Avisar(s.InfraAtivo ? "Infravermelho ligado" : "Infravermelho desligado");
    }
}
