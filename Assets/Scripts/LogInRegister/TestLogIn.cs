using UnityEngine;
using UnityEngine.Networking;
using System.Collections;

public class TestLogin : MonoBehaviour
{
    public void TryLogin(string username, string password)
    {
        StartCoroutine(Login(username, password));
    }

    private IEnumerator Login(string username, string password)
    {
        string url = "http://localhost:3000/login";
        var json = JsonUtility.ToJson(new { username = username, password = password });

        using (UnityWebRequest www = new UnityWebRequest(url, "POST"))
        {
            byte[] bodyRaw = System.Text.Encoding.UTF8.GetBytes(json);
            www.uploadHandler = new UploadHandlerRaw(bodyRaw);
            www.downloadHandler = new DownloadHandlerBuffer();
            www.SetRequestHeader("Content-Type", "application/json");

            yield return www.SendWebRequest();

            if (www.result != UnityWebRequest.Result.Success)
            {
                Debug.Log("Error: " + www.error);
            }
            else
            {
                Debug.Log("Response: " + www.downloadHandler.text);
            }
        }
    }
}
