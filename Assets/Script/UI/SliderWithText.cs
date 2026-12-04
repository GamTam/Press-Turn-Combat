using System.Collections;
using System.Globalization;
using Core.EasingFunctions;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SliderWithText : MonoBehaviour
{
    [SerializeField] private TMP_Text _frontText;
    [SerializeField] private TMP_Text _backText;
    [SerializeField] private Slider _slider;
    
    [Space] [SerializeField] private float _transitionTime = 0.25f;

    private bool _inTransition = false;
    
    public void InitSliderValue(int max, int startingPoint)
    {
        _slider.maxValue = max;
        _slider.value = startingPoint;
        _backText.text = Mathf.Round(startingPoint).ToString(CultureInfo.InvariantCulture);
        _frontText.text = Mathf.Round(startingPoint).ToString(CultureInfo.InvariantCulture);
    }

    public void SetSliderPosition(int pos)
    {
        if (!_inTransition)
            StartCoroutine(SetSliderPositionAnimated(pos));
    }
    
    private IEnumerator SetSliderPositionAnimated(int pos)
    {
        _inTransition = true;
        
        float time = 0f;
        float duration = _transitionTime;

        float startingPos = _slider.value;
        float endPos = pos;

        while (time < duration)
        {
            time += Time.deltaTime;
            float value = Mathf.Lerp(startingPos, endPos, EasingFunctions.EaseOutQuart(time / duration));

            _slider.value = value;
            _backText.text = Mathf.Round(value).ToString(CultureInfo.InvariantCulture);
            _frontText.text = Mathf.Round(value).ToString(CultureInfo.InvariantCulture);
            yield return null;
        }
        
        _inTransition = false;
    }
}