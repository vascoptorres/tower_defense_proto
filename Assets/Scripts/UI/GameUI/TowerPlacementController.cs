// Last edited by: Vasco
// Project: vascoptorres.Main
// File: TowerPlacementController.cs
// Last edited: 07/08/2023 23:22

using Sirenix.OdinInspector;
using UnityEngine;

public class TowerPlacementController : MonoBehaviour{
    [Title("References")]
    [SerializeField]
    private Camera _camera;

    [SerializeField]
    private GameObject BaseTowerPrefab;

    [Title("Events")]
    public FuncIntBoolSO CheckGoldEvent;

    public FuncIntBoolSO RemoveGoldEvent;

    private Transform _currentSpawnedTower;
    private GameTowerPlacementUtil _currentSpawnedTowerPlacementUtil;
    private TowerSO _currentTowerDetails;

    private void Reset(){
        _currentSpawnedTower = null;
        _currentTowerDetails = null;
        _currentSpawnedTowerPlacementUtil = null;
        gameObject.SetActive(false);
    }

    private void Update(){
        if (_currentSpawnedTower == null) return;
        _currentSpawnedTower.position = GetMousePosition();

        if (Input.GetMouseButtonDown(0)){
            Debug.Log($"Clicked, can be placed: {_currentSpawnedTowerPlacementUtil.CanBePlaced}");
            if (_currentSpawnedTowerPlacementUtil.CanBePlaced &&
                RemoveGoldEvent.Raise(_currentTowerDetails.GetFirstTowerLevelDetails().Cost)){
                _currentSpawnedTowerPlacementUtil.PlaceTower();
                Reset();
            }
        }
        else if (Input.GetMouseButtonDown(1) || Input.GetKeyDown(KeyCode.Escape)){
            Destroy(_currentSpawnedTower.gameObject);
            Reset();
        }
    }

    private Vector3 GetMousePosition(){
        Vector3 mousePos = _camera.ScreenToWorldPoint(Input.mousePosition);
        mousePos.z = 0;
        return mousePos;
    }

    public void SetCurrentTower(TowerSO towerDetails){
        if (!CheckGoldEvent.Raise(towerDetails.GetFirstTowerLevelDetails().Cost)){
            Debug.Log("Not enough gold to buy this tower!");
            return;
        }

        _currentTowerDetails = towerDetails;
        gameObject.SetActive(true);
        GameObject newTowerGo = Instantiate(BaseTowerPrefab, GetMousePosition(), Quaternion.identity);
        newTowerGo.name = towerDetails.Name;
        _currentSpawnedTower = newTowerGo.transform;
        _currentSpawnedTowerPlacementUtil =
            _currentSpawnedTower.GetComponent<TowerController>().Initialize(towerDetails, 1);
    }
}