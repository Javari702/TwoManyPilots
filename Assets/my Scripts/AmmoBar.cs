using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class AmmoBar : MonoBehaviour
{
    public TextMeshProUGUI ammoText;
    public int currentAmmo;
    public int maxAmmo = 150;


    void Start()
    {
        setMaxAmmo();
    }

    void Update()
    {
        ammoText.text = currentAmmo + " / " + maxAmmo;
    }

    public void setAmmo(int ammo)
    {
        currentAmmo -= ammo;
        if (currentAmmo > maxAmmo) currentAmmo = maxAmmo;
    }

    public void setMaxAmmo()
    {
        currentAmmo += maxAmmo;
        // Debug.Log(currentAmmo);
    }

    public int getCurrentAmmo()
    {
        return currentAmmo;
    }
}
