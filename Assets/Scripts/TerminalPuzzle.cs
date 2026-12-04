using UnityEngine;
using TMPro;
using System;

public class TerminalPuzzle : Interactable
{
    public static bool SistemaLigado;
    
    public string senha = "LUZ";
    public GameObject painel;
    public TMP_InputField campo;
    public TextMeshProUGUI textoMensagem;
    public PlayerController jogador;

    bool aberto;

    void Start()
    {
        SistemaLigado = false;
        textoDica = "Pressione E para usar o computador";
        painel.SetActive(false);
    }

    void Update()
    {
        if(!aberto) return;

        if(Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter)) Confirmar();
        if(Input.GetKeyDown(KeyCode.Escape)) Fechar();
    }

    public override void Interagir()
    {
        if (SistemaLigado)
        {
            InventoryManager.Instancia.Avisar("O sistema já está ligado.");
            return;
        }

        if(!InventoryManager.Instancia.Tem("Cartão de Operador"))
        {
            InventoryManager.Instancia.Avisar("O terminal exige um cartão de operador.");
            return;
        }

        Abrir();
    }

    void Abrir()
    {
        aberto = true;
        painel.SetActive(true);
        jogador.podeMover = false;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        campo.text = "";
        textoMensagem.text = "Digite a senha:";
        campo.ActivateInputField();
    }

    void Fechar()
    {
        aberto = false;
        painel.SetActive(false);
        jogador.podeMover = true;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Confirmar()
    {
        if(campo.text.Trim().ToUpper() == senha.ToUpper())
        {
            SistemaLigado = true;
            AudioManager.Instancia.Acerto();
            Fechar();
            InventoryManager.Instancia.Avisar("Sistema de câmeras ligado.");
        } else
        {
            AudioManager.Instancia.Erro();
            textoMensagem.text = "Senha incorreta. Tente novamente:";
            campo.text = "";
            campo.ActivateInputField();
        }
    }
}
