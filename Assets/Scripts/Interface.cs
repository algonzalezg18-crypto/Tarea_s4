using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Interface : MonoBehaviour
{
 public void ChangeScene(int nivel)
    {
        SceneManager.LoadScene(nivel);
    }
        
}

