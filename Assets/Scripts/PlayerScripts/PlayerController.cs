using UnityEngine;

public class PlayerController : MonoBehaviour
{
    Rigidbody2D rb;
    Animator animator;
    SpriteRenderer spriteRenderer;


    public GameObject bombAttackReference;

    public float horizontalSpeed = 5f;

    public float jumpSpeed = 3f;

    public bool isJumping = false;

    public Vector2 attackLaunchVelocity;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        isJumping = false;

    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.A))
        {
            rb.linearVelocityX = horizontalSpeed * -1f;
            spriteRenderer.flipX = true;

        }
        else if (Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.D))
        {
            rb.linearVelocityX = horizontalSpeed;
            spriteRenderer.flipX = false;
        }
        else
        {
            rb.linearVelocityX = 0f;
        }




        if (GetRigidbodyVelocityY() == 0f)
        {
            isJumping = false;
        }


        if (Input.GetKeyDown(KeyCode.Space) && isJumping == false)
        {
            ExecuteJump(jumpSpeed);
        }

        if (Input.GetKeyDown(KeyCode.X))
        {
            if (bombAttackReference != null)
            {
                GameObject currentBomb = Instantiate(bombAttackReference, transform);

                float offset = 1.2f;

                //Para disparo lineal recto. Dejar X con la velocidad.
                //Dejar Y como 0. Dejar gravityScale = 0.
                //FreezePositionY activado en prefab en editor.


                if (spriteRenderer.flipX == false)
                {
                    currentBomb.transform.Translate(Vector2.right * offset);
                    currentBomb.GetComponent<Rigidbody2D>().linearVelocityX = attackLaunchVelocity.x;
                    currentBomb.GetComponent<Rigidbody2D>().linearVelocityY = attackLaunchVelocity.y;

                }
                else
                {
                    currentBomb.transform.Translate(Vector2.left * offset);

                    currentBomb.GetComponent<Rigidbody2D>().linearVelocityX = attackLaunchVelocity.x * -1f;
                    currentBomb.GetComponent<Rigidbody2D>().linearVelocityY = attackLaunchVelocity.y;
                }


            }
        }


        //Debug.Log(horizontalSpeed);


    }


    private void LateUpdate()
    {
        // float speedParameter = Mathf.Abs(rb.linearVelocityX);
        //animator.SetFloat("Speed", speedParameter);

        animator.SetFloat("Speed", Mathf.Abs(rb.linearVelocityX));

        animator.SetBool("IsJumping", isJumping);

    }



    public void ExecuteJump(float customJumpSpeed)
    {
        rb.linearVelocityY = customJumpSpeed;
        isJumping = true;
    }

    public float GetRigidbodyVelocityY()
    {
        return rb.linearVelocityY;
    }


}





//SpriteRenderer sr;

//transform.position.x
//GetComponent<Transform>().position.x = 3f;
//sr = GetComponent<SpriteRenderer>();
//sr.flipY = false;
//transform.position.x = 3.5f;
//transform.Rotate(0f, 0f, 0.1f);





/*
if (GetComponent<SpriteRenderer>().flipY == true)
{
    GetComponent<SpriteRenderer>().flipY = false;
}
else
{
    GetComponent<SpriteRenderer>().flipY = true;
}
*/