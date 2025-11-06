using System.Collections;
using UnityEngine;

public class PlayerInteraction : MonoBehaviour
{
    private bool isUpArrowPressed = false;

    private bool isOnInvincibilityTime = false;

    void Start()
    {
        isUpArrowPressed = false;
        isOnInvincibilityTime = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.UpArrow))
        {
            isUpArrowPressed = true;
        }

        if (Input.GetKeyUp(KeyCode.UpArrow))
        {
            isUpArrowPressed = false;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
        {
             //Debug.Log("El jugador chocó con un trigger");
            if (collision.gameObject.CompareTag("Collectable"))
            {
            
            DestroyCollectable(collision.gameObject);

            }
       else if (collision.gameObject.CompareTag("Hazard"))
        {
            if (isOnInvincibilityTime == false)
            {
                GetComponent<PlayerDamage>().RecieveDamage();
                float time = GetComponent<PlayerDamage>().invencibilityTimeOnDamage;
                StartCoroutine(InvincibilityTime(time));
            }

        }

    }

    public void DestroyCollectable(GameObject collectable)
    {
        Destroy(collectable.gameObject);
    }

    IEnumerator InvincibilityTime(float seconds)
    {

        isOnInvincibilityTime = true;

        GetComponent<SpriteRenderer>().color = Color.red;
        yield return new WaitForSeconds(seconds / 5);

        GetComponent<SpriteRenderer>().color = Color.white;
        yield return new WaitForSeconds(seconds / 5);

        GetComponent<SpriteRenderer>().color = Color.red;
        yield return new WaitForSeconds(seconds / 5);

        GetComponent<SpriteRenderer>().color = Color.white;
        yield return new WaitForSeconds(seconds / 5);

        GetComponent<SpriteRenderer>().color = Color.red;
        yield return new WaitForSeconds(seconds / 5);


        GetComponent<SpriteRenderer>().color = Color.white;

        isOnInvincibilityTime = false;

    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // Debug.Log(collision.gameObject);
    }

   


}

