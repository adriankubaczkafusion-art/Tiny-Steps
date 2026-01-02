using UnityEngine;
using UnityEngine.UI;
public class Counter : MonoBehaviour
{
    int numberOfBoxes;
    public Text counterView;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ResetCounter();
    }
    public void IncrementBoxCount()
    {
        numberOfBoxes++;
        Debug.Log("Boxes collected: " + numberOfBoxes);
        counterView.text = numberOfBoxes.ToString();
        // CounterView = GetComponent<Text>();
        // CounterView.text = "Boxes: " + numberOfBoxes.ToString();
    }
    public void ResetCounter()
    {
        numberOfBoxes = 0;
        counterView.text = numberOfBoxes.ToString();
    }
}
