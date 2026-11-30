using Unity.VisualScripting;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField] private Floor _floor;
    [SerializeField] private FloorConfig _floorConfig;


    private void Start()
    {
        _floor.Generate(_floorConfig);
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.P))
            PauseManager.TogglePause();
    }
}