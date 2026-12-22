/*
 * Edukativní hra zaměřená na elektrické obvody
 * Author: Jakub Pikal
 * Year: 2026
 * Module: Lightbulb
 */

using System.Collections;
using UnityEngine;

/// <summary>
/// Represents a lightbulb circuit component and manages its brightness,
/// visual states, breakage, repair, and interaction with connected circuit nodes.
/// </summary>
public class Lightbulb : CircuitComponent
{
    [SerializeField] private string _breakingGlassKey;
    [SerializeField] private float _brightness;
    [Header("Control Data")]
    [SerializeField] private LightbulbData lightbulbData;
    [SerializeField] private float maxBrightness;

    [Header("Refference set up")]
    [SerializeField] private Light pointLight;
    [SerializeField] private Mesh solid_base;
    [SerializeField] private Mesh broken_base;
    [SerializeField] private GameObject glassSolid;
    [SerializeField] private GameObject glassBroken;
    [SerializeField] private Renderer rend;
    [SerializeField] private MeshFilter meshFilter;

    [Header("Collor States")]
    [SerializeField] private Color OFF;
    [SerializeField] private Color ON_33P;
    [SerializeField] private Color ON_66P;
    [SerializeField] private Color ON_MAX;

    private Vector3[] shardPositions;
    private Quaternion[] shardRotations;
    private MaterialPropertyBlock propertyBlock;
    private bool broken = false;

    private const float PointLightIntensity = 3f;

    /// <summary>
    /// Initializes the lightbulb's visual components and stores the original
    /// positions and rotations of its broken glass shards.
    /// </summary>
    public void Start()
    {
        propertyBlock = new MaterialPropertyBlock();
        RepairLight();

        int numberOfChildren = glassBroken.transform.childCount;
        shardPositions = new Vector3[numberOfChildren];
        shardRotations = new Quaternion[numberOfChildren];
        for (int i = 0; i < numberOfChildren; i++)
        {
            Transform obj = glassBroken.transform.GetChild(i);
            shardPositions[i] = obj.localPosition;
            shardRotations[i] = obj.localRotation;
        }
    }

    private void RepairLight()
    {
        broken = false;

        glassBroken.SetActive(false);
        glassSolid.SetActive(true);

        TurnLightOFF();

        meshFilter.mesh = solid_base;
    }

    private IEnumerator BreakLight()
    {
        broken = true;
        yield return new WaitForSeconds(0.5f);
        isConnected = false;
        LockGrab(false);

        glassBroken.SetActive(true);
        for (int i = 0; i < glassBroken.transform.childCount; i++)
        {
            Transform obj = glassBroken.transform.GetChild(i);
            obj.localPosition = shardPositions[i];
            obj.localRotation = shardRotations[i];
        }
        glassSolid.SetActive(false);
        
        TurnLightOFF();

        meshFilter.mesh = broken_base;
        _audioPlayer.PlaySound(_breakingGlassKey);
        
        SendData(nodeInteraction, false);
    }

    private void TurnLightOFF()
    {
        pointLight.intensity = 0f;
        propertyBlock.SetFloat("_Intensity", 0.0f);
        propertyBlock.SetColor("_Color", OFF);
        rend.SetPropertyBlock(propertyBlock);
    }

    private void SetLightColor(float brightness)
    {
        float intensity = brightness * maxBrightness;

        if(brightness > 0.66f)
        {
            propertyBlock.SetColor("_Color", ON_MAX);
            pointLight.color = ON_MAX;
        }
        else if(brightness > 0.33f)
        {
            propertyBlock.SetColor("_Color", ON_66P);
            pointLight.color = ON_66P;
        }
        else if(brightness > 0.0f)
        {
            propertyBlock.SetColor("_Color", ON_33P);
            pointLight.color = ON_33P;
        }
        else
        {
            TurnLightOFF();
        }

        pointLight.intensity = brightness * PointLightIntensity;
        propertyBlock.SetFloat("_Intensity", intensity);
        rend.SetPropertyBlock(propertyBlock);
    }
    
    public override ComponentData GetComponentData() => lightbulbData;

    public override void SetData(ComponentControlState controlState, ComplexFloat voltage, ComplexFloat current, ComplexFloat R, bool isDC)
    {
        var (state ,brightness)= lightbulbData.GetBrightness(voltage);
        if(state != ComponentControlState.UNCHANGED)
        {
            controlState = state;
        }

        switch(controlState)
        {
            case ComponentControlState.ACTIVE:
                SetLightColor(brightness);
            break;
            case ComponentControlState.INACTIVE:
                TurnLightOFF();
            break;
            case ComponentControlState.REPAIR:
                RepairLight();
            break;
            case ComponentControlState.BROKEN:
                if(!broken) StartCoroutine(BreakLight());
            break;
        }
    }

    /// <summary>
    /// Initializes the lightbulb with the specified data and updates its displayed properties
    /// according to the current level difficulty.
    /// </summary>
    /// <param name="lightbulbData">Data defining the lightbulb's electrical properties.</param>
    public void LoadLightbulb(LightbulbData lightbulbData)
    {
        this.lightbulbData = lightbulbData;
        ComponentPropertyData[] data;
        if(PersistanceManager.GetLevelDifficulty() == LevelDifficulty.EASY) {
            data = new ComponentPropertyData[]
            {
                new ComponentPropertyData
                {
                    label = "Odpor",
                    value = NodeCalculationModel.FormatValue(lightbulbData.Resistance, ElectricalQuantityType.RESISTANCE)
                },
                new ComponentPropertyData
                {
                    label = "Pracovní Napětí",
                    value = NodeCalculationModel.FormatValue(lightbulbData.RatedVoltage, ElectricalQuantityType.VOLTAGE)
                },
                new ComponentPropertyData
                {
                    label = "Maximální Napětí",
                    value = NodeCalculationModel.FormatValue(lightbulbData.MaxVoltage, ElectricalQuantityType.VOLTAGE)
                }
            };
        }
        else
        {
            ComplexFloat I = lightbulbData.MaxVoltage / lightbulbData.Resistance;
            data = new ComponentPropertyData[]
            {
                new ComponentPropertyData
                {
                    label = "Odpor",
                    value = NodeCalculationModel.FormatValue(lightbulbData.Resistance, ElectricalQuantityType.RESISTANCE)
                },
                new ComponentPropertyData
                {
                    label = "Maximální Výkon",
                    value = NodeCalculationModel.FormatValue(lightbulbData.MaxVoltage * I, ElectricalQuantityType.VOLTAGE)
                }
            };
        }
        _componentPropertyPanel.SetData(data, "Žárovka");
    }

    [ContextMenu("Test Brightness")]
    private void LoadSetUp()
    {
        propertyBlock = new MaterialPropertyBlock();
        SetLightColor(_brightness);
    }

    [ContextMenu("Repair")]
    private void RepairContextMenu()
    {
        propertyBlock = new MaterialPropertyBlock();
        SetData(ComponentControlState.REPAIR, new ComplexFloat(),new ComplexFloat(),new ComplexFloat(), false);
    }

    public override bool CanConnectToNode() {
        if(nodeInteraction == null) return false;
        return !broken && nodeInteraction.CanConnect(lightbulbData.type);
    }
}
