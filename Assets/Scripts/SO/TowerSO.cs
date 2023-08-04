using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;

[CreateAssetMenu(fileName = "New Tower", menuName = "GameSOs/New Tower")]
public class TowerSO : SerializedScriptableObject{
   [SerializeField] private string _name;
   public string Name { get => _name;
      private set => _name = value;
   }
   [SerializeField] private Sprite _sprite;
   public Sprite Sprite { get => _sprite;
      private set => _sprite = value;
   }

   [SerializeField] private Dictionary<int, TowerLevelDetails> _towerLevelDetails;
   public Dictionary<int, TowerLevelDetails> TowerLevelDetails { get => _towerLevelDetails;
      private set => _towerLevelDetails = value;
   }
   
}

