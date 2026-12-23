using Assets.Scripts.WeatherAndEnvironment.FatigueHandler.Events;
using Assets.Scripts.WeatherAndEnvironment.Weather.Events;
using UnityEngine;

namespace Assets.Scripts.WeatherAndEnvironment.FatigueHandler
{
    public class FatigueManager : MonoBehaviour
    {
        private float _weatherFatigueModifier;

        private Coroutine _updateFatigue;

        private void OnEnable()
        {
            WeatherEvents.OnFatigueModifierChanged += HandleFatigueModified;

            _updateFatigue = StartCoroutine(UpdateFatigue());
        }

        private void OnDisable()
        {
            WeatherEvents.OnFatigueModifierChanged -= HandleFatigueModified;
            if (_updateFatigue != null)
            {
                StopCoroutine(_updateFatigue);
                _updateFatigue = null;
            }
        }

        private void HandleFatigueModified(float modifier)
        {
            _weatherFatigueModifier = modifier;
        }

        private System.Collections.IEnumerator UpdateFatigue()
        {
            var interval = Helper.weatherModifiersInterval;
            while (true)
            {
                yield return new WaitForSeconds(interval);
                FatigueEvents.RaiseFatigueModifierChanged(_weatherFatigueModifier);
            }
        }
    }
}
