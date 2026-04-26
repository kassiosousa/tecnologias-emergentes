using System;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class InteractableScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void objetcGrabled()
    {
        Debug.Log("Item coletado");
    }

    public void OnFirstActivate(ActivateEventArgs args)
    {
        Debug.Log("Trigger Pressed");
    }

    // Call this in "Deactivate" (Trigger Release)
    public void OnLastDeactivate(DeactivateEventArgs args)
    {
        Debug.Log("Trigger Released");
    }
}
