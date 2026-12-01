using UnityEngine;

public class PhysicLayerSwitch : MonoBehaviour
{
    public int m_defaultLayer;

    public int m_holeLayer;

    public int m_sizeThreshold;

    private void OnTriggerEnter(Collider other)
    {
        // TODO (workshop) : passer l'objet dans m_holeLayer pour qu'il traverse le sol.
        // Si l'objet possède un SizeRange, ne le faire que si sa taille <= m_sizeThreshold.
        Debug.Log(other.gameObject.layer);
        var sizeRange = other.GetComponent<SizeRange>();
        if (sizeRange != null && sizeRange.m_size <= m_sizeThreshold)
        {
            other.gameObject.layer = m_holeLayer;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        other.gameObject.layer = m_defaultLayer;
    }
}
