using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CajaCollosionDetection : MonoBehaviour
{
    public CajaMovement cajamovementScript;

    void Start()
    {
        cajamovementScript = GetComponent<CajaMovement>();
    }

    void Update()
    {

    }
    
    void OnCollisionEnter(Collision col)
    {
    {
        if (col.gameObject.CompareTag("piso"))
        {
            cajamovementScript.MoveBoxToRandomPosition();
        }
    }
    }
}
