using UnityEngine;
using UnityEngine.UIElements;
using Vuforia;

public class UI_Pokedex : MonoBehaviour
{
    
    private Label targetLabel;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Obtener el UIDocument
        var root = GetComponent<UIDocument>().rootVisualElement;

        // Buscar el label
        targetLabel = root.Q<Label>("TargetLabel");
    }

    public void UpdateTargetLabel(string name)
    {
        targetLabel.text = name.ToUpper();
    }
}
