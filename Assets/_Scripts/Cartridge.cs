using UnityEngine;

public class Cartridge : MonoBehaviour
{
    public int id = -1;
    private short synthID = 0; // which synth to assign values to, 0 to denote to none
    private int preset = -1; // which preset of values to draw from/modify (if any)
    private string paramPrefix = "S0";
    private static int presets_num = 0;
    private static int cart_num = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        id = cart_num;
        cart_num++;
    }

    public string GetID()
    {
        return id.ToString();
    }

    void LoadPreset(int presetToLoad)
    {
        preset = presetToLoad;
    }

    int AssignNewPreset()
    {
        int newPreset = presets_num;
        presets_num++;
        return newPreset;
    }

    public void AssignSynthID(short idToAssign)
    {
        synthID = idToAssign;
        paramPrefix = "S" + synthID.ToString();
        if (synthID != 0)
        {
            LoadGameParams();
        }
    }

    public short GetSynthID()
    {
        return synthID;
    }

    public void LoadGameParams()
    {
        LoadGameParam("IMParam", PlayerPrefs.GetFloat(id.ToString() + "_IMParam"));
        // add the rest of the params
    }

    public void LoadGameParam(string param, float value)
    {
        AkUnitySoundEngine.SetRTPCValue(paramPrefix + "_" + param, value);
    }

    public string GetPrefix()
    {
        return paramPrefix;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    // Each cartridge has an ID according to the kind of synth it is. 
    // It starts off generic, but once it is saved, it gains an ID and
    // all of the synth's parameters are saved to the game's longterm
    // memory. Whenever a saved synth is instantiated, a new cartridge 
    // is instantiated and the saved ID is loaded onto the cartridge.
    // This means that when the cartridge is called on to be edited,
    // the appropriate parameters are (lazily) copied from the game's 
    // longterm memory to the menu as well as the OneShot RTPCs. This 
    // also means that if the cartridge is loaded into a music box, the
    // appropriate parameters are (again lazily) copied from the game's
    // longterm memory to the right MB synth RTPCs.
}
