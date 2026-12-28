using Assets.Scripts.WeatherAndEnvironment.TemperatureHandler.Models;
using Assets.Scripts.WeatherAndEnvironment.Weather.Enums;
using Assets.Scripts.WeatherAndEnvironment.Weather.Models;
using System;

namespace Assets.Scripts.WeatherAndEnvironment.Weather.Events
{
    public static class WeatherEvents
    {
        public static event Action<WeatherModel> OnWeatherChanged;
        public static event Action<TemperatureSourceModel> OnTemperatureChanged;
        public static event Action<float> OnMovementSpeedModifierChanged;
        public static event Action<float> OnNourishmentModifierChanged;
        public static event Action<float> OnFatigueModifierChanged;
        public static event Action<ActiveWindModel> OnWindChanged;
        public static event Action<float> OnWithWindMovementSpeedModifierChanged;
        public static event Action<float> OnAgainstWindMovementSpeedModifierChanged;

        public static void RaiseWeatherChanged(WeatherModel currentWeather) => OnWeatherChanged?.Invoke(currentWeather);
        public static void RaiseTemperatureChanged(float temperatureModifier) => OnTemperatureChanged?.Invoke(new TemperatureSourceModel(temperatureModifier, TemperatureSources.Weather));
        public static void RaiseMovementSpeedModifierChanged(float modifier) => OnMovementSpeedModifierChanged?.Invoke(modifier);
        public static void RaiseNourishmentModifierChanged(float modifier) => OnNourishmentModifierChanged?.Invoke(modifier);
        public static void RaiseFatigueModifierChanged(float modifier) => OnFatigueModifierChanged?.Invoke(modifier);
        public static void RaiseWindChanged(ActiveWindModel windInfo) => OnWindChanged?.Invoke(windInfo);
        public static void RaiseWithWindMovementSpeedModifierChanged(float modifier) => OnWithWindMovementSpeedModifierChanged?.Invoke(modifier);
        public static void RaiseAgainstWindMovementSpeedModifierChanged(float modifier) => OnAgainstWindMovementSpeedModifierChanged?.Invoke(modifier);
    }
}
