using UnityEngine;

public class followingHero : MonoBehaviour
{
    public Transform hero;
    public float smoothSpeed = 0.125f;
    public float speed = 2f;
    //public GameObject hero;

    void Update()
    {
        //if (hero != null)
        //{
          // Vector3 targetPosition = new Vector3(hero.position.x, hero.position.y, transform.position.z);
          // transform.position = Vector3.Lerp(transform.position, targetPosition, speed * Time.deltaTime);
        //}
        Vector3 newCameraPosition = new Vector3(hero.position.x, transform.position.y, transform.position.z);
        transform.position = Vector3.Lerp (transform.position, newCameraPosition, speed * smoothSpeed);
    }
    
}

