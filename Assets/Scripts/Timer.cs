using TMPro;
using UnityEngine;

public class Timer : MonoBehaviour
{
    private TextMeshProUGUI _timerText;
    private LevelManager _levelManager;
    private float _time;
    private bool _isStoppingTime;


    private void Start()
    {
        _timerText = GetComponent<TextMeshProUGUI>();
        _time = 0.0f;
        StartTime();
        UpdateText();
    }

    private void Update()
    {
        if (_isStoppingTime == false)
        {
            IncreaseTime();
            UpdateText();
        }
    }

    private void IncreaseTime()
    {
        _time += Time.deltaTime;
    }

    private void UpdateText()
    {
        //_timerText.text = "Time : " + _time;
    }

    public void StopTime()
    {
        _isStoppingTime = true;
    }

    public void StartTime()
    {
        _time = 0.0f;
        _isStoppingTime = false;
    }

    public float GetTime() => _time;
}
