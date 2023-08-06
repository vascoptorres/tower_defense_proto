// Last edited by: Vasco
// Project: vascoptorres.Main
// File: TowerButton.cs
// Created: 06/08/2023 10:54
// Last edited: 06/08/2023 11:10

using TMPro;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

public class TowerButton : MonoBehaviour{
    [SerializeField]
    private TextMeshProUGUI _name;

    [SerializeField]
    private TextMeshProUGUI _cost;

    [FormerlySerializedAs("_sprite")]
    [SerializeField]
    private Image _image;

    public TextMeshProUGUI Name{
        get => _name;
        private set => _name = value;
    }

    public TextMeshProUGUI Cost{
        get => _cost;
        private set => _cost = value;
    }

    public Image Image{
        get => _image;
        private set => _image = value;
    }

    public void Initialize(TowerSO towerDetails){
        Name.text = towerDetails.Name;
        TowerLevelDetails level1 = towerDetails.GetTowerLevelDetails(1);
        Cost.text = $"<sprite name=\"Gold\"> {level1.Cost}";
        Image.sprite = towerDetails.Sprite;
    }
}