using EasyBuildSystem.Features.Runtime.Buildings.Part.Conditions;
using EasyBuildSystem.Features.Runtime.Buildings.Placer;
using I2.Loc;
using TMPro;
using UnityEngine;
using static EasyBuildSystem.Features.Runtime.Buildings.Placer.BuildingPlacer;



public class UIViewBuildMode : UIPopup
{
    public TextMeshProUGUI txtEnergy;
    public TextMeshProUGUI txtEnergy_Add;
    public TextMeshProUGUI txtEnergy_Max;

    public TextMeshProUGUI txtBuild;
    public TextMeshProUGUI txtBuild_Add;
    public TextMeshProUGUI txtBuild_Max;

    public TextMeshProUGUI txtKeyGuild;

    public Color colorNormal = Color.white;
    public Color colorError = Color.red;

    FItemBuilder              CurrentBuildItem;
    ObjectBuildingController  CurrentBuildingController = null;
    PlanetBehaviour           CurrentPlanet;
    BuildMode                 CurrentBuildMode = 0;

    [SerializeField]
    Transform                 TopView;



    public override void Show()
    {
        base.Show();

        // GameController.Instance.SetShortcut(false);
    }

    public override void Hide()
    {
        base.Hide();

        // GameController.Instance.SetShortcut(true);
    }

    public void Show(FItemBuilder item)
    {
        CurrentBuildItem = item;

        TopView.gameObject.SetActive(!PlanetManager.IsPublicPlanet(PlayerDataManager.Instance.planetSelectData.MapIndex));
        if (TopView.gameObject.activeSelf == true)
        {
            CurrentPlanet = PlanetManager.Instance.GetPlanet(PlayerDataManager.Instance.planetSelectData.MapIndex, PlayerDataManager.Instance.planetSelectData.PlanetDBID);
        }
    }

    private void Update()
    {
        if (CurrentPlanet == null)
        {
            PrintDefaultValue(Color.green);
            return;
        }

        switch (CurrentBuildMode)
        {
            case BuildMode.PLACE:
                PrintPlaceModeStatus();
                break;
            case BuildMode.DESTROY:
                PrintDestroyModeStatus();
                break;
            default:
                PrintDefaultValue(Color.green);
                break;
        }
    }

