using Assets.Scripts.WeatherAndEnvironment.Daylight.Events;
using Assets.Scripts.WeatherAndEnvironment.TemperatureHandler.Models;
using Assets.Scripts.WeatherAndEnvironment.Weather.Enums;
using UnityEngine;

[RequireComponent(typeof(Light))]
public class DaylightManager : MonoBehaviour
{
    [SerializeField] private float dayDurationInSeconds;
    [SerializeField] private float nightDurationInSeconds;
    [SerializeField] private float lightIntensityTransitionTimeInSeconds;

    [SerializeField, Range(0, 1)] private float dayProgress;
    [SerializeField, Range(0, 1)] private float dayPartProgress;
    [SerializeField, Range(0, 1)] private float nightPartProgress;

    [SerializeField] AnimationCurve dayTemperatureModifierCurve;

    private Light light;

    private const int startingAngleOffsetX = 75;
    private const int startingAngleOffsetY = 75;

    private const float startingAngleX = Mathf.PI / 8;
    private const float rotationAmplitudeX = 3 * Mathf.PI / 4;

    private const float startingAngleY = 3 * Mathf.PI / 2;
    private const float rotationAmplitudeY = Mathf.PI;

    private Coroutine _updateDayTemperatureModifier;

    void Start()
    {
        dayDurationInSeconds = 8f * 60;
        nightDurationInSeconds = 7f * 60;
        lightIntensityTransitionTimeInSeconds = 10f / dayDurationInSeconds;

        dayProgress = 0;
        dayPartProgress = 0;
        nightPartProgress = 0;

        // sped up for testing
        // remove in the future
        dayDurationInSeconds /= 40;
        nightDurationInSeconds /= 80;

        light = GetComponent<Light>();
        light.enabled = true;
    }

    private void OnEnable()
    {
        _updateDayTemperatureModifier = StartCoroutine(UpdateDayTemperatureModifier());
    }

    private void OnDisable()
    {
        if (_updateDayTemperatureModifier != null)
        {
            StopCoroutine(_updateDayTemperatureModifier);
            _updateDayTemperatureModifier = null;
        }
    }

    void LateUpdate()
    {
        float totalDuration = dayDurationInSeconds + nightDurationInSeconds;

        dayProgress += Time.deltaTime / totalDuration;

        if (dayProgress >= 1f)
            dayProgress -= 1f;

        float dayRatio = dayDurationInSeconds / totalDuration;
        float intensity;

        if (dayProgress < dayRatio)
        {
            dayPartProgress = dayProgress / dayRatio;

            intensity = Mathf.Clamp01(
                Mathf.Min(
                    dayPartProgress / lightIntensityTransitionTimeInSeconds,
                    (1f - dayPartProgress) / lightIntensityTransitionTimeInSeconds
                )
            );
        }
        else
        {
            intensity = 0f;
            nightPartProgress = (dayProgress - dayRatio) / (1f - dayRatio);
        }

        light.enabled = intensity > 0f;
        light.intensity = intensity;

        transform.rotation = Quaternion.Euler(
            startingAngleOffsetX * Mathf.Sin(startingAngleX + (rotationAmplitudeX * dayPartProgress)),
            startingAngleOffsetY * Mathf.Sin(startingAngleY + (rotationAmplitudeY * dayPartProgress)),
            0);
    }

    private System.Collections.IEnumerator UpdateDayTemperatureModifier()
    {
        var interval = Helper.weatherModifiersInterval;
        while (true)
        {
            yield return new WaitForSeconds(interval);
            DaylightEvents.RaiseDayTemperatureModifierChanged(new TemperatureSourceModel(
                dayTemperatureModifierCurve.Evaluate(dayProgress),
                TemperatureSources.Daylight));
        }
    }
}
