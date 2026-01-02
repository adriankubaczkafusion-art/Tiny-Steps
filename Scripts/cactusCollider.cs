using UnityEngine;

public class KolizjaKakrusa : MonoBehaviour
{
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.name == "Girl")
        {
            collision.gameObject.GetComponent<Animator>().SetTrigger("fail");
        }
    }

    // Update is called once per frame

}
