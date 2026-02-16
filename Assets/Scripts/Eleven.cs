using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class Eleven : MonoBehaviour
{

    [SerializeField] List<GameObject> waypoints;
    private int index;
    private float speed = 300f;

    // Start is called before the first frame update
    void Start()
    {
        index = 0;
    }

    // Update is called once per frame
    void Update()
    {
        if (Vector2.Distance(transform.position, waypoints[index].transform.position) > 0.1f)
        {
            transform.position = Vector2.MoveTowards(transform.position, waypoints[index].transform.position, speed * Time.deltaTime);

        }
        else if (Vector2.Distance(transform.position, waypoints[index].transform.position) <= 0.1f && index < waypoints.Count - 1)
        {
            if (index == 1)
            {
                transform.localScale = new Vector3(0.3f, 0.3f, 1f);
            }
            index++;
            
        }
    }
}
