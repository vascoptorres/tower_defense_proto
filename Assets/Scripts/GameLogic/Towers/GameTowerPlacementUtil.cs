// Last edited by: Vasco
// Project: vascoptorres.Main
// File: GameTowerPlacementUtil.cs
// Last edited: 07/08/2023 23:22

using Sirenix.OdinInspector;
using UnityEngine;

public class GameTowerPlacementUtil : MonoBehaviour{
    [SerializeField, ReadOnly]
    private bool _canBePlaced = true;

    private int _colliderCount;
    private SpriteRenderer _spriteRenderer;

    public bool CanBePlaced{
        get => _canBePlaced;
        private set => _canBePlaced = value;
    }

    private void OnTriggerEnter2D(Collider2D other){
        _spriteRenderer.color = Color.red;
        CanBePlaced = false;
        _colliderCount++;
    }

    private void OnTriggerExit2D(Collider2D other){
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
    }
}