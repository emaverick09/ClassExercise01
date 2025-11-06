using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerDamage : MonoBehaviour

{

    public int health = 5;

    public float invencibilityTimeOnDamage = 1.5f;

    public float deathPositionLimit;

    public TMP_Text healthTextComponent;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (healthTextComponent != null)
        {
            healthTextComponent.text = health.ToString();
        }
    }
    // Update is called once per frame
    void Update()
    {
        if (transform.position.y < deathPositionLimit)
        {
            resetLevel();
        }
    }


    public void RecieveDamage()
    {
        health = health - 1;

        if (healthTextComponent != null)
        {
            healthTextComponent.text = health.ToString();
        }
        if (health <= 0)
        {
            resetLevel();
        }
    }
    public void resetLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

}


