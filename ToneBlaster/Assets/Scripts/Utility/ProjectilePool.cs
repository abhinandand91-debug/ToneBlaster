using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ProjectilePool : MonoBehaviour
{
    [SerializeField] private Rigidbody2D projectilePrefab;
    [SerializeField] private int initialSize = 10;

    private ObjectPool<Rigidbody2D> pool;

    private void Awake()
    {
        pool = new ObjectPool<Rigidbody2D>(projectilePrefab, initialSize, transform);
    }

    public Rigidbody2D Get()
    {
        return pool.Get();
    }

    public void Release(Rigidbody2D obj)
    {
        pool.Release(obj);
    }
}