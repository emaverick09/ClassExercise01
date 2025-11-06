using UnityEngine;

public class squareMovement : MonoBehaviour
{

    public float speedX =0.02f;
    public float speedY =0.01f;

    public float posicionYTecho =5f;
    public float posicionYSuelo =-5f;
    public float posicionXIzquierda =-8f;
    public float posicionXDerecha =8f;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(speedX, speedY ,0f); 

        if(transform.position.x > posicionXDerecha)
        {
            speedX = speedX * -1f;

        }
        if (transform.position.x < posicionXIzquierda)
        {
            speedX = speedX * -1f;
        }

        if(transform.position.y > posicionYTecho)
        {
            speedY = speedY * -1f;

        }
        if (transform.position.y < posicionYSuelo)
        {
            speedY = speedY * -1f;
        }
    }
}

