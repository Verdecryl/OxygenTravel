using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

public class NineMovement : MonoBehaviour
{
    [SerializeField] GameObject gater;
    [SerializeField] GameObject gatel;
    [SerializeField] GameObject rlgate;
    [SerializeField] List<GameObject> waypoints;
    private int index;
    private float speed = 2f;

    // Start is called before the first frame update
    void Start()
    {
        index = 0;
        gater.GetComponent<SpriteRenderer>().color = new Color(255,255,255,0);
        gatel.GetComponent<SpriteRenderer>().color = new Color(255, 255, 255, 0);
    }

    // Update is called once per frame
    void Update()
    {
        if (Vector2.Distance(transform.position, waypoints[index].transform.position) > 0.1f)
        {
            transform.position = Vector2.MoveTowards(transform.position, waypoints[index].transform.position, speed * Time.deltaTime);
        }
        else
        {
            if (index < waypoints.Count - 1)
            {
                index++;
            }
            else
            {
                rlgate.GetComponent<SpriteRenderer>().color = new Color(255, 255, 255, 1);
                gater.GetComponent<SpriteRenderer>().color = new Color(255, 255, 255, 0);
                gatel.GetComponent<SpriteRenderer>().color = new Color(255, 255, 255, 0);
                StartCoroutine(wait(3));
                Scene scene = SceneManager.GetActiveScene();
                SceneManager.LoadScene(scene.buildIndex + 1);
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.name == "Zone0")
        {
            this.transform.localScale = new Vector3(2f, 2f, 1f);
        }
        else if (collision.name == "Zone")
        {
            rlgate.GetComponent<SpriteRenderer>().color = new Color(255, 255, 255, 0);
            gater.GetComponent<SpriteRenderer>().color = new Color(255, 255, 255, 1);
            gatel.GetComponent<SpriteRenderer>().color = new Color(255, 255, 255, 1);
        }
    }


    IEnumerator wait(int time)
    {
        yield return new WaitForSeconds(time);
    }

}
