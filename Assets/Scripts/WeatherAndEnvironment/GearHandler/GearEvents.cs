using Assets.Scripts.WeatherAndEnvironment.TemperatureHandler.Models;
using Assets.Scripts.WeatherAndEnvironment.Weather.Enums;
using System;

namespace Assets.Scripts.WeatherAndEnvironment.GearHandler
{
    public class GearEvents
    {
        public static event Action<TemperatureSourceModel> OnTemperatureChanged;

        public static void RaiseTemperatureChanged(float temperatureModifier) => OnTemperatureChanged?.Invoke(new TemperatureSourceModel(temperatureModifier, TemperatureSources.Gear));
    }
}
