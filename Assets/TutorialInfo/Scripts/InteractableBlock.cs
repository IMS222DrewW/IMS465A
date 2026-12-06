using UnityEngine;

public class InteractableBlock : MonoBehaviour, IInteractable
{
    public Color Normalcolor = Color.white;
    public void Interact()
    {
        // Debug.Log("Interacted with the block!");
        Normalcolor = Random.ColorHSV();
        GetComponent<Renderer>().material.color = Normalcolor;
    }
    public void SetNormalColor()
    {
        gameObject.GetComponent<Renderer>().material.color = Normalcolor;
    }
    public void SetHighlightedColor(Color highlightcolor)
    {
        gameObject.GetComponent<Renderer>().material.color = highlightcolor;
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
}
