using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;

[RequireComponent(typeof(CharacterController))]
public class Player : MonoBehaviour
{
    [Header("Speed options")]
    [SerializeField] 
    private float walkSpeed = 2.5f;
    [SerializeField]
    private float runSpeed = 5f;
    [SerializeField] 
    private float crouchSpeed = 1.25f;

    private float _finalSpeed = 0f;
    
    [Header("Input actions references")]
    [SerializeField]
    private InputActionReference _walkReference;
    [SerializeField] 
    private InputActionReference _jumpReference;
    [SerializeField] 
    private InputActionReference _runReference;
    [SerializeField] 
    private InputActionReference _crouchReference;
    [SerializeField]
    private InputActionReference _aimReference;
    [SerializeField]
    private InputActionReference _shootReference;
    
    private CharacterController _characterController;

    private Animator _animator;

    private bool _walkTriggered;

    private bool _runTriggered;

    private bool _crouchTriggered;

    private bool _aimTriggered;

    private bool _shootTriggered;

    private Gun _gunInfo;

    private bool _drawedGun;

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
        _crouchReference.action.Enable();
        _aimReference.action.Enable();
        _shootReference.action.Enable();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Debug.Log("Incializado script de movimiento de jugador");
        
         // En esta sentencia estamos vinculando el evento started del conjunto de actions "Movement" al método "StartWalkActions".
         // Es decir, que cada vez que se desencadena el evento started del conjunto de actions "Movement", se llamará
         // al método "StartWalkActions".
        _walkReference.action.started += StartWalkActions;
        _walkReference.action.canceled += StopWalkActions;
        _jumpReference.action.started += StartJumpAction;
        _jumpReference.action.canceled += StopJumpActions;
        _runReference.action.started += StartRunningActions;
        _runReference.action.canceled += StopRunningActions;
        _crouchReference.action.started += StartCrouchingActions;
        _crouchReference.action.canceled += StopCrouchingActions;
        _aimReference.action.started += StartAimingActions;
        _aimReference.action.canceled += StopAimingActions;
        _shootReference.action.started += StartShootingActions;
        _shootReference.action.canceled += StopShootingActions;

    }

    // Update is called once per frame
    void Update()
    {
        calculateMovementAndAnimations();

        _animator.SetFloat("Speed",_finalSpeed);
        _animator.SetBool("Crouch",_crouchTriggered);
        _animator.SetBool("drawedGun",_drawedGun);
        _animator.SetBool("Aim",_aimTriggered);
        _animator.SetBool("Shoot",_shootTriggered);
        _finalSpeed = 0;
    }
    
    /**
     * 
     */
    void calculateMovementAndAnimations()
    {
        if (_walkTriggered)
        {
            if (_runTriggered)
            {
                _finalSpeed = _crouchTriggered ? runSpeed/2f : runSpeed;
            }

            else
            {
                _finalSpeed = _crouchTriggered ? crouchSpeed : walkSpeed;
            }
            
            Vector3 movementPositionVector = _walkReference.action.ReadValue<Vector3>();
            
            // Teniendo un máximo (Valor definido para _finalSpeed) dependiendo de lo que movamos el stick, iremos más o menos rápido.
            // Pásamos a positivo los valores negativos para poder comparar los valores.
            float movementXPosition = movementPositionVector.x < 0 ? movementPositionVector.x * -1 : movementPositionVector.x;
            float movementYPosition = movementPositionVector.y < 0 ? movementPositionVector.y * -1 : movementPositionVector.y;
            float movementZPosition = movementPositionVector.z < 0 ? movementPositionVector.z * -1 : movementPositionVector.z;
            _finalSpeed *= Math.Max(Math.Max(movementXPosition, movementYPosition), movementZPosition);
            
            //Debug.Log("Final Speed: " + _finalSpeed);
            changePlayerLookDirection(movementPositionVector);
            _characterController.SimpleMove(new Vector3(movementPositionVector.x*_finalSpeed,0f,
                movementPositionVector.z*_finalSpeed));
            
        }

    }

    void StartWalkActions(InputAction.CallbackContext ctx)
    {
        _walkTriggered = true;
    }

    void StopWalkActions(InputAction.CallbackContext ctx)
    {
        _walkTriggered = false;
        _finalSpeed = 0f;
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
        _runTriggered = true;
    }

    void StopRunningActions(InputAction.CallbackContext ctx)
    {
        _runTriggered = false;
        _walkTriggered = true;
    }
    
    void StartCrouchingActions(InputAction.CallbackContext obj)
    {
        Debug.Log("AGÁCHATE");
        _crouchTriggered = !_crouchTriggered;

    }
    
    void StopCrouchingActions(InputAction.CallbackContext obj)
    {
        //_crouchTriggered = false;
    }
    
    void StartAimingActions(InputAction.CallbackContext obj)
    {
        _aimTriggered = true;
    }

    void StopAimingActions(InputAction.CallbackContext obj)
    {
        _aimTriggered = false;
    }
    
    void StartShootingActions(InputAction.CallbackContext obj)
    {
        _shootTriggered = _aimTriggered;
    }
    
    void StopShootingActions(InputAction.CallbackContext obj)
    {
        _shootTriggered = false;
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
        transform.rotation = Quaternion.RotateTowards(transform.rotation.normalized,Quaternion.LookRotation(movementDirection),720f*Time.deltaTime);
    }

    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if (hit.gameObject.CompareTag("Gun"))
        {
            Debug.Log("El jugador ha conseguido el arma.");
            _gunInfo = hit.gameObject.GetComponent<Gun>();
            Debug.Log("Info de arma obtenida: Capacidad del cargador: " + _gunInfo.GetGunChargertCapacity() + "/n Balas totales: " + _gunInfo.GetCurrentBullets());
            hit.gameObject.gameObject.SetActive(false);
            _drawedGun = true;
        }
    }
}
