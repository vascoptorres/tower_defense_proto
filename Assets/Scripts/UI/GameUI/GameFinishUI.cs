// Last edited by: Vasco
// Project: vascoptorres.Main
// File: GameFinishUI.cs
// Last edited: 08/08/2023 20:22

using Sirenix.OdinInspector;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameFinishUI : MonoBehaviour{
    [Title("References")]
    [SerializeField]
    private GameObject _gameOverUI;

    [SerializeField]
    private TextMeshProUGUI _titleText;

    [Title("Events")]
    [SerializeField]
    private ActionNullSO GameOverEvent;

    [SerializeField]
    private ActionNullSO GameWonEvent;

    private void OnEnable(){
        GameOverEvent.Subscribe(OnGameOver);
        GameWonEvent.Subscribe(OnGameWon);
    }

    private void OnDisable(){
        GameOverEvent.Unsubscribe(OnGameOver);
        GameWonEvent.Unsubscribe(OnGameWon);
    }

    private void OnGameWon(){
        _titleText.text = "You Won!";
        _gameOverUI.SetActive(true);
    }

    private void OnGameOver(){
        _titleText.text = "Game Over";
        _gameOverUI.SetActive(true);
    }

    public void Restart(){
        SceneManager.LoadScene("GameScene");
    }

    public void MainMenu(){
        SceneManager.LoadScene("Main");
    }
}