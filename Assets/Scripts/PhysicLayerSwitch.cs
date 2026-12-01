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

        while (_itemsToProcess.Count >= 0)
        {
            var item =  _itemsToProcess.Dequeue();
            var sizeRangeDequeued = item.gameObject.GetComponent<SizeRange>();

            if (sizeRangeDequeued.m_hasToPingHoleSize = true)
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
        // TODO (workshop) : passer l'objet dans m_holeLayer pour qu'il traverse le sol.
        // Si l'objet possède un SizeRange, ne le faire que si sa taille <= m_sizeThreshold.
        
        Debug.Log(other.gameObject.layer);
        var sizeRangeEnter = other.GetComponent<SizeRange>();
        if (sizeRangeEnter != null && sizeRangeEnter.m_size <= m_sizeThreshold)
        {
            sizeRangeEnter.m_hasToPingHoleSize  = true;
            other.gameObject.layer = m_holeLayer;
        }
    }

    /*private void OnTriggerStay(Collider other)
    {
        if (other.transform.position.y <= -_fallDistancethreshold / 2 && _hasToCheckHoleSize)
        {
            _itemsToProcess.Enqueue(other);
        }
    }*/

    private void OnTriggerExit(Collider other)
    {
        other.gameObject.layer = m_defaultLayer;
        var sizeRangeExit = other.GetComponent<SizeRange>();
        if (sizeRangeExit != null && transform.position.y <= -_fallDistancethreshold)
        {
            if (sizeRangeExit.m_hasToPingHoleSize)
            {
                _itemsToProcess.Enqueue(other);
            }
        }
    }
}
