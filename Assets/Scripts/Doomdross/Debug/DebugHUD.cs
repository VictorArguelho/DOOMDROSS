using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DebugHUD : MonoBehaviour
{
    [SerializeField] private GameObject _panel;
    [SerializeField] private TMP_InputField _comandLine;
    [SerializeField] private Button _sendButton;
    [SerializeField] private TextMeshProUGUI _response;

    private readonly KeyCode[] KEYS_TO_OPEN_PROMPT =
    {
        KeyCode.Alpha6,
        KeyCode.Alpha7,
        KeyCode.Alpha4,
        KeyCode.Alpha2
    };

    private int _keysProgress = 0;
    private bool _prompIsOpen = false;

    private void Awake()
    {
        _sendButton.onClick.AddListener(HandleSend);
        _comandLine.onSubmit.AddListener(_ => HandleSend());
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
            ClosePrompt();

        foreach (KeyCode key in System.Enum.GetValues(typeof(KeyCode)))
        {
            if (Input.GetKeyDown(key))
            {
                if (key == KEYS_TO_OPEN_PROMPT[_keysProgress])
                {
                    _keysProgress++;
                    if (_keysProgress >= KEYS_TO_OPEN_PROMPT.Length)
                    {
                        _keysProgress = 0;
                        OpenPrompt();
                    }
                }
                else
                {
                    _keysProgress = 0;
                }
            }
        }
    }

    private void OpenPrompt()
    {
        if (_prompIsOpen)
            return;

        _prompIsOpen = true;

        _panel.SetActive(true);

        InputManager.ReadKeys = false;
    }

    private void ClosePrompt()
    {
        if (!_prompIsOpen)
            return;

        _prompIsOpen = false;

        _panel.SetActive(false);

        InputManager.ReadKeys = true;
    }

    private void HandleSend()
    {
        if (string.IsNullOrWhiteSpace(_comandLine.text))
            return;

        _response.text = Debug.Execute(_comandLine.text);
        _comandLine.text = "";
    }
}