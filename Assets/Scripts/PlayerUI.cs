using UnityEngine;
using UnityEngine.UI;

public class PlayerUI : MonoBehaviour
{
    [SerializeField] private Slider _slider;
    [SerializeField] private SpeedLevels _speedLevels;

    void Start()
    {
        _slider.maxValue = 1000;
        _slider.value = 0;
    }

    void Update()
    {
        _slider.value = _speedLevels.SpeedPointValue;
    }
}
