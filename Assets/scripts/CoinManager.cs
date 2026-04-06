using UnityEngine;
using UnityEngine.UI;

public class CoinManager : MonoBehaviour
{
    public static CoinManager instance;

    public int totalCoins;
    private int remainingCoins;
    public Text coinsText;

    private void Awake()
    {
        if (instance == null)
            instance = this;
        else
            Destroy(gameObject);
    }

    private void Start()
    {
        remainingCoins = totalCoins;
        UpdateCoinText();
    }

    public void CollectCoin()
    {
        remainingCoins--;
        UpdateCoinText();

        if (remainingCoins <= 0)
        {
            Debug.Log("All coins collected!");
        }
    }

    void UpdateCoinText()
    {
        coinsText.text = "Coins Remaining: " + remainingCoins;
    }
}