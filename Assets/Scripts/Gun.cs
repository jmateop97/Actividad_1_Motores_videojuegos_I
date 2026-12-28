using System;
using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public class Gun : MonoBehaviour
{
    
    [SerializeField] 
    private short gunChargerCapacity;
    [SerializeField] 
    private short currentBullets;
    [SerializeField] 
    private int currentChargerBullets;
    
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

    public short GetGunChargertCapacity()
    {
        return gunChargerCapacity;
    }
    
    public short GetCurrentBullets()
    {
        return currentBullets;
    }
    
    public int GetCurrentChargerBullets()
    {
        return currentChargerBullets;
    }

    public void SetCurrentChargerBullets()
    {
        currentChargerBullets -= 1;
    }
}
