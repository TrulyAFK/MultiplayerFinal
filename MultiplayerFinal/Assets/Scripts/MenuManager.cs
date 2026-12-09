using UnityEngine;
using TMPro;
using Unity.Services.Core;
using Unity.Services.Authentication;
using System.Threading.Tasks;
using UnityEngine.SceneManagement;
using Unity.Netcode;
using Unity.Services.Multiplayer;

public class MenuManager : MonoBehaviour
{
    [Header("Extra")]
    [SerializeField] NetworkManager manager;
    [Header("Menu toggle options")]
    [SerializeField] GameObject loginMenu;
    [SerializeField] GameObject mainMenu;
    [SerializeField] GameObject settings;
    [SerializeField] GameObject waitScreen;
    
    [Header("Login Components")]
    [SerializeField] TMP_InputField username;
    [SerializeField] TMP_InputField password;
    [SerializeField] TMP_Text errorText;

    [Header("Setting Componets")]
    [SerializeField] TMP_InputField oldPassword;
    [SerializeField] TMP_InputField newPassword;
    [SerializeField] TMP_Text updateErrorText;
    [Header("Start ")]
    [SerializeField] TMP_InputField joinCode;
    [SerializeField] TMP_Text sessionId;
    private ISession activeSession;
    async void Start()
    {
        SceneManager.activeSceneChanged+=OnSceneChanged;
        await UnityServices.InitializeAsync();
        await SignCashedUserAsync();
        if (AuthenticationService.Instance.IsSignedIn){
            if (MultiplayerService.Instance.Sessions.Count > 0)
            {
                LeaveSession();
            }
            else
            {
                ChangeMenu(mainMenu);
            }
        } else{
            ChangeMenu(loginMenu);
        }
    }
    public void ChangeMenu(GameObject open)
    {
        loginMenu.SetActive(false);
        mainMenu.SetActive(false);
        settings.SetActive(false);
        waitScreen.SetActive(false);
        open.SetActive(true);
    }

    //authentication functions
    async Task SignUpWithUsernamePasswordAsync(string username, string password)
    {
        try
        {
            await AuthenticationService.Instance.SignUpWithUsernamePasswordAsync(username, password);
            Debug.Log("Sign up successful!");
            ChangeMenu(mainMenu);
        }
        catch (AuthenticationException ex)
        {
            errorText.text = ex.Message;
        }
        catch (RequestFailedException ex)
        {
            errorText.text = ex.Message;
        }
    }
    public async void SignUp()
    {
        await SignUpWithUsernamePasswordAsync(username.text,password.text);
        if (AuthenticationService.Instance.IsSignedIn)
        {
            ChangeMenu(mainMenu);
        }
    }
    async Task SignInWithUsernamePasswordAsync(string username, string password)
    {
        try
        {
            await AuthenticationService.Instance.SignInWithUsernamePasswordAsync(username, password);
            Debug.Log("Sign in successful!");
            ChangeMenu(mainMenu);
        }
        catch (AuthenticationException ex)
        {
            errorText.text = ex.Message;
        }
        catch (RequestFailedException ex)
        {
            errorText.text = ex.Message;
        }
    }
    public async void SignIn()//temp login:AFK/test Pa$$word1
    {
        await SignInWithUsernamePasswordAsync(username.text,password.text);
        if (AuthenticationService.Instance.IsSignedIn)
        {
            ChangeMenu(mainMenu);
        }
    }
    async Task UpdatePasswordAsync(string currentPassword, string newPassword)
    {
        try
        {
            await AuthenticationService.Instance.UpdatePasswordAsync(currentPassword, newPassword);
            Debug.Log("Password updated");
            updateErrorText.color=Color.green;
            updateErrorText.text="Password updated";
            
        } catch (AuthenticationException ex)
        {
            updateErrorText.color=Color.red;
            updateErrorText.text=ex.Message;
        }
        catch (RequestFailedException ex)
        {
            updateErrorText.color=Color.red;
            updateErrorText.text=ex.Message;
        }
    }
    public async void UpdatePassword()
    {
        await UpdatePasswordAsync(oldPassword.text,newPassword.text);
    }
    async Task SignCashedUserAsync()
    {
        if (!AuthenticationService.Instance.SessionTokenExists)
        {
            return;
        }
        try
        {
            await AuthenticationService.Instance.SignInAnonymouslyAsync();
            Debug.Log("Sign in successful!");
        }
        catch (AuthenticationException ex)
        {
            errorText.text = ex.Message;
        }
        catch (RequestFailedException ex)
        {
            errorText.text = ex.Message;
        }
    }
    public void SignOut()
    {
        AuthenticationService.Instance.SignOut();
        ChangeMenu(loginMenu);
    }
    //other menu funcitons
    public void Quit()
    {
        Application.Quit();
    }

    public async void StartGame()
    {
        SessionOptions option = new SessionOptions
        {
            MaxPlayers = 2
        };
        try
        {
            var session = await MultiplayerService.Instance.CreateOrJoinSessionAsync(joinCode.text,option);
            Debug.Log("joined/create:{session.Code}");
            sessionId.text=session.Id+": waiting on player2";
            ChangeMenu(waitScreen);
            activeSession=session;
            CheckToStart();
            activeSession.PlayerJoined+=CheckToStart;
        } catch (SessionException ex)
        {
            Debug.Log("error");
            Debug.Log(ex.Message);
        }
        
    }
    public async void LeaveSession()
    {
        foreach (var s in MultiplayerService.Instance.Sessions.Values)
        {
            try
            {
                if (s.IsHost)
                {
                    await s.AsHost().DeleteAsync();
                }
                else
                {
                    await s.LeaveAsync();
                }
            }
            catch (System.Exception e)
            {
                Debug.Log($"Failed to delete session: {e.Message}");
            }
        }
        Debug.Log("Session Left");
        ChangeMenu(mainMenu);
    }
    private void CheckToStart(string playerId="")
    {
        if (activeSession.PlayerCount == activeSession.MaxPlayers)
        {
            Debug.Log("Starting Game");
            SceneManager.LoadScene(1);
        }
    }
    private void OnSceneChanged(Scene current, Scene next)
    {
        if (next.buildIndex == 1)
        {
            if (activeSession.IsHost)
            {
                Debug.Log("Starting Host");
                manager.StartHost();
            } else
            {
                Debug.Log("Starting Client");
                manager.StartClient();
            }
        }
    }
}
