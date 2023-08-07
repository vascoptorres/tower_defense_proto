// Last edited by: Vasco
// Project: vascoptorres.Main
// File: PlayerDetailsSO.cs
// Last edited: 07/08/2023 23:22

using Sirenix.OdinInspector;
using UnityEngine;

[CreateAssetMenu(fileName = "PlayerDetailsSO", menuName = "GameSOs/PlayerDetailsSO")]
public class PlayerDetailsSO : SerializedScriptableObject{
    [Title("Details")]
    [SerializeField]
    private int _gold;

    [SerializeField]
    private int _hp;

    [Title("Events")]
    [SerializeField]
    private ActionIntSO _goldUpdated;

    [SerializeField]
    private ActionIntSO _hpUpdated;

    public int Gold{
        get => _gold;
        set{
            _gold = value;
            _goldUpdated.Raise(_gold);
        }
    }

    public int Hp{
        get => _hp;
        set{
            _hp = value;
            _hpUpdated.Raise(_hp);
        }
    }

    public bool RemoveGold(int cost){
        if (Gold < cost){ return false; }

        Gold -= cost;
        return true;
    }

    [Button("Refresh Resources")]
    private void RefreshResources(){
        _goldUpdated.Raise(_gold);
        _hpUpdated.Raise(_hp);
    }
}