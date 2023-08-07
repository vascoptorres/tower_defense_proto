// Last edited by: Vasco
// Project: vascoptorres.Main
// File: TowerButton.cs
// Last edited: 07/08/2023 23:22

using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TowerButton : MonoBehaviour{
    [SerializeField]
    private TextMeshProUGUI _name;

    [SerializeField]
    private TextMeshProUGUI _cost;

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

    public void Initialize(TowerSO towerDetails, TowerPlacementController towerPlacementController){
        GetComponent<Button>().onClick.AddListener(() => {
            towerPlacementController.SetCurrentTower(towerDetails);
        });
        Name.text = towerDetails.Name;
        TowerLevelDetails level1 = towerDetails.GetFirstTowerLevelDetails();
        Cost.text = $"<sprite name=\"Gold\"> {level1.Cost}";
        Image.sprite = towerDetails.Sprite;
    }
}