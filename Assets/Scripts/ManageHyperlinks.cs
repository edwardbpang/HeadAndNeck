using UnityEngine;
using TMPro;

public class ManageHyperlinks : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void JayHyperlink()
    {
        Application.OpenURL("https://www.youtube.com/watch?v=dQw4w9WgXcQ");
    }

    public void ElliHyperlink()
    {
        Application.OpenURL("https://youtu.be/cE0wfjsybIQ?list=RDcE0wfjsybIQ&t=67");
    }

    public void EdHyperLink()
    {
        //Application.OpenURL("");
    }
}
