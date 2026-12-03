using System.Collections;
using UnityEngine;

public class BattleTarget : MonoBehaviour
{
    [SerializeField] private AK.Wwise.Event _selectSound;
    [SerializeField] private GameObject _reticle;
    
    private RectTransform _rectTransform;
    private SliderWithText _slider;

    private float _moveTime = 0.075f;
    
    private void Awake()
    {
        _rectTransform = GetComponent<RectTransform>();
        _slider = GetComponentInChildren<SliderWithText>();
    }

    public void SetPosition(Vector2 screenPos, int targetHP, int targetMaxHP, bool playSound)
    {
        if (playSound) _selectSound.Post(gameObject);

        if (gameObject.activeSelf)
        {
            StartCoroutine(SetPositionAnim(screenPos));
        }
        else
        {
            _rectTransform.anchoredPosition = screenPos;
        }

        _slider.InitSliderValue(targetMaxHP, targetHP);
    }

    private IEnumerator SetPositionAnim(Vector2 screenPos)
    {
        float time = 0;
        float duration = _moveTime;

        Vector2 startPos = _rectTransform.anchoredPosition;
        _reticle.transform.localScale = Vector3.one * 0.75f;
        _slider.gameObject.SetActive(false);
        
        while (time < duration)
        {
            time += Time.deltaTime;

            _rectTransform.anchoredPosition = Vector2.Lerp(startPos, screenPos, time / duration);
            yield return null;
        }
        
        _reticle.transform.localScale = Vector3.one;
        _slider.gameObject.SetActive(true);
        
        _rectTransform.anchoredPosition = screenPos;
    }
}
