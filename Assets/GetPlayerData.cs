using System;
using System.Text;
using System.Collections;
using UnityEngine;
using UnityEngine.Networking;

public class GetPlayerData : MonoBehaviour
{
    [SerializeField] private string baseUrl = "http://localhost:3000/player";

    [Serializable] public class Vec3DTO { public float x, y, z; }
    [Serializable]
    public class PlayerData
    {
        public int id; // json-server assigns this on POST
        public string playerName;
        public int playerHealth;
        public int score;
        public Vec3DTO playerPosition;
    }

    [Serializable] private class ArrayWrapper<T> { public T[] Items; }
    private static T[] FromJsonArray<T>(string jsonArray)
    {
        var wrapped = "{\"Items\":" + jsonArray + "}";
        return JsonUtility.FromJson<ArrayWrapper<T>>(wrapped).Items;
    }

    public PlayerData[] latestPlayers;
    [TextArea] public string lastJson;

    public void GetPlayers()
    {
        StartCoroutine(GetPlayersCo());
    }

    private IEnumerator GetPlayersCo()
    {
        using (var req = UnityWebRequest.Get(baseUrl))
        {
            yield return req.SendWebRequest();

            if (req.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError("GET failed: " + req.error);
                yield break;
            }

            lastJson = req.downloadHandler.text;
            latestPlayers = FromJsonArray<PlayerData>(lastJson);
            Debug.Log($"GET ok. Count={latestPlayers?.Length ?? 0}");

            CurrentPlayerData.Instance.StoreData();


        }
    }

    public void PostPlayer()
    {
        StartCoroutine(PostPlayerCo());
    }

    private IEnumerator PostPlayerCo()
    {
        var toPost = new PlayerData
        {
            playerName = CurrentPlayerData.Instance.storeName,
            playerHealth = CurrentPlayerData.Instance.storeHealth,
            score = CurrentPlayerData.Instance.storeScore,
            playerPosition = new Vec3DTO
            {
                x = CurrentPlayerData.Instance.transform.position.x,
                y = CurrentPlayerData.Instance.transform.position.y,
                z = CurrentPlayerData.Instance.transform.position.z
            }
        };

        string body = JsonUtility.ToJson(toPost);
        using (var req = new UnityWebRequest(baseUrl, "POST"))
        {
            req.uploadHandler = new UploadHandlerRaw(Encoding.UTF8.GetBytes(body));
            req.downloadHandler = new DownloadHandlerBuffer();
            req.SetRequestHeader("Content-Type", "application/json");

            yield return req.SendWebRequest();
        }

        GetPlayers();
    }
}