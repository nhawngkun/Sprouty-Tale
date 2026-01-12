using UnityEngine;

public class uihowtoplay : UICanvas
{
    public void back()
    {
        UIManager.Instance.EnableHowToPlay(false);
        UIManager.Instance.EnableHome(true);
        SoundManager.Instance.PlayVFXSound(1);
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
