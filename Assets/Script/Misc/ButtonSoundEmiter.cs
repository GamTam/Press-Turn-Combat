using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ButtonSoundEmitter : MonoBehaviour, ISelectHandler
{
    [SerializeField] private AK.Wwise.Event _selectSound;
    [SerializeField] private AK.Wwise.Event _pressSound;

    private bool _shouldPlaySelectSound;
    
    private void OnEnable()
    {
        _shouldPlaySelectSound = true;
    }

    private void OnDisable()
    {
        _shouldPlaySelectSound = false;
    }

    private void PlayPressSound(BaseEventData eventData)
    {
        _pressSound.Post(gameObject);
    }

    public void OnSelect(BaseEventData eventData)
    {
        if (_shouldPlaySelectSound)
            _selectSound.Post(gameObject);
    }
}
