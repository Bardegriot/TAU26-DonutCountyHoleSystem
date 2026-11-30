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
    }

    private void OnTriggerExit(Collider other)
    {
        // TODO (workshop) : remettre l'objet dans m_defaultLayer.
    }
}
