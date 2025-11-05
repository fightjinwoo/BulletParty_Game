using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Ingame : MonoBehaviour
{
    public void next()
    {
        SceneManager.LoadScene(1);
    }
}
