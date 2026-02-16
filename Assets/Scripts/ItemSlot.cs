using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ItemSlot : MonoBehaviour, IDropHandler
{
    
    [SerializeField] Sprite newimage;
    [SerializeField] Sprite oldimage;
    [SerializeField] List<GameObject> waypoints;
    private int index;
    private float speed = 450f;
    private bool move;



    void Start()
    {
        index = 0;
        move = true;
    }

    void Update()
    {
        if (move)
        {
            transform.position = Vector2.MoveTowards(transform.position, waypoints[index].transform.position, speed * Time.deltaTime);
            if (transform.position == waypoints[index].transform.position)
            {
                if (index == 21)
                {
                    index = 0;
                    this.GetComponent<Image>().sprite = oldimage;
                }
                else if (index == 10)
                {
                    move = false;
                    index++;
                }
                else
                {
                    index++;
                }

            }
        }
    }

    public void OnDrop(PointerEventData eventData)
    {
        if (eventData.pointerDrag != null)
        {
            eventData.pointerDrag.GetComponent<RectTransform>().anchoredPosition = GetComponent<RectTransform>().anchoredPosition;
            //destroy object and change sprite.
            Destroy(eventData.pointerDrag.gameObject);
            this.GetComponent<Image>().sprite = newimage;
            move = true;
        }
    }
}
