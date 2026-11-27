using UnityEngine;

// Script for managing movement of space. 

public class SpaceManager : MonoBehaviour
{
    public GameObject Space;
    public float speed = 0.5f;

    void Update()
    {
        Space.transform.position += new Vector3(-1, 0, 0) * speed * Time.deltaTime;
    }
}
