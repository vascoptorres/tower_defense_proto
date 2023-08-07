// Last edited by: Vasco
// Project: vascoptorres.Main
// File: TowerSO.cs
// Last edited: 07/08/2023 23:22

using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;

[CreateAssetMenu(fileName = "New Tower", menuName = "GameSOs/New Tower")]
public class TowerSO : SerializedScriptableObject{
    [SerializeField]
    private string _name;

    [SerializeField]
    private Sprite _sprite;

    [SerializeField]
    private GameObject _gamePrefab;

    [SerializeField]
    private Dictionary<int, TowerLevelDetails> _towerLevelDetails;

    public string Name{
        get => _name;
        private set => _name = value;
    }

    public Sprite Sprite{
        get => _sprite;
        private set => _sprite = value;
    }

    public GameObject GamePrefab{
        get => _gamePrefab;
        private set => _gamePrefab = value;
    }

    public Dictionary<int, TowerLevelDetails> TowerLevelDetails{
        get => _towerLevelDetails;
        private set => _towerLevelDetails = value;
    }

    public TowerLevelDetails GetTowerLevelDetails(int level){
        return TowerLevelDetails[level];
    }

    public TowerLevelDetails GetFirstTowerLevelDetails(){
        return GetTowerLevelDetails(1);
    }
}