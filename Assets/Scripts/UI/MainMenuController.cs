// Last edited by: Vasco
// Project: vascoptorres.Main
// File: MainMenuController.cs
// Created: 04/08/2023 10:37
// Last edited: 07/08/2023 11:26

using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour{
    public void PlayGame(){
        SceneManager.LoadScene("GameScene");
    }

    public void QuitGame(){
#if UNITY_EDITOR
        EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
    }
}