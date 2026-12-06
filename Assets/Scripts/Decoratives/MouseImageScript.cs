using UnityEngine;

public class MouseImageScript : MonoBehaviour
{
    [SerializeField] private float escala = 1f;
    [SerializeField] private bool ocultarCursorDelSistema = true;

    private Camera cam;

    private void Awake()
    {
        cam = Camera.main;
        transform.localScale = Vector3.one * escala;
        if (ocultarCursorDelSistema) Cursor.visible = false;
    }

    private void OnDisable()
    {
        Cursor.visible = true;
    }

    private void Update()
    {
        Vector3 mousePos = Input.mousePosition;

        mousePos.z = cam.nearClipPlane;

        Vector3 worldPos = cam.ScreenToWorldPoint(mousePos);

        worldPos.z = 0f;

        transform.position = worldPos;
    }
}
