using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TwoCellsTen : MonoBehaviour
{

    public int zone;


    [SerializeField] List<GameObject> waypoints1;
    [SerializeField] List<GameObject> waypoints2;


    private Vector2 startpos1;
    private Vector2 startpos2;

    private float speed = 300f;
    private int index1;
    private int index2;





    void Start()
    {
        index1 = 0;
        index2 = 0;
        zone = 0;

        if (this.name == "Celula1")
        {
            startpos1 = transform.position;
        }
        else if (this.name == "Celula2")
        {
            startpos2 = transform.position;
        }
    }


    void Update()
    {
        if (zone == 1)
        {
            if (this.name == "Celula1" && Vector2.Distance(transform.position, waypoints1[0].transform.position) > 0.1f)
            {
                transform.position = Vector2.MoveTowards(transform.position, waypoints1[index1].transform.position, speed * Time.deltaTime);
                if (Vector2.Distance(transform.position, waypoints1[index1].transform.position) <= 0.1f && index1 < waypoints1.Count - 1)
                {
                    index1++;
                }
            }
            else if (this.name == "Celula2" && Vector2.Distance(transform.position, waypoints2[0].transform.position) > 0.1f)
            {
                transform.position = Vector2.MoveTowards(transform.position, waypoints2[index2].transform.position, speed * Time.deltaTime);

                if (Vector2.Distance(transform.position, waypoints2[index2].transform.position) <= 0.1f && index2 < waypoints2.Count - 1)
                {
                    index2++;
                }
                //move towards waypoints2[index]
            }
        }
        else if (zone == 2)
        {
            if (this.name == "Celula1" && Vector2.Distance(transform.position, waypoints1[1].transform.position) > 0.1f)
            {
                transform.position = Vector2.MoveTowards(transform.position, waypoints1[index1].transform.position, speed * Time.deltaTime);
                if (Vector2.Distance(transform.position, waypoints1[index1].transform.position) <= 0.1f && index1 < waypoints1.Count - 1)
                {
                    index1++;
                }
            }
            else if (this.name == "Celula2" && Vector2.Distance(transform.position, waypoints2[1].transform.position) > 0.1f)
            {
                transform.position = Vector2.MoveTowards(transform.position, waypoints2[index2].transform.position, speed * Time.deltaTime);

                if (Vector2.Distance(transform.position, waypoints2[index2].transform.position) <= 0.1f && index2 < waypoints2.Count - 1)
                {
                    index2++;
                }
                //move towards waypoints2[index]
            }
        }
        else if (zone == 3)
        {
            if (this.name == "Celula1" && Vector2.Distance(transform.position, waypoints1[8].transform.position) > 0.1f)
            {
                transform.position = Vector2.MoveTowards(transform.position, waypoints1[index1].transform.position, speed * Time.deltaTime);
                if (Vector2.Distance(transform.position, waypoints1[index1].transform.position) <= 0.1f && index1 < waypoints1.Count - 1)
                {
                    index1++;
                }
            }
            else if (this.name == "Celula2" && Vector2.Distance(transform.position, waypoints2[10].transform.position) > 0.1f)
            {
                transform.position = Vector2.MoveTowards(transform.position, waypoints2[index2].transform.position, speed * Time.deltaTime);

                if (Vector2.Distance(transform.position, waypoints2[index2].transform.position) <= 0.1f && index2 < waypoints2.Count - 1)
                {
                    index2++;
                }
                //move towards waypoints2[index]
            }
        }
        else if (zone == 4)
        {
            zone = 0;
            if (this.name == "Celula1")
            {
                transform.position = startpos1;
            }
            else if (this.name == "Celula2")
            {
                transform.position = startpos2;
            }
            index1 = 0;
            index2 = 0;
        }
    }

}