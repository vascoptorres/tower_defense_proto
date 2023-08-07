// Last edited by: Vasco
// Project: vascoptorres.Main
// File: PlayerController.cs
// Last edited: 07/08/2023 23:22

using Sirenix.OdinInspector;
using UnityEngine;

public class PlayerController : MonoBehaviour{
    [Title("Details")]
    public PlayerDetailsSO PlayerDetails;

    [Title("Events")]
    public FuncIntBoolSO CheckGoldEvent;

    public FuncIntBoolSO RemoveGoldEvent;

    public void OnEnable(){
        PlayerDetails.Gold = 400;
        PlayerDetails.Hp = 20;
        CheckGoldEvent.Subscribe(CheckGold);
        RemoveGoldEvent.Subscribe(RemoveGold);
    }

    public void OnDisable(){
        CheckGoldEvent.Unsubscribe(CheckGold);
        RemoveGoldEvent.Unsubscribe(RemoveGold);
    }

    private bool CheckGold(int cost){
        return PlayerDetails.Gold >= cost;
    }

    private bool RemoveGold(int cost){
        return PlayerDetails.RemoveGold(cost);
    }
}