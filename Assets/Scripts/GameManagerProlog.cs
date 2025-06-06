using UnityEngine;

public class GameManagerProlog : MonoBehaviour
{
    [Header("Target Objects")]
    public GameObject targetObject1;
    public GameObject targetObject2;

    [Header("UI Panel")]
    public GameObject victoryPanel;
    public GameObject TextReal;
    public GameObject TextFake;

    private bool object1Destroyed = false;
    private bool object2Destroyed = false;

    void Start()
    {
        // Ensure the victory panel is hidden at the start
        if (victoryPanel != null)
        {
            victoryPanel.SetActive(false);
        }
    }


    private void Update()
    {
        // Check if both objects are destroyed
        if (!object1Destroyed && targetObject1 == null)
        {
            object1Destroyed = true;
            CheckVictoryCondition();
        }

        if (!object2Destroyed && targetObject2 == null)
        {
            object2Destroyed = true;
            CheckVictoryCondition();
        }
    }

    private void CheckVictoryCondition()
    {
        if (object1Destroyed && object2Destroyed)
        {
            victoryPanel.SetActive(true);
            TextReal.SetActive(false);
            TextFake.SetActive(false);
        }
    }
}