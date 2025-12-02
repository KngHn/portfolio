using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CsSceneLightAreaManager : MonoBehaviour 
{
	SceneSettingValue m_DefaultSceneSetting;
	AmplifyColorEffect m_AmplifyColorEffect;
    Skybox m_skyBox;
    Material m_defalutMaterial;
	Texture m_tx;
	List<CsSceneLightArea> m_listSceneLightArea;

	SceneSettingValue m_CurrentSceneSetting;
	Coroutine m_coroutine;
    
    [SerializeField, Range(0.1f, 10f)]
    float m_flBlendingTime = 1f;

    public Light m_LightValue;
	//Color m_colorDefalutSkyBox;
	[SerializeField]
	Color m_DefalutSkyBoxColor;
	public SceneSettingValue DefaultSceneSetting { get { return m_DefaultSceneSetting; } }
	public AmplifyColorEffect AmplifyColorEffect { get { return m_AmplifyColorEffect; } }
	public List<CsSceneLightArea> EnterSceneLightAreaList { get { return m_listSceneLightArea; } }
	//---------------------------------------------------------------------------------------------------
	void Awake()
	{
        m_listSceneLightArea = new List<CsSceneLightArea>();
		m_coroutine = null;
	}

    //---------------------------------------------------------------------------------------------------
    void Start()
    {
        if (m_LightValue == null) return;
        if (CsIngameData.Instance.InGameCamera.GetComponent<AmplifyColorEffect>() != null)
        {
            m_AmplifyColorEffect = CsIngameData.Instance.InGameCamera.GetComponent<AmplifyColorEffect>();
        }

		if (CsIngameData.Instance.InGameCamera.GetComponent<Skybox>() != null)
		{
			m_skyBox = CsIngameData.Instance.InGameCamera.GetComponent<Skybox>();
#if UNITY_EDITOR
			m_skyBox.material.shader = Shader.Find(m_skyBox.material.shader.name);
#endif
		}

        if (m_skyBox != null)
        {
            m_defalutMaterial = m_skyBox.material;
        }
		if (RenderSettings.skybox.HasProperty("_Tint"))
		{
			RenderSettings.skybox.SetColor("_Tint", m_DefalutSkyBoxColor);
		}
		float flBlendAmount = 0; 
        if (m_AmplifyColorEffect == null)
        {
            m_DefaultSceneSetting = new SceneSettingValue(m_LightValue, RenderSettings.fogColor, RenderSettings.fogStartDistance, RenderSettings.fogEndDistance, m_tx, flBlendAmount, m_defalutMaterial, m_DefalutSkyBoxColor);
        }
        else
        {
            flBlendAmount = m_AmplifyColorEffect.BlendAmount; // 공통
            m_tx = m_AmplifyColorEffect.LutTexture;
            m_DefaultSceneSetting = new SceneSettingValue(m_LightValue, RenderSettings.fogColor, RenderSettings.fogStartDistance, RenderSettings.fogEndDistance, m_tx, flBlendAmount, m_defalutMaterial, m_DefalutSkyBoxColor);
        }

        m_CurrentSceneSetting = m_DefaultSceneSetting;
    }

	//---------------------------------------------------------------------------------------------------
	void OnDestroy()
	{
		if (RenderSettings.skybox.HasProperty("_Tint"))
		{
			RenderSettings.skybox.SetColor("_Tint", m_DefalutSkyBoxColor);
		}
	}

	//---------------------------------------------------------------------------------------------------
	public void SetPlay(CsSceneLightArea csSceneLightArea, bool bisEnter)
	{
		if (csSceneLightArea == null) return;
        if (m_LightValue == null) return;

		if (bisEnter)
		{
			if (m_listSceneLightArea.Contains(csSceneLightArea) == false)
			{
				m_listSceneLightArea.Add(csSceneLightArea);

				if (m_CurrentSceneSetting == m_DefaultSceneSetting)
				{
					if (m_coroutine != null)
					{
						StopCoroutine(m_coroutine);
					}
					m_CurrentSceneSetting = csSceneLightArea.TargetSceneSetting;
					m_coroutine = StartCoroutine(ChangeValue(csSceneLightArea.TargetSceneSetting));
				}
				else
				{
					if (m_CurrentSceneSetting.AreaRank > csSceneLightArea.TargetSceneSetting.AreaRank)  // 낮은수 우선(1,2,3,4,5...)
					{
						if (m_coroutine != null)
						{
							StopCoroutine(m_coroutine);
						}
						m_CurrentSceneSetting = csSceneLightArea.TargetSceneSetting;
						m_coroutine = StartCoroutine(ChangeValue(csSceneLightArea.TargetSceneSetting));
					}
				}
			}
		}
		else
		{
			m_listSceneLightArea.Remove(csSceneLightArea);

			if (m_CurrentSceneSetting == csSceneLightArea.TargetSceneSetting)
			{
				SceneSettingValue SceneSettingValue = null;

				for (int i = 0; i < m_listSceneLightArea.Count; i++)
				{
					if (SceneSettingValue == null || SceneSettingValue.AreaRank > m_listSceneLightArea[i].TargetSceneSetting.AreaRank)
					{
						SceneSettingValue = m_listSceneLightArea[i].TargetSceneSetting;
					}
				}

				if (m_coroutine != null)
				{
					StopCoroutine(m_coroutine);
				}

				if (SceneSettingValue != null)
				{
					m_CurrentSceneSetting = SceneSettingValue;
					m_coroutine = StartCoroutine(ChangeValue(SceneSettingValue));
				}
				else
				{
					m_CurrentSceneSetting = m_DefaultSceneSetting;
					m_coroutine = StartCoroutine(ChangeValue(m_DefaultSceneSetting));
				}
			}
		}
	}

	//---------------------------------------------------------------------------------------------------
	IEnumerator ChangeValue(SceneSettingValue sceneSettingValue)
	{
        float flLightIntensity = m_LightValue.intensity;

        float flLightRotX = m_LightValue.transform.rotation.eulerAngles.x;
        float flLightRotY = m_LightValue.transform.rotation.eulerAngles.y;
		float flEulerX = sceneSettingValue.LightRotationX;
		float flEulerY = sceneSettingValue.LightRotationY;

        float flShadowStrength = m_LightValue.shadowStrength;

		float flFogStart = RenderSettings.fogStartDistance;
		float flflFogEnd = RenderSettings.fogEndDistance;
		float flflBlendAmount = 0;
        if (m_AmplifyColorEffect != null)
        {
            flflBlendAmount = m_AmplifyColorEffect.BlendAmount;
        }
		float flTime = 0;

        m_LightValue.color = sceneSettingValue.LightColor;
		Color colorFog = RenderSettings.fogColor;
		Color colorSkyBox = RenderSettings.skybox.GetColor("_Tint");
		Color SettingColor = colorSkyBox;
		Material materialSkyBox = RenderSettings.skybox;

		m_LightValue.shadowBias = 0.05f;
        m_LightValue.shadowNormalBias = 0.4f;

        if (m_AmplifyColorEffect != null)
        {
			if (m_AmplifyColorEffect.LutTexture != sceneSettingValue.LutTexture)
			{
				m_AmplifyColorEffect.BlendTo(sceneSettingValue.LutTexture, 0.5f, null);
			}
        }

		if (m_skyBox != null)
		{
			Debug.Log("Change m_skyBox");
			m_skyBox.material = sceneSettingValue.MaterialSkyBox;
		}

		if (flEulerX < 0)
		{
			flEulerX = flEulerX + 360;
		}
		else if (flEulerX > 360)
		{
			flEulerX = flEulerX - 360;
		}

		if (flEulerY < 0)
		{
			flEulerY += 360;
		}
		else if (flEulerY > 360)
		{
			flEulerY -= 360;
		}

        Quaternion qtCurrentRotation = m_LightValue.transform.rotation;
        Quaternion qtTargetRotation = Quaternion.Euler(flEulerX, flEulerY, m_LightValue.transform.eulerAngles.z);
		
		while (flTime < 1)
		{
			flTime += Time.deltaTime / m_flBlendingTime;
            if (flTime > 1)
			{
                flTime = 1;
			}

            m_LightValue.transform.rotation = Quaternion.Lerp(qtCurrentRotation, qtTargetRotation, flTime);
            m_LightValue.intensity = Mathf.Lerp(flLightIntensity, sceneSettingValue.LightIntensity, flTime);
            m_LightValue.shadowStrength = Mathf.Lerp(flShadowStrength, sceneSettingValue.ShadowsStrength, flTime);
			RenderSettings.fogStartDistance = Mathf.Lerp(flFogStart, sceneSettingValue.FogStart, flTime);
			RenderSettings.fogEndDistance = Mathf.Lerp(flflFogEnd, sceneSettingValue.FogEnd, flTime);
			RenderSettings.fogColor = Color.Lerp(colorFog, sceneSettingValue.FogColor, flTime);
			SettingColor = Color.Lerp(colorSkyBox, sceneSettingValue.SkyBoxColor, flTime);
			RenderSettings.skybox.SetColor("_Tint", SettingColor);
			//RenderSettings.skybox.Lerp(RenderSettings.skybox, sceneSettingValue.MaterialSkyBox, flTime);

			if (m_AmplifyColorEffect != null)
            {
                m_AmplifyColorEffect.BlendAmount = Mathf.Lerp(flflBlendAmount, sceneSettingValue.BlendAmount, flTime);
            }
			yield return null;
		}
		m_LightValue.intensity = sceneSettingValue.LightIntensity;
        m_LightValue.transform.rotation = qtTargetRotation;
        m_LightValue.shadowStrength = sceneSettingValue.ShadowsStrength;

		if (m_AmplifyColorEffect != null)
        {
            m_AmplifyColorEffect.BlendAmount = sceneSettingValue.BlendAmount;
        }

		m_coroutine = null;
	}
}
