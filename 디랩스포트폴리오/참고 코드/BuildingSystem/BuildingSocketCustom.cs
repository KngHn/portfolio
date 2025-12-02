using UnityEngine;

using EasyBuildSystem.Features.Runtime.Buildings.Part;



namespace EasyBuildSystem.Features.Runtime.Buildings.Socket
{
    public partial class BuildingSocket : MonoBehaviour
    {

        /// <summary>
        /// Clear the current preview.
        /// </summary>
        public void ClearPreview()
        {
            if (!gameObject.activeSelf)
                return;
            // 필요 없는 내용
            //for (int i = 0; i < transform.childCount; i++)
            //{
            //    if (transform.GetChild(i) != null)
            //    {
            //        if (transform.GetChild(i).name.Contains("Preview"))
            //        {
            //            if (Application.isPlaying)
            //            {
            //                Destroy(transform.GetChild(i).gameObject);
            //            }
            //            else
            //            {
            //                DestroyImmediate(transform.GetChild(i).gameObject, true);
            //            }
            //        }
            //    }
            //}

            if (m_Preview == null)
            {
                return;
            }

            if (Application.isPlaying)
            {
                Destroy(m_Preview.gameObject);
            }
            else
            {
                DestroyImmediate(m_Preview.gameObject, true);
            }

            m_Preview = null;
        }


        /// <summary>
        /// Snap a preview to a specified snapping point settings with an offset rotation.
        /// </summary>
        /// <param name="buildingPart">The Building Part to be snapped.</param>
        /// <param name="offsetSettings">The snapping point settings to snap to.</param>
        /// <param name="offsetRotation">The offset rotation to apply to the snapped Building Part.</param>
        /// <returns>True if the snap operation is successful, false otherwise.</returns>
        public bool Snap(BuildingPart buildingPart, SnappingPointSettings offsetSettings, Vector3 offsetRotation)
        {
            if (buildingPart == null)
            {
                return false;
            }

            buildingPart.transform.SetPositionAndRotation(transform.TransformPoint(offsetSettings.Position), transform.rotation *
                (buildingPart.GetPreviewSettings.CanRotateOnSocket ? Quaternion.Euler(offsetSettings.Rotation + offsetRotation) :
                Quaternion.Euler(offsetSettings.Rotation)));

            if (offsetSettings.Scale != Vector3.one)
            {
                buildingPart.transform.localScale = offsetSettings.Scale;
            }
            else
            {
                buildingPart.transform.localScale = transform.parent != null ?
                    transform.parent.localScale : transform.localScale;
            }

            return true;
        }




    }
}
