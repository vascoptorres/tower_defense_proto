// Last edited by: Vasco
// Project: vascoptorres.Main
// File: WaveEnemiesPanel.cs
// Last edited: 08/08/2023 20:22

using Sirenix.OdinInspector;
using TMPro;
using UnityEngine;

public class WaveEnemiesPanel : MonoBehaviour{
    [Title("References")]
    [SerializeField]
    private TextMeshProUGUI _roundTimerText;

    [SerializeField]
    private TextMeshProUGUI _enemyCountText;

    [SerializeField]
    private TextMeshProUGUI _waveCountText;

    [SerializeField]
    private GameObject _nextRoundTimerPanel;

    [Title("Events")]
    [SerializeField]
    private ActionIntSO UpdateRoundTimer;

    [SerializeField]
    private ActionIntSO UpdateWaveNumber;

    [SerializeField]
    private ActionIntSO UpdateEnemyCount;

    private void OnEnable(){
        UpdateRoundTimer.Subscribe(UpdateRoundTimerText);
        UpdateWaveNumber.Subscribe(UpdateWaveNumberText);
        UpdateEnemyCount.Subscribe(UpdateEnemyCountText);
    }

    private void OnDisable(){
        UpdateRoundTimer.Unsubscribe(UpdateRoundTimerText);
        UpdateWaveNumber.Unsubscribe(UpdateWaveNumberText);
        UpdateEnemyCount.Unsubscribe(UpdateEnemyCountText);
    }

    private void UpdateEnemyCountText(int value){
        _enemyCountText.text = $"{value}";
    }

    private void UpdateWaveNumberText(int value){
        _waveCountText.text = $"{value}";
    }

    private void UpdateRoundTimerText(int value){
        _roundTimerText.text = $"{value:0}";
        _nextRoundTimerPanel.SetActive(value > 0);
    }
}