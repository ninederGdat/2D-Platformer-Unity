using UnityEngine;
using UnityEngine.UI;
public class ItemCollection : MonoBehaviour
{
    private int coins = 0;


    [SerializeField] private Text coinsText;
    [SerializeField] private AudioSource CollectSound;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Coin"))
        {
            Destroy(collision.gameObject);
            CollectSound.Play();
            coins++;
            coinsText.text = "Coins: " + coins;
        }


    }



}
