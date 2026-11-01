using UnityEngine;

public class HowToPlay : MonoBehaviour
{
    public GameObject Camera;
    public GameObject title;
    public GameObject goBackButton;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        title.SetActive(true);
        goBackButton.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void RotateCamera()
    {
        Camera.transform.rotation *= Quaternion.Euler(0, 180, 0);
        title.SetActive(false);
        goBackButton.SetActive(true);
    }
    public void RotateCameraBack()
    {
        Camera.transform.rotation *= Quaternion.Euler(0, 180, 0);
        title.SetActive(true);
        goBackButton.SetActive(false);
    }
}
