using UnityEngine;
using UnityEngine.UI;

public class IMSlider : MonoBehaviour
{
    private Cartridge cartRef;

    public Slider slider;
    private float oldValue = 0.0f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    public void SetCart(GameObject c)
    {
        cartRef = c.GetComponent<Cartridge>();
    }

    // Update is called once per frame
    void Update()
    {
        if (oldValue != slider.value)
        {
            string cartID = cartRef.GetID();

            oldValue = slider.value;

            AkUnitySoundEngine.SetRTPCValue("OS_IMParam", slider.value);
            PlayerPrefs.SetFloat(cartID + "_IMParam:", slider.value);
            Debug.Log(cartID + "_IMParam:" + PlayerPrefs.GetFloat(cartID + "_IMParam:").ToString());
 
            if (cartRef.GetSynthID() != 0)
            {
                cartRef.LoadGameParam("IMParam", slider.value);
            }
        }
    }
}
