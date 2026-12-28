using System;

namespace Assets.Scripts.WeatherAndEnvironment.NourishmentHandler.Events
{
    public class NourishmentEvents
    {
        public static Action<float> OnNourishmentModifierChanged;
        public static void RaiseNourishmentModifierChanged(float modifier) => OnNourishmentModifierChanged?.Invoke(modifier);
    }
}
