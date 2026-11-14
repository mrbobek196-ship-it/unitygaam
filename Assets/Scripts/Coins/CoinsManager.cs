using UnityEngine;

public class CoinsManager : MonoBehaviour
{
    int coins = 0;

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }


    public void addCoins() 
    {
        coins = coins + 1;
        Debug.Log("1 Coin Collected");
    }
}
