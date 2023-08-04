using System;
using UnityEngine;

[Serializable]
public class TowerLevelDetails{
    [SerializeField] private int _damage;
    public int Damage{
        get => _damage;
        private set => _damage = value;
    }
    [SerializeField] private float _range;
    public float Range{
        get => _range;
        private set => _range = value;
    }
    [SerializeField] private float _fireRate;
    public float FireRate{
        get => _fireRate;
        private set => _fireRate = value;
    }
    [SerializeField] private int _cost;
    public int Cost{
        get => _cost;
        private set => _cost = value;
    }
    [SerializeField] private int _sellPrice;
    public int SellPrice{
        get => _sellPrice;
        private set => _sellPrice = value;
    }
}
