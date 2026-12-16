using System;
using Unity.ProjectAuditor.Editor.Core;
using UnityEngine;
using UnityEngine.Rendering;

public class MusicBoxLogic : MonoBehaviour
{
    public GameObject slot1;
    public GameObject slot2;
    public GameObject slot3;
    public AK.Wwise.Event muteS1;
    public AK.Wwise.Event muteS2;
    public AK.Wwise.Event muteS3;
    public AK.Wwise.Event unmuteS1;
    public AK.Wwise.Event unmuteS2;
    public AK.Wwise.Event unmuteS3;
    private uint loadedSynthMask = 0b_0000;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {}

    // Update is called once per frame
    void Update() {}

    public void CheckSynthAssignment(GameObject cart)
    {
        Cartridge scr = cart.GetComponent<Cartridge>();
        if (!(CheckSlot(scr, cart, slot1.transform, 1) ||
            CheckSlot(scr, cart, slot2.transform, 2) ||
            CheckSlot(scr, cart, slot3.transform, 3)))
        {
           scr.AssignSynthID(0);
        }
    }

    bool CheckSlot(Cartridge s, GameObject g, Transform slotT, short synth)
    {
        uint slotMask = (uint)(1 << (synth - 1));
        if (Vector2.Distance(g.transform.position, slotT.position) < 5 && ((loadedSynthMask & slotMask) != slotMask))
        {
            // snap to slot position
            g.transform.position = slotT.position;
            s.AssignSynthID(synth);
            loadedSynthMask |= slotMask;
            // unmute
            switch (synth)
            {
                case 1:
                    unmuteS1.Post(gameObject);
                    break;
                case 2:
                    unmuteS2.Post(gameObject);
                    break;
                case 3:
                    unmuteS3.Post(gameObject);
                    break;
                default:
                    break;
            }
            return true;
        }
        else if (((loadedSynthMask & slotMask) == slotMask) && s.GetSynthID() == synth)
        {
            Debug.Log("time to mute");
            slotMask ^= 0b_0111;
            loadedSynthMask &= slotMask;
            // mute
            switch (synth)
            {
                case 1:
                    muteS1.Post(gameObject);
                    break;
                case 2:
                    muteS2.Post(gameObject);
                    break;
                case 3:
                    muteS3.Post(gameObject);
                    Debug.Log("muted s3");
                    break;
                default:
                    break;
            }
            s.AssignSynthID(0);
            return true;
        }
        return false;
    }
}
