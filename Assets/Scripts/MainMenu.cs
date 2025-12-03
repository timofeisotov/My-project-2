using UnityEngine;

public class MainMenu : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

    }
    
    public void OnClick()
    {
        Debug.Log("MainMenu::OnClick(); -- ");
    }
    
    public void OnClick(int intValue)
    {
        Debug.Log("MainMenu::OnClick(); -- intValue:" + intValue);
    }
}
