// Last edited by: Vasco
// Project: vascoptorres.Main
// File: WavesController.cs
// Last edited: 08/08/2023 20:22

using System.Collections;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;

public class WavesController : MonoBehaviour{
    // These can be instantiated in the editor when changed, thus impacting level load time instead of runtime performance
    [SerializeField, InlineEditor, Title("Waves")]
    private List<Wave> _waves;

    [SerializeField]
    private float _timeBetweenWaves = 10;

    [SerializeField, Title("Enemy Details")]
    private GameObject _baseEnemyPrefab;

    [SerializeField, Space(10)]
    private List<Transform> _enemyPath;

    [Title("Events")]
    [SerializeField]
    private ActionIntSO UpdateRoundTimer;

    [SerializeField]
    private ActionIntSO UpdateWaveNumber;

    [SerializeField]
    private ActionIntSO UpdateEnemyCount;

    [SerializeField]
    private ActionNullSO GameWonEvent;

    private int _currentWaveIndex;
    private List<GameObject> _enemies;

    private void Start(){
        _currentWaveIndex = 0;
        StartCoroutine(StartNextWave());
    }

    private IEnumerator StartNextWave(){
        UpdateWaveNumber.Raise(_currentWaveIndex + 1);
        _enemies = new List<GameObject>();
        UpdateEnemyCount.Raise(_enemies.Count);
        float time = 0;
        while (time < _timeBetweenWaves){
            time += Time.deltaTime;
            UpdateRoundTimer.Raise((int)(_timeBetweenWaves - time));
            yield return null;
        }

        StartCoroutine(LaunchWave(_waves[_currentWaveIndex]));
    }

    private IEnumerator LaunchWave(Wave wave){
        float time = Time.time;
        foreach (WaveEnemyDetails waveEnemyDetails in wave.WaveEnemies){
            while (Time.time - time < waveEnemyDetails.SpawnTime){
                yield return null;
            }

            GameObject enemy = Instantiate(_baseEnemyPrefab, _enemyPath[0].position, Quaternion.identity);
            enemy.GetComponent<EnemyController>().Initialize(waveEnemyDetails.EnemyDetails, _enemyPath, EnemyDestroyed);
            _enemies.Add(enemy);
            UpdateEnemyCount.Raise(_enemies.Count);
        }
    }

    private void EnemyDestroyed(GameObject enemy){
        _enemies.Remove(enemy);
        UpdateEnemyCount.Raise(_enemies.Count);
        if (_enemies.Count == 0){
            _currentWaveIndex++;
            if (_currentWaveIndex >= _waves.Count){
                GameWonEvent.Raise();
            }
            else StartCoroutine(StartNextWave());
        }
    }
}