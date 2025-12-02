using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class MapZoomAndMoveController : MonoBehaviour
{
    [SerializeField]
    int zoomChangeValue = 10;
    [SerializeField]
    float moveChangeValue = 10f;
    [SerializeField]
    float minFieldOfView = 200f;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        float wheelInput = Input.GetAxis("Mouse ScrollWheel");
        if (MapManager.Instance == null) return;
        if (MapManager.Instance.MapCamera == null) return;
        if(wheelInput > 0)
        {
            if(MapManager.Instance.MapCamera.fieldOfView > minFieldOfView)
            {
                MapManager.Instance.MapCamera.fieldOfView -= wheelInput * zoomChangeValue;
            }
            else
            {
                MapManager.Instance.MapCamera.fieldOfView = minFieldOfView;
            }
            MapManager.Instance.SettingMapCamera.SetMoveRange();
            
            UpdateMap();
        }
        else if(wheelInput < 0)
        {
            if(MapManager.Instance.MapCamera.fieldOfView < MapManager.Instance.SettingMapCamera.MaxCameraFieldOfView)
            {
                MapManager.Instance.MapCamera.fieldOfView -= wheelInput * zoomChangeValue;
                if (MapManager.Instance.MapCamera.fieldOfView > MapManager.Instance.SettingMapCamera.MaxCameraFieldOfView)
                {
                    MapManager.Instance.MapCamera.fieldOfView = MapManager.Instance.SettingMapCamera.MaxCameraFieldOfView;
                }
                else
                {
                    
                }
            }
            else
            {
                MapManager.Instance.MapCamera.fieldOfView = MapManager.Instance.SettingMapCamera.MaxCameraFieldOfView;
            }
            MapManager.Instance.SettingMapCamera.SetMoveRange();

            UpdateMap();
        }
    }

    void UpdateMap()
    {
        if (MapManager.Instance == null) return;
        if (MapManager.Instance.MapCamera == null) return;
        if (MapManager.Instance.SettingMapCamera == null) return;
        float range = MapManager.Instance.SettingMapCamera.MoveRange;

        if (MapManager.Instance.MapCamera.transform.position.x > range)
        {
            Vector3 newVector = new Vector3(range, MapManager.Instance.MapCamera.transform.position.y, MapManager.Instance.MapCamera.transform.position.z);
            MapManager.Instance.MapCamera.transform.position = newVector;
        }
        else if (MapManager.Instance.MapCamera.transform.position.x < range * -1)
        {
            Vector3 newVector = new Vector3(range * -1, MapManager.Instance.MapCamera.transform.position.y, MapManager.Instance.MapCamera.transform.position.z);
            MapManager.Instance.MapCamera.transform.position = newVector;
        }

        if (MapManager.Instance.MapCamera.transform.position.z > range)
        {
            Vector3 newVector = new Vector3(MapManager.Instance.MapCamera.transform.position.x, MapManager.Instance.MapCamera.transform.position.y, range);
            MapManager.Instance.MapCamera.transform.position = newVector;
        }
        else if (MapManager.Instance.MapCamera.transform.position.z < range * -1)
        {
            Vector3 newVector = new Vector3(MapManager.Instance.MapCamera.transform.position.x, MapManager.Instance.MapCamera.transform.position.y, range * -1);
            MapManager.Instance.MapCamera.transform.position = newVector;
        }

        if (UIScreenManager.Instance.GetCurrentPopup<UIPopupWorldMap>())
        {
            MapManager.Instance.HideToolTip();
        }
    }

    public void MoveMap(Vector3 startpos, Vector3 dragPos)
    {
        if (MapManager.Instance == null) return;
        if (MapManager.Instance.MapCamera == null) return;
        if (MapManager.Instance.SettingMapCamera == null) return;
        float range = MapManager.Instance.SettingMapCamera.MoveRange;
        Vector3 deltaPosition = (dragPos - startpos) * - 1.0f;
        MapManager.Instance.MapCamera.transform.position += deltaPosition * moveChangeValue * Time.deltaTime;
        if(MapManager.Instance.MapCamera.transform.position.x > range)
        {
            Vector3 newVector = new Vector3(range, MapManager.Instance.MapCamera.transform.position.y, MapManager.Instance.MapCamera.transform.position.z);
            MapManager.Instance.MapCamera.transform.position = newVector;
        }
        else if(MapManager.Instance.MapCamera.transform.position.x < range * -1)
        {
            Vector3 newVector = new Vector3(range * -1, MapManager.Instance.MapCamera.transform.position.y, MapManager.Instance.MapCamera.transform.position.z);
            MapManager.Instance.MapCamera.transform.position = newVector;
        }

        if(MapManager.Instance.MapCamera.transform.position.z > range)
        {
            Vector3 newVector = new Vector3(MapManager.Instance.MapCamera.transform.position.x, MapManager.Instance.MapCamera.transform.position.y, range);
            MapManager.Instance.MapCamera.transform.position = newVector;
        }
        else if(MapManager.Instance.MapCamera.transform.position.z < range * -1)
        {
            Vector3 newVector = new Vector3(MapManager.Instance.MapCamera.transform.position.x, MapManager.Instance.MapCamera.transform.position.y, range * -1);
            MapManager.Instance.MapCamera.transform.position = newVector;
        }


    }
}
