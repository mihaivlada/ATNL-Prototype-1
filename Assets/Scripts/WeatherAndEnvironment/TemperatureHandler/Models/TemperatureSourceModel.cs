using Assets.Scripts.WeatherAndEnvironment.Weather.Enums;

namespace Assets.Scripts.WeatherAndEnvironment.TemperatureHandler.Models
{
    public class TemperatureSourceModel
    {
        public float TemperatureModifier { get; set; }
        public TemperatureSources TemperatureSource { get; set; }

        public TemperatureSourceModel(float temperatureModifier, TemperatureSources temperatureSource)
        {
            TemperatureModifier = temperatureModifier;
            TemperatureSource = temperatureSource;
        }
    }
}