    public void PrintPlaceModeStatus()
    {
        int currentEnergy = 0;
        int currentBuild = 0;
        int maxEnergy = 0;
        int maxBuild = 0;
        int consumeEnergy = 0;
        int consumeBuild = 0;

        ObjectMonolithController  monolith = BuildingPlacerControlManager.Instance.FindMonolithAtPoint(GameController.Instance.Player.transform.position);
        if (monolith != null)
        {
            maxEnergy = monolith.max_energy_capacity;
            maxBuild  = monolith.max_build_capacity;

            Protocol.MonolithCapacity capacity = CurrentPlanet.GetMonolithCapacity(monolith.objOID);
            if (capacity != null)
            {
                currentEnergy = capacity.CurEnergyCapacity;
                currentBuild  = capacity.CurBuildCapacity;
            }
        }

        var data = TBL_ObjectBuildingLevel.TBL_ObjectBuildingLevel.GetList().Find(y => y.group_index == CurrentBuildItem.constructIndex);
        if (data != null)
        {
            consumeEnergy = data.consume_energy_capacity;
            consumeBuild  = data.consume_build_capacity;
        }

        txtEnergy_Add.color = Color.green;
        txtBuild_Add.color  = Color.green;

        //Energy
        txtEnergy.text     = UtilityHelper.GetCommaString(currentEnergy);
        txtEnergy_Add.text = $"(+{UtilityHelper.GetCommaString(consumeEnergy)})";
        txtEnergy_Max.text = $"/{UtilityHelper.GetCommaString(maxEnergy)}";

        if (currentEnergy + consumeEnergy > maxEnergy)
        {
            txtEnergy.color = colorError;
        }
        else
        {
            txtEnergy.color = colorNormal;
        }

        //Build
        txtBuild.text     = UtilityHelper.GetCommaString(currentBuild);
        txtBuild_Add.text = $"(+{UtilityHelper.GetCommaString(consumeBuild)})";
        txtBuild_Max.text = $"/{UtilityHelper.GetCommaString(maxBuild)}";

        if (currentBuild + consumeBuild > maxBuild)
        {
            txtBuild.color = colorError;
        }
        else
        {
            txtBuild.color = colorNormal;
        }
    }

    
    public void PrintDestroyModeStatus()
    {
        int currentEnergy = 0;
        int currentBuild = 0;
        int maxEnergy = 0;
        int maxBuild = 0;
        int consumeEnergy = 0;
        int consumeBuild = 0;

        ObjectMonolithController  monolith = BuildingPlacerControlManager.Instance.FindMonolithAtPoint(GameController.Instance.Player.transform.position);

        if (monolith != null)
        {
            maxEnergy = monolith.max_energy_capacity;
            maxBuild  = monolith.max_build_capacity;

            Protocol.MonolithCapacity capacity = CurrentPlanet.GetMonolithCapacity(monolith.objOID);
            if (capacity != null)
            {
                currentEnergy = capacity.CurEnergyCapacity;
                currentBuild  = capacity.CurBuildCapacity;
            }
        }

        if (CurrentBuildingController != null)
        {
            consumeEnergy = CurrentBuildingController.consume_energy_capacity;
            consumeBuild  = CurrentBuildingController.consume_build_capacity;
        }

        txtEnergy_Add.color = colorError;
        txtBuild_Add.color  = colorError;

        txtEnergy.text     = UtilityHelper.GetCommaString(currentEnergy);
        txtEnergy_Add.text = $"(-{UtilityHelper.GetCommaString(consumeEnergy)})";
        txtEnergy_Max.text = $"/{UtilityHelper.GetCommaString(maxEnergy)}";

        txtBuild.text     = UtilityHelper.GetCommaString(currentBuild);
        txtBuild_Add.text = $"(-{UtilityHelper.GetCommaString(consumeBuild)})";
        txtBuild_Max.text = $"/{UtilityHelper.GetCommaString(maxBuild)}";

        if (currentEnergy - consumeEnergy > maxEnergy)
        {
            txtEnergy.color = colorError;
        }
        else
        {
            txtEnergy.color = colorNormal;
        }

        if (currentBuild - consumeBuild > maxBuild)
        {
            txtBuild.color = colorError;
        }
        else
        {
            txtBuild.color = colorNormal;
        }
    }

    public void SetKeyGuideText(BuildMode _state)
    {
        this.CurrentBuildMode = _state;
        Localize localeTxtKeyGuild = txtKeyGuild.GetComponent<Localize>();
        string term = "";
        if (localeTxtKeyGuild != null)
        {
            if (_state == BuildMode.PLACE)
            {
                term = "building_mode_keyguide02";
            }
            else
            {
                term = "demolition_mode_end";
            }
            localeTxtKeyGuild.Term = term;
            txtKeyGuild.text = LocalizationManager.GetTranslation(localeTxtKeyGuild.Term);
        }
    }

    public void PrintDefaultValue(Color _Color)
    {
        txtBuild.text = "0";
        txtBuild_Add.text = $"(-{UtilityHelper.GetCommaString(0)})";
        txtBuild_Max.text = "/ 0";
        txtBuild_Add.color = _Color;

        txtEnergy.text = "0";
        txtEnergy_Add.text = $"(-{UtilityHelper.GetCommaString(0)})";
        txtEnergy_Max.text = "/ 0";
        txtEnergy_Add.color = colorError;
    }

    public override bool HasMouseControl()
    {
        return false;
    }

    public override void Release()
    {
    }

    public void SetTargetDemolishBuilding(ObjectBuildingController _buildingObject)
    {
        if (CurrentBuildingController == _buildingObject)
            return;
        CurrentBuildingController = _buildingObject;
    }
}
