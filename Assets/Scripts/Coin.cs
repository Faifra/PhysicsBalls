using UnityEngine;
using TMPro;

public class Coin : MonoBehaviour
{
    public TextMeshProUGUI coinText; 
    private static int coinCount = 0;

    private void Start()
    {
        coinText.text = coinCount.ToString();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            coinCount++;
            coinText.text = coinCount.ToString();
            Destroy(gameObject);
        }
    }
}
