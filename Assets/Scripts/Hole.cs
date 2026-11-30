//using DG.Tweening;
using UnityEngine;

public class Hole : MonoBehaviour
{
    public float m_growthFactor = 1.2f;
    public PhysicLayerSwitch m_physicLayerSwitch;

    public void Expand()
    {
        // TODO (workshop) : agrandir le trou (m_growthFactor), par exemple avec DOTween :
        // transform.DOScale(transform.localScale * m_growthFactor, .3f).SetEase(Ease.OutBounce);
        // puis augmenter le seuil de taille de m_physicLayerSwitch.
    }
}
