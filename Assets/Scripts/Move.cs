using UnityEngine;

public class Move : MonoBehaviour 
{
    public float speed = 5f;
    public Vector3 direction;
    public Transform transdor;

    void Start()
    {
        
    }
    private void Update()
    {
        transform.Translate(Vector3.left * Time.deltaTime);

    }


    }