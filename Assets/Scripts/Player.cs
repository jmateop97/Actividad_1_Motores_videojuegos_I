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
    [SerializeField] 
    private InputActionReference _meleeReference;
    [SerializeField] 
    private InputActionReference _drawGunReference;
    [SerializeField] 
    private InputActionReference _lookReference;
    [SerializeField]
    private InputActionReference _reloadReference;

    private UI_actions _uiActions;
    
    private CharacterController _characterController;

    private Animator _animator;

    private bool _walkTriggered;

    private bool _runTriggered;

    private bool _crouchTriggered;

    private bool _aimTriggered;

    private bool _shootTriggered;

    private Gun _gunInfo;

    private bool _drawedGun;

    private bool _aimingBackwards;
    
    private bool _meleeTriggered;
    
    private bool lookTriggered;
    
    private bool _reloadTriggered;

    private void Awake()
    {
        _characterController = GetComponent<CharacterController>();
        _animator = GetComponent<Animator>();
        _uiActions = GameObject.FindWithTag("UI").GetComponent<UI_actions>();
        Debug.Log("Gráfica en uso: " + SystemInfo.graphicsDeviceName);
    }

    private void OnEnable()
    {
        _walkReference.action.Enable();
        _jumpReference.action.Enable();
        _runReference.action.Enable();
        _crouchReference.action.Enable();
        _aimReference.action.Enable();
        _shootReference.action.Enable();
        _meleeReference.action.Enable();
        _drawGunReference.action.Enable();
        _reloadReference.action.Enable();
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
        _meleeReference.action.started += StartMeleeActions;
        _meleeReference.action.canceled += StopMeleeActions;
        _drawGunReference.action.started += StartDrawingGunActions;
        _drawGunReference.action.canceled += StopDrawingGunActions;
        _lookReference.action.started += StartLookingActions;
        _lookReference.action.canceled += StopLookingActions;
        _reloadReference.action.started += StartReloadingActions;
        _reloadReference.action.canceled += StopReloadingActions;


    }




    // Update is called once per frame
    void Update()
    {
        if (!_animator.GetCurrentAnimatorStateInfo(0).IsTag("MeleeAttack"))
        {
            CalculateMovementAndAnimations();
            //Debug.Log("FINAL SPEED IS: " + _finalSpeed);
            _animator.SetFloat("Speed",_finalSpeed);
            _animator.SetBool("Crouch",_crouchTriggered);
            _animator.SetBool("drawedGun",_drawedGun);
            _animator.SetBool("Aim",_aimTriggered);
            _animator.SetBool("Shoot",_shootTriggered);
            _animator.SetBool("aimingBackwards",_aimingBackwards);
            _animator.SetBool("Reload",_reloadTriggered);
        }
        _animator.SetBool("Melee",_meleeTriggered);
        _finalSpeed = 0;
    }

    /**
     * 
     */
    private void CalculateMovementAndAnimations()
    {
        if (_walkTriggered)
        {
            Vector3 movementPositionVector = _walkReference.action.ReadValue<Vector3>();
            // Teniendo un máximo (Valor definido para _finalSpeed) dependiendo de lo que movamos el stick, iremos más o menos rápido.
            // Pásamos a positivo los valores negativos para poder comparar los valores.
            float movementXPosition = movementPositionVector.x < 0 ? movementPositionVector.x * -1 : movementPositionVector.x;
            float movementYPosition = movementPositionVector.y < 0 ? movementPositionVector.y * -1 : movementPositionVector.y;
            float movementZPosition = movementPositionVector.z < 0 ? movementPositionVector.z * -1 : movementPositionVector.z;
            _aimingBackwards = false;   
            _finalSpeed = walkSpeed * Math.Max(Math.Max(movementXPosition, movementYPosition), movementZPosition);
            if (_crouchTriggered)
            {
                _finalSpeed = crouchSpeed * Math.Max(Math.Max(movementXPosition, movementYPosition), movementZPosition);
                _aimingBackwards = false;
                _finalSpeed = _aimTriggered?0f:_finalSpeed;
            }
            
            else if (_runTriggered)
            {
                if (_aimingBackwards)
                {
                    _finalSpeed = walkSpeed * Math.Max(Math.Max(movementXPosition, movementYPosition), movementZPosition);
                }
                else
                {
                    _finalSpeed = _crouchTriggered ? runSpeed/2f : runSpeed;
                }
            }

            
            //Debug.Log("Final Speed: " + _finalSpeed);
                _characterController.SimpleMove(new Vector3(movementPositionVector.x*_finalSpeed,0f,
                    movementPositionVector.z*_finalSpeed));

            ChangePlayerLookDirection(movementPositionVector,false);
        }
        else
        {
            if (lookTriggered)
            {
                Vector2 rotationPositionVector = _lookReference.action.ReadValue<Vector2>();
                ChangePlayerLookDirection(new Vector3(rotationPositionVector.x,0f,rotationPositionVector.y),true);
            }
        }

    }

    private void StartWalkActions(InputAction.CallbackContext ctx)
    {
        _walkTriggered = true;
    }

    private void StopWalkActions(InputAction.CallbackContext ctx)
    {
        _walkTriggered = false;
        _finalSpeed = 0f;
    }

    private void StartJumpAction(InputAction.CallbackContext ctx)
    {
    }
    private void StopJumpActions(InputAction.CallbackContext obj)
    {
        throw new NotImplementedException();
    }
    
    private void StartRunningActions(InputAction.CallbackContext ctx)
    {
        _runTriggered = !_aimTriggered;
    }

    private void StopRunningActions(InputAction.CallbackContext ctx)
    {
        _runTriggered = false;
        _walkTriggered = true;
    }
    
    private void StartCrouchingActions(InputAction.CallbackContext obj)
    {
        Debug.Log("AGÁCHATE");
        _crouchTriggered = !_crouchTriggered;

    }
    
    private void StopCrouchingActions(InputAction.CallbackContext obj)
    {
        //_crouchTriggered = false;
    }
    
    private void StartAimingActions(InputAction.CallbackContext obj)
    {
        if (_gunInfo != null)
        {
            if (_crouchTriggered)
            {
                _aimTriggered = _finalSpeed == 0f && _drawedGun;
            }
            else if (!_runTriggered)
            {
                _aimTriggered = _drawedGun;
            }
        }

    }

    private void StopAimingActions(InputAction.CallbackContext obj)
    {
        _aimTriggered = false;
    }
    
    private void StartShootingActions(InputAction.CallbackContext obj)
    {
        bool emptyCharger = _gunInfo.GetCurrentChargerBullets() == 0;
        bool gunHasAmmo = _gunInfo.GetCurrentBullets()>0;
        _shootTriggered = _aimTriggered && !emptyCharger && gunHasAmmo;
        if (_shootTriggered)
        {
            _gunInfo.SetCurrentChargerBullets(false);
            _uiActions.DecreaseGunChargerBulletsNumber(_gunInfo);
        }
        else if (_aimTriggered && emptyCharger && gunHasAmmo)
        {
            _reloadTriggered = true;
        }
        else
        {
            Debug.Log("No me quedan balas.");
        }

    }
    
    private void StopShootingActions(InputAction.CallbackContext obj)
    {
        _shootTriggered = false;
    }
    
    private void StartMeleeActions(InputAction.CallbackContext obj)
    {
        _meleeTriggered = true;
        Debug.Log("Atacando");
    }

    private void StopMeleeActions(InputAction.CallbackContext obj)
    {
        _meleeTriggered = false;
    }
    
    private void StartDrawingGunActions(InputAction.CallbackContext obj)
    {
        _drawedGun = _gunInfo != null && !_drawedGun;
        Debug.Log(_drawedGun?"Desenfundada arma":"Enfundo arma");
        _uiActions.ToogleGunPanelVisibility(_drawedGun,_gunInfo);

    }
    private void StopDrawingGunActions(InputAction.CallbackContext obj)
    {
    }
    
    private void StartLookingActions(InputAction.CallbackContext obj)
   {
       lookTriggered = _aimTriggered;
      // Debug.Log(lookTriggered?"ROTANDO EN APUNTADO":"");

   }

    void StopLookingActions(InputAction.CallbackContext obj)
    {
        lookTriggered = false;
       // Debug.Log("YA NO ROTO EN APUNTADO");
    }
    
    private void StartReloadingActions(InputAction.CallbackContext obj)
    {
        _reloadTriggered = _gunInfo != null;
    }

    private void StopReloadingActions(InputAction.CallbackContext obj)
    {
        _reloadTriggered = false;
    }

    /**
     * Gira el personaje para que mire hacia donde se está moviendo.
     * @param movementDirecion - Me dice hacia donde me estoy moviendo.
     */
    private void ChangePlayerLookDirection(Vector3 movementDirection, bool aiming)
    {
        // Quaternion.LookRotation me dice qué rotación se tendría que aplicar para que el personaje mire hacia la dirección
        // que le hemos pasado. Asignamos esa rotación al componente transform.
        // Quaternion.RotateTowards nos hace esa rotación de manera más suave. Hay que pasarle la rotación actual, la objetivo y
        // la velocidad a la que queremos ir girando. Con Time.deltaTime hacemos que el tiempo para girar sea el mismo independiente
        // de los FPS a los que vaya el juego.
        transform.rotation = Quaternion.RotateTowards(transform.rotation.normalized,
            Quaternion.LookRotation(movementDirection),aiming?180f*Time.deltaTime:720f*Time.deltaTime);
    }

    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if (!hit.gameObject.CompareTag("Gun")) return;
        Debug.Log("El jugador ha conseguido el arma.");
        _gunInfo = hit.gameObject.GetComponent<Gun>();
        hit.gameObject.gameObject.SetActive(false);
        _drawedGun = true;
        _uiActions.ToogleGunPanelVisibility(_drawedGun,_gunInfo);
    }

    public void ReloadGun()
    {
        _gunInfo.SetCurrentChargerBullets(true);
        _uiActions.DecreaseGunChargerBulletsNumber(_gunInfo);
        _reloadTriggered = false;
    }
}
