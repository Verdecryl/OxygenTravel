using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.EventSystems;

public class ItemSlotSeven : MonoBehaviour, IDropHandler
{
    [SerializeField] GameObject particle;
    [SerializeField] GameObject scriptParent;
    DragDropSeven script;
    // Start is called before the first frame update
    void Start()
    {
        script = scriptParent.GetComponent<DragDropSeven>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnDrop(PointerEventData eventData)
    {
        if (eventData != null)
        {
            Debug.Log("Just got dropped");
            eventData.pointerDrag.GetComponent<RectTransform>().anchoredPosition = GetComponent<RectTransform>().anchoredPosition;
            script.drag = false;
            GameObject newparticle = Instantiate(particle, transform.position, Quaternion.identity) as GameObject;
            newparticle.transform.SetParent(GameObject.FindGameObjectWithTag("canvas").transform, false);
            newparticle.transform.position = transform.position;
        }
        //Destroy(eventData.gameObject)
        //Create instance of new particles that move in the body
    }

}
