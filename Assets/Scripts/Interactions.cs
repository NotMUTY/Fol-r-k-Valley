using System;
using System.Security.Cryptography;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class Interactions : MonoBehaviour
{

    [SerializeField]
        TMP_Text ForkCount;

    [SerializeField]
        CharControl charControl;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    InputAction iaSingleAttack;
    void Start()
    {
        iaAttack = InputSystem.actions.FindAction("Attack");
        ForkCount.text = cd.ForkCount.ToString();
        iaSingleAttack = InputSystem.actions.FindAction("Aim");
    }

    // Update is called once per frame
    void Update()
    {
        HandleInput();
    }

    [Header("Collecting")]
    InputAction iaAttack;
    [SerializeField]
        Transform Camera;

    [SerializeField]
        float Distance = 2.5f;

    RaycastHit raycastHit;
    [SerializeField]
        CharData cd;

    [SerializeField]
        GameObject[] particles;

    int usedIndex = 0;
    

    void HandleInput()
    {
        

        if ((iaAttack.WasPressedThisFrame() && !cd.isUpgraded) || (iaAttack.IsPressed() && cd.isUpgraded))
        {
            
            Physics.Raycast(Camera.transform.position, Camera.transform.forward, out raycastHit, Distance);

            if (raycastHit.collider.CompareTag("Fork"))
            {
                cd.ForkCount += 1;
                particles[usedIndex].transform.position = raycastHit.point;
                particles[usedIndex].GetComponent<ParticleSystem>().Play();
                usedIndex++;
                if (usedIndex > 4) usedIndex = 0;
                Destroy(raycastHit.collider.gameObject, 0);
            }
            if (raycastHit.collider.CompareTag("HoldUp"))
            {
                if (cd.ForkCount < 20) return;
                cd.ForkCount -= 20;
                cd.isUpgraded = true;
            }
            if (raycastHit.collider.CompareTag("DistanceUp"))
            {
                if (cd.ForkCount < 5) return;
                cd.ForkCount -= 5;
                Distance += 0.1f;
            }
            if (raycastHit.collider.CompareTag("SpeedUp"))
            {
                if (cd.ForkCount < 5) return;
                cd.ForkCount -= 5;
                charControl.Speed += 0.1f;
            }
            if (raycastHit.collider.CompareTag("TpUp"))
            {
                if (cd.ForkCount < 100) return;
                cd.ForkCount -= 100;
                cd.canTp = true;
            }
            ForkCount.text = cd.ForkCount.ToString();
        }
        
        if (iaSingleAttack.WasPressedThisFrame())
        {
            Physics.Raycast(Camera.transform.position, Camera.transform.forward, out raycastHit, Distance);

            if (raycastHit.collider.CompareTag("HoldUp"))
            {
                if (cd.ForkCount < 20) return;
                cd.ForkCount -= 20;
                cd.isUpgraded = true;
            }
            if (raycastHit.collider.CompareTag("DistanceUp"))
            {
                if (cd.ForkCount < 5) return;
                cd.ForkCount -= 5;
                Distance += 0.1f;
            }
            if (raycastHit.collider.CompareTag("SpeedUp"))
            {
                if (cd.ForkCount < 5) return;
                cd.ForkCount -= 5;
                charControl.Speed += 0.1f;
            }
            if (raycastHit.collider.CompareTag("TpUp"))
            {
                if (cd.ForkCount < 100) return;
                cd.ForkCount -= 100;
                cd.canTp = true;
            }
            ForkCount.text = cd.ForkCount.ToString();
        }
    }
}
