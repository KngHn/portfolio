using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

using EasyBuildSystem.Features.Runtime.Extensions;
using EasyBuildSystem.Features.Runtime.Buildings.Part.Conditions;



namespace EasyBuildSystem.Features.Runtime.Buildings.Part
{
    public partial class BuildingPart : MonoBehaviour
    {
        public partial class GeneralSettings
        {
            //[SerializeField] string id;
            //public string ID { get { return id; } set { id = value; } }

            //EBSTuning 파괴용 collider 등록할 수 있도록 추가
            [SerializeField] GameObject colliderDestroy;

            public GameObject ColliderDestroy { get { return colliderDestroy; } set { colliderDestroy = value; } }

            //EBSTuning 설치시 사운드변수 추가
            [SerializeField]
            string placedSound;

            public string PlacedSound { get { return placedSound; } }
        }

        void Start()
        {
            //EBS
            if (State != StateType.PREVIEW)
            {
                int    setLayer       = LayerMask.NameToLayer("ObjectBase");
                string objectTag      = gameObject.tag;
                this.gameObject.layer = setLayer;

                if (GetGeneralSettings.ColliderDestroy != null)
                {
                    GetGeneralSettings.ColliderDestroy.layer = setLayer;
                    GetGeneralSettings.ColliderDestroy.tag = objectTag;
                }

                if (State == StateType.NONE && GameController.Instance.IsLoadingOrSequence() == false)
                {
                    FAudioController.Instance.Play(GetGeneralSettings.PlacedSound, transform);
                }
            }
        }


        void OnValidate()
        {
#if UNITY_EDITOR
            if (Renderers != null && Renderers.Count != 0)
            {
                Renderer renderer = Renderers[0];

                if (renderer != null && renderer.name.Contains("Indicator"))
                {
                    GetModelSettings.Models.Add(GetComponentsInChildren<Renderer>()[0].gameObject);
                }
            }
#endif

            //if (GetGeneralSettings.Identifier == string.Empty)
            //{
            //    GetGeneralSettings.Identifier = Guid.NewGuid().ToString("N");
            //}
            //EBS
            if (!Application.isPlaying)
            {
                GetModelSettings.Models = GetModelSettings.Models.Where(s => s != null).Distinct().ToList();

                for (int i = 0; i < GetModelSettings.Models.Count; i++)
                {
                    if (i == GetModelSettings.ModelIndex)
                    {
                        GetModelSettings.Models[i].SetActive(true);
                    }
                    else
                    {
                        GetModelSettings.Models[i].SetActive(false);
                    }
                }
            }
            //if (m_PreviewSettings.Material == null)
            //{
            //    m_PreviewSettings.Material = Resources.Load<Material>("Materials/Default_Preview");
            //}
            //else
            //{
            //    if (GraphicsSettings.currentRenderPipeline)
            //    {
            //        m_PreviewSettings.Material.SetColor("_BaseColor", new Color(1, 1, 1, m_PreviewSettings.Material.color.a));
            //    }
            //    else
            //    {
            //        m_PreviewSettings.Material.SetColor("_Color", new Color(1, 1, 1, m_PreviewSettings.Material.color.a));
            //    }
            //}

            if (m_PreviewSettings.Indicator)
            {
#if UNITY_EDITOR
                EditorApplication.delayCall += () =>
                {
                    //if (m_PreviewSettings.GetIndicatorSettings.Object == null)
                    //{
                    //    m_PreviewSettings.GetIndicatorSettings.Object = Resources.Load<GameObject>("Prefabs/Default_Preview_Indicator");
                    //}
                    if (transform.Find("DefaultMaterial") != null)
                    {
                        Material material = transform.Find("DefaultMaterial").GetComponent<MeshRenderer>().material;
                        m_PreviewSettings.Material = new Material(material);
                    }

                    if (m_InstancedIndicatorObject != null)
                    {
                        MeshRenderer indicatorRenderer = m_InstancedIndicatorObject.GetComponent<MeshRenderer>();

                        if (indicatorRenderer)
                        {
                            if (GraphicsSettings.currentRenderPipeline)
                            {
                                indicatorRenderer.sharedMaterial.SetColor("_BaseColor", m_PreviewSettings.GetIndicatorSettings.IndicatorColor);
                            }
                            else
                            {
                                indicatorRenderer.sharedMaterial.SetColor("_Color", m_PreviewSettings.GetIndicatorSettings.IndicatorColor);
                            }

                            if (!m_PreviewSettings.IgnoreRenderers.Contains(indicatorRenderer))
                            {
                                m_PreviewSettings.IgnoreRenderers.Add(indicatorRenderer);
                            }
                        }

                        m_InstancedIndicatorObject.transform.localPosition =
                            m_PreviewSettings.GetIndicatorSettings.OffsetPosition;

                        m_InstancedIndicatorObject.transform.localEulerAngles =
                            m_PreviewSettings.GetIndicatorSettings.OffsetRotation;

                        m_InstancedIndicatorObject.transform.localScale =
                            m_PreviewSettings.GetIndicatorSettings.OffsetScale;

                        m_InstancedIndicatorObject.name = "Preview_Indicator";
                    }
                };
#endif
            }
            else
            {
                HidePreviewIndicator();
            }
        }
        void OnDrawGizmosSelected()
        {
            bool canPlacing = CheckPlacingCondition();
            Gizmos.color = (canPlacing ? Color.cyan : Color.red);

            if (GetPreviewSettings.PreviewElevation)
            {
                Gizmos.DrawRay(transform.position, -transform.up * GetPreviewSettings.PreviewElevationHeight);
            }

            Gizmos.matrix = transform.localToWorldMatrix;
            Gizmos.DrawWireCube(GetModelSettings.ModelBounds.center, GetModelSettings.ModelBounds.size * 1.001f);
        }

