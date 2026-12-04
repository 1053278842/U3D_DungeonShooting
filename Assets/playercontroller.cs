using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class playercontroller : MonoBehaviour
{
    //移动
    public float moveSpeed;
    private Rigidbody2D rb;
    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        MoveMent();
    }

    public void MoveMent()
    {
        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");
        rb.velocity = new Vector2(h*Time.deltaTime*moveSpeed, v*moveSpeed*Time.deltaTime);
        if (h!=0)
        {
            transform.localScale = new Vector3(h, 1, 1);
        }
    }
}
