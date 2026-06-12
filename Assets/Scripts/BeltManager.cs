using System;
using System.Collections.Generic;
using UnityEngine;

public class BeltManager : MonoBehaviour
{
    [SerializeField] private GridMap map;

    public Material material;
    public float beltUpdateRate = 0.032f;
    private float _beltSpeed;
    private List<Belt> _belts = new List<Belt>();

    private float _latsBeltUpdateTime;

    void Awake()
    {
        _beltSpeed = Config.Instance.Belt.animationSpeed;

        map.OnBildingPlaced += _OnBuildindPlaced;
    }

    private void _OnBuildindPlaced(Building building)
    {
        if (building.TryGetComponent(out Belt belt))
        {
            _belts.Add(belt);
        }
    }

    // Update is called once per frame
    void Update()
    {
        material.mainTextureOffset -= Vector2.up * _beltSpeed * Time.deltaTime;

        if (_latsBeltUpdateTime + beltUpdateRate <= Time.time)
        {
            foreach (var belt in _belts)
            {
                belt.BeltUpdate(Time.time - _latsBeltUpdateTime);
            }

            _latsBeltUpdateTime = Time.time;
        }
    }
}
