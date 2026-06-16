using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class gasoline : MonoBehaviour
{

    public Image gasol;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        gasol.fillAmount -= Input.GetAxis("Horizontal") / 10000f;
    }

    public void addFuel()
    {
        gasol.fillAmount += 0.3f;
    }
}
