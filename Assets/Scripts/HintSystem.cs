using UnityEngine;

public class HintSystem : MonoBehaviour
{
    public int maxDicas = 5;
    public float penalidadeSegundos = 15f;
    public PlayerController jogador;

    int usadas;
    int etapaAtual = -1;
    int nivel;

    void Update()
    {
        if(!jogador.podeMover) return;
        if(Input.GetKeyDown(KeyCode.H)) PedirDica();
    }

    int EtapaAtual()
    {
        InventoryManager inv = InventoryManager.Instancia;

        if(!inv.Tem("Manual do Operador")) return 1;
        if(!TerminalPuzzle.SistemaLigado) return 2;
        if(!inv.Tem("Cartão QR")) return 3;
        return 4;
    }

    string[] DicasDaEtapa(int etapa)
    {
        InventoryManager inv = InventoryManager.Instancia;

        switch (etapa)
        {
            case 1:
                if (GavetaPuzzle.Aberta)
                {
                    return new string[]
                    {
                        "Pegue o manual e o cartão dentro da gaveta aberta."
                    };
                }

                if (inv.Tem("Chave"))
                {
                    return new string[]
                    {
                        "Use a chave encontrada na gaveta do armário.",
                        "A gaveta fica no armário baixo."
                    };
                }
                return new string[]
                {
                    "Encontre uma chave pela sala.",
                    "Olhe o chão perto da mesa do computador."
                };

            case 2:
                if (!inv.Tem("Cartão de Operador"))
                {
                    return new string[]
                    {
                        "O terminal exige um cartão. Procure na gaveta."
                    };
                }

                return new string[]
                {
                    "Ouça o rádio, suas palavras escondem uma senha.",
                    "Use o manual (M): o alfabeto fonético indica a primeira letra de cada palavra.",
                    "A senha é LUZ, digite-a no computador."
                };

            case 3:
                return new string[]
                {
                    "Troque de câmera no monitor (E). Algo está escondido na parede.",
                    "O botão liga o infravermelho. Veja as câmeras.",
                    "O código da CAM 2 abre o cofre."
                };

            default:
                return new string[]
                {
                    "Aperte Q para ver o QR Code do cartão e escaneie com o celular.",
                    "Abra o link e mostre a tela verde do celular ao leitor da porta."
                };
        }
    }

    void PedirDica()
    {
        if(usadas >= maxDicas)
        {
            InventoryManager.Instancia.Avisar("Sem dicas disponíveis.");
            return;
        }

        int etapa = EtapaAtual();
        if(etapa != etapaAtual)
        {
            etapaAtual = etapa;
            nivel = 0;
        }

        string[] dicas = DicasDaEtapa(etapa);
        string texto = dicas[Mathf.Min(nivel, dicas.Length - 1)];
        nivel++;
        usadas++;

        GameManager.Instancia.PerdeuTempo(penalidadeSegundos);
        InventoryManager.Instancia.Avisar("DICA " + usadas + "/" + maxDicas + " (-" + penalidadeSegundos + "s): " + texto, 6f);
    }
}
