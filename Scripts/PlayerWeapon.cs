using System;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerWeapon : MonoBehaviour
{
    [SerializeField] GameObject[] lasers;
    [SerializeField] RectTransform crosshair;
    [SerializeField] Transform targetPoint;
    [SerializeField] float targetDistance;
    bool isfiring = false;

    void Start()
    {
        Cursor.visible = false;
    }

    private void Update()
    {
        ProcessFiring();
        MoveCrosshair();
        MoveTargetPont();
        AimLasers();
    }


    public void OnFire(InputValue value)
    {
        isfiring = value.isPressed;
        
    }

    void ProcessFiring()
    {
        foreach (GameObject laser in lasers)
        {

            var emmissionModule = laser.GetComponent<ParticleSystem>().emission;
            emmissionModule.enabled = isfiring;
    
        }
    }
    void MoveCrosshair()
    {
        crosshair.position = Input.mousePosition;
    }
    private void MoveTargetPont()
    {
        Vector3 targetPointPosition = new Vector3(Input.mousePosition.x, Input.mousePosition.y, targetDistance);
        targetPoint.position = Camera.main.ScreenToWorldPoint(targetPointPosition);
    }

    void AimLasers()
    {
        foreach (GameObject laser in lasers)
        {
            Vector3 fireDirection = targetPoint.transform.position - this.transform.position;
            Quaternion rotationToTarget = Quaternion.LookRotation(fireDirection);
            laser.transform.rotation = rotationToTarget;
        }
       
    }
}
  
