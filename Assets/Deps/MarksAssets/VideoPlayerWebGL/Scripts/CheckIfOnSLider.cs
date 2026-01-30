
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine;

public class CheckIfOnSLider : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    public UnityEvent clickOnThisUI;
    public UnityEvent leftThisUI;

    public void OnPointerDown(PointerEventData eventData)
    {
     //   Debug.Log("Mouse Button Pressed Down");
        clickOnThisUI.Invoke();
    }

    public void OnPointerUp(PointerEventData eventData)
    {
       // Debug.Log("Mouse Button Released");
        // Call your function for when the mouse button is released here

        leftThisUI.Invoke();
    }

    /*
    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Left)
        {
           
            Debug.Log("Left click on the UI component.");
        }
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        
        leftThisUI.Invoke();
        
        Debug.Log("Pointer up detected on this UI element.");
    }
    */

}
