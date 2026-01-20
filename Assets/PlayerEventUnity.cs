using UnityEngine;
using UnityEngine.Events;

public class PlayerEventUnity : MonoBehaviour
{
    public UnityEvent OnDamaged;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.H))
        {
            OnDamaged.Invoke();
        }
    }
}
