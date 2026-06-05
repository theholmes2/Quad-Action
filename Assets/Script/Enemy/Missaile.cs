using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Missaile : MonoBehaviour
{
    
    void Update()
    {
        transform.Rotate(Vector3.right*30*Time.deltaTime);
    }
}
