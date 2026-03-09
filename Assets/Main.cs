using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Main : MonoBehaviour
{
    public static GameObject goMain;
    public static GameObject goSmall;
    // Start is called before the first frame update
    void Start()
    {
        Main.goMain = GameObject.Find("Canvas/Panel_Main");
        Main.goSmall = GameObject.Find("Canvas/Panel_Small");
        Main.goSmall.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
