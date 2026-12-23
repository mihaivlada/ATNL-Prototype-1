using System;

namespace Assets.Scripts.WeatherAndEnvironment.MovementSpeedHandler.Events
{
    public class MovementSpeedEvents
    {
        public static Action<float> OnMovementSpeedChanged;
        public static Action<float> OnWithWindMovementSpeedChanged;
        public static Action<float> OnAgainstWindMovementSpeedChanged;
        public static void RaiseMovementSpeedModifierChanged(float modifier) => OnMovementSpeedChanged?.Invoke(modifier);
        public static void RaiseWithWindMovementSpeedChanged(float modifier) => OnWithWindMovementSpeedChanged?.Invoke(modifier);
        public static void RaiseAgainstWindMovementSpeedChanged(float modifier) => OnAgainstWindMovementSpeedChanged?.Invoke(modifier);
    }
}
