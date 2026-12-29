using System;
using TMPro;
using UnityEngine;

public class UI_actions : MonoBehaviour
{
    [Header("UI panel and object references")]
    [SerializeField] 
    private GameObject gunPanel;
    [SerializeField]
    private GameObject currentGunChargerBullets;
    [SerializeField] 
    private GameObject totalGunBullets;

    private void Awake()
    {
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    /**
     * Enables the gun panel. When drawing a gun or picking one for the first time.
     */
    public void ToogleGunPanelVisibility(bool visible,Gun gunInfo)
    {
        currentGunChargerBullets.GetComponent<TextMeshProUGUI>().SetText(gunInfo.GetCurrentChargerBullets().ToString());
        totalGunBullets.GetComponent<TextMeshProUGUI>().SetText(gunInfo.GetBulletsInInventory().ToString());
        gunPanel.SetActive(visible);
    }

    public void DecreaseGunChargerBulletsNumber(Gun gunInfo)
    {
        Debug.Log(gunInfo.GetCurrentBullets() + "|" + gunInfo.GetCurrentChargerBullets() + "|" + gunInfo.GetGunChargertCapacity());
        currentGunChargerBullets.GetComponent<TextMeshProUGUI>().SetText(gunInfo.GetCurrentChargerBullets().ToString());
        totalGunBullets.GetComponent<TextMeshProUGUI>().SetText(gunInfo.GetBulletsInInventory().ToString());
    }
    
    
}
