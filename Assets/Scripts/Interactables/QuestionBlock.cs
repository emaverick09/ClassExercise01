using UnityEngine;

public class QuestionBlock : MonoBehaviour
{
    public Sprite defaultBlock;
    public Sprite pushedBlock;

    private SpriteRenderer renderer;

    public int resistance = 5;

    public GameObject collectablePrefab;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        renderer = GetComponent<SpriteRenderer>();
        if (defaultBlock != null)
        {
            renderer.sprite = defaultBlock;
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            if (pushedBlock != null)
            {
                resistance = resistance - 1;

                GameObject newObject = Instantiate(collectablePrefab, this.transform);

                newObject.transform.Translate(Vector2.up * 1f);

                if(resistance <= 0)
                {
                    renderer.sprite = pushedBlock;
                }
            }
        }
    }
}
