
using System.Net;
using TMPro;
using UnityEngine;

public class LevelHUD : MonoBehaviour
{
    [SerializeField] private WeaponHolder weapons;
    [SerializeField] private TMP_Text weaponNameText;
    [SerializeField] private TMP_Text enemiesText;
    [SerializeField] private float escalaPulso = 1.35f;
    [SerializeField] private float duracionPulso = 0.18f;

    private int indiceAnterior = -1;
    private float pulso;

    private void Update()
    {
        if (weapons == null || weaponNameText == null || weapons.Count == 0)
            return;
        if (enemiesText != null)
            enemiesText.text = $"Enemigos: {EnemyHealth.Alive.Count}";

        WeaponData weapon = weapons?.GetData(weapons.CurrentIndex);
        weaponNameText.text = $"[{weapons?.CurrentIndex + 1}] {weapon?.displayName}";
        if(weapon != null)
        {
            weaponNameText.color = weapon.color;
        }

        if (weapons.CurrentIndex != indiceAnterior)
        {
            indiceAnterior = weapons.CurrentIndex;
            pulso = duracionPulso;
        }

        if (pulso > 0f)
        {
            pulso -= Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(pulso / duracionPulso);
            weaponNameText.transform.localScale = Vector3.one * Mathf.Lerp(1f, escalaPulso, t);
        }
        else
        {
            weaponNameText.transform.localScale = Vector3.one;
        }
    }
}
