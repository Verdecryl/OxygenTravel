using System.Collections;
using System.Collections.Generic;
using UnityEditor.Rendering;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class DragDropSeven : MonoBehaviour, IPointerDownHandler, IBeginDragHandler, IEndDragHandler, IDragHandler, IDropHandler
{
    [SerializeField] List<GameObject> waypoints;
    [SerializeField] Sprite spriteo;
    [SerializeField] Sprite sprite;
    [SerializeField] GameObject parent;
    [SerializeField] Canvas canvas;
    private CanvasGroup canvasGroup;
    private RectTransform rectTransform;
    public bool drag;
    private int index;
    private float speed = 300f;

    // Start is called before the first frame update

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        canvasGroup = GetComponent<CanvasGroup>();
    }

    void Start()
    {
        index = 0;
        drag = false;
        rectTransform.anchoredPosition = parent.GetComponent<RectTransform>().anchoredPosition;
        GetComponent<Image>().color = new Color(255, 255, 255, 0);
        parent.transform.position = waypoints[0].transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        if (!drag)
        {
            GetComponent<RectTransform>().anchoredPosition = parent.GetComponent<RectTransform>().anchoredPosition;
            GetComponent<Image>().color = new Color(255,255,255,0);
        }

        //celula move script
        if (Vector2.Distance(parent.transform.position, waypoints[index].transform.position) <= 0.1f)
        {
            if (index != 1 || index == 1 && drag)
            {
                if (index < waypoints.Count - 1)
                {
                    index++;
                }
                else
                {
                    index = 0;
                    parent.transform.position = waypoints[0].transform.position;
                    parent.GetComponent<Image>().sprite = spriteo;
                }
            }
            
        }
        else
        {
            parent.transform.position = Vector2.MoveTowards(parent.transform.position, waypoints[index].transform.position, speed * Time.deltaTime);
        }

    }
    public void OnPointerDown(PointerEventData eventData)
    {

    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        canvasGroup.blocksRaycasts = false;
        GetComponent<Image>().color = new Color(255, 255, 255, 1);
        parent.GetComponent<Image>().sprite = sprite;
        drag = true;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        canvasGroup.blocksRaycasts = true;
    }

    public void OnDrag(PointerEventData eventData)
    {
        GetComponent<RectTransform>().anchoredPosition += eventData.delta / canvas.scaleFactor;
    }
    public void OnDrop(PointerEventData eventData) 
    {
        
    }

}
