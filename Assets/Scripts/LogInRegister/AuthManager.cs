using System.Collections;
using UnityEngine;
using UnityEngine.Networking;
using TMPro;
using UnityEngine.UI;

public class AuthManager : MonoBehaviour
{
    [Header("UI Panels")]
    public GameObject loginPanel;
    public GameObject registerPanel;
    public GameObject gamePanel;

    [Header("Login UI")]
    public TMP_InputField loginUsernameInput;
    public TMP_InputField loginPasswordInput;
    public TextMeshProUGUI loginErrorText;

    [Header("Register UI")]
    public TMP_InputField registerUsernameInput;
    public TMP_InputField registerEmailInput;
    public TMP_InputField registerPasswordInput;
    public TMP_InputField registerRepeatPasswordInput;
    public TextMeshProUGUI registerErrorText;

    [Header("Buttons")]
    public Button loginButton;
    public Button registerButton;
    public Button goToRegisterButton;
    public Button goToLoginButton;

    private string baseUrl = "http://localhost:3000"; // change to your backend URL

    private void Start()
    {
        // Button Listeners
        loginButton.onClick.AddListener(OnLoginButton);
        registerButton.onClick.AddListener(OnRegisterButton);
        goToRegisterButton.onClick.AddListener(ShowRegisterPanel);
        goToLoginButton.onClick.AddListener(ShowLoginPanel);

        ShowLoginPanel();
    }

    #region UI Panels
    private void ShowLoginPanel()
    {
        loginPanel.SetActive(true);
        registerPanel.SetActive(false);
        gamePanel.SetActive(false);
        ClearErrors();
    }

    private void ShowRegisterPanel()
    {
        loginPanel.SetActive(false);
        registerPanel.SetActive(true);
        gamePanel.SetActive(false);
        ClearErrors();
    }

    private void ShowGamePanel()
    {
        loginPanel.SetActive(false);
        registerPanel.SetActive(false);
        gamePanel.SetActive(true);
        ClearErrors();
    }

    private void ClearErrors()
    {
        loginErrorText.text = "";
        registerErrorText.text = "";
    }
    #endregion

    #region Login / Register
    public void OnLoginButton()
    {
        string username = loginUsernameInput.text.Trim();
        string password = loginPasswordInput.text;
        StartCoroutine(LoginRequest(username, password));
    }

    public void OnRegisterButton()
    {
        string username = registerUsernameInput.text.Trim();
        string email = registerEmailInput.text.Trim();
        string password = registerPasswordInput.text;
        string repeatPassword = registerRepeatPasswordInput.text;

        if (password != repeatPassword)
        {
            registerErrorText.text = "Passwords do not match!";
            return;
        }

        StartCoroutine(RegisterRequest(username, email, password));
    }

    private IEnumerator LoginRequest(string username, string password)
    {
        string jsonData = JsonUtility.ToJson(new { username = username, password = password });

        UnityWebRequest request = new UnityWebRequest(baseUrl + "/login", "POST");
        byte[] bodyRaw = System.Text.Encoding.UTF8.GetBytes(jsonData);
        request.uploadHandler = new UploadHandlerRaw(bodyRaw);
        request.downloadHandler = new DownloadHandlerBuffer();
        request.SetRequestHeader("Content-Type", "application/json");

        yield return request.SendWebRequest();

        if (request.result != UnityWebRequest.Result.Success)
        {
            loginErrorText.text = "Network error: " + request.error;
        }
        else
        {
            var response = JsonUtility.FromJson<AuthResponse>(request.downloadHandler.text);
            if (response.status == "success")
            {
                PlayerPrefs.SetString("JWT_TOKEN", response.token);
                PlayerPrefs.Save();
                ShowGamePanel();
            }
            else
            {
                loginErrorText.text = response.message;
            }
        }
    }

    private IEnumerator RegisterRequest(string username, string email, string password)
    {
        string jsonData = JsonUtility.ToJson(new { username = username, password = password, email = email });

        UnityWebRequest request = new UnityWebRequest(baseUrl + "/register", "POST");
        byte[] bodyRaw = System.Text.Encoding.UTF8.GetBytes(jsonData);
        request.uploadHandler = new UploadHandlerRaw(bodyRaw);
        request.downloadHandler = new DownloadHandlerBuffer();
        request.SetRequestHeader("Content-Type", "application/json");

        yield return request.SendWebRequest();

        if (request.result != UnityWebRequest.Result.Success)
        {
            registerErrorText.text = "Network error: " + request.error;
        }
        else
        {
            var response = JsonUtility.FromJson<AuthResponse>(request.downloadHandler.text);
            if (response.status == "success")
            {
                registerErrorText.color = Color.green;
                registerErrorText.text = "Registration successful! Login now.";
                yield return new WaitForSeconds(1.5f);
                ShowLoginPanel();
            }
            else
            {
                registerErrorText.text = response.message;
            }
        }
    }

    [System.Serializable]
    private class AuthResponse
    {
        public string status;
        public string token;
        public string message;
    }
    #endregion

    #region Protected Endpoints
    public void GetAllUsers()
    {
        StartCoroutine(GetUsersRequest());
    }

    private IEnumerator GetUsersRequest()
    {
        string token = PlayerPrefs.GetString("JWT_TOKEN", "");
        UnityWebRequest request = UnityWebRequest.Get(baseUrl + "/users");
        request.SetRequestHeader("Authorization", "Bearer " + token);
        yield return request.SendWebRequest();

        if (request.result != UnityWebRequest.Result.Success)
            Debug.LogError("Error: " + request.error);
        else
            Debug.Log("Users: " + request.downloadHandler.text);
    }

    public void GetSpecificUser(string userId)
    {
        StartCoroutine(GetUserRequest(userId));
    }

    private IEnumerator GetUserRequest(string userId)
    {
        string token = PlayerPrefs.GetString("JWT_TOKEN", "");
        UnityWebRequest request = UnityWebRequest.Get(baseUrl + "/user/" + userId);
        request.SetRequestHeader("Authorization", "Bearer " + token);
        yield return request.SendWebRequest();

        if (request.result != UnityWebRequest.Result.Success)
            Debug.LogError("Error: " + request.error);
        else
            Debug.Log("User Info: " + request.downloadHandler.text);
    }

    public void DeleteUser(string userId)
    {
        StartCoroutine(DeleteUserRequest(userId));
    }

    private IEnumerator DeleteUserRequest(string userId)
    {
        string token = PlayerPrefs.GetString("JWT_TOKEN", "");
        UnityWebRequest request = UnityWebRequest.Delete(baseUrl + "/user/" + userId);
        request.SetRequestHeader("Authorization", "Bearer " + token);
        yield return request.SendWebRequest();

        if (request.result != UnityWebRequest.Result.Success)
            Debug.LogError("Error: " + request.error);
        else
            Debug.Log("Delete Response: " + request.downloadHandler.text);
    }
    #endregion
}
