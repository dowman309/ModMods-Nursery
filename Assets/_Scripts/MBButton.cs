using System;
using UnityEngine;
using ui = UnityEngine.UI;
using UnityEngine.UIElements;

public class MBButton : MonoBehaviour
{
    [Header("References")]
    public ui::Button button;
    private bool playFlag = true;
    private bool firstFlag = true;
    public AK.Wwise.Event playEvent;
    public AK.Wwise.Event resumeEvent;
    public AK.Wwise.Event pauseEvent;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        button.onClick.AddListener(OnClick);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnClick()
    {
        if (playFlag && firstFlag)
        {
            playEvent.Post(gameObject);
            firstFlag = false;
        }
        else if (playFlag)
        {
            resumeEvent.Post(gameObject);
        }
        else
        {
            pauseEvent.Post(gameObject);
        }
        playFlag = !playFlag;
    }
}
