using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements.Experimental;

public class experiment : MonoBehaviour
{
    [SerializeField]
    int lives = 3; 
    public GameObject gameObject;
    [SerializeField]
    Vector3 Values;
    float value = 0.5f;


    private void Start()
    {
        gameObject.SetActive(true);
        //gameObject.GetComponent<BoxCollider>().enabled =false ;
        






        //void Add()
        //{
        //   
        //    Debug.Log("the value is");
        //}

    }

    public void Update()
    {



        myFunction();





        //int temp;
        //temp = lives + 3;
        //Debug.Log(lives);
    }
    public void myFunction()
    {
        
        if(gameObject.transform.localScale.x < 20)
        {
            gameObject.transform.localScale = new Vector3(gameObject.transform.localScale.x + value, Values.y + value, Values.z + value);
        }
    }
}
