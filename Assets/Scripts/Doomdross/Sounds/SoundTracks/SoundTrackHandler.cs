using UnityEngine;

public class SoundTrackHandler : MonoBehaviour
{
    private void Awake()
    {
        DontDestroyOnLoad(gameObject);

        GlobalManager.OnLoadMenu += HandleLoadMenu;
        GlobalManager.OnLoadGame += HandleLoadGame;
    }

    private void HandleLoadMenu()
    {
        SoundTrackManager.PlaySoundTrack(SoundTrackCode.Menu);
    }

    private void HandleLoadGame()
    {
        SoundTrackManager.PlaySoundTrack(SoundTrackCode.FirstFloor);
        MapManager.OnChangeFloor += HandleFloorChange;
    }

    private void HandleFloorChange(int floorIndex)
    {
        switch (floorIndex)
        {
            case 0:
                SoundTrackManager.PlaySoundTrack(SoundTrackCode.FirstFloor);
                break;
            case 1:
                SoundTrackManager.PlaySoundTrack(SoundTrackCode.SecondFloor);
                break;
            case 2:
                SoundTrackManager.PlaySoundTrack(SoundTrackCode.ThirdFloor);
                break;
        }
    }
}