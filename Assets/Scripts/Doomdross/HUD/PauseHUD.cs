using UnityEngine;

public class PauseHUD : MonoBehaviour
{
    [SerializeField] GameObject _text;

    private void Update() =>
        _text.SetActive(PauseManager.IsPaused);
}