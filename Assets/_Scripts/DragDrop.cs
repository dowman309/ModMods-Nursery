using UnityEngine;
using UnityEngine.InputSystem;

public class DragDrop : MonoBehaviour
{
    [Header("References")]
    public InputActionReference trackingAction;
    public InputActionReference clickingAction;
    public GameObject paramMenu;
    public Camera cam;

    private Vector2 currentTouchPos;
    public GameObject selectedGameObject;
    public GameObject musicBox;
    private Vector2 offset;
    private bool dragged = false;

    private void OnEnable()
    {
        trackingAction.action.Enable();
        clickingAction.action.Enable();

        trackingAction.action.performed += OnTouchPosition;
        clickingAction.action.performed += OnTouchPress;
        clickingAction.action.canceled += OnTouchRelease;
    }

    private void OnDisable()
    {
        trackingAction.action.performed -= OnTouchPosition;
        clickingAction.action.performed -= OnTouchPress;
        clickingAction.action.canceled -= OnTouchRelease;

        trackingAction.action.Disable();
        clickingAction.action.Disable();
    }

    private void OnTouchPress(InputAction.CallbackContext context)
    {
        Ray ray = cam.ScreenPointToRay(currentTouchPos);
        RaycastHit2D hitInfo = Physics2D.Raycast(ray.origin, ray.direction);
        if (hitInfo.collider) 
        { 
            Debug.Log("Collided!");
            selectedGameObject = hitInfo.transform.gameObject;

            if (selectedGameObject.GetComponent<Cartridge>())
            {
                Debug.Log("It's a cartridge!");
                paramMenu.GetComponentInChildren<IMSlider>().SetCart(selectedGameObject);
            }

            if (selectedGameObject.tag == "Drag")  
            {
                offset = (Vector2)selectedGameObject.transform.position - hitInfo.point;
            }
            
            Debug.Log("Selected Object: " + selectedGameObject + " at " + selectedGameObject.transform.position);
        }
    }

    private void OnTouchPosition(InputAction.CallbackContext context)
    {
        currentTouchPos = context.ReadValue<Vector2>();

        if(selectedGameObject != null)
        {
            Ray ray = cam.ScreenPointToRay(currentTouchPos);
            selectedGameObject.transform.position = (Vector2)ray.origin + offset;
            dragged = true;
        }
    }

    private void OnTouchRelease(InputAction.CallbackContext context)
    {
        if (selectedGameObject != null) 
        {
            if (selectedGameObject.tag == "Drag")
            {
                if (dragged)
                {
                    dragged = false;
                    musicBox.GetComponent<MusicBoxLogic>().CheckSynthAssignment(selectedGameObject);
                }
                else paramMenu.SetActive(true);
            }
            // else if (selectedGameObject.layer == LayerMask.NameToLayer("Spawners"))
            // {
            //     // to fix
            //     selectedGameObject.SendMessageUpwards("Spawn", null, SendMessageOptions.DontRequireReceiver);
            // }
            Debug.Log("Unselected Object: " + selectedGameObject + " at " + selectedGameObject.transform.position);
            selectedGameObject = null;
        }
    }
}
