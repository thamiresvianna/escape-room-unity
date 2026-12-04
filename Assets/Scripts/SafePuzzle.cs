using UnityEngine;
using TMPro;

public class SafePuzzle : Interactable
{
    public string codigo = "0523";
    public GameObject painel;
    public TMP_InputField campo;
    public TextMeshProUGUI textoMensagem;
    public PlayerController jogador;
    public GameObject cartaoQR;

    bool painelAberto;
    bool resolvido;

    void Start()
    {
        textoDica = "Pressione E para usar o cofre";
        painel.SetActive(false);
        if(cartaoQR != null)
        {
            cartaoQR.SetActive(false);
        }
    }

    void Update()
    {
        if (!painelAberto) return;
        
        if(Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter)) Confirmar();
        if(Input.GetKeyDown(KeyCode.Escape)) Fechar();
    }

    public override void Interagir()
    {
        if (resolvido)
        {
            InventoryManager.Instancia.Avisar("O cofre já está aberto.");
            return;
        }

        Abrir();
    }

    void Abrir()
    {
        painelAberto = true;
        painel.SetActive(true);
        jogador.podeMover = false;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        campo.text = "";
        textoMensagem.text = "Digite o código:";
        campo.ActivateInputField();
    }

    void Fechar()
    {
        painelAberto = false;
        painel.SetActive(false);
        jogador.podeMover = true;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Confirmar()
    {
        if(campo.text.Trim() == codigo)
        {
            resolvido = true;
            AudioManager.Instancia.Acerto();
            textoDica = "";
            Fechar();

            if(cartaoQR != null) cartaoQR.SetActive(true);
            InventoryManager.Instancia.Avisar("Cofre aberto! Há um cartão lá dentro.");
        } else
        {
            AudioManager.Instancia.Erro();
            textoMensagem.text = "Código incorreto. Tente novamente:";
            campo.text = "";
            campo.ActivateInputField();
        }
    }
}
