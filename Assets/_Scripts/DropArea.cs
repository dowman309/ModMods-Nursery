using UnityEngine;

public class NewMonoBehaviourScript : MonoBehaviour
{
    [SerializeField] private GameObject _dragObjPrefab;
    void Start(){
        Spawn();
    }

    public void Spawn(){
        // create draggable obj
        Debug.Log("Spawn called");
        var newDragObj = Instantiate(_dragObjPrefab, transform.position, Quaternion.identity);
        // newDragObj.Init();
    }
}
