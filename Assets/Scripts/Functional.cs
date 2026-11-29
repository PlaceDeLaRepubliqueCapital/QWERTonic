using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FunctionPress : MonoBehaviour
{
    SpriteRenderer sr;
    public KeyCode key;
    Color originalColor;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        originalColor = sr.color;
    }

    void Update()
    {
        bool held = Input.GetKey(key);
        if (key == KeyCode.LeftShift && CapsLockToggle.Locked)
        {
            held = true;
        }
        sr.color = held ? new Color(0, 0, 0, 0.5f) : originalColor;
    }
}