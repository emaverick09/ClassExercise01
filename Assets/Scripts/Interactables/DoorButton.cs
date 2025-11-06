using UnityEngine;

public class DoorButton : MonoBehaviour
{
    public Sprite defaultButton;
    public Sprite pushedButton;

    private SpriteRenderer renderer;

    public GameObject doorReference;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        renderer = GetComponent<SpriteRenderer>();
        if(defaultButton != null)
        {
            renderer.sprite = defaultButton;
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag ("Player"))
        {
            if(pushedButton != null)
            {
                renderer.sprite = pushedButton;
                doorReference.GetComponent<Door>().OpenDoor();
            }
        }
    }
}
