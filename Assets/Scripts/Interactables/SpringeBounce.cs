using UnityEngine;

public class SpringBounce : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    private SpriteRenderer parentSpriteRenderer;

    public Sprite springSprite;
    public Sprite springPushedSprite;



    public int springType = 0;

    public float springJumpSpeed = 5f;


    void Start()
    {
        parentSpriteRenderer = GetComponentInParent<SpriteRenderer>();

        if (springSprite != null)
        {
            parentSpriteRenderer.sprite = springSprite;
        }

        if (springType == 0)
        {
            parentSpriteRenderer.color = Color.green;
        }
        else if (springType == 1)
        {
            parentSpriteRenderer.color = Color.blue;
        }


    }

    // Update is called once per frame
    void Update()
    {

    }


    private void OnTriggerEnter2D(Collider2D collision)
    {
        //PlayerController playerControllerReference = collision.gameObject.GetComponent<PlayerController>();

        //if(playerControllerReference != null)
        //{
        //}

        if (springType == 0)
        {
            if (collision.gameObject.CompareTag("Player"))
            {
                collision.gameObject.GetComponent<PlayerController>().ExecuteJump(springJumpSpeed);
                Debug.Log("SpringBounce");
            }
        }
        else if (springType == 1)
        {
            if (collision.gameObject.CompareTag("Player"))
            {
                parentSpriteRenderer.sprite = springPushedSprite;
            }
        }



    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (springType == 1)
        {
            if (collision.gameObject.CompareTag("Player"))
            {
                parentSpriteRenderer.sprite = springSprite;
                if (collision.gameObject.GetComponent<PlayerController>().isJumping)
                {
                    collision.gameObject.GetComponent<PlayerController>().ExecuteJump(springJumpSpeed);
                    Debug.Log("SpringBounce");
                }

            }
        }
    }

}

