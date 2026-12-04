using System.Collections;
using UnityEngine;

namespace Assets.Scripts.WeatherAndEnvironment.GearHandler
{
    public class GearManager : MonoBehaviour
    {
        private Coroutine _gearEffects;

        private void OnEnable()
        {
            _gearEffects = StartCoroutine(ThrowGearEffects());
            // Initialize with a default value
        }

        private void OnDisable()
        {
            if (_gearEffects != null)
            {
                StopCoroutine(_gearEffects);
                _gearEffects = null;
            }
        }

        private IEnumerator ThrowGearEffects()
        {
            var interval = Helper.weatherModifiersInterval;
            while (true)
            {
                yield return new WaitForSeconds(interval);

                float gearTemperatureModifier = Random.Range(-2f, 2f);
                GearEvents.RaiseTemperatureChanged(gearTemperatureModifier);
            }
        }
    }
}
