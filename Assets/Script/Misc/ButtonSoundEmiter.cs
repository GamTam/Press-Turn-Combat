using System;
using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ButtonSoundEmitter : MonoBehaviour, ISelectHandler
{
    [SerializeField] private AK.Wwise.Event _selectSound;
    [SerializeField] private AK.Wwise.Event _pressSound;

    private Button _button;
    private bool _shouldPlaySelectSound;

    private void Start()
    {
        _button = GetComponent<Button>();
        _button.onClick.AddListener(PlayPressSound);
    }
    
    private void OnEnable()
    {
        StartCoroutine(WaitToEnablePlaySound());
    }

    private IEnumerator WaitToEnablePlaySound()
    {
        yield return null;
        _shouldPlaySelectSound = true;
    }

    private void OnDisable()
    {
        _shouldPlaySelectSound = false;
    }

    private void PlayPressSound()
    {
        _pressSound.Post(gameObject);
    }

    public void OnSelect(BaseEventData eventData)
    {
        if (_shouldPlaySelectSound)
            _selectSound.Post(gameObject);
    }
}
