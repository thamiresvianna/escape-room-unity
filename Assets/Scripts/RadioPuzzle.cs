using System.Collections;
using UnityEngine;
using TMPro;

public class RadioPuzzle : Interactable
{
    public string[] palavras = { "Lima", "Uniform", "Zulu" };
    public TextMeshProUGUI textoRadio;
    public AudioSource fonte;
    public AudioClip mensagemAudio;
    public float segundosNaTela = 8f;

    Coroutine atual;

    void Start()
    {
        textoDica = "Pressione E para ouvir o rádio";
        textoRadio.text = "";
    }

    public override void Interagir()
    {
        if(atual != null) StopCoroutine(atual);
        atual = StartCoroutine(Transmitir());
    }

    IEnumerator Transmitir()
    {
        if(fonte != null && mensagemAudio != null)
        {
            fonte.clip = mensagemAudio;
            fonte.Play();
        }

        string msg = "Rádio: ";
        foreach(string p in palavras)
        {
            msg += p + "... ";
            textoRadio.text = msg;
            yield return new WaitForSeconds(1.5f);
        }

        yield return new WaitForSeconds(segundosNaTela);
        textoRadio.text = "";
    }
}
