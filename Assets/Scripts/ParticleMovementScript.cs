using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ParticleMovementScript : MonoBehaviour
{

    List<GameObject> waypoints;
    private int index = 0;
    private float speed = 50f;

    private void Awake()
    {
        GameObject parent = GameObject.FindGameObjectWithTag("pulamea");
        waypoints = new List<GameObject>();

        foreach (Transform child in parent.transform)
        {
            waypoints.Add(child.gameObject);
        }
    }
    // Update is called once per frame
    void Update()
    {
        transform.position = Vector2.MoveTowards(transform.position, waypoints[index].transform.position, speed * Time.deltaTime);

        if (Vector2.Distance(transform.position, waypoints[index].transform.position) <= 0.1f)
        {
            index = Random.Range(0, waypoints.Count);
        }
    }
}
