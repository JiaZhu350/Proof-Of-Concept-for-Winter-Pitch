using UnityEngine;

public class SpeedLevels : MonoBehaviour
{
    private int SpeedLevel;
    public float SpeedPointValue {get; private set;}
    private float[] SpeedThreshold = {10, 25, 50, 100, 200, 350, 550, 700, 1000};
    private float[] PointMultiplier = {1.1f, 1.2f, 1.3f, 1.4f, 1.5f, 1.6f, 1.7f, 1.8f, 1.9f, 2.0f};

    private float timer;

    void Start()
    {
        SpeedLevel = 1;
        SpeedPointValue = 0;
    }

    void Update()
    {
        for (int level = 0; level < SpeedThreshold.Length; ++level)
        {
            if (SpeedThreshold[level] < SpeedPointValue){ SpeedLevel = level + 1;}
        }
    }

    public void IncreasePoints(float value){ SpeedPointValue +=  value; }

    public float GetSpeedMult(){ return SpeedLevel; }

    public float GetPointMult(){ return PointMultiplier[SpeedLevel - 1];}
}
