using System.Collections;
using UnityEngine;

public class BombAttackBehavior : MonoBehaviour
{
    public float selfDestroyTime = 5f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(SelfDestroyTimer(selfDestroyTime));
    }

    // Update is called once per frame
    void Update()
    {

    }

    IEnumerator SelfDestroyTimer(float time)
    {
        yield return new WaitForSeconds(time);
        Destroy(this.gameObject);
    }


    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Hazard"))
        {
            StartCoroutine(DestroyOnTime(collision.gameObject, 0.1f));
        }
    }

    IEnumerator DestroyOnTime(GameObject destroyable, float time)
    {
        yield return new WaitForSeconds(time);
        Destroy(destroyable);
        Destroy(this.gameObject);
    }
}
