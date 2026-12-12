using UnityEngine;

public class Obstacledestroy : MonoBehaviour
{
   void OnTriggerEnter(Collider other)
   {
     Destroy(other.gameObject);


    }
}
