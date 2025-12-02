using EasyBuildSystem.Features.Runtime.Buildings.Placer;
using EasyBuildSystem.Features.Runtime.Extensions;
using System.Linq;
using UnityEngine;



namespace EasyBuildSystem.Features.Runtime.Buildings.Part.Conditions
{
    public partial class BuildingCollisionCondition : BuildingCondition
    {
        //EBSTuning 충돌 판별용 ignoreLayer, tagmask 추가
        [SerializeField] LayerMask m_ignoreLayer = 1 << 0;

        //EBSTuning 충돌 높이 범위 지정으로 사용할 변수: m_ToleranceHeight
        [SerializeField][Range(0f, 10f)] float m_ToleranceHeight = 0.9f;

        //EBS Tuning soket에 붙을 때 충돌 무시 여부 변수
        [SerializeField] bool m_IgnoreCollisionWhenSnap;

        RaycastHit[] raycastHits = new RaycastHit[256];

        [SerializeField] BuildingActivePylon m_LastActivePylon;

        public BuildingActivePylon GetLastActivePylon
        {
            get
            {
                return m_LastActivePylon;
            }
        }



        void OnDrawGizmosSelected()
        {
            if (!m_ShowGizmos)
            {
                return;
            }

#if UNITY_EDITOR
            if (UnityEditor.Selection.gameObjects.Length > 6)
            {
                return;
            }
#endif

            if (GetBuildingPart == null)
            {
                return;
            }

            Gizmos.color = Color.cyan;

            Gizmos.DrawLine(transform.position + new Vector3(0, 0.1f, 0), transform.position + new Vector3(0, -m_OverlappingRaycastLength, 0));

            bool canPlacing = CheckPlacingCondition();

            Gizmos.matrix = GetBuildingPart.transform.localToWorldMatrix;

            //EBSTuning gizmo y값에 m_ToleranceHeight 값 적용
            Gizmos.color = (canPlacing ? Color.cyan : Color.red) / 2f;
            Gizmos.DrawCube(
                            GetBuildingPart.GetModelSettings.ModelBounds.center,
                            new Vector3(m_Tolerance * GetBuildingPart.GetModelSettings.ModelBounds.size.x,
                                        m_ToleranceHeight * GetBuildingPart.GetModelSettings.ModelBounds.size.y,
                                        m_Tolerance * GetBuildingPart.GetModelSettings.ModelBounds.size.z));

            Gizmos.color = (canPlacing ? Color.cyan : Color.red);
            Gizmos.DrawWireCube(
                                GetBuildingPart.GetModelSettings.ModelBounds.center,
                                new Vector3(m_Tolerance * GetBuildingPart.GetModelSettings.ModelBounds.size.x,
                                            m_ToleranceHeight * GetBuildingPart.GetModelSettings.ModelBounds.size.y,
                                            m_Tolerance * GetBuildingPart.GetModelSettings.ModelBounds.size.z));
        }

