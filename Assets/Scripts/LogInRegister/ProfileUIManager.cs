using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.Networking;

public class ProfileUIManager : MonoBehaviour
{
    [Header("Panels")]
    public GameObject loginPanel;
    public GameObject registerPanel;
    public GameObject profilePanel;
    public GameObject editProfilePanel;
    public GameObject gamePanel;

    [Header("Profile UI")]
    public TextMeshProUGUI usernameText;
    public TextMeshProUGUI emailText;
    public Button editProfileButton;
    public Button logoutButton;
    public Button startGameButton;

    [Header("Edit Profile UI")]
    public TMP_InputField editUsernameInput;
    public TMP_InputField editEmailInput;
    public TMP_InputField editPasswordInput;
    public Button saveButton;
    public Button deleteButton;
    public Button cancelEditButton;

    private string token; // JWT token
    private string currentUsername;

    private void Start()
    {
        // Hook up buttons
        editProfileButton.onClick.AddListener(OpenEditProfile);
        logoutButton.onClick.AddListener(Logout);
        startGameButton.onClick.AddListener(StartGame);

        saveButton.onClick.AddListener(SaveProfileChanges);
        deleteButton.onClick.AddListener(DeleteAccount);
        cancelEditButton.onClick.AddListener(CancelEdit);

        // Show login panel initially
        loginPanel.SetActive(true);
        registerPanel.SetActive(false);
        profilePanel.SetActive(false);
        editProfilePanel.SetActive(false);
        gamePanel.SetActive(false);
    }

    // Call this after login is successful
    public void ShowProfile(string username, string jwtToken)
    {
        currentUsername = username;
        token = jwtToken;

        loginPanel.SetActive(false);
        registerPanel.SetActive(false);
        profilePanel.SetActive(true);
        editProfilePanel.SetActive(false);
        gamePanel.SetActive(false);

        StartCoroutine(GetUserInfo());
    }

    private void OpenEditProfile()
    {
        editProfilePanel.SetActive(true);
        profilePanel.SetActive(false);

        editUsernameInput.text = usernameText.text;
        editEmailInput.text = emailText.text;
        editPasswordInput.text = ""; // leave empty
    }

    private void CancelEdit()
    {
        editProfilePanel.SetActive(false);
        profilePanel.SetActive(true);
    }

    private void StartGame()
    {
        gamePanel.SetActive(true);
        profilePanel.SetActive(false);
    }

    private void Logout()
    {
        token = null;
        currentUsername = null;

        loginPanel.SetActive(true);
        registerPanel.SetActive(false);
        profilePanel.SetActive(false);
        editProfilePanel.SetActive(false);
        gamePanel.SetActive(false);
    }

    // ===========================
    // API Calls
    // ===========================

    private IEnumerator GetUserInfo()
    {
        UnityWebRequest request = UnityWebRequest.Get("http://localhost:3000/user/" + currentUsername);
        request.SetRequestHeader("Authorization", "Bearer " + token);
        yield return request.SendWebRequest();

        if (request.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError("GetUserInfo Error: " + request.error);
        }
        else
        {
            // Assuming backend returns JSON like: { "username":"", "email":"" }
            UserData data = JsonUtility.FromJson<UserData>(request.downloadHandler.text);
            usernameText.text = data.username;
            emailText.text = data.email;
        }
    }

    private void SaveProfileChanges()
    {
        StartCoroutine(UpdateUserProfile());
    }

    private IEnumerator UpdateUserProfile()
    {
        string newUsername = editUsernameInput.text.Trim();
        string newEmail = editEmailInput.text.Trim();
        string newPassword = editPasswordInput.text;

        UpdateUserData updatedData = new UpdateUserData()
        {
            username = newUsername,
            email = newEmail,
            password = newPassword
        };

        string json = JsonUtility.ToJson(updatedData);

        UnityWebRequest request = UnityWebRequest.Put("http://localhost:3000/user/" + currentUsername, json);
        request.method = "PATCH";
        request.SetRequestHeader("Content-Type", "application/json");
        request.SetRequestHeader("Authorization", "Bearer " + token);
        yield return request.SendWebRequest();

        if (request.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError("Update Error: " + request.error);
        }
        else
        {
            Debug.Log("Profile updated!");
            currentUsername = newUsername;
            usernameText.text = newUsername;
            emailText.text = newEmail;

            CancelEdit();
        }
    }

    private void DeleteAccount()
    {
        StartCoroutine(DeleteUserCoroutine());
    }

    private IEnumerator DeleteUserCoroutine()
    {
        UnityWebRequest request = UnityWebRequest.Delete("http://localhost:3000/user/" + currentUsername);
        request.SetRequestHeader("Authorization", "Bearer " + token);
        yield return request.SendWebRequest();

        if (request.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError("Delete Error: " + request.error);
        }
        else
        {
            Debug.Log("Account deleted!");
            Logout();
        }
    }

    [System.Serializable]
    private class UserData
    {
        public string username;
        public string email;
    }

    [System.Serializable]
    private class UpdateUserData
    {
        public string username;
        public string email;
        public string password;
    }
}
