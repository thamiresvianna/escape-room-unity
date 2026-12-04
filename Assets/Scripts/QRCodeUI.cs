using UnityEngine;

public class QRCodeUI : MonoBehaviour
{
    public GameObject painel;
    public PlayerController jogador;
    public string nomeItem = "Cartão QR";

    bool aberto;

    void Start()
    {
        if (painel != null) painel.SetActive(false);    
    }

    void Update()
    {
        if (!Input.GetKeyDown(KeyCode.Q)) return;

        if (aberto)
        {
            Alternar(false);
        }
        else if (jogador.podeMover)
        {
            if(InventoryManager.Instancia.Tem(nomeItem)) Alternar(true);
            else InventoryManager.Instancia.Avisar("Ainda não possui o cartão QR.");
        }
    }

    void Alternar(bool abrir)
    {
        aberto = abrir;
        painel.SetActive(abrir);
        jogador.podeMover = !abrir;
    }
}
