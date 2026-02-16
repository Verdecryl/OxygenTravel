using System.Collections;
using System.Collections.Generic;
using System.Runtime.ExceptionServices;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class fiftth : MonoBehaviour
{

    public Object scriptParent;
    public Object secondParent;
    TwoCellsScript script1;
    TwoCellsScript script2;
    //basically I have to restructure the whole script as a parent to all the children

    Button buton1;
    Button buton2;
    Button buton3;
    Button buton4;
    Button retry;
    Button next;

    [SerializeField] TextMeshProUGUI label;

    [SerializeField] Image image;
    [SerializeField] Sprite firstsprite;
    [SerializeField] Sprite secondsprite;
    [SerializeField] Sprite thirdsprite;


    private void Awake()
    {
        buton1 = GameObject.Find("Button1").GetComponent<Button>();
        buton2 = GameObject.Find("Button2").GetComponent<Button>();
        buton3 = GameObject.Find("Button3").GetComponent<Button>();
        buton4 = GameObject.Find("Button4").GetComponent<Button>();
        retry = GameObject.Find("Repeat").GetComponent<Button>();
        next = GameObject.Find("Next").GetComponent<Button>();
        script1 = scriptParent.GetComponent<TwoCellsScript>();
        script2 = secondParent.GetComponent<TwoCellsScript>();
    }





    void Start()
    {
        script1.zone = 0;
        script2.zone = 0;

        buton1.enabled = true;
        buton2.enabled = false;
        buton3.enabled = false;
        buton4.enabled = false;

        retry.enabled = false;
        retry.GetComponentInChildren<TextMeshProUGUI>().color = new Color(0, 0, 0, 0);
        retry.image.color = new Color(255, 255, 255, 0);

        next.enabled = false;
        next.GetComponentInChildren<TextMeshProUGUI>().color = new Color(0, 0, 0, 0);
        next.image.color = new Color(255, 255, 255, 0);

        label.text = "Sângele bogat in oxigen este transportat prin venele pulmonare, spre atriul stâng al inimii. \n \n Atriul stâng este o cameră superioară a inimii. \n \n Faceți click pe el pentru a aduce sângele oxigenat în inimă.";

        image.sprite = firstsprite;
    }



    public void ButtonClick1()
    {
        script1.zone = 1;
        script2.zone = 1;

        buton1.enabled = false;
        buton2.enabled = true;
        label.text = "Atriul stâng pompează sânge în ventriculul stâng. Ventriculul stâng este camera stangă inferioară a inimii. \n \n Faceți click pe ventriculul stâng pentru a vedea cum atriul stâng pompează sângele. \n \n Atrageți atentia la valva care separă atriul stâng si ventriculul stâng. Aceasta este forțată să se deschidă, permițând sângelui să treacă.";
        Debug.Log("button1 clicked");

    }

    public void ButtonCLick2()
    {
        script1.zone = 2;
        script2.zone = 2;

        buton2.enabled = false;
        buton3.enabled = true;
        buton4.enabled = true;
        label.text = "Ventriculul stâng are mușchi bine dezvoltați și este cea mai puternică parte a inimii noastre. Acest lucru se datorează faptului că ventriculul pompează sângele în tot restul corpului nostru. \n \n Sângele este pompat prin aortă, cea mai mare arteră din organism. \n \n Faceți click pe aortă și observați cum ventriculul stâng se contractă, forțând sângele să treacă prin valvă și să intre în aortă.";

        image.sprite = secondsprite;

        Debug.Log("button 2 clicked");
        //make the text aorta visible
    }

    public void LastButton()
    {
        script1.zone = 3;
        script2.zone = 3;

        label.text = "Aorta se ramifică către toate celelalte artere care furnizeaza sânge către creier, mușchi, organe si orice altă parte a organismului nostru.  \n \n Faceți click pe \"Next\" pentru a vedea unde merge sângele bogat în oxigen.";

        buton3.enabled = false;
        buton4.enabled = false;

        retry.enabled = true;
        retry.GetComponentInChildren<TextMeshProUGUI>().color = new Color(255, 241, 93, 1);
        retry.image.color = new Color(255, 255, 255, 1);

        next.enabled = true;
        next.GetComponentInChildren<TextMeshProUGUI>().color = new Color(255, 241, 93, 1);
        next.image.color = new Color(255, 255, 255, 1);

        image.sprite = thirdsprite;
        
        Debug.Log("Go to The next scene if not retry");
    }

    public void retrybutton()
    {
        script1.zone = 4;
        script2.zone = 4;
        Debug.Log("Ce pula mea 1 = " + script1.zone + ", ce pula mea 2 = " +  script2.zone);

        label.text = "Sângele bogat in oxigen este transportat prin venele pulmonare, spre atriul stâng al inimii. \n \n Atriul stâng este o cameră superioară a inimii. \n \n Faceți click pe el pentru a aduce sângele oxigenat în inimă.";

        retry.enabled = false;
        retry.GetComponentInChildren<TextMeshProUGUI>().color = new Color(255, 241, 93, 0);
        retry.image.color = new Color(255, 255, 255, 0);
        next.enabled = false;
        next.GetComponentInChildren<TextMeshProUGUI>().color = new Color(255, 241, 93, 0);
        next.image.color = new Color(255, 255, 255, 0);
        buton1.enabled = true;

        image.sprite = firstsprite;

        //cells.transform.position = default position.
        Debug.Log("Repeat");
    }

}
