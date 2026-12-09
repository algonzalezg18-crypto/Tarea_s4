using System.Collections;
using System.Runtime.CompilerServices;
using Unity.VisualScripting;
using UnityEngine;

public class Bullet_Enemy : MonoBehaviour
{
    public int number;
    public GameObject bullet;
    public float timeShoot;
    public CharapterControler Character;


    private void Update()
    {
        //while (number < 30)
        //{
        //    number++;
        //    Debug.Log(number);
        //}
    }
    private void Start()
    {
        Character = GameObject.Find("Player").GetComponent<CharapterControler>();
        StartCoroutine("Shooting");
    }
    IEnumerator Shooting()
    {
        while (!Character.isDead)
        {
            Instantiate(bullet, transform.position, transform.rotation);
            yield return new WaitForSeconds(timeShoot);
        }

    }
}
   
        
    