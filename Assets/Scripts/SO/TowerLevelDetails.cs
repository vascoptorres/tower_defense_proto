// Last edited by: Vasco
// Project: vascoptorres.Main
// File: TowerLevelDetails.cs
// Created: 04/08/2023 20:30
// Last edited: 06/08/2023 11:10

using System;
using UnityEngine;

[Serializable]
public class TowerLevelDetails{
    [SerializeField]
    private int _damage;

    [SerializeField]
    private float _range;

    [SerializeField]
    private float _fireRate;

    [SerializeField]
    private int _cost;

    [SerializeField]
    private int _sellPrice;

    public int Damage{
        get => _damage;
        private set => _damage = value;
    }

    public float Range{
        get => _range;
        private set => _range = value;
    }

    public float FireRate{
        get => _fireRate;
        private set => _fireRate = value;
    }

    public int Cost{
        get => _cost;
        private set => _cost = value;
    }

    public int SellPrice{
        get => _sellPrice;
        private set => _sellPrice = value;
    }
}