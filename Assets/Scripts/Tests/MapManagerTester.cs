using UnityEngine;

public class MapManagerTester : MonoBehaviour
{
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.LeftArrow))
            MapManager.Instance.BackFloor();

        if (Input.GetKeyDown(KeyCode.RightArrow))
            MapManager.Instance.NextFloor();

        if (Input.GetKeyDown(KeyCode.KeypadEnter))
        {
            if (MapManager.Instance.IsDoorsOpen)
                MapManager.Instance.CloseDoors();
            else
                MapManager.Instance.OpenDoors();
        }
    }
}