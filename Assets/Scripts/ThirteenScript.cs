using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ThirteenScript : MonoBehaviour
{
    private float speed = 2f;

    Vector2 lastClickedPos;

    bool moving;
    [SerializeField] ParticleSystem clickeffect;



    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            lastClickedPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            moving = true;
            Instantiate(clickeffect, lastClickedPos, Quaternion.identity);
        }

        if (moving && (Vector2)transform.position != lastClickedPos)
        {
            float step = speed * Time.deltaTime;
            transform.position = Vector2.MoveTowards(transform.position, lastClickedPos, step);

        }
        else
        {
            moving = false;
        }
    }

    private void ChangeScene()
    {
        Scene scene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(scene.buildIndex + 1);
    }


    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.name == "Zone4")
        {
            Debug.Log("entered zone 4");
            this.transform.localScale = new Vector3(1f, 1f, 1f);
        }
        if (collision.name == "Zone0")
        {
            Debug.Log("Change The Scene");
            ChangeScene();
        }
    }


}
