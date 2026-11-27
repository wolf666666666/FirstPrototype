
using UnityEngine;
using System.Collections;

// Script for managing door visuals. Controls doors opening and closing. 

public class DoorController : MonoBehaviour
{
    public SpriteRenderer background;
    public Sprite doorsClosed;
    public Sprite doorsOpen;

    public float openDuration = 1f;
    private bool doorsAnimating = false;

    private void Start()
    {
        background.sprite = doorsClosed;
    }

    public void OpenDoors()
    {
        if (!doorsAnimating)
        {
            StartCoroutine(OpenDoorsRoutine());
        }
    }

    private IEnumerator OpenDoorsRoutine()
    {
        doorsAnimating = true;

        background.sprite = doorsOpen;

        yield return new WaitForSeconds(openDuration);

        background.sprite = doorsClosed;

        doorsAnimating = false;
    }
}
