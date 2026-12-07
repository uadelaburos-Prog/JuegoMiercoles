using System.Collections.Generic;
using UnityEngine;

public class WeaponHolder : MonoBehaviour
{
    [SerializeField] private List<WeaponData> loadout = new List<WeaponData>();
    [SerializeField] private Transform firePoint;
    [SerializeField] private PlayerAmmoHUD ammoHUD;
    [SerializeField] private SpriteRenderer weaponRenderer;

    private List<int> ammo;
    private List<float> nextFireTime;
    private int current;
    private Camera cam;
    private PlayerController movement;

    public int Count => loadout.Count;
    public int CurrentIndex => current;
    public WeaponData GetData(int i) 
    {
        return (i >= 0 && i < loadout.Count) ? loadout[i] : null; 
    }
    public int GetAmmo(int i) 
    { 
        return (i >= 0 && i < ammo.Count) ? ammo[i] : 0; 
    }

    public bool IsReloading { get; set; }

    public void Refill(int i)
    {
        ammo[i] = loadout[i].maxAmmo;
        if(i == current) RefreshHUD();
    }

    public bool HasAnyAmmo
    {
        get
        {
            for (int i = 0; i < ammo.Count; i++) if (ammo[i] > 0) return true;
            return false;
        }
    }

    private void Awake()
    {
        cam = Camera.main;
        movement = GetComponent<PlayerController>();
        if (firePoint == null) firePoint = transform;

        ammo = new List<int>();
        nextFireTime = new List<float>();
        for (int i = 0; i < loadout.Count; i++)
        {
            ammo?.Add(loadout[i].maxAmmo);
            nextFireTime.Add(0f);
        }
    }

    public bool HasWeapon(WeaponData data)
    {
        return data != null && loadout.Contains(data);
    }

    public bool AddWeapon(WeaponData data)
    {
        if (data == null) return false;
        int index = loadout.IndexOf(data);

        if (index >= 0)
        {
            if (ammo[index] >= data.maxAmmo) return false;
            Refill(index);
            return true;
        }

        loadout.Add(data);
        ammo.Add(data.maxAmmo);
        nextFireTime.Add(0f);
        current = loadout.Count - 1;
        IsReloading = false;
        RefreshHUD();
        return true;
    }

    private void Start()
    {
        RefreshHUD();
    }

    private void Update()
    {
        if (Time.timeScale == 0f || loadout.Count == 0) return;

        HandleSwitch();
        if (Input.GetMouseButton(0)) TryFire();
    }

    private void HandleSwitch()
    {
        int previous = current;

        for (int i = 0; i < loadout.Count && i < 9; i++)
            if (Input.GetKeyDown(KeyCode.Alpha1 + i)) current = i;

        float scroll = Input.mouseScrollDelta.y;
        if (scroll > 0f) current = (current + 1) % loadout.Count;
        else if (scroll < 0f) current = (current - 1 + loadout.Count) % loadout.Count;

        if (current != previous)
            RefreshHUD();
    }

    private Vector2 AimDirection()
    {
        Vector3 mouse = cam.ScreenToWorldPoint(Input.mousePosition);
        return ((Vector2)mouse - (Vector2)firePoint.position).normalized;
    }

    private void TryFire()
    {
        WeaponData w = loadout[current];
        if (IsReloading ||ammo[current] <= 0 || Time.time < nextFireTime[current]) return;

        ammo[current]--;
        nextFireTime[current] = Time.time + w.cooldown;

        Vector2 dir = AimDirection();
        w.fireBehaviour.Fire(w, firePoint.position, dir, gameObject);

        if (w.recoil > 0f && movement != null) movement.Nudge(-dir * w.recoil);

        RefreshHUD();
    }

    private void RefreshHUD()
    {
        if (loadout.Count == 0)
        {
            if (weaponRenderer != null) weaponRenderer.sprite = null;
            if (ammoHUD != null) ammoHUD.UpdateAmmo(0, 0);
            return;
        }

        if (weaponRenderer != null)
        {
            weaponRenderer.sprite = loadout[current].sprite;
            weaponRenderer.color = loadout[current].color;
        }

        if (ammoHUD == null) return;
        ammoHUD.UpdateAmmo(ammo[current], loadout[current].maxAmmo);
    }
}