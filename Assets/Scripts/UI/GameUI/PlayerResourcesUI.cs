// Last edited by: Vasco
// Project: vascoptorres.Main
// File: PlayerResourcesUI.cs
// Last edited: 07/08/2023 23:22

using Sirenix.OdinInspector;
using TMPro;
using UnityEngine;

public class PlayerResourcesUI : MonoBehaviour{
    [Title("References")]
    [SerializeField]
    private TextMeshProUGUI _goldText;

    [SerializeField]
    private TextMeshProUGUI _hpText;

    [Title("Events")]
    [SerializeField]
    private ActionIntSO _goldUpdated;

    [SerializeField]
    private ActionIntSO _hpUpdated;

    private void OnEnable(){
        _goldUpdated.Subscribe(UpdateGold);
        _hpUpdated.Subscribe(UpdateHp);
    }

    private void OnDisable(){
        _goldUpdated.Unsubscribe(UpdateGold);
        _hpUpdated.Unsubscribe(UpdateHp);
    }

    private void UpdateHp(int hpValue){
        _hpText.text = hpValue.ToString();
    }

    private void UpdateGold(int goldValue){
        _goldText.text = goldValue.ToString();
    }
}