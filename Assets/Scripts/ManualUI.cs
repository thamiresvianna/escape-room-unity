using UnityEngine;
using TMPro;

public class ManualUI : MonoBehaviour
{
    public GameObject painel;
    public TextMeshProUGUI texto;
    public PlayerController jogador;

    bool aberto;

    void Start()
    {
        if(painel != null) painel.SetActive(false);

        if(painel == null || texto == null || jogador == null)
        {
            Debug.LogError("ManualUI: preencha Painel, Texto e Jogador no Inspector.");
            enabled = false;
            return;
        }

        texto.text = "<color=#50DCC8>MANUAL DO OPERADOR</color>\n<color=#50DCC8>Alfabeto fonético</color>\n\n" +
                    "A Alfa<pos=25%>B Bravo<pos=50%>C Charlie<pos=75%>D Delta\n" +
                    "E Echo<pos=25%>F Foxtrot<pos=50%>G Golf<pos=75%>H Hotel\n" +
                    "I India<pos=25%>J Juliett<pos=50%>K Kilo<pos=75%>L Lima\n" +
                    "M Mike<pos=25%>N November<pos=50%>O Oscar<pos=75%>P Papa\n" +
                    "Q Quebec<pos=25%>R Romeo<pos=50%>S Sierra<pos=75%>T Tango\n" +
                    "U Uniform<pos=25%>V Victor<pos=50%>W Whiskey<pos=75%>X X-ray\n" +
                    "Y Yankee<pos=25%>Z Zulu\n" +
                    "\n(M para fechar)";
    }

    void Update()
    {
        if(!Input.GetKeyDown(KeyCode.M)) return;

        if (aberto)
        {
            Alternar(false);
        } 
        else if (jogador.podeMover)
        {
            if(InventoryManager.Instancia.Tem("Manual do Operador")) Alternar(true);
            else InventoryManager.Instancia.Avisar("Ainda não possui um manual.");
        }
    }

    void Alternar(bool abrir)
    {
        aberto = abrir;
        painel.SetActive(abrir);
        jogador.podeMover = !abrir;
    }
}
