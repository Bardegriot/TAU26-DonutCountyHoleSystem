using PrimeTween;
using UnityEngine;

public class DoorSystem : MonoBehaviour
{
    [SerializeField] private GameObject door_01;
    [SerializeField] private GameObject door_02;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    [ContextMenu("Open Door")]
    public void OpenDoor()
    {
        var sequence = Sequence.Create();

        sequence.Chain(Tween.LocalPositionX(door_01.transform, endValue:-1.3f, duration:1.5f, startDelay:.2f, ease: Ease.Linear));
        sequence.Chain(Tween.LocalPositionX(door_02.transform, endValue:1.3f, duration:1.8f));
    }
}
