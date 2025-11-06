using UnityEngine;

public class Door : MonoBehaviour
{
    public Sprite defaultDoor;
    public Sprite openedDoor;

    private SpriteRenderer renderer;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        renderer = GetComponent<SpriteRenderer>();
        if(defaultDoor != null)
        {
            renderer.sprite = defaultDoor;
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OpenDoor()
    {
        if(openedDoor != null)
        {
            renderer.sprite = openedDoor;
            GetComponent<BoxCollider2D>().enabled = false;
        }
    }
}
