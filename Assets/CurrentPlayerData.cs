using System.Data.Common;
using TMPro;
using UnityEngine;

public class CurrentPlayerData : MonoBehaviour
{
    public static CurrentPlayerData Instance { get; private set; }
    public GetPlayerData getPlayerData;
    public TextMeshProUGUI name, health, score, position;
    public string storeName;
    public int storeHealth;
    public int storeScore;

    void Awake()
    {
        Instance = this;
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        UiManager();
    }

    public void StoreData()
    {
        if (getPlayerData.latestPlayers != null && getPlayerData.latestPlayers.Length > 0)
        {
            int lastIndex = getPlayerData.latestPlayers.Length - 1;
            var latest = getPlayerData.latestPlayers[lastIndex];

            storeName = latest.playerName;
            storeHealth = latest.playerHealth;
            storeScore = latest.score;
            transform.position = new Vector3(latest.playerPosition.x, latest.playerPosition.y, latest.playerPosition.z);
        }
    }

    void UiManager()
    {
        name.SetText("name: " + storeName);
        health.SetText("health: " + storeHealth.ToString());
        score.SetText("score: " + storeScore.ToString());
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Coin"))
        {
            Destroy(collision.gameObject);
            storeScore += 20;
        }
        else if (collision.gameObject.CompareTag("Health"))
        {
            Destroy(collision.gameObject);
            storeHealth += 20;
        }
    }
}
