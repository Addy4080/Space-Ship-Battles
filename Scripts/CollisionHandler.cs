
using Unity.Mathematics;
using UnityEngine;

public class CollisionHandler : MonoBehaviour
{
   
    [SerializeField] GameObject distroyedParticle;
    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("Hit " + other.name);

        Instantiate(distroyedParticle, transform.position, Quaternion.identity);

        Debug.Log("hello there");
        Destroy(this.gameObject);
    } 

}
