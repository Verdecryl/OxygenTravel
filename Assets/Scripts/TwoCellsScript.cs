using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class TwoCellsScript : MonoBehaviour
{
    public int zone;

    [SerializeField] List<GameObject> waypoints1;
    [SerializeField] List<GameObject> waypoints2;

    private Vector2 startpos1;
    private Vector2 startpos2;



    private float speed = 400f;
    private int index1;
    private int index2;
    //refference the points, check the buttons clicks, save the initial position, make em move




    private void Start()
    {
        if (this.name == "Celula1")
        {
            startpos1 = transform.position;
        }
        else if(this.name == "Celula2")
        {
            startpos2 = transform.position;
        }
    }

    private void Update()
    {
        Debug.Log("pizda matii" + zone);
        if (zone == 1)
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
        else if (zone == 2)
        {
            if (this.name == "Celula1" && Vector2.Distance(transform.position, waypoints1[2].transform.position) > 0.1f)
            {
                transform.position = Vector2.MoveTowards(transform.position, waypoints1[index1].transform.position, speed * Time.deltaTime);
                if (Vector2.Distance(transform.position, waypoints1[index1].transform.position) <= 0.1f && index1 < waypoints1.Count - 1)
                {
                    index1++;
                }
            }
            else if (this.name == "Celula2" && Vector2.Distance(transform.position, waypoints2[2].transform.position) > 0.1f)
            {
                transform.position = Vector2.MoveTowards(transform.position, waypoints2[index2].transform.position, speed * Time.deltaTime);

                if (Vector2.Distance(transform.position, waypoints2[index2].transform.position) <= 0.1f && index2 < waypoints2.Count - 1)
                {
                    index2++;
                }
            }
        }
        else if (zone == 3)
        {
            if (this.name == "Celula1" && Vector2.Distance(transform.position, waypoints1[6].transform.position) > 0.1f)
            {
                transform.position = Vector2.MoveTowards(transform.position, waypoints1[index1].transform.position, speed * Time.deltaTime);
                
                if (Vector2.Distance(transform.position, waypoints1[3].transform.position) <= 0.1f)
                {
                    this.GetComponent<Image>().color = new Color(255, 255, 255, 0);
                }
                else if (Vector2.Distance(transform.position, waypoints1[5].transform.position) <= 0.1f)
                {
                    this.GetComponent<Image>().color = new Color(255, 255, 255, 1);
                }

                if (Vector2.Distance(transform.position, waypoints1[index1].transform.position) <= 0.1f && index1 < waypoints1.Count - 1)
                {
                    index1++;
                }
            }
            else if (this.name == "Celula2" && Vector2.Distance(transform.position, waypoints2[13].transform.position) > 0.1f)
            {
                transform.position = Vector2.MoveTowards(transform.position, waypoints2[index2].transform.position, speed * Time.deltaTime);

                if (Vector2.Distance(transform.position, waypoints2[3].transform.position) <= 0.1f)
                {
                    this.GetComponent<Image>().color = new Color(255, 255, 255, 0);
                }
                else if (Vector2.Distance(transform.position, waypoints2[4].transform.position) <= 0.1f)
                {
                    this.GetComponent<Image>().color = new Color(255, 255, 255, 1);
                }

                if (Vector2.Distance(transform.position, waypoints2[8].transform.position) <= 0.1f)
                {
                    this.GetComponent<Image>().color = new Color(255, 255, 255, 0);
                }
                else if (Vector2.Distance(transform.position, waypoints2[12].transform.position) <= 0.1f)
                {
                    this.GetComponent<Image>().color = new Color(255, 255, 255, 1);
                }


                if (Vector2.Distance(transform.position, waypoints2[index2].transform.position) <= 0.1f && index2 < waypoints2.Count - 1)
                {
                    index2++;
                }
            }
            
        }
        if (zone == 4)
        {
            Debug.Log("ce pula mea");
            zone = 0;
            if (this.name == "Celula1")
            {
                transform.position = startpos1;
                this.GetComponent<Image>().color = new Color(255, 255, 255, 1);
            }
            else if (this.name == "Celula2")
            {
                transform.position = startpos2;
                this.GetComponent<Image>().color = new Color(255, 255, 255, 1);
            }
            index1 = 0;
            index2 = 0;
            //reset positions
            }
    }
}
