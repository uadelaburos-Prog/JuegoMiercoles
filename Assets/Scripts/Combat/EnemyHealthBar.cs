using UnityEngine;

public class EnemyHealthBar : MonoBehaviour
{
    [SerializeField] private float ancho = 1f;
    [SerializeField] private float alto = 0.12f;
    [SerializeField] private Vector3 offset = new Vector3(0f, 0.75f, 0f);
    [SerializeField] private Color colorFondo = new Color(0f, 0f, 0f, 0.7f);
    [SerializeField] private Color colorVida = new Color(0.2f, 0.9f, 0.2f, 1f);
    [SerializeField] private int sortingOrder = 10;

    private EnemyHealth health;
    private Transform raiz;
    private Transform fill;
    private static Sprite cuadro;

    private void Awake()
    {
        health = GetComponentInParent<EnemyHealth>();
        if (cuadro == null) cuadro = CrearCuadro();

        raiz = new GameObject("BarraVida").transform;

        CrearBarra("Fondo", colorFondo);
        fill = CrearBarra("Vida", colorVida);
    }

    private Transform CrearBarra(string nombre, Color color)
    {
        Transform t = new GameObject(nombre).transform;
        t.SetParent(raiz, false);
        t.localScale = new Vector3(ancho, alto, 1f);

        SpriteRenderer sr = t.gameObject.AddComponent<SpriteRenderer>();
        sr.sprite = cuadro;
        sr.color = color;
        sr.sortingOrder = sortingOrder;
        return t;
    }

    private void LateUpdate()
    {
        if (health == null || fill == null) return;

        raiz.position = health.transform.position + offset;
        raiz.rotation = Quaternion.identity;

        float ratio = Mathf.Clamp01(health.Current / health.Data.maxHealth);
        fill.localScale = new Vector3(ancho * ratio, alto, 1f);

        Vector3 pos = fill.localPosition;
        pos.x = -ancho * 0.5f + ancho * ratio * 0.5f;
        fill.localPosition = pos;
    }

    private void OnDestroy()
    {
        if (raiz != null) Destroy(raiz.gameObject);
    }

    private static Sprite CrearCuadro()
    {
        Texture2D tex = new Texture2D(1, 1);
        tex.SetPixel(0, 0, Color.white);
        tex.Apply();
        return Sprite.Create(tex, new Rect(0f, 0f, 1f, 1f), new Vector2(0.5f, 0.5f), 1f);
    }
}
