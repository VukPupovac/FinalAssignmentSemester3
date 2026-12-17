using UnityEngine;

public class MoveTowards : MonoBehaviour
{
    public float speed = 1;
   public void MoveObjectTowards(RaycastHit hit)
    {
        Debug.Log("moving");
        transform.position = Vector3.MoveTowards(transform.position, hit.point, speed * Time.deltaTime);
    }
}
