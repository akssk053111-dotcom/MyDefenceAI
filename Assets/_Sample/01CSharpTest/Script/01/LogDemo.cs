using UnityEngine;

public class LogDemo : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Debug.Log("Hello World!!!");

        //[2]
        UnityEngine.Debug.Log("Hello Unity!!!");

        //[3]
        Debug.Log("결과는 : " + 5);

        Debug.Log("결과는 : " + (5 + 10));

        Debug.Log("결과는 : " + 5 + 10);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
