using Assets.Scripts.WeatherAndEnvironment.MovementSpeedHandler.Events;
using Assets.Scripts.WeatherAndEnvironment.Weather.Events;
using System.Collections;
using UnityEngine;

namespace Assets.Scripts.WeatherAndEnvironment.MovementSpeedHandler
{
    public class MovementSpeedManager : MonoBehaviour
    {
        private float _weatherMovementSpeedModifier;
        private float _weatherWithWindMovementSpeedModifier;
        private float _weatherAgainstWindMovementSpeedModifier;

        private Coroutine _updateMovementSpeed;

        private void OnEnable()
        {
            WeatherEvents.OnMovementSpeedModifierChanged += HandleMovementSpeedModified;
            WeatherEvents.OnWithWindMovementSpeedModifierChanged += HandleWithWindMovementSpeedModified;
            WeatherEvents.OnAgainstWindMovementSpeedModifierChanged += HandleAgainstWindMovementSpeedModified;

            _updateMovementSpeed = StartCoroutine(UpdateMovementSpeed());
        }

        private void OnDisable()
        {
            WeatherEvents.OnMovementSpeedModifierChanged -= HandleMovementSpeedModified;
            if (_updateMovementSpeed != null)
            {
                StopCoroutine(_updateMovementSpeed);
                _updateMovementSpeed = null;
            }
        }

        private void HandleMovementSpeedModified(float modifier)
        {
            _weatherMovementSpeedModifier = modifier;
        }

        private void HandleWithWindMovementSpeedModified(float modifier)
        {
            _weatherWithWindMovementSpeedModifier = modifier;
        }

        private void HandleAgainstWindMovementSpeedModified(float modifier)
        {
            _weatherAgainstWindMovementSpeedModifier = modifier;
        }

        private IEnumerator UpdateMovementSpeed()
        {
            var interval = Helper.weatherModifiersInterval;
            while (true)
            {
                yield return new WaitForSeconds(interval);
                MovementSpeedEvents.RaiseMovementSpeedModifierChanged(_weatherMovementSpeedModifier);
                MovementSpeedEvents.RaiseWithWindMovementSpeedChanged(_weatherWithWindMovementSpeedModifier);
                MovementSpeedEvents.RaiseAgainstWindMovementSpeedChanged(_weatherAgainstWindMovementSpeedModifier);
            }
        }
    }
}