        /// <summary>
        /// Change the state of the Building Part.
        /// </summary>
        /// <param name="state">The new state to assign to the Building Part.</param>
        public virtual void ChangeState(StateType state)
        {
            if (m_InstancedIndicatorObject != null)
            {
                m_InstancedIndicatorObject.SetActive(state == StateType.PREVIEW);
            }

            if (Application.isPlaying)
            {
                if (m_State == state)
                {
                    return;
                }
            }

            m_State = state;

            if (state == StateType.PLACED)
            {
                RenderExtension.ChangeMaterialRecursively(Renderers.ToArray(), m_DefaultMaterials, m_PreviewSettings.IgnoreRenderers.ToArray());

                HidePreviewIndicator();

                //EnableChildrenRigidbodies();
                EnableChildrenColliders();
                EnableChildrenAreas();
                EnableChildrenSockets();
            }
            else if (state == StateType.PREVIEW)
            {
                RenderExtension.ChangeMaterialRecursively(Renderers.ToArray(), m_PreviewSettings.Material, m_PreviewSettings.IgnoreRenderers.ToArray());

                ShowPreviewIndicator();

                //DisableChildrenRigidbodies();
                DisableChildrenColliders();
                DisableChildrenAreas();
                DisableChildrenSockets();
            }
            else if (state == StateType.DESTROY)
            {
                RenderExtension.ChangeMaterialRecursively(Renderers.ToArray(), m_PreviewSettings.Material, m_PreviewSettings.IgnoreRenderers.ToArray());

                HidePreviewIndicator();

                //DisableChildrenRigidbodies();
                EnableChildrenColliders();
                DisableChildrenAreas();
                DisableChildrenSockets();
            }
            else if (state == StateType.EDIT)
            {
                RenderExtension.ChangeMaterialRecursively(Renderers.ToArray(), m_PreviewSettings.Material, m_PreviewSettings.IgnoreRenderers.ToArray());

                HidePreviewIndicator();

                //DisableChildrenRigidbodies();
                EnableChildrenColliders();
                DisableChildrenAreas();
                DisableChildrenSockets();
            }
            else if (state == StateType.QUEUE)
            {
                RenderExtension.ChangeMaterialColorRecursively(Renderers.ToArray(), m_PreviewSettings.PlacingColor, m_PreviewSettings.IgnoreRenderers.ToArray());
                RenderExtension.ChangeMaterialRecursively(Renderers.ToArray(), m_PreviewSettings.Material, m_PreviewSettings.IgnoreRenderers.ToArray());

                HidePreviewIndicator();

                //DisableChildrenRigidbodies();
                EnableChildrenColliders();
                EnableChildrenAreas();
                EnableChildrenSockets();
            }

            for (int i = 0; i < m_PreviewSettings.DisableGameObjects.Length; i++)
            {
                if (m_PreviewSettings.DisableGameObjects[i] != null)
                {
                    m_PreviewSettings.DisableGameObjects[i].SetActive(state != StateType.PREVIEW && state != StateType.QUEUE);
                }
            }

            for (int i = 0; i < m_PreviewSettings.DisableMonoBehaviours.Length; i++)
            {
                if (m_PreviewSettings.DisableMonoBehaviours[i] != null)
                {
                    m_PreviewSettings.DisableMonoBehaviours[i].enabled = state != StateType.PREVIEW && state != StateType.QUEUE;
                }
            }

            OnChangedStateEvent.Invoke(state);
        }

        public T GetCondition<T>() where T : BuildingCondition
        {
            for (int i = 0; i < Conditions.Count; i++)
            {
                T condition = Conditions[i] as T;
                if (condition != null)
                    return condition;
            }

            return null;
        }




    }


}
