using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Ten : MonoBehaviour
{
    [SerializeField] GameObject scriptparent;
    [SerializeField] GameObject secondparent;
    [SerializeField] TextMeshProUGUI label;

    [SerializeField] Image image;
    [SerializeField] Sprite sprite1;
    [SerializeField] Sprite sprite2;
    [SerializeField] Sprite sprite3;

    TwoCellsTen script1;
    TwoCellsTen script2;

    private Button buton1;
    private Button buton2;
    private Button buton3;
    private Button buton4;
    private Button buton5;

    private Button retry;
    private Button next;


    private void Awake()
    {
        buton1 = GameObject.Find("Zone1").GetComponent<Button>();
        buton2 = GameObject.Find("Zone2").GetComponent<Button>();
        buton3 = GameObject.Find("Zone22").GetComponent<Button>();
        buton4 = GameObject.Find("Zone3").GetComponent<Button>();
        buton5 = GameObject.Find("Zone33").GetComponent<Button>();

        retry = GameObject.Find("Retry").GetComponent<Button>();
        next = GameObject.Find("Next").GetComponent<Button>();

        script1 = scriptparent.GetComponent<TwoCellsTen>();
        script2 = secondparent.GetComponent<TwoCellsTen>();
    }


    void Start()
    {
        label.text = "Sângele sărac în oxigen din corpul nostru trece în atriul drept prin venele cave. \n \n Acest sânge conține dioxid de carbon de care corpul nostru trebuie să scape. \n \n Faceți click pe atriul drept pentru a permite acestui sânge să intre.";

        script1.zone = 0;
        script2.zone = 0;

        buton2.enabled = false;
        buton3.enabled = false;
        buton4.enabled = false;
        buton5.enabled = false;

        retry.enabled = false;
        next.enabled = false;
        if (retry != null)
        {
            Debug.Log("not null");
        }
        retry.GetComponentInChildren<TextMeshProUGUI>().color = new Color(0, 0, 0, 0);
        next.GetComponentInChildren<TextMeshProUGUI>().color = new Color(0, 0, 0, 0);
        retry.image.color = new Color(255, 255, 255, 0);
        next.image.color = new Color(255, 255, 255, 0);


    }
    public void Zone1Click()
    {
        buton1.enabled = false;
        buton2.enabled = true;
        buton3.enabled = true;

        script1.zone = 1;
        script2.zone = 1;

        label.text = "Sângele plin cu CO2 a intrat în inimă. \n Atriul drept pompează acest sânge sărac în oxigen către ventriculul drept. \n \n Faceți click pe ventriculul drept pentru a pompa sângele în el. Observă cum valvele sunt forțate să se deschidă.";
    }
    public void Zone2Click() 
    {
        buton2.enabled = false;
        buton3.enabled = false;
        buton4.enabled = true;
        buton5.enabled = true;

        script1.zone = 2;
        script2.zone = 2;

        label.text = "Ventriculul drept pompează sânge în plămâni prin arterele pulmonare. \n \n Apasă pe arterele pulmonare pentru a pompa sângele în plămâni.";

        image.sprite = sprite2;

    }
    public void Zone3Click() 
    {
        buton4.enabled = false;
        buton5.enabled = false;
        retry.enabled = true;
        retry.image.color = new Color(255, 255, 255, 1);
        retry.GetComponentInChildren<TextMeshProUGUI>().color = new Color(0, 0, 0, 1);


        next.enabled = true;
        next.image.color = new Color(255, 255, 255, 1);
        next.GetComponentInChildren<TextMeshProUGUI>().color = new Color(0, 0, 0, 1);

        script1.zone = 3;
        script2.zone = 3;

        image.sprite = sprite3;

    }
    public void repeat()
    {
        retry.enabled = false;
        retry.image.color = new Color(255, 255, 255, 0);
        retry.GetComponentInChildren<TextMeshProUGUI>().color = new Color(0, 0, 0, 0);


        next.enabled = false;
        next.image.color = new Color(255, 255, 255, 0);
        next.GetComponentInChildren<TextMeshProUGUI>().color = new Color(0, 0, 0, 0);


        buton1.enabled = true;
        script1.zone = 4;
        script2.zone = 4;

        image.sprite = sprite1;
        label.text = "Sângele sărac în oxigen din corpul nostru trece în atriul drept prin venele cave. \n \n Acest sânge conține dioxid de carbon de care corpul nostru trebuie să scape. \n \n Faceți click pe atriul drept pentru a permite acestui sânge să intre.";


    }

}
