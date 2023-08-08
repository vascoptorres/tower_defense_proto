// Last edited by: Vasco
// Project: vascoptorres.Main
// File: Wave.cs
// Last edited: 08/08/2023 20:22

using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;

[CreateAssetMenu(fileName = "New Wave", menuName = "GameSOs/Enemies/New Wave")]
public class Wave : SerializedScriptableObject{
    [SerializeField]
    private List<WaveEnemyDetails> _waveEnemies;

    public List<WaveEnemyDetails> WaveEnemies => _waveEnemies;

    [Button("Order Enemies")]
    private void OrderEnemies(){
        _waveEnemies.Sort((a, b) => a.SpawnTime.CompareTo(b.SpawnTime));
    }
}