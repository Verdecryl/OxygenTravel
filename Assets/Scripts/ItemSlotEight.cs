using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class ItemSlotEight : MonoBehaviour, IDropHandler
{

    private Vector2 destination = new Vector2(1100f, -360f);
    private GameObject pulamea;

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (pulamea != null && Vector2.Distance(pulamea.transform.localPosition, destination) > 0.1f)
        {
            pulamea.transform.localPosition = Vector2.MoveTowards(pulamea.transform.localPosition,  destination, 500f * Time.deltaTime);
        }
        else if (pulamea != null && Vector2.Distance(pulamea.transform.localPosition, destination) <= 0.1f)
        {
            Destroy(pulamea);
        }
    }

    public void OnDrop(PointerEventData eventData)
    {
        if (eventData != null) 
        {
            eventData.pointerDrag.GetComponent<RectTransform>().anchoredPosition = GetComponent<RectTransform>().anchoredPosition;
            if (pulamea != null)
            {
                Destroy(pulamea);
            }
            pulamea = eventData.pointerDrag;
            
        }
    }
}
