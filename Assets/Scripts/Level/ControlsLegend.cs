using TMPro;
using UnityEngine;

public class ControlsLegend : MonoBehaviour
{
    [SerializeField] private TMP_Text text;

    private void Awake()
    {
        if (text == null) text = GetComponent<TMP_Text>();
        if (text == null) return;

        text.text =
            "CONTROLES\n" +
            "Mover: WASD / Flechas\n" +
            "Apuntar: Mouse\n" +
            "Disparar: Click Izq\n" +
            "Dash: Espacio / Click Der\n" +
            "Golpe: F / V / Click Central\n" +
            "Cambiar arma: 1-5 / Rueda\n" +
            "Reiniciar: R\n" +
            "Pausa: Esc";
    }
}
