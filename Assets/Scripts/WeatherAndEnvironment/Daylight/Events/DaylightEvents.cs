using Assets.Scripts.WeatherAndEnvironment.TemperatureHandler.Models;
using System;

namespace Assets.Scripts.WeatherAndEnvironment.Daylight.Events
{
    public class DaylightEvents
    {
        public static Action<TemperatureSourceModel> OnDayTemperatureModifierChanged;
        public static void RaiseDayTemperatureModifierChanged(TemperatureSourceModel model) => OnDayTemperatureModifierChanged?.Invoke(model);
    }
}
