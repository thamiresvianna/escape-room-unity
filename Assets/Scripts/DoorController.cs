using System.Collections;
using UnityEngine;

public class DoorController : MonoBehaviour
{
    public Vector3 deslocamento = new Vector3(-1.3f, 0f, 0f);
    public float velocidade = 1.5f;
    public float segundosAteVitoria = 2.5f;

    bool aberta;
    Vector3 alvo;

    public void Abrir()
    {
        if(aberta) return;
        aberta = true;
        AudioManager.Instancia.Porta();
        alvo = transform.position + deslocamento;
        StartCoroutine(Sequencia());
    }

    IEnumerator Sequencia()
    {
        while(Vector3.Distance(transform.position, alvo) > 0.01f)
        {
            transform.position = Vector3.MoveTowards(transform.position, alvo, velocidade * Time.deltaTime);
            yield return null;
        }

        yield return new WaitForSeconds(segundosAteVitoria);
        GameManager.Instancia.Vitoria();
    }
}
