using Assets.Scripts.WeatherAndEnvironment.NourishmentHandler.Events;
using Assets.Scripts.WeatherAndEnvironment.Weather.Events;
using UnityEngine;

namespace Assets.Scripts.WeatherAndEnvironment.NourishmentHandler
{
    public class NourishmentManager : MonoBehaviour
    {
        private float _weatherNourishmentModifier;

        private Coroutine _updateNourishment;

        private void OnEnable()
        {
            WeatherEvents.OnNourishmentModifierChanged += HandleNourishmentModified;
            _updateNourishment = StartCoroutine(UpdateNourishment());
        }

        private void OnDisable()
        {
            WeatherEvents.OnNourishmentModifierChanged -= HandleNourishmentModified;
            if (_updateNourishment != null)
            {
                StopCoroutine(_updateNourishment);
                _updateNourishment = null;
            }
        }

        private void HandleNourishmentModified(float modifier)
        {
            _weatherNourishmentModifier = modifier;
        }

        private System.Collections.IEnumerator UpdateNourishment()
        {
            var interval = Helper.weatherModifiersInterval;
            while (true)
            {
                yield return new WaitForSeconds(interval);
                NourishmentEvents.RaiseNourishmentModifierChanged(_weatherNourishmentModifier);
            }
        }
    }
}
