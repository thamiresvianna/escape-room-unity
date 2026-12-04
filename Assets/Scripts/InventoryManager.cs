using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class InventoryManager : MonoBehaviour
{
    public static InventoryManager Instancia;
    public GameObject painel;
    public TextMeshProUGUI textoLista;
    public TextMeshProUGUI textoAviso;
    public PlayerController jogador;

    List<string> itens = new List<string>();
    bool aberto;
    Coroutine avisoAtual;

    void Awake()
    {
        Instancia = this;
    }

    void Start()
    {
        painel.SetActive(false);
        textoAviso.text = "";
        AtualizarLista();
    }

    void Update()
    {
        if(Input.GetKeyDown(KeyCode.Tab) && (jogador.podeMover || aberto)) Alternar();
    }

    void Alternar()
    {
        aberto = !aberto;
        painel.SetActive(aberto);
        jogador.podeMover = !aberto;
        Cursor.lockState = aberto ? CursorLockMode.None : CursorLockMode.Locked;
        Cursor.visible = aberto;
    }

    public void Adicionar(string nome)
    {
        itens.Add(nome);
        AtualizarLista();
        Avisar("Pegou: " + nome);
    }

    public void Remover(string nome)
    {
        itens.Remove(nome);
        AtualizarLista();
    }

    public bool Tem(string nome)
    {
        return itens.Contains(nome);
    }

    void AtualizarLista()
    {
        textoLista.text = "<color=#50DCC8>INVENTÁRIO</color>\n\n" + (itens.Count == 0 ? "(vazio)" : "- " + string.Join("\n- ", itens));
    }

    public void Avisar(string msg, float segundos = 2.5f)
    {
        if(avisoAtual != null)
        {
            StopCoroutine(avisoAtual);
        }

        avisoAtual = StartCoroutine(MostrarAviso(msg, segundos));
    }

    IEnumerator MostrarAviso(string msg, float s)
    {
        textoAviso.text = msg;
        yield return new WaitForSeconds(s);
        textoAviso.text = "";
    }
}
