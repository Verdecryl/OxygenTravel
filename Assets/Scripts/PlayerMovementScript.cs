using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerMovementScript : MonoBehaviour
{
    private float speed = 2f;

    Vector2 lastClickedPos;

    bool moving;
    [SerializeField] ParticleSystem clickeffect;
    [SerializeField] TextMeshProUGUI label;


    private void Start()
    {
        if (label  != null)
        {
            label.text = "După ce ai trecut prin faringe, ai ajuns în laringe";
        }
        
    }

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
        if (collision.name == "Zone0" && label != null)
        {
            label.text = "Acum treci prin trahee. Inelele din cartilaj o țin mereu deschisă.";
        }
        if (collision.name == "Zone1" && label != null)
        {
            label.text = "Două bronhii se ramifică din trahee. Una merge la plămânul stâng, cealaltă - la cel drept.";
        }
        if (collision.name == "Zone2" && label != null)
        {
            label.text = "Ai intrat într-o bronhie, acum te afli în plămân.";
        }
        if (collision.name == "Zone3" && label != null)
        {
            label.text = "Bronhiile se ramifică în tuburi tot mai mici și mai mici, numite bronhiole.";
        }
        if (collision.name == "Zone4" && label != null)
        {
            label.text = "Bronhiolele se termin cu alveolele, mici saci cu aer unde are loc schimbul de gaze.";
            Debug.Log("entered zone 4");
            this.transform.localScale = new Vector3(0.7f,0.7f,1f);
        }
        if (collision.name == "End")
        {
            Debug.Log("Change The Scene");
            ChangeScene();
        }
    }


}
