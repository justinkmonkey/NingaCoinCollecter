using UnityEngine;

public class Coin : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            // Increment the player's coin count
            CoinManager.instance.CollectCoin();
            // Destroy the coin object
            Destroy(gameObject);
        }
    }
}
