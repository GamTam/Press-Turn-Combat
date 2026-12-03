using TMPro;
using UnityEngine;

public class UIHPContainer : MonoBehaviour
{
    [SerializeField] private TMP_Text _fname;
    [SerializeField] private TMP_Text _lname;
    [SerializeField] private SliderWithText _HPBar;
    [SerializeField] private SliderWithText _MPBar;

    public void Init(string name, int currentHP, int maxHP, int currentMP, int maxMP)
    {
        string fname = name.Split(" ")[0];
        string lname = name.Split(" ")[^1];

        if (lname.Equals(fname)) lname = "";

        _fname.text = fname;
        _lname.text = lname;
        
        _HPBar.InitSliderValue(currentHP, maxHP);
        _MPBar.InitSliderValue(currentMP, maxMP);
    }
    
    public void UpdateState(string name, int currentHP, int maxHP, int currentMP, int maxMP)
    {
        string fname = name.Split(" ")[0];
        string lname = name.Split(" ")[^1];

        if (lname.Equals(fname)) lname = "";

        _fname.text = fname;
        _lname.text = lname;
        
        _HPBar.SetSliderPosition(currentHP);
        _MPBar.SetSliderPosition(currentMP);
    }
}
