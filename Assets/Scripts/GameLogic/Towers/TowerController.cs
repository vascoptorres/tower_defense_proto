// Last edited by: Vasco
// Project: vascoptorres.Main
// File: TowerController.cs
// Last edited: 08/08/2023 20:22

using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.EventSystems;

public class TowerController : MonoBehaviour, IPointerClickHandler{
    [SerializeField]
    private Transform _towerRangeTransform;

    [SerializeField, ReadOnly]
    private List<EnemyController> _enemiesInRange;

    private int _enemyLayer;
    private float _nextAttackTime;

    private bool _placed;

    private TowerSO _towerDetails;
    private GameTowerPlacementUtil _towerPlacementUtil;
    private SpriteRenderer _towerRangeSpriteRenderer;

    [Title("References")]
    private SpriteRenderer _towerSpriteRenderer;

    private void Update(){
        if (!_placed || _enemiesInRange.Count == 0 || Time.time < _nextAttackTime) return;
        EnemyController enemyController = GetEnemyInRange();
        if (enemyController == null) return;
        enemyController.TakeDamage(_towerDetails.GetFirstTowerLevelDetails().Damage);
        _nextAttackTime = Time.time + _towerDetails.GetFirstTowerLevelDetails().FireRate;
    }

    private void OnTriggerEnter2D(Collider2D other){
        if (other.gameObject.layer != _enemyLayer) return;
        _enemiesInRange.Add(other.gameObject.GetComponent<EnemyController>());
    }

    private void OnTriggerExit2D(Collider2D other){
        if (other.gameObject.layer != LayerMask.NameToLayer("Enemy")) return;
        _enemiesInRange.Remove(other.gameObject.GetComponent<EnemyController>());
    }

    public void OnPointerClick(PointerEventData eventData){
        if (!_placed) return;
        SetTowerRangeVisibility(!_towerRangeSpriteRenderer.enabled);
    }

    public GameTowerPlacementUtil Initialize(TowerSO towerDetails, int towerLevel){
        _towerSpriteRenderer = GetComponent<SpriteRenderer>();
        _towerDetails = towerDetails;
        _towerSpriteRenderer.sprite = _towerDetails.Sprite;
        TowerLevelDetails towerLevelDetails = _towerDetails.GetTowerLevelDetails(towerLevel);
        _towerRangeTransform.localScale = Vector3.one * towerLevelDetails.Range;
        _towerRangeSpriteRenderer = _towerRangeTransform.GetComponent<SpriteRenderer>();
        _towerPlacementUtil = gameObject.AddComponent<GameTowerPlacementUtil>();
        _towerPlacementUtil.Initialize(_towerSpriteRenderer);
        _enemiesInRange = new List<EnemyController>();
        _placed = false;
        _nextAttackTime = 0;
        _enemyLayer = LayerMask.NameToLayer("Enemy");
        return _towerPlacementUtil;
    }

    private EnemyController GetEnemyInRange(){
        for (int i = 0; i < _enemiesInRange.Count; i++){
            if (_enemiesInRange[i] == null){
                _enemiesInRange.RemoveAt(i);
                i--;
            }
            else{
                return _enemiesInRange[i];
            }
        }

        return null;
    }

    private void SetTowerRangeVisibility(bool visible){
        _towerRangeSpriteRenderer.enabled = visible;
    }

    public void PlaceTower(){
        GetComponent<Collider2D>().isTrigger = false;
        Destroy(_towerPlacementUtil);
        _towerPlacementUtil = null;
        SetTowerRangeVisibility(false);
        _placed = true;
    }
}