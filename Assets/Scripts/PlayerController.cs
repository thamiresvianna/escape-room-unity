using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    public float velocidade = 4f;
    public float sensibilidade = 2f;
    public Transform cameraTransform;

    CharacterController cc;
    float rotX;
    public bool podeMover = true;

    void Start()
    {
        cc = GetComponent<CharacterController>();
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        if (!podeMover) return;
        
        float mousex = Input.GetAxis("Mouse X") * sensibilidade;
        float mousey = Input.GetAxis("Mouse Y") * sensibilidade;

        rotX = Mathf.Clamp(rotX - mousey, -80f, 80f);
        cameraTransform.localRotation = Quaternion.Euler(rotX, 0f, 0f);
        transform.Rotate(Vector3.up * mousex);
        
        float horiz = Input.GetAxis("Horizontal");
        float vert = Input.GetAxis("Vertical");

        Vector3 mov = transform.right * horiz + transform.forward * vert;
        cc.SimpleMove(mov * velocidade);
    }
}
