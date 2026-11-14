using UnityEngine;

public class PlayerController : MonoBehaviour
{
    int health = 100;
    int coins = 0;
    int keys = 0;


    float money = 45.4f;
    string name = "hqd";

    void TakeDamage(int damage)
    {
        health = health - damage;
        Debug.Log("Damage = " + damage);
        Debug.Log("health after damage = " + health);
    }
    void TakeHeal(int heal)
    { health = health + heal;
        Debug.Log("HP healed = " + heal);
        Debug.Log("HP after heal = " + health);
     }
    void Start()
    {
        TakeDamage(20);
        TakeHeal(40);
    }


    // Update is called once per frame
    void Update()
    {
        
    }
}
