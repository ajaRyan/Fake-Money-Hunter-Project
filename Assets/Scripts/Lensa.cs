using UnityEngine;

public class Lensa : MonoBehaviour
{
    [SerializeField]
    private Transform FGUang, BGUang;

    // Update is called once per frame
    void Update()
    {
        BGUang.position = FGUang.position * 2 - transform.position;
    }
}
