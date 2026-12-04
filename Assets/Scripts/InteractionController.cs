using UnityEngine;
using TMPro;

public class InteractionController : MonoBehaviour
{
    public float alcance = 3f;
    public TextMeshProUGUI textoDica;

    PlayerController jogador;

    void Start()
    {
        jogador = GetComponentInParent<PlayerController>();
    }

    void Update()
    {
        if(jogador != null && !jogador.podeMover)
        {
            textoDica.text = "";
            return;
        }
        
        Ray ray = new Ray(transform.position, transform.forward);

        if(Physics.Raycast(ray, out RaycastHit hit, alcance))
        {
            Interactable alvo = hit.collider.GetComponentInParent<Interactable>();

            if(alvo != null)
            {
                textoDica.text = alvo.textoDica;

                if(Input.GetKeyDown(KeyCode.E)) alvo.Interagir();
                return;
            }
        }

        textoDica.text = "";
    }
}
