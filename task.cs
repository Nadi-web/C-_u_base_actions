using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class task : MonoBehaviour
{
    public float moveSpeed = 5f;

    public Vector3 SizeM = new Vector3(1.5f, 1.5f, 1.5f);

    void Update()
    {
        if (Input.GetKey(KeyCode.D))
        {
            transform.Translate(Vector3.right * moveSpeed * Time.deltaTime);
        }

        if (Input.GetKeyDown(KeyCode.C))
        {
            transform.localScale += SizeM;
        }
    }
}
