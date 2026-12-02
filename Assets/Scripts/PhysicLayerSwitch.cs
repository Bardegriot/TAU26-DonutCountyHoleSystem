using System;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class PhysicLayerSwitch : MonoBehaviour
{
    public int m_defaultLayer;

    public int m_holeLayer;

    public int m_sizeThreshold;
    
    [SerializeField] private float _fallDistancethreshold = 3f;
    [SerializeField] private float _sizeChangeSpeed = 3f;
    
    private Transform _parentTransform;
    private bool _hasToCheckHoleSize;
    private Vector3 _initialScale;
    private Vector3 _targetScale;
    
    private Queue<Collider> _itemsToProcess = new Queue<Collider>();

    private void Start()
    {
        _parentTransform = transform.parent;
        _initialScale = _parentTransform.localScale;
    }

    private void FixedUpdate()
    {
        _targetScale = _initialScale * m_sizeThreshold / 2;
        _parentTransform.localScale = Vector3.MoveTowards(_parentTransform.localScale, _targetScale, _sizeChangeSpeed * Time.deltaTime);

        while (_itemsToProcess.Count > 0)
        {
            var item =  _itemsToProcess.Dequeue();
            var sizeRangeDequeued = item.gameObject.GetComponent<SizeRange>();

            if (sizeRangeDequeued.m_hasToPingHoleSize)
            {
                float width = item.bounds.extents.x * 2;
                sizeRangeDequeued.m_hasToPingHoleSize = false;
                item.gameObject.SetActive(false);
                m_sizeThreshold += Mathf.RoundToInt(width);
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log(other.gameObject.layer);
        var sizeRangeEnter = other.GetComponent<SizeRange>();
        if (sizeRangeEnter != null && sizeRangeEnter.m_size <= m_sizeThreshold)
        {
            sizeRangeEnter.m_hasToPingHoleSize  = true;
            other.gameObject.layer = m_holeLayer;
            Collider[] childrenGO = other.GetComponentsInChildren<Collider>();
            if(childrenGO.Length < 1) Debug.Log($"{other.gameObject.name} has {childrenGO.Length} children colliders");
            foreach (Collider go in childrenGO)
            {
                go.gameObject.layer = m_holeLayer;
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        other.gameObject.layer = m_defaultLayer;
        Collider[] chidrenGO = other.GetComponentsInChildren<Collider>();
        foreach (Collider go in chidrenGO)
        {
            go.gameObject.layer = m_defaultLayer;
        }
    
        var sizeRangeExit = other.GetComponent<SizeRange>();
        if (sizeRangeExit != null && other.transform.position.y <= -_fallDistancethreshold / 2)
        {
            if (sizeRangeExit.m_hasToPingHoleSize)
            {
                _itemsToProcess.Enqueue(other);
            }
        }
    }
}
