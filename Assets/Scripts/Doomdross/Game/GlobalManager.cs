using System;
using UnityEngine.SceneManagement;

public class GlobalManager : Singleton<GlobalManager>
{
    public static bool IsOnGame { get; private set; } = false;
    public static bool IsOnMenu { get; private set; } = true;

    public static event Action OnLoadMenu;
    public static event Action OnLoadGame;

    protected override void Awake()
    {
        base.Awake();
        DontDestroyOnLoad(gameObject);

        SceneManager.sceneLoaded += HandleSceneLoad;
    }

    public static void ToGame()
    {
        if (IsOnGame)
            return;

        SceneManager.LoadScene("Game");
    }

    public static void ToMenu()
    {
        if (IsOnMenu)
            return;

        SceneManager.LoadScene("Menu");
    }

    private void HandleSceneLoad(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == "Game")
        {
            IsOnGame = true;
            IsOnMenu = false;
            OnLoadGame?.Invoke();
        }

        if (scene.name == "Menu")
        {
            IsOnGame = false;
            IsOnMenu = true;
            OnLoadMenu?.Invoke();
        }
    }
}