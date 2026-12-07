using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GraphicsQuality : MonoBehaviour
{
    public TMP_Dropdown graphicsDropdown;



    public void ChangeGraphicsQuality()
    {
        QualitySettings.SetQualityLevel(graphicsDropdown.value, false);
    }
    void Start()
    {
        
    }

   
    void Update()
    {
        
    }
}
