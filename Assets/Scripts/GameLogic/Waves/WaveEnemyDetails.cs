// Last edited by: Vasco
// Project: vascoptorres.Main
// File: WaveEnemyDetails.cs
// Last edited: 08/08/2023 20:23

using System;
using UnityEngine;

[Serializable]
public class WaveEnemyDetails{
    [SerializeField]
    private EnemySO _enemyDetails;

    [SerializeField]
    private float _spawnTime;

    public EnemySO EnemyDetails => _enemyDetails;
    public float SpawnTime => _spawnTime;
}