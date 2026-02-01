using UnityEngine; 
using UnityEngine.SceneManagement; 
public class MenuStart : MonoBehaviour { 
    void Update() { 
        if (Input.GetKeyDown(KeyCode.Space)) { 
            SceneManager.LoadScene("main scene"); 
        } 
    } 
}
