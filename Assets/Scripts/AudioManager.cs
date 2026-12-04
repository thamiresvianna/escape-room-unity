using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instancia;

    public AudioSource musica;
    public AudioSource efeitos;

    public AudioClip somPegar;
    public AudioClip somAbrir;
    public AudioClip somAcerto;
    public AudioClip somErro;
    public AudioClip somPorta;
    public AudioClip somVitoria;
    public AudioClip somDerrota;

    void Awake()
    {
        Instancia = this;
    }

    void Tocar(AudioClip clip)
    {
        if(clip != null && efeitos != null) efeitos.PlayOneShot(clip);
    }

    public void Pegar() { Tocar(somPegar); }
    public void Abrir() { Tocar(somAbrir); }
    public void Acerto() { Tocar(somAcerto); }
    public void Erro() { Tocar(somErro); }
    public void Porta() { Tocar(somPorta); }

    public void Vitoria() { 
        if(musica != null) musica.Stop();
        Tocar(somVitoria); 
    }

    public void Derrota() { 
        if(musica != null) musica.Stop();
        Tocar(somDerrota); 
    }
}
