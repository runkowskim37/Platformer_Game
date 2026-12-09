using UnityEngine;

public class Platform : MonoBehaviour
{


    private Vector3 pos1_vec;
    private Vector3 pos2_vec;

    public Vector2 pos1;
    public Vector2 pos2;
    public Vector3 currentPosition;
    public float speed = 2f;

    void Start()
    {
        pos1_vec = new Vector3(pos1.x, pos1.y, 0);
        pos2_vec = new Vector3(pos2.x, pos2.y, 0);
        currentPosition = pos1_vec;
    }


    void Update()
    {
        transform.position = Vector2.Lerp(transform.position, currentPosition, speed * Time.deltaTime); // i love lerp 
        if(Vector3.Distance(transform.position, currentPosition) < 0.5f)
        {
            if(currentPosition == pos1_vec) currentPosition = pos2_vec;
            else currentPosition = pos1_vec;
        }
    }
}
