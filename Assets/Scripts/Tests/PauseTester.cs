using TMPro;
using UnityEngine;

public class PauseTester : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _text;

    private void Update() =>
        _text.gameObject.SetActive(PauseManager.IsPaused);
}