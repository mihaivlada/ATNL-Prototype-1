using Assets.Scripts.WeatherAndEnvironment.Weather.WeatherSettings.Base;

namespace Assets.Scripts.WeatherAndEnvironment.Weather.Models
{
    public class WeatherStateModel
    {
        public BaseStateSettings State { get; }
        public BaseTierSettings Tier { get; }

        public WeatherStateModel(BaseStateSettings state, BaseTierSettings tier)
        {
            State = state;
            Tier = tier;
        }
    }
}
