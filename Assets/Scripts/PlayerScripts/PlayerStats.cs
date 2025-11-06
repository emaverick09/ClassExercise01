using TMPro;
using UnityEngine;

public class PlayerStats : MonoBehaviour
{

    public int score = 0;
    public TMP_Text textComponent;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {


    }

    // Update is called once per frame
    void Update()
    {

    }

    public void AddScore(int add)
    {
        score = score + add;
        Debug.Log(score);

        if (textComponent != null)
        {
            textComponent.text = score.ToString();
        }
    }
}
