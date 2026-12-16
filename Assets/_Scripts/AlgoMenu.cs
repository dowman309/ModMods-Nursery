using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

public class AlgoMenu : MonoBehaviour
{
    public InputActionReference cancelAction;
    public GameObject algoMenu;
    public GameObject paramMenu;
    private Button button;

    private void OnEnable()
    {
        cancelAction.action.Enable();
        cancelAction.action.performed += OnCancel;
    }

    private void OnDisable()
    {
        cancelAction.action.performed -= OnCancel;
        cancelAction.action.Disable();
    }

    void OnStart()
    {
        button = algoMenu.GetComponentInChildren<Button>(true);
        Debug.Log(button.ToString());
    }

    void OnAlgoButtonClick()
    {
        paramMenu.SetActive(true);
    }

    void OnCancel(InputAction.CallbackContext context)
    {
        if (paramMenu.activeInHierarchy)
        {
            paramMenu.SetActive(false);
        }
        else if (algoMenu.activeInHierarchy)
        {
            algoMenu.SetActive(false);
        }
    }
}
