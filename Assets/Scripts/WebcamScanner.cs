using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class WebcamScanner : Interactable
{
    public string itemNecessario = "Cartão QR";
    public GameObject painel;
    public RawImage imagem;
    public TextMeshProUGUI textoMensagem;
    public PlayerController jogador;
    public DoorController porta;

    public float proporcaoMinima = 0.2f;
    public float segundosParaConfirmar = 1f;

    WebCamTexture webcam;
    Color32[] pixels;
    bool aberto;
    bool resolvido;
    float tempoDetectado;

    void Start()
    {
        textoDica = "Pressione E para usar o leitor";
        painel.SetActive(false);
   }

    public override void Interagir()
    {
        if (resolvido) return;

        if(!InventoryManager.Instancia.Tem(itemNecessario))
        {
            InventoryManager.Instancia.Avisar("Necessita de um cartão de acesso.");
            return;
        }

        Abrir();
    }

    void Abrir()
    {
        aberto = true;
        tempoDetectado = 0f;
        painel.SetActive(true);
        jogador.podeMover = false;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if(WebCamTexture.devices.Length > 0)
        {
            webcam = new WebCamTexture(WebCamTexture.devices[0].name, 640, 480, 30);
            imagem.texture = webcam;
            webcam.Play();
            textoMensagem.text = "Mostre a tela VERDE do celular à câmera (Esc para sair | F2 para simular)";
        }
        else
        {
            textoMensagem.text = "Webcam não encontrada. Aperte F2 para simular.";
        }
    }

    void Fechar()
    {
        aberto = false;
        painel.SetActive(false);

        if(webcam != null)
        {
            webcam.Stop();
            webcam = null;
        }

        jogador.podeMover = true;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        if(!aberto) return;

        if(Input.GetKeyDown(KeyCode.Escape)) { Fechar(); return; }
        if(Input.GetKeyDown(KeyCode.F2)) { Sucesso(); return; }

        if(webcam == null || !webcam.isPlaying || webcam.width < 100) return;

        bool espelhoVertical = webcam.videoVerticallyMirrored;
        imagem.uvRect = new Rect(1f, espelhoVertical ? 1f : 0f, -1f, espelhoVertical ? -1f : 1f);

        if(!webcam.didUpdateThisFrame) return;

        ultimaProporcao = ProporcaoVerde();
        textoMensagem.text = "Verde: " + (ultimaProporcao * 100f).ToString("0") + "%  |  " + infoCentro + "\n(Esc para sair | F2 para simular)";
        
        if (ultimaProporcao >= proporcaoMinima)
        {
            tempoDetectado += Time.deltaTime;
            if(tempoDetectado >= segundosParaConfirmar) Sucesso();
        } else
        {
            tempoDetectado = 0f;
        }
    }

    float ultimaProporcao;
    string infoCentro;

    float ProporcaoVerde()
    {
        int tamanho = webcam.width * webcam.height;
        if(pixels == null || pixels.Length != tamanho) pixels = new Color32[tamanho];
        webcam.GetPixels32(pixels);

        int total = 0;
        int verdes = 0;

        for (int i=0; i < pixels.Length; i += 16)
        {
            float h, s, v;
            Color.RGBToHSV(pixels[i], out h, out s, out v);
            total++;
            if(h > 0.18f && h < 0.50f && s > 0.30f && v > 0.20f) verdes++;
        }

        float ch, cs, cv;
        Color.RGBToHSV(pixels[pixels.Length/2], out ch, out cs, out cv);
        infoCentro = "centro H:" + ch.ToString("0.00") + " S:" + cs.ToString("0.00") + " V:" + cv.ToString("0.00");

        return total > 0 ? (float)verdes / total : 0f;
    }

    void Sucesso()
    {
        resolvido = true;
        AudioManager.Instancia.Acerto();
        textoDica = "";
        Fechar();
        InventoryManager.Instancia.Avisar("Acesso liberado!");
        porta.Abrir();
    }

    void OnDestroy()
    {
        if(webcam != null) webcam.Stop();
    }
}
