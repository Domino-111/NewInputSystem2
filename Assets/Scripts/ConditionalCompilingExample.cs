using UnityEngine;

public class ConditionalCompilingExample : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        print("The current platform is " + Application.platform);

        #if UNITY_EDITOR
        print("This is a special message for Editor only!");
        #elif UNITY_STANDALONE_WIN
        print("We're in the standalone player Windows!");
        #endif
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
