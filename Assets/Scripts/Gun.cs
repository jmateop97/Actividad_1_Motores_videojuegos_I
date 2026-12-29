using System;
using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public class Gun : MonoBehaviour
{
    
    [SerializeField] 
    private int gunChargerCapacity;
    [SerializeField] 
    private int currentBullets;
    [SerializeField] 
    private int currentChargerBullets;
    private int _bulletsInInventory;

    private void Awake()
    {
        if (currentBullets > 0)
        {
            _bulletsInInventory = currentBullets -  currentChargerBullets;
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
    }

    private void OnCollisionEnter(Collision collision)
    {
        //Debug.Log("El componente " + collision.gameObject.name + "ha chocado con el arma.");
    }

    public int GetGunChargertCapacity()
    {
        return gunChargerCapacity;
    }
    
    public int GetCurrentBullets()
    {
        return currentBullets;
    }  
    
    public int GetCurrentChargerBullets()
    {
        return currentChargerBullets;
    }

    public void SetCurrentChargerBullets(bool reload)
    {
        if (reload)
        {
            Reload();
        }
        else
        {
            currentChargerBullets -= 1;
            currentBullets -= 1;
        }
         
    }

    private void Reload()
    {
        currentChargerBullets = gunChargerCapacity > currentBullets ? currentBullets : gunChargerCapacity;
        currentBullets = currentBullets - 1 < 0 ? 0 : currentBullets;
        _bulletsInInventory = _bulletsInInventory - gunChargerCapacity <= 0
            ? 0 
            : _bulletsInInventory - gunChargerCapacity;
    }
    
    public void SetCurrentBullets()
    {
        currentBullets -= 1;
    }

    public int GetBulletsInInventory()
    {
        return _bulletsInInventory;
    }

    /**
     * Only called when you find bullets for a weapon
     */
    public void SetBulletsInInventory(int value)
    {
        _bulletsInInventory = value;
        currentBullets+= value;
    }
}
