using Assets.Scripts.WeatherAndEnvironment.Daylight.Events;
using Assets.Scripts.WeatherAndEnvironment.TemperatureHandler.Events;
using Assets.Scripts.WeatherAndEnvironment.TemperatureHandler.Models;
using Assets.Scripts.WeatherAndEnvironment.Weather.Events;
using System.Collections;
using UnityEngine;

namespace Assets.Scripts.WeatherAndEnvironment.TemperatureHandler
{
    public class TemperatureManager : MonoBehaviour
    {
        private float _weatherTemperatureModifier;
        private float _daylightTemperatureModifier;

        private float _currentTemperatureModifier => _weatherTemperatureModifier + _daylightTemperatureModifier;

        private Coroutine _updateTemperature;

        private void OnEnable()
        {
            WeatherEvents.OnTemperatureChanged += HandleTemperatureModified;
            DaylightEvents.OnDayTemperatureModifierChanged += HandleTemperatureModified;

            _updateTemperature = StartCoroutine(UpdateTemperature());
        }

        private void OnDisable()
        {
            WeatherEvents.OnTemperatureChanged -= HandleTemperatureModified;
            DaylightEvents.OnDayTemperatureModifierChanged -= HandleTemperatureModified;

            if (_updateTemperature != null)
            {
                StopCoroutine(_updateTemperature);
                _updateTemperature = null;
            }
        }

        private void HandleTemperatureModified(TemperatureSourceModel temperatureSource)
        {
            switch (temperatureSource.TemperatureSource)
            {
                case Weather.Enums.TemperatureSources.Weather:
                    _weatherTemperatureModifier = temperatureSource.TemperatureModifier;
                    break;
                case Weather.Enums.TemperatureSources.Daylight:
                    _daylightTemperatureModifier = temperatureSource.TemperatureModifier;
                    break;
                default:
                    break;
            }
        }

        private IEnumerator UpdateTemperature()
        {
            var interval = Helper.weatherModifiersInterval;

            while (true)
            {
                yield return new WaitForSeconds(interval);
                TemperatureEvents.RaiseTemperatureChanged(_currentTemperatureModifier * interval);
            }
        }
    }
}
