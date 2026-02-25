using UnityEngine;

public class AimArrow : MonoBehaviour
{
    public Transform pivot;                 // ArrowPivot
    [Range(10f, 330f)] public float arcAngle = 120f; // общий угол дуги (100, 270...)
    public float degreesPerSecond = 90f;    // скорость движения
    public bool pingPong = true;            // туда-сюда (true) или по кругу (false)

    private float angle;
    private float dir = 1f;

    void Update()
    {
        if (pivot == null) return;

        float half = arcAngle * 0.5f;

        if (pingPong)
        {
            angle += dir * degreesPerSecond * Time.deltaTime;

            if (angle > half) { angle = half; dir = -1f; }
            if (angle < -half){ angle = -half; dir = 1f; }
        }
        else
        {
            angle += degreesPerSecond * Time.deltaTime;
            // держим угол в пределах [-half, half] циклом
            if (angle > half) angle = -half;
        }

        // вращаем в плоскости пола (по Y)
        pivot.localRotation = Quaternion.Euler(0f, angle, 0f);
    }
}