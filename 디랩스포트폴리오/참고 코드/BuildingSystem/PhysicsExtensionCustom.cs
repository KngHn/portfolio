using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;



namespace EasyBuildSystem.Features.Runtime.Extensions
{
    public static partial class PhysicsExtension
    {

        // EBSTuning 충돌관련 phsicsScene을 파라미터로 한 주변의 충돌되는 Sphere형태 체크
        //private static Collider[] sphereColliders = new Collider[MAX_ALLOC_COUNT];
        //public static T[] GetNeighborsTypeBySphere<T>(PhysicsScene physicsScene, Vector3 position, float size, LayerMask layer, QueryTriggerInteraction query = QueryTriggerInteraction.UseGlobal)
        //{
        //    sphereColliders = new Collider[MAX_ALLOC_COUNT];
        //    int ColliderCount = physicsScene.OverlapSphereNonAlloc(position, size, sphereColliders, layer, query);

        //    List<T> types = new List<T>();

        //    for (int i = 0; i < ColliderCount; i++)
        //    {
        //        T type = sphereColliders[i].GetComponentInParent<T>();

        //        if (type != null)
        //        {
        //            if (type is T)
        //            {
        //                if (!types.Contains(type))
        //                {
        //                    types.Add(type);
        //                }
        //            }
        //        }
        //    }

        //    return types.ToArray();
        //}

        //// EBSTuning 충돌관련 phsicsScene을 파라미터로 한 주변의 충돌되는 Box형태 체크 
        //private static Collider[] boxColliders = new Collider[MAX_ALLOC_COUNT];
        //public static T[] GetNeighborsTypeByBox<T>(PhysicsScene physicsScene, Vector3 position, Vector3 size, Quaternion rotation, LayerMask layer, QueryTriggerInteraction query = QueryTriggerInteraction.UseGlobal)
        //{
        //    bool initQueries = Physics.queriesHitTriggers;

        //    Physics.queriesHitTriggers = true;

        //    boxColliders = new Collider[MAX_ALLOC_COUNT];
        //    int colliderCount = physicsScene.OverlapBoxNonAlloc(position, size, boxColliders, rotation, layer, query);

        //    Physics.queriesHitTriggers = initQueries;

        //    List<T> types = new List<T>();

        //    for (int i = 0; i < colliderCount; i++)
        //    {
        //        T type = boxColliders[i].GetComponentInParent<T>();

        //        if (type != null)
        //        {
        //            if (type is T)
        //            {
        //                if (!types.Contains(type))
        //                {
        //                    types.Add(type);
        //                }
        //            }
        //        }
        //    }

        //    return types.ToArray();
        //}

        private static Collider[] colliders = new Collider[MAX_ALLOC_COUNT];
        public static T[] GetNeighborsTypeBySphere<T>(this Scene scene, Vector3 position, float size, LayerMask layer, QueryTriggerInteraction query = QueryTriggerInteraction.UseGlobal)
        {
            int colliderCount = scene.OverlapSphere(position, size, colliders, layer, query);

            List<T> types = new List<T>();

            for (int i = 0; i < colliderCount; i++)
            {
                T type = colliders[i].GetComponentInParent<T>();

                if (type != null)
                {
                    if (type is T)
                    {
                        if (!types.Contains(type))
                        {
                            types.Add(type);
                        }
                    }
                }
            }

            return types.ToArray();
        }

        // EBSTuning 충돌관련 phsicsScene을 파라미터로 한 주변의 충돌되는 Box형태 체크 
        public static T[] GetNeighborsTypeByBox<T>(this Scene scene, Vector3 position, Vector3 size, Quaternion rotation, LayerMask layer, QueryTriggerInteraction query = QueryTriggerInteraction.UseGlobal)
        {
            bool initQueries = Physics.queriesHitTriggers;

            Physics.queriesHitTriggers = true;

            int colliderCount = scene.OverlapBox(position, size, colliders, rotation, layer, query);

            Physics.queriesHitTriggers = initQueries;

            List<T> types = new List<T>();

            for (int i = 0; i < colliderCount; i++)
            {
                T type = colliders[i].GetComponentInParent<T>();

                if (type != null)
                {
                    if (type is T)
                    {
                        if (!types.Contains(type))
                        {
                            types.Add(type);
                        }
                    }
                }
            }

            return types.ToArray();
        }

    }
}

