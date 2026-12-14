using UnityEngine;
using UnityEngine.InputSystem;


public class Player_Movement : MonoBehaviour
{
    [SerializeField] 
    private float speed = 5f;
    
    private PlayerInput _customInputActions;

    private CharacterController _characterController;

    private bool walkTriggered;

    private bool runTriggered;

    private void Awake()
    {
        _customInputActions = GetComponent<PlayerInput>();
        _characterController = GetComponent<CharacterController>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Debug.Log("Incializado script de movimiento de jugador");
        
         // En esta sentencia estamos vinculando el evento started del conjunto de actions "Movement" al método "StartWalkActions".
         // Es decir, que cada vez que se desencadena el evento started del conjunto de actions "Movement", se llamará
         // al método "StartWalkActions".
        _customInputActions.actions["Walk"].started += StartWalkActions;
        // En este caso, cuando se termine de pulsar la tecla, se llamará al método "StopMovementActions"
        _customInputActions.actions["Walk"].canceled += StopWalkActions;
        _customInputActions.actions["Jump"].started += StartJumpAction;
        _customInputActions.actions["Run"].started += StartRunningActions;
        _customInputActions.actions["Run"].canceled += StopRunningActions;
    }

    // Update is called once per frame
    void Update()
    {
        if (walkTriggered)
        {
            Vector3 movementPositionVector = _customInputActions.actions["Walk"].ReadValue<Vector3>();
            Debug.Log("Moviendo personaje");
            _characterController.SimpleMove(new Vector3(movementPositionVector.x*speed, movementPositionVector.y*speed,
                movementPositionVector.z*speed));
        }
        // ------Forma mas incial de comprobar que el evento se ha disparado.-----------
        // if (customInputActions.actions["Jump"].triggered) 
        // {
        //    Debug.Log("Pulsada algunas de las teclas del conjunto de acciones de Jump"); 
        // }
        //
        // if (customInputActions.actions["Movement"].triggered)
        // {
        //     Debug.Log("Pulsada algunas de las teclas del conjunto de acciones de Movement");
        // }
        // ------------------------------------------------------------------
    }

    void StartWalkActions(InputAction.CallbackContext ctx)
    {

        walkTriggered = true;
    }

    void StopWalkActions(InputAction.CallbackContext ctx)
    {
        Debug.Log("Paro de moverme");
        walkTriggered = false;
    }

    void StartJumpAction(InputAction.CallbackContext ctx)
    {
        Debug.Log("Saltando");
    }
    
    void StartRunningActions(InputAction.CallbackContext ctx)
    {
        Debug.Log("CORRE!!!");
    }

    void StopRunningActions(InputAction.CallbackContext ctx)
    {
        Debug.Log("Paro de correr");
    }
}
