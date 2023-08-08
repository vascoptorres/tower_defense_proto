// Last edited by: Vasco
// Project: vascoptorres.Main
// File: EnemyController.cs
// Last edited: 08/08/2023 20:22

using System;
using System.Collections.Generic;
using DG.Tweening;
using Sirenix.OdinInspector;
using UnityEngine;

public class EnemyController : MonoBehaviour{
    [Title("Details")]
    [SerializeField, InlineEditor, ReadOnly]
    private EnemySO _enemyDetails;

    [SerializeField, ReadOnly]
    private List<Transform> _enemyPath;

    [Title("Events")]
    [SerializeField]
    private ActionIntSO RemoveUserHealth;

    [SerializeField]
    private ActionIntSO AddUserMoney;

    private int _currentHealth;

    private int _currentPathIndex;

    private Action<GameObject> _onEnemyDestroyed;

    SpriteRenderer _spriteRenderer;

    private void Update(){
        if (_enemyPath == null || _enemyPath.Count == 0){
            return;
        }

        if (_currentPathIndex < _enemyPath.Count){
            transform.position = Vector2.MoveTowards(transform.position, _enemyPath[_currentPathIndex].position,
                _enemyDetails.Speed * Time.deltaTime);
            if (Vector2.Distance(transform.position, _enemyPath[_currentPathIndex].position) < 0.05f){
                _currentPathIndex++;
            }
        }
        else{
            RemoveUserHealth.Raise(_enemyDetails.Health);
            _onEnemyDestroyed?.Invoke(gameObject);
            Destroy(gameObject);
        }
    }

    public void Initialize(EnemySO enemyDetails, List<Transform> enemyPath, Action<GameObject> enemyDestroyed){
        _enemyDetails = enemyDetails;
        _onEnemyDestroyed = enemyDestroyed;
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _spriteRenderer.sprite = _enemyDetails.Sprite;
        gameObject.name = _enemyDetails.Name;
        _currentHealth = _enemyDetails.Health;
        _enemyPath = enemyPath;
    }

    public void TakeDamage(int damage){
        _currentHealth -= damage;
        if (_currentHealth <= 0){
            _onEnemyDestroyed?.Invoke(gameObject);
            AddUserMoney.Raise(_enemyDetails.GoldReward);
            Destroy(gameObject);
        }
        else{
            _spriteRenderer.material.DOColor(Color.red, 0.1f).
                OnComplete(() => _spriteRenderer.material.DOColor(Color.white, 0.1f));
        }
    }
}