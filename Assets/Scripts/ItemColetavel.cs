using UnityEngine;

public class ItemColetavel : Interactable
{
    public string nomeItem = "Chave";

    void Awake()
    {
        textoDica = "Pressione E para pegar: " + nomeItem;
    }

    public override void Interagir()
    {
        InventoryManager.Instancia.Adicionar(nomeItem);
        AudioManager.Instancia.Pegar();
        Destroy(gameObject);
    }
}
