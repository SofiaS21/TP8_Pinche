using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Pinche_Sturzenegger : MonoBehaviour
{
    public float rotationSpeed;
    
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space)){
            rotationSpeed = 2f;
        }
        if(Input.GetKeyUp(KeyCode.Space)){
                    rotationSpeed = 0f;
        }


        transform.Rotate(0,rotationSpeed,0);
    }

}
