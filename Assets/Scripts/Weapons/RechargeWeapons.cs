using System.Collections;
using UnityEngine;

public class RechargeWeapons : MonoBehaviour
{
    [SerializeField] private float reloadTime = 1.5f;
    [SerializeField] private KeyCode reloadKey = KeyCode.Q;

    private WeaponHolder holder;

    private void Awake()
    {
        holder = GetComponent<WeaponHolder>();
    }

    private void Update()
    {
        if(Time.timeScale == 0f || holder.IsReloading || holder.Count == 0) return;

        int i = holder.CurrentIndex;
        bool full = holder.GetAmmo(i) >= holder.GetData(i).maxAmmo;

        if (Input.GetKeyDown(reloadKey) && !full)
            StartCoroutine(Reload(i));
    }

    private IEnumerator Reload(int index)
    {
        holder.IsReloading = true;
        yield return new WaitForSeconds(reloadTime);

        if (holder.CurrentIndex == index)
            holder.Refill(index);

        holder.IsReloading = false;
    }
}
