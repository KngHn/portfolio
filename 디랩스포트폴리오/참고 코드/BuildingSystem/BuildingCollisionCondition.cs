/// <summary>
/// Project : Easy Build System
/// Class : BuildingCollisionCondition.cs
/// Namespace : EasyBuildSystem.Features.Runtime.Buildings.Part.Conditions
/// Copyright : © 2015 - 2022 by PolarInteractive
/// </summary>

using UnityEngine;



namespace EasyBuildSystem.Features.Runtime.Buildings.Part.Conditions
{
    [BuildingCondition("Building Collision Condition",
        "This condition checks if the Building Part avoids collisions with undesired colliders during the preview state.\n\n" +
        "You can find more information on the Building Collision Condition component in the documentation.", 2)]
    public partial class BuildingCollisionCondition : BuildingCondition
    {
        #region Fields

        [SerializeField] LayerMask m_LayerMask = 1 << 0;

        [SerializeField] FTagMask m_ableTagMask = new FTagMask("ObjectBuilding", "Untagged");
        
        [SerializeField] [Range(0f, 10f)] float m_Tolerance = 0.9f;
        
        [SerializeField] bool m_PreventOverlapping = false;

        [SerializeField] float m_OverlappingRaycastLength = 0.5f;

        [SerializeField, BuildingType] string[] m_IgnoreOverlappingTypes;

        [SerializeField] bool m_RequiredBuildingPartCollision = false;
        
        [SerializeField] bool m_RequireBuildingSurfaces = false;

        [SerializeField] string[] m_BuildingSurfaceTags;

        [SerializeField] bool m_ShowDebugs = false;

        [SerializeField] bool m_ShowGizmos = true;

        #endregion

        public void SetLayerMask(string[] layerNames)
        {
            m_LayerMask = 0;

            foreach (string name in layerNames)
            {
                int layerIndex = LayerMask.NameToLayer(name);

                if (layerIndex != -1)
                {
                    m_LayerMask |= 1 << layerIndex;
                }
                else
                {
                    Debug.LogError("Layer '" + name + "' does not exist.");
                }
            }
        }


        #region Unity Methods


        #endregion

        #region Internal Methods

 

        bool ContainsSurface(string tag)
        {
            for (int i = 0; i < m_BuildingSurfaceTags.Length; i++)
            {
                if (tag == m_BuildingSurfaceTags[i])
                {
                    return true;
                }
            }

            return false;
        }

        #endregion
    }
}