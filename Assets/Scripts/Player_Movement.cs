using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;

[RequireComponent(typeof(CharacterController))]
public class Player_Movement : MonoBehaviour
{
    [Header("Speed options")]
    [SerializeField] 
    private float walkSpeed = 2.5f;
    [SerializeField]
    private float runSpeed = 5f;

    private float finalSpeed = 0f;
    
    [Header("Input actions references")]
    [SerializeField]
    private InputActionReference _walkReference;
    [SerializeField] 
    private InputActionReference _jumpReference;
    [SerializeField] 
    private InputActionReference _runReference;
    
    
    private CharacterController _characterController;

    private Animator _animator;

    private bool walkTriggered;

    private bool runTriggered;

    private void Awake()
    {
        _characterController = GetComponent<CharacterController>();
        _animator = GetComponent<Animator>();
    }

    private void OnEnable()
    {
        _walkReference.action.Enable();
        _jumpReference.action.Enable();
        _runReference.action.Enable();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Debug.Log("Incializado script de movimiento de jugador");
        
         // En esta sentencia estamos vinculando el evento started del conjunto de actions "Movement" al método "StartWalkActions".
         // Es decir, que cada vez que se desencadena el evento started del conjunto de actions "Movement", se llamará
         // al método "StartWalkActions".
        _walkReference.action.started += StartWalkActions;
        // En este caso, cuando se termine de pulsar la tecla, se llamará al método "StopMovementActions"
        _jumpReference.action.started += StartJumpAction;
        _runReference.action.started += StartRunningActions;

        _walkReference.action.canceled += StopWalkActions;
        _jumpReference.action.canceled += StopJumpActions;
        _runReference.action.canceled += StopRunningActions;
    }



    // Update is called once per frame
    void Update()
    {
        if (walkTriggered || runTriggered)
        {
            finalSpeed = walkTriggered ? walkSpeed : runSpeed;
            Vector3 movementPositionVector = _walkReference.action.ReadValue<Vector3>();
            changePlayerLookDirection(movementPositionVector);
            _characterController.SimpleMove(new Vector3(movementPositionVector.x*finalSpeed,0f,
                movementPositionVector.z*finalSpeed));
            
        }
        _animator.SetFloat("Speed",finalSpeed);
    }

    void StartWalkActions(InputAction.CallbackContext ctx)
    {
        walkTriggered = true;
    }

    void StopWalkActions(InputAction.CallbackContext ctx)
    {
        walkTriggered = false;
        finalSpeed = 0f;
    }

    void StartJumpAction(InputAction.CallbackContext ctx)
    {
    }
    private void StopJumpActions(InputAction.CallbackContext obj)
    {
        throw new NotImplementedException();
    }
    
    void StartRunningActions(InputAction.CallbackContext ctx)
    {
        runTriggered = true;
        walkTriggered = false;
    }

    void StopRunningActions(InputAction.CallbackContext ctx)
    {
        runTriggered = false;
        walkTriggered = true;
    }

    /**
     * Gira el personaje para que mire hacia donde se está moviendo.
     * @param movementDirecion - Me dice hacia donde me estoy moviendo.
     */
    private void changePlayerLookDirection(Vector3 movementDirection)
    {
        // Quaternion.LookRotation me dice qué rotación se tendría que aplicar para que el personaje mire hacia la dirección
        // que le hemos pasado. Asignamos esa rotación al componente transform.
        // Quaternion.RotateTowards nos hace esa rotación de manera más suave. Hay que pasarle la rotación actual, la objetivo y
        // la velocidad a la que queremos ir girando. Con Time.deltaTime hacemos que el tiempo para girar sea el mismo independiente
        // de los FPS a los que vaya el juego.
        this.transform.rotation = Quaternion.RotateTowards(transform.rotation.normalized,Quaternion.LookRotation(movementDirection),720f*Time.deltaTime);
    }
}
