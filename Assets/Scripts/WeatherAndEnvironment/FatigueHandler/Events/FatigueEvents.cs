using System;

namespace Assets.Scripts.WeatherAndEnvironment.FatigueHandler.Events
{
    public class FatigueEvents
    {
        public static Action<float> OnFatigueModifierChanged;

        public static void RaiseFatigueModifierChanged(float modifier) => OnFatigueModifierChanged?.Invoke(modifier);
    }
}
