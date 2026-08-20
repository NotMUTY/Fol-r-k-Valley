
using System;
using System.Reflection.Metadata;
using System.Runtime.InteropServices;
using TMPro;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class CharControl : MonoBehaviour
{

    [Header("Global")]
    Rigidbody Rigidbody;
    CharacterController CharacterController;
    CharData cd;

    Vector3 TpPos;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
        FindActions();
        Rigidbody = GetComponent<Rigidbody>();
        CharacterController = GetComponent<CharacterController>();
        TpPos = transform.position;
        cd = GetComponent<CharData>();
    }

    [Header("Pause Menu")]

    bool isPaused;

    [SerializeField]
        Canvas PauseUI, GameUI;
    [SerializeField]
        TMP_InputField SensInput;
    
    InputAction iaPause;

    float storedSensivity = 0, storedSpeed = 0;
    // Update is called once per frame
    void Update()
    {
        
        HandlePausing();        

        HandleLooking();

        HandleMovement();

    }

    void HandlePausing()
    {
        if (iaPause.WasPressedThisFrame())
        {
            if (!isPaused){
                storedSensivity = Sensivity;
                storedSpeed = Speed;
                Sensivity = 0;
                GameUI.enabled = false;
                PauseUI.enabled = true;
                Cursor.visible = true;
                Cursor.lockState = CursorLockMode.None;
                SensInput.text = storedSensivity.ToString();
                isPaused = true;
            }
            else
            {
                isPaused = false;
        
                if (float.TryParse(SensInput.text, out float parsedSens))
                {
                    Sensivity = parsedSens;
                }
                else
                {
                    Sensivity = storedSensivity; // Geçersiz metin girildiyse eski değere dön
                }

                Speed = storedSpeed;
        
                GameUI.enabled = true;
                PauseUI.enabled = false;
        
                Cursor.visible = false;
                Cursor.lockState = CursorLockMode.Locked;


            }
        }
    }

    void LateUpdate()
    {
        Camera.rotation = Quaternion.Euler(CamX, CamY, 0);
        
    }

    InputAction iaTp;
    void FindActions()
    {
        iaPause = InputSystem.actions.FindAction("Pause");
        iaMovement = InputSystem.actions.FindAction("Move");
        iaLook = InputSystem.actions.FindAction("Look");
        iaTp = InputSystem.actions.FindAction("Tp");
    }


    [Header("Camera")]
    InputAction iaLook;
    
    [SerializeField]
        Transform Camera;
    [SerializeField]
        float Sensivity;

    float CamY;
    float CamX;

    void HandleLooking()
    {
        
        Vector2 Look = iaLook.ReadValue<Vector2>();
        CamX += -Look.y * Time.deltaTime * Sensivity;
        CamY += Look.x * Time.deltaTime * Sensivity;

        // Kameranın kafasının geriye takla atmasını engellemek için sınırlama
        CamX = Mathf.Clamp(CamX, -80f, 80f);

        transform.rotation = Quaternion.Euler(0, CamY, 0);
    }

    [Header("Movement")]
    
    InputAction iaMovement;
    [SerializeField]
        public float Speed;
    [SerializeField]
        Transform Foot; 

    float GravityForce = 0;
    Vector3 MoveV3 = Vector3.zero;
    void HandleMovement()
    {
        
        Vector2 Move = iaMovement.ReadValue<Vector2>();

        if (!CharacterController.isGrounded)
        {
            GravityForce += -9.81f * Time.deltaTime;
        }
        else
        {
            GravityForce = -1f;
        }

        if (iaTp.WasPressedThisFrame() && cd.canTp)
        {
            CharacterController.enabled = false;
            transform.position = TpPos;
            CharacterController.enabled = true;
        }

        MoveV3 =  Move.x * Speed * Time.deltaTime * transform.right +  Move.y * Speed * Time.deltaTime * transform.forward + GravityForce * Time.deltaTime * transform.up;
        CharacterController.Move(MoveV3);

    }  

}
