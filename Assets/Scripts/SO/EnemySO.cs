// Last edited by: Vasco
// Project: vascoptorres.Main
// File: EnemySO.cs
// Last edited: 08/08/2023 20:23

using Sirenix.OdinInspector;
using UnityEngine;

[CreateAssetMenu(fileName = "New Enemy", menuName = "GameSOs/Enemies/New Enemy")]
public class EnemySO : SerializedScriptableObject{
    [SerializeField]
    private string _name;

    [SerializeField]
    private Sprite _sprite;

    [SerializeField]
    private int _health;

    [SerializeField]
    private int _speed;

    [SerializeField]
    private int _goldReward;

    public string Name{
        get => _name;
        private set => _name = value;
    }

    public Sprite Sprite{
        get => _sprite;
        private set => _sprite = value;
    }

    public int Health{
        get => _health;
        private set => _health = value;
    }

    public int Speed{
        get => _speed;
        private set => _speed = value;
    }

    public int GoldReward{
        get => _goldReward;
        private set => _goldReward = value;
    }
}