using UnityEngine;
using UnityEngine.Events;
using System.Collections.Generic;
public class SpriteAttributeSwapper : MonoBehaviour
{
    [SerializeField]
    private UnityEvent Human;

    [SerializeField]
    private UnityEvent Wolf;

    public UnityEvent<string> Human()
    {
        Human.Invoke(_speed);
    }

    public UnityEvent<string> Wolf()
    {
        Wolf.Invoke(_speed);
    }
    
}

