using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem.iOS;

public class Life : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player") ;
        {
            collision.GetComponent<PlayerMovement>().life++;
            Destroy(this.gameObject);
        }
    }
}   
