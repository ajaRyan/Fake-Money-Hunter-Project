using TMPro;
using UnityEngine;

public class GameManagerProlog : MonoBehaviour
{
    public GameObject object1;
    public GameObject object2;
    public GameObject panelToShow;
    public GameObject UangAsliText;
    public GameObject UangPalsuText;

    private bool panelShown = false;

    void Update()
    {
        if (!panelShown && object1 == null && object2 == null)
        {
            UangAsliText.SetActive(false);
            UangPalsuText.SetActive(false);
            panelToShow.SetActive(true);
            panelShown = true;
           
        }
    }
}
