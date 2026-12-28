using System;

namespace Assets.Scripts.WeatherAndEnvironment.TemperatureHandler.Events
{
    public class TemperatureEvents
    {
        public static event Action<float> OnTemperatureChanged;

        public static void RaiseTemperatureChanged(float temperatureModifier) => OnTemperatureChanged?.Invoke(temperatureModifier);
    }
}
