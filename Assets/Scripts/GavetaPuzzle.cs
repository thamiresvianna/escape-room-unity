using UnityEngine;

public class GavetaPuzzle : Interactable
{
    public string itemNecessario = "Chave";
    public Vector3 deslocamento = new Vector3(0, 0, 0.5f);
    public GameObject[] conteudo;

    public static bool Aberta;

    bool aberta;
    Vector3 posFechada, posAberta;

    void Start()
    {
        Aberta = false;
        textoDica = "Pressione E para abrir";
        posFechada = transform.position;
        posAberta = posFechada + deslocamento;
        foreach(GameObject o in conteudo) o.SetActive(false);
    }

    void Update()
    {
        Vector3 alvo = aberta ? posAberta : posFechada;
        transform.position = Vector3.Lerp(transform.position, alvo, Time.deltaTime * 5f);
    }

    public override void Interagir()
    {
        if(aberta) return;

        if (!InventoryManager.Instancia.Tem(itemNecessario))
        {
            InventoryManager.Instancia.Avisar("Está trancada. Necessita de uma chave.");
            return;
        }

        aberta = true;
        Aberta = true;
        AudioManager.Instancia.Abrir();
        textoDica = "";
        InventoryManager.Instancia.Remover(itemNecessario);
        InventoryManager.Instancia.Avisar("Gaveta aberta");
        foreach (GameObject o in conteudo) o.SetActive(true);
    }
}