        public bool CheckPylonCondition()
        {
            Bounds worldCollisionBounds = GetBuildingPart.transform.GetWorldBounds(GetBuildingPart.GetModelSettings.ModelBounds);
            Collider[] colliders = GetBuildingPart.gameObject.scene.GetNeighborsTypeByBox<Collider>(worldCollisionBounds.center,
                                                                                                    worldCollisionBounds.extents * m_Tolerance,
                                                                                                    GetBuildingPart.transform.rotation,
                                                                                                    m_LayerMask);

            if (
                BuildingPlacer.Instance != null
             && BuildingPlacer.Instance.GetPylongSystem.ActiveSystem)
            {
                foreach (Collider collider in colliders)
                {
                    var activePylon = collider.GetComponent<BuildingActivePylon>();
                    if (activePylon && activePylon.GetMonolithController().IsActiveMonolith())
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        public override bool CheckPlacingCondition()
        {
#if UNITY_EDITOR
#if UNITY_2019_4_OR_NEWER
            if (UnityEditor.SceneManagement.PrefabStageUtility.GetCurrentPrefabStage() != null)
            {
                return true;
            }
#else
            if (UnityEditor.SceneManagement.PrefabStageUtility.GetCurrentPrefabStage() != null)
            {
                return true;
            }
#endif
#endif

            m_LastActivePylon = null;
            Bounds worldCollisionBounds = GetBuildingPart.transform.GetWorldBounds(GetBuildingPart.GetModelSettings.ModelBounds);
            //EBSTuning ContainsSurface 충돌된 콜라이더를 박스 범위로 설정
            Collider[] colliders = GetBuildingPart.gameObject.scene.GetNeighborsTypeByBox<Collider>(worldCollisionBounds.center,
                                                                                                    worldCollisionBounds.extents * m_Tolerance,
                                                                                                    GetBuildingPart.transform.rotation,
                                                                                                    m_LayerMask);

            // furzx
            // Start - 파일런 시스템
            if (
                BuildingPlacer.Instance != null
             && BuildingPlacer.Instance.GetPylongSystem.ActiveSystem)
            {
                bool isFoundPylonSystemComponent = false;
                foreach (Collider collider in colliders)
                {
                    m_LastActivePylon = collider.GetComponent<BuildingActivePylon>();
                    if (m_LastActivePylon)
                    {
                        isFoundPylonSystemComponent = true;
                        break;
                    }
                }

                if (!isFoundPylonSystemComponent)
                    return false;

            }

            colliders = colliders.Where(x => !x.isTrigger).ToArray();
            // End

            bool requiredBuildingPartCollisionSatisfied = !m_RequiredBuildingPartCollision;
            bool requireBuildingSurfacesSatisfied = !m_RequireBuildingSurfaces;

            if (m_PreventOverlapping)
            {
                var hitCount = gameObject.scene.RaycastAll(new Ray(transform.position + new Vector3(0, 0.1f, 0), -transform.up),
                                                           raycastHits,
                                                           m_OverlappingRaycastLength,
                                                           m_LayerMask);

                for (int i = 0; i < hitCount; i++)
                {
                    if (raycastHits[i].collider != null)
                    {
                        BuildingPart buildingPart = raycastHits[i].collider.GetComponentInParent<BuildingPart>();

                        if (buildingPart != null && buildingPart.GetInstanceID() != GetBuildingPart.GetInstanceID())
                        {
                            if (m_IgnoreOverlappingTypes.Length == 0)
                            {
                                return false;
                            }
                            else
                            {
                                if (!m_IgnoreOverlappingTypes.Contains(buildingPart.GetGeneralSettings.Type))
                                {
                                    return false;
                                }
                            }
                        }
                    }

                }
            }

            foreach (Collider collider in colliders)
            {
                if (collider == null)
                    continue;

                if (!m_RequiredBuildingPartCollision && !m_RequireBuildingSurfaces)
                {
                    if (collider != null)
                    {
                        BuildingPart colliderBuildingPart = collider.GetComponentInParent<BuildingPart>();

                        if (colliderBuildingPart != null)
                        {
                            if (colliderBuildingPart.GetInstanceID() != GetBuildingPart.GetInstanceID())
                            {
                                if (m_ShowDebugs)
                                {
                                    Debug.LogWarning($"<b>Easy Build System</b> Colliding with object: ({collider.name}).");
                                }

                                return false;
                            }
                        }
                        else
                        {
                            if (
                                m_ignoreLayer != (m_ignoreLayer | 1 << collider.gameObject.layer)
                             || !m_ableTagMask.Contains(collider.tag))
                            {
                                if (m_ShowDebugs)
                                {
                                    Debug.LogWarning($"<b>Easy Build System</b> Colliding with object: ({collider.name}).");
                                }

                                return false;
                            }
                        }
                    }
                }
                else
                {
                    BuildingPart             colliderBuildingPart     = collider.GetComponentInParent<BuildingPart>();
                    BuildingCollisionSurface buildingCollisionSurface = collider.GetComponent<BuildingCollisionSurface>();

                    if (colliderBuildingPart != null && colliderBuildingPart.GetInstanceID() == GetBuildingPart.GetInstanceID())
                        continue;

                    if (m_ShowDebugs)
                    {
                        Debug.LogWarning($"<b>Easy Build System</b> Colliding with object: ({collider.name}).");
                    }

                    if (m_RequiredBuildingPartCollision && colliderBuildingPart != null)
                    {
                        requiredBuildingPartCollisionSatisfied = true;
                    }

                    if (m_RequireBuildingSurfaces && buildingCollisionSurface != null && ContainsSurface(buildingCollisionSurface.Tag))
                    {
                        requireBuildingSurfacesSatisfied = true;
                    }
                    else
                    {
                        if (m_RequiredBuildingPartCollision && colliderBuildingPart != null)
                        {
                            requiredBuildingPartCollisionSatisfied = true;
                        }
                        else
                        {
                            return false;
                        }
                    }
                }
            }

            //EBSTuning socket에 snap이 아닌 상태에서의 조건 추가
            if (!m_IgnoreCollisionWhenSnap)
            {
                Vector3 size = new Vector3(
                                           worldCollisionBounds.extents.x * m_Tolerance,
                                           worldCollisionBounds.extents.y * m_ToleranceHeight,
                                           worldCollisionBounds.extents.z * m_Tolerance);
                colliders = GetBuildingPart.gameObject.scene.GetNeighborsTypeByBox<Collider>(worldCollisionBounds.center,
                                                                                             size,
                                                                                             GetBuildingPart.transform.rotation,
                                                                                             m_LayerMask)
                            .Where(x => !x.isTrigger).ToArray();

                for (int i = 0; i < colliders.Length; i++)
                {
                    if (m_ignoreLayer != (m_ignoreLayer | 1 << colliders[i].gameObject.layer))
                    {
                        return false;
                    }
                    else
                    {
                        if (!m_ableTagMask.Contains(colliders[i].tag))
                        {
                            return false;
                        }
                    }
                }
            }

            return requiredBuildingPartCollisionSatisfied && requireBuildingSurfacesSatisfied;
        }

        public ObjectMonolithController GetOwnerMonolith()
        {
            Bounds worldCollisionBounds = GetBuildingPart.transform.GetWorldBounds(GetBuildingPart.GetModelSettings.ModelBounds);
            Collider[] colliders = GetBuildingPart.gameObject.scene.GetNeighborsTypeByBox<Collider>(worldCollisionBounds.center,
                                                                                                    worldCollisionBounds.extents * m_Tolerance,
                                                                                                    GetBuildingPart.transform.rotation,
                                                                                                    m_LayerMask);

            foreach (Collider collider in colliders)
            {
                BuildingActivePylon activePylon = collider.GetComponent<BuildingActivePylon>();
                if (activePylon == null)
                    continue;

                ObjectMonolithController ownerMonolith = activePylon.GetMonolithController();
                if (ownerMonolith)
                    return ownerMonolith;
            }

            return null;
        }

    }



}