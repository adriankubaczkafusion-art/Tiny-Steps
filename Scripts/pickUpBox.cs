using UnityEngine;

public class pickUpBox : MonoBehaviour
{
    Counter counterController;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        counterController = GameObject.Find("Manager").GetComponent<Counter>();
        if (counterController == null)
        {
            Debug.LogError("CounterController not found on Manager object.");
        }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.name == "Girl")
        {
            Destroy(this.gameObject);
            counterController.IncrementBoxCount();

        }
    }
}
