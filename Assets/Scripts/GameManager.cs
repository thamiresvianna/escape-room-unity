using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instancia;
    public float tempoTotal = 300f;
    public TextMeshProUGUI textoTempo;
    public GameObject painelVitoria;
    public GameObject painelDerrota;
    public PlayerController jogador;

    float restante;
    bool fim;

    void Awake()
    {
        Instancia = this;
    }

    void Start()
    {
        restante = tempoTotal;
        painelVitoria.SetActive(false);
        painelDerrota.SetActive(false);
    }

    void Update()
    {
        if(Input.GetKeyDown(KeyCode.F10)) Application.Quit();
        if(fim) return;

        restante -= Time.deltaTime;
        if(restante <= 0f)
        {
            restante = 0f;
            Fim(false);
        }

        int min = (int)(restante / 60f);
        int seg = (int)(restante % 60f);
        textoTempo.text = min.ToString("00") + ":" + seg.ToString("00");
        textoTempo.color = restante < 60f ? Color.red : Color.white;

        #if UNITY_EDITOR
        if(Input.GetKeyDown(KeyCode.F1)) Vitoria();
        #endif
    }

    public void Vitoria()
    {
        Fim(true);
    }

    public void PerdeuTempo(float segundos)
    {
        if(!fim) restante -= segundos;
    }

    void Fim(bool venceu)
    {
        fim = true;
        if(venceu) AudioManager.Instancia.Vitoria();
        else AudioManager.Instancia.Derrota();
        jogador.podeMover = false;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        (venceu ? painelVitoria : painelDerrota).SetActive(true);
    }

    public void Reiniciar()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
