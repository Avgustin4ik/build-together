using UnityEngine;
using ParrelSync;
public class MyMultiplayerTestScript: MonoBehaviour
{
    private void Start()
    {
        if (ClonesManager.IsClone())
        {
            Debug.Log("This is a clone project.");
            var customArgument = ClonesManager.GetArgument();
            Debug.Log("The custom argument of this clone project is: " + customArgument);            
            if (customArgument.Contains("client"))
            {
                Debug.LogWarning("Launch Client on clone");
                NewNetworkManager.singleton.StartClient();
            }
        }
        else
        {
            Debug.LogWarning("Launch Server on main project");
            NewNetworkManager.singleton.StartHost();
        }
    }
}
