using UnityEngine;

public abstract class Interactable : MonoBehaviour
{
    public string textoDica = "Pressione E para interagir";
    public abstract void Interagir();
}
