using UnityEngine;

public class SecurityCameraSystem : MonoBehaviour
{
    public static SecurityCameraSystem Instancia;

    public Camera[] cameras;
    public RenderTexture saida;
    public Renderer tela;
    public Material materialLigado;
    public Material materialDesligado;
    public GameObject filtroIR;
    public string nomeLayerCodigo = "Codigo";

    int atual;
    int layerCodigo;
    bool ligado;
    bool ir;

    public bool Ligado { get { return ligado; } }
    public bool InfraAtivo { get { return ir; } }
    public int CameraAtual { get { return atual + 1; } }

    void Awake(){ Instancia = this; }

    void Start()
    {
        layerCodigo = LayerMask.NameToLayer(nomeLayerCodigo);
        foreach(Camera c in cameras)
        {
            c.targetTexture = saida;
            c.enabled = false;
        }

        tela.material = materialDesligado;
        AplicarIR();
    }

    void Update()
    {
        if(!ligado && TerminalPuzzle.SistemaLigado)
        {
            ligado = true;
            tela.material = materialLigado;
            Mostrar(0);
        }
    }

    void Mostrar(int i)
    {
        atual = i;
        for(int k=0; k < cameras.Length; k++)
        {
            cameras[k].enabled = (k == atual);
        }
    }

    void AplicarIR()
    {
        foreach(Camera c in cameras)
        {
            if (ir)
            {
                c.cullingMask |= (1 << layerCodigo);
            } else
            {
                c.cullingMask &= ~(1 << layerCodigo);
            }
        }
        filtroIR.SetActive(ir);
    }

    public void ProximaCamera()
    {
        if (ligado)
        {
            Mostrar((atual + 1) % cameras.Length);
        }
    }

    public void AlternarIR()
    {
        if (!ligado) return;
        ir = !ir;
        AplicarIR();
    }
}
