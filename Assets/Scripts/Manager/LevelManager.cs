using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LevelManager : MonoBehaviour
{
    public GameObject door;
    

    public void RestartLevel()
    {
        DeactivateDoor();
        RandomizeDoorPosition();
    }

    public void RandomizeDoorPosition()
    {
        var pos = door.transform.localPosition;
        pos.x = Random.Range(-7.3f, -2f);
        door.transform.localPosition = pos;

    }

    public void DeactivateDoor()
    {
       door.SetActive(false);
    }

    public void AppleCollected()
    {
        door.SetActive(true);
    }
}
