using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class ClickObjectScript : MonoBehaviour
{
    public UnityEvent onMouse1Click;

    void OnMouseDown()
    {
        onMouse1Click.Invoke();
    }
    public void ButtonClick()
    {
        Destroy(GameObject.Find("GameStartPanel"));
    }
}