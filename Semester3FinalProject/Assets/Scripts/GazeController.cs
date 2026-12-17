using UnityEngine;
using UnityEngine.Events;

public class GazeController : MonoBehaviour
{
    public LayerMask targetLayer;
    public UnityEvent<RaycastHit> OnGaze;
    private void Update()
    {
        Ray ray = Camera.main.ScreenPointToRay(new Vector3(Screen.width / 2f, Screen.height / 2f));
        bool hit = Physics.Raycast(ray, out RaycastHit hitInfo, Mathf.Infinity, targetLayer);
        if (hit)
        {
            OnGaze?.Invoke(hitInfo);
        }
    }
}
