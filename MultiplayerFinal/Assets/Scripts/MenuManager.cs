using UnityEngine;
using TMPro;
using Unity.Services.Core;
using Unity.Services.Authentication;
using System.Threading.Tasks;
using Unity.VisualScripting;

public class MenuManager : MonoBehaviour
{
    [Header("Menu toggle options")]
    [SerializeField] GameObject loginMenu;
    [SerializeField] GameObject mainMenu;
    [SerializeField] GameObject settings;
    
    [Header("Login Components")]
    [SerializeField] TMP_InputField username;
    [SerializeField] TMP_InputField password;
    [SerializeField] TMP_Text errorText;

    [Header("Setting Componets")]
    [SerializeField] TMP_InputField oldPassword;
    [SerializeField] TMP_InputField newPassword;
    [SerializeField] TMP_Text updateErrorText;


    async void Start()
    {
        await UnityServices.InitializeAsync();
        await SignCashedUserAsync();
        if (AuthenticationService.Instance.IsSignedIn)
        {
            ChangeMenu(mainMenu);
        } else
        {
            ChangeMenu(loginMenu);
        }
    }
    public void ChangeMenu(GameObject open)
    {
        loginMenu.SetActive(false);
        mainMenu.SetActive(false);
        settings.SetActive(false);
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
    public async void SignIn()//temp login:AFK Pa$$word1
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
}
