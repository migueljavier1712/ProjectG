using UnityEngine;

public class Coin : MonoBehaviour, ICollectable
{
    public int value = 1;

    public void Collect()
    {
        int totalCoins = PlayerPrefs.GetInt("Coins", 0) + value;
        PlayerPrefs.SetInt("Coins", totalCoins);
        PlayerPrefs.Save();

        Debug.Log("Monedas recogidas: " + totalCoins);
        Destroy(gameObject);
    }
}

