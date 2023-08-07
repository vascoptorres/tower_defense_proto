// Last edited by: Vasco
// Project: vascoptorres.Main
// File: TowerListController.cs
// Created: 06/08/2023 10:15
// Last edited: 07/08/2023 11:26

using System.Collections.Generic;
using UnityEngine;

public class TowerListController : MonoBehaviour{
    [SerializeField]
    private List<TowerSO> _availableTowers;

    [SerializeField]
    private RectTransform _listTransform;

    [SerializeField]
    private GameObject _towerButtonPrefab;

    [SerializeField]
    private TowerPlacementController _towerPlacementController;

    public List<TowerSO> AvailableTowersList{
        get => _availableTowers;
        private set => _availableTowers = value;
    }

    public RectTransform ListTransform{
        get => _listTransform;
        private set => _listTransform = value;
    }

    public GameObject TowerButtonPrefab{
        get => _towerButtonPrefab;
        private set => _towerButtonPrefab = value;
    }

    public void Awake(){
        PopulateTowerList();
    }

    private void PopulateTowerList(){
        CleanList();
        foreach (TowerSO tower in _availableTowers){
            GameObject towerButton = Instantiate(TowerButtonPrefab, ListTransform);
            towerButton.GetComponent<TowerButton>().Initialize(tower, _towerPlacementController);
        }
    }

    private void CleanList(){
        foreach (Transform child in ListTransform){
            Destroy(child.gameObject);
        }
    }
}