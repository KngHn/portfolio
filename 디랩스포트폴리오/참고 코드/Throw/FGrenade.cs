using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class FGrenade : MonoBehaviour
{
    [NotNull]
    public FExplosive explosive;

    public UnityEngine.Events.UnityEvent onInit;
    public UnityEngine.Events.UnityEvent onExplode;
    public UnityEngine.Events.UnityEvent onDestroy;
    public UnityEngine.Events.UnityEvent<List<ObjectHPController>> onDamage;
    public FGrenadeInstantiateData instantiateData;

    Rigidbody _rigidbody;

    // Use this for initialization
    void Start()
    {
        //ApplyInstantiateData();
    }

    private void OnDisable()
    {
        onInit.RemoveAllListeners();
        onExplode.RemoveAllListeners();
        onDamage.RemoveAllListeners();
        onDestroy.RemoveAllListeners();
    }

    public void SetInstantiateData(Vector3 pos, Vector3 force, Int64 accoundDBID)
    {
        instantiateData = new FGrenadeInstantiateData(pos, force, accoundDBID);
    }

    public void ApplyInstantiateData()
    {
        transform.position = instantiateData.pos;

        explosive.Init();
        explosive.SetSender(instantiateData.accoundDBID);

        onInit.Invoke();

        explosive.onExplode.AddListener(() =>
        {
            onExplode.Invoke();
        });

        explosive.onDamage.AddListener(targets =>
        {
            onDamage.Invoke(targets);
        });

        explosive.onDestroy.AddListener(() =>
        {
            InitRigidbody();
            onDestroy.Invoke();
        });


        InitRigidbody();
        _rigidbody.AddForce(instantiateData.force, ForceMode.Impulse);
        _rigidbody.AddTorque(Random.Range(0, 500), Random.Range(0, 500), Random.Range(0, 500));
    }

    protected virtual void OnCollisionEnter(Collision collision)
    {
        if (explosive.method == FExplosive.ExplosiveMethod.collisionEnter)
        {
            InitRigidbody();
        }
    }

    public void InitRigidbody()
    {
        if (!_rigidbody)
        {
            _rigidbody = GetComponent<Rigidbody>();
        }

        _rigidbody.velocity = Vector3.zero;
        _rigidbody.angularVelocity = Vector3.zero;
    }

    public void ExplosionForce(Vector3 position)
    {
        transform.position = position;
        explosive.onExplode.Invoke();
        explosive.ExplosionForce();
    }

    public FDamage GetDamage()
    {
        return explosive.damage;
    }
}

[System.Serializable]
public class FGrenadeInstantiateData
{
    public Vector3 pos;
    public Vector3 force;
    public Int64 accoundDBID;

    public FGrenadeInstantiateData(Vector3 pos, Vector3 force, Int64 accoundDBID)
    {
        this.pos = pos;
        this.force = force;
        this.accoundDBID = accoundDBID;
    }
}