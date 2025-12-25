using UnityEngine;

public class Health : MonoBehaviour
{
    public float startingHealth;
    public float currentHealth; // dibuat public agar bisa dilihat / diakses

    private void Awake()
    {
        currentHealth = startingHealth;
        Debug.Log("HP Awal: " + currentHealth, gameObject);
    }

    public void takeDamage(float damage)
    {
        float oldHealth = currentHealth;

        currentHealth = Mathf.Clamp(currentHealth - damage, 0, startingHealth);

        // LOG DAMAGE
        Debug.Log(
            gameObject.name + " terkena damage: " + damage +
            " | HP: " + oldHealth + " → " + currentHealth,
            gameObject
        );

        if (currentHealth > 0)
        {
            Debug.Log("Player HURT!", gameObject);
        }
        else
        {
            Debug.Log("Player DEAD!", gameObject);
        }
    }

    private void Update()
    {
        // TEST MANUAL
        if (Input.GetKeyDown(KeyCode.E))
        {
            takeDamage(1);
        }
    }
}
