using System;
using UnityEngine;
using UnityEngine.AI;

public class Enemy : MonoBehaviour
{
    [Header("NavMesh Waypoints")] 
    [SerializeField]
    private Transform[] waypoints;
    
    private NavMeshAgent _navMeshAgent;

    private Animator _animator;
    
    private void Awake()
    {
        _navMeshAgent = GetComponent<NavMeshAgent>();
        _animator = GetComponent<Animator>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _navMeshAgent.speed = 1.5f; 
        _animator.SetFloat("Speed",_navMeshAgent.speed);
        _navMeshAgent.SetDestination(waypoints[0].position);
    }

    // Update is called once per frame
    void Update()
    {
        if (!_navMeshAgent.pathPending)
        {
            
            Debug.Log("Distance left: " + _navMeshAgent.remainingDistance);
            
            if (_navMeshAgent.remainingDistance <=0.5f)
            {
                _animator.SetFloat("Speed",_navMeshAgent.speed*_navMeshAgent.remainingDistance);
            }
        }
    }
}
