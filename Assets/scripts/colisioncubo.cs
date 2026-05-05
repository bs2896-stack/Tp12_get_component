using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class colisioncubo : MonoBehaviour
{
    cubescript cubeData;
    

    // Update is called once per frame
    void OnCollisionEnter(Collision col)
    {
        Debug.Log("Hubo colision");
        cubeData = col.gameObject.GetComponent <cubescript>();
        Debug.Log("Nombre del otro objeto: " + cubeData.objectName);
    }
}
