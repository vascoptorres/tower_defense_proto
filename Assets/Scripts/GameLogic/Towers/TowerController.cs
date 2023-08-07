// Last edited by: Vasco
// Project: vascoptorres.Main
// File: TowerController.cs
// Last edited: 07/08/2023 23:22

using Sirenix.OdinInspector;
using UnityEngine;

public class TowerController : MonoBehaviour{
    [SerializeField]
    private Transform _towerRangeTransform;

    private TowerSO _towerDetails;
    private GameTowerPlacementUtil _towerPlacementUtil;
    private SpriteRenderer _towerRangeSpriteRenderer;

    [Title("References")]
    private SpriteRenderer _towerSpriteRenderer;

    public GameTowerPlacementUtil Initialize(TowerSO towerDetails, int towerLevel){
        _towerSpriteRenderer = GetComponent<SpriteRenderer>();
        _towerDetails = towerDetails;
        _towerSpriteRenderer.sprite = _towerDetails.Sprite;
        TowerLevelDetails towerLevelDetails = _towerDetails.GetTowerLevelDetails(towerLevel);
        _towerRangeTransform.localScale = Vector3.one * towerLevelDetails.Range;
        _towerRangeSpriteRenderer = _towerRangeTransform.GetComponent<SpriteRenderer>();
        _towerPlacementUtil = gameObject.AddComponent<GameTowerPlacementUtil>();
        _towerPlacementUtil.Initialize(_towerSpriteRenderer);
        return _towerPlacementUtil;
    }

    public void SetTowerRangeVisibility(bool visible){
        _towerRangeSpriteRenderer.enabled = visible;
    }

    public void PlaceTower(){
        GetComponent<Collider2D>().isTrigger = false;
        Destroy(_towerPlacementUtil);
        _towerPlacementUtil = null;
        SetTowerRangeVisibility(false);
    }
}