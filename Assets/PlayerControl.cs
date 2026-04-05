using UnityEngine;

public class PlayerControl : MonoBehaviour
{
    [SerializeField] float speed = 10f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        float move = Input.GetAxis("Vertical");
        transform.Translate(Vector2.up * move * speed * Time.deltaTime);        
    }
}
