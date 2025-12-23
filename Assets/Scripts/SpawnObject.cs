using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnObject : MonoBehaviour
{
    [SerializeField] GameObject coin;
    Vector3 wordPosition;
    [SerializeField] private bool isCreated = false;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        CloneCoin();
    }
    private void CloneCoin()
    {
        //if (Input.GetButtonDown("Jump"))
        //{
        //    isCreated = true;
        //    Vector3 mousepos = Input.mousePosition;
        //    mousepos.z = Camera.main.nearClipPlane;
        //    wordPosition = Camera.main.ScreenToWorldPoint(mousepos);
        //    Instantiate(coin, wordPosition, Quaternion.identity);
        //}
    }
}
