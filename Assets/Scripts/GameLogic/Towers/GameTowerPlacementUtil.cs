// Last edited by: Vasco
// Project: vascoptorres.Main
// File: GameTowerPlacementUtil.cs
// Last edited: 08/08/2023 20:22

using Sirenix.OdinInspector;
using UnityEngine;

public class GameTowerPlacementUtil : MonoBehaviour{
    [SerializeField, ReadOnly]
    private bool _canBePlaced = true;

    private int _colliderCount;
    private int _enemyLayer;
    private SpriteRenderer _spriteRenderer;

    public bool CanBePlaced{
        get => _canBePlaced;
        private set => _canBePlaced = value;
    }

    private void OnTriggerEnter2D(Collider2D other){
        //Change physics collision matrix to handle this later
        if (other.gameObject.layer == _enemyLayer) return;
        _spriteRenderer.color = Color.red;
        CanBePlaced = false;
        _colliderCount++;
    }

    private void OnTriggerExit2D(Collider2D other){
        if (other.gameObject.layer == _enemyLayer) return;
        _colliderCount--;
        if (_colliderCount == 0){
            CanBePlaced = true;
            _spriteRenderer.color = Color.white;
        }
    }

    public void PlaceTower(){
        GetComponentInParent<TowerController>().PlaceTower();
    }

    public void Initialize(SpriteRenderer towerSpriteRenderer){
        _spriteRenderer = towerSpriteRenderer;
        _enemyLayer = LayerMask.NameToLayer("Enemy");
    }
}