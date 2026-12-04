using Assets.Scripts.WeatherAndEnvironment.GearHandler;
using Assets.Scripts.WeatherAndEnvironment.TemperatureHandler.Events;
using Assets.Scripts.WeatherAndEnvironment.TemperatureHandler.Models;
using Assets.Scripts.WeatherAndEnvironment.Weather.Events;
using System.Collections;
using UnityEngine;

namespace Assets.Scripts.WeatherAndEnvironment.TemperatureHandler
{
    public class TemperatureManager : MonoBehaviour
    {
        // there is no way to reset it
        private float _weatherTemperatureModifier;
        private float _gearTemperatureModifier;

        private float _currentTemperatureModifier => _weatherTemperatureModifier + _gearTemperatureModifier;

        private Coroutine _updateTemperature;

        private void OnEnable()
        {
            WeatherEvents.OnTemperatureChanged += HandleTemperatureModified;
            GearEvents.OnTemperatureChanged += HandleTemperatureModified;

            _updateTemperature = StartCoroutine(UpdateTemperature());
        }

        private void OnDisable()
        {
            WeatherEvents.OnTemperatureChanged -= HandleTemperatureModified;
            GearEvents.OnTemperatureChanged -= HandleTemperatureModified;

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
                case Weather.Enums.TemperatureSources.Gear:
                    _gearTemperatureModifier = temperatureSource.TemperatureModifier;
                    break;
                default:
                    break;
            }

            Debug.Log($"Temperature changed {temperatureSource.TemperatureModifier} due to {temperatureSource.TemperatureSource}. Cumulated value: {_currentTemperatureModifier}");
        }

        private IEnumerator UpdateTemperature()
        {
            var interval = Helper.weatherModifiersInterval;

            while (true)
            {
                yield return new WaitForSeconds(interval);
                TemperatureEvents.RaiseTemperatureChanged(_currentTemperatureModifier);
            }
        }
    }
}
