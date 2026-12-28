using Assets.Scripts.WeatherAndEnvironment.Weather.Enums;
using Assets.Scripts.WeatherAndEnvironment.Weather.Events;
using Assets.Scripts.WeatherAndEnvironment.Weather.Models;
using Assets.Scripts.WeatherAndEnvironment.Weather.Selector;
using Assets.Scripts.WeatherAndEnvironment.Weather.WeatherSettings;
using System.Collections;
using UnityEngine;

namespace Assets.Scripts.WeatherAndEnvironment.Weather
{
    public class WeatherManager : MonoBehaviour
    {
        [SerializeField] private WeatherProfileSO profile;
        [SerializeField] private Material windMaterial;
        [SerializeField] private ParticleSystem snowParticleSystem;
        [SerializeField] private AnimationCurve temperatureTransitionCurve;
        [SerializeField] private AnimationCurve withWindMovementSpeedTransitionCurve;
        [SerializeField] private AnimationCurve againstWindMovementSpeedTransitionCurve;
        [SerializeField] private AnimationCurve movementSpeedTransitionCurve;
        [SerializeField] private AnimationCurve nourishmentTransitionCurve;
        [SerializeField] private AnimationCurve fatigueTransitionCurve;
        [SerializeField] private AnimationCurve windDirectionChangeCurve;
        [SerializeField] private AnimationCurve windSpeedChangeCurve;

        public WeatherModel PreviousWeatherModel { get; set; }
        public WeatherModel TransitionWeatherModel { get; set; }
        public WeatherModel CurrentWeatherModel { get; set; }
        private WeatherSelector _selector;
        private Coroutine _weatherCycleCoroutine;

        private void Awake()
        {
            if (profile == null)
            {
                Debug.LogError($"{nameof(WeatherManager)} has no {nameof(WeatherProfileSO)} assigned.", this);
                enabled = false;
                return;
            }
            _selector = new WeatherSelector(profile);
        }

        private void OnEnable()
        {
            _weatherCycleCoroutine = StartCoroutine(WeatherCycle());
            snowParticleSystem.Play();
        }

        private void OnDisable()
        {
            if (_weatherCycleCoroutine != null)
            {
                StopCoroutine(_weatherCycleCoroutine);
                _weatherCycleCoroutine = null;
            }
            snowParticleSystem.Stop();
        }

        private void UpdateWeatherUI(WeatherModel transitionWeatherModel = null)
        {
            // Update wind material properties based on the current wind info (TBD)
            if (CurrentWeatherModel.WindInfo.HasWind)
            {
                windMaterial.SetFloat("_WindIntensity", 0.3f);
                windMaterial.SetFloat("_WindSpeed", transitionWeatherModel?.WindInfo.WindSpeed ?? CurrentWeatherModel.WindInfo.WindSpeed);
                windMaterial.SetFloat("_XExternalInfluence", transitionWeatherModel?.WindInfo.Direction.x ?? CurrentWeatherModel.WindInfo.Direction.x);
                windMaterial.SetFloat("_YExternalInfluence", transitionWeatherModel?.WindInfo.Direction.z ?? CurrentWeatherModel.WindInfo.Direction.z);
            }
            else
            {
                windMaterial.SetFloat("_WindIntensity", 0.3f);
                windMaterial.SetFloat("_WindSpeed", transitionWeatherModel?.WindInfo.WindSpeed ?? 0f);
                windMaterial.SetFloat("_XExternalInfluence", transitionWeatherModel?.WindInfo.Direction.x ?? 0f);
                windMaterial.SetFloat("_YExternalInfluence", transitionWeatherModel?.WindInfo.Direction.z ?? 0f);
            }

            // Update snow particle system based on the current weather states (TBD)
            var snowTier = CurrentWeatherModel.ActiveWeathers.Find(w => w.State.Type == WeatherType.Snow)?.Tier;

            if (snowTier == null)
            {
                var emission = snowParticleSystem.emission;
                var velocityOverLifetime = snowParticleSystem.velocityOverLifetime;
                emission.enabled = false;
                velocityOverLifetime.enabled = false;
            }
            else
            {
                var emission = snowParticleSystem.emission;
                var velocityOverLifetime = snowParticleSystem.velocityOverLifetime;
                emission.enabled = true;
                velocityOverLifetime.enabled = true;

                switch (snowTier.TierType)
                {
                    case WeatherTierType.Tier1:
                        emission.rateOverTime = 100f;
                        break;
                    case WeatherTierType.Tier2:
                        emission.rateOverTime = 500f;
                        break;
                    default:
                        emission.rateOverTime = 0f;
                        break;
                }

                velocityOverLifetime.x = 5 * (transitionWeatherModel?.WindInfo.Direction.x ?? CurrentWeatherModel.WindInfo.Direction.x);
            }
        }

        #region Coroutines
        private IEnumerator WeatherCycle()
        {
            while (true)
            {
                PreviousWeatherModel = CurrentWeatherModel;
                CurrentWeatherModel = _selector.GetCombinedWeatherStates();

                WeatherEvents.RaiseWeatherChanged(CurrentWeatherModel);

                if (PreviousWeatherModel == null)
                {
                    // this is only the first time the weather is set, so we just display it without transition
                    UpdateWeatherUI();
                    RaiseWeatherEffects();
                }
                else
                {
                    // Transition between previous and current weather states
                    float transitionDuration = Helper.weatherTransionDuration;
                    float elapsedTime = 0f;

                    while (elapsedTime < transitionDuration)
                    {
                        elapsedTime += Time.deltaTime;
                        float transitionMoment = Mathf.Clamp01(elapsedTime / transitionDuration);

                        // Interpolate between previous and current weather states
                        TransitionWeatherModel = _selector.GetIntermediateWeatherState(
                            PreviousWeatherModel,
                            CurrentWeatherModel,
                            temperatureTransitionCurve.Evaluate(transitionMoment),
                            withWindMovementSpeedTransitionCurve.Evaluate(transitionMoment),
                            againstWindMovementSpeedTransitionCurve.Evaluate(transitionMoment),
                            movementSpeedTransitionCurve.Evaluate(transitionMoment),
                            nourishmentTransitionCurve.Evaluate(transitionMoment),
                            fatigueTransitionCurve.Evaluate(transitionMoment),
                            windDirectionChangeCurve.Evaluate(transitionMoment),
                            windSpeedChangeCurve.Evaluate(transitionMoment)
                        );

                        UpdateWeatherUI(TransitionWeatherModel);
                        RaiseWeatherEffects(TransitionWeatherModel);

                        yield return null;
                    }
                    //delete the model so current weather can be displayed
                    TransitionWeatherModel = null;
                }
                // wait for next weather change
                yield return new WaitForSeconds(CurrentWeatherModel.Duration);
            }
        }

        private void RaiseWeatherEffects(WeatherModel transitionWeatherModel = null)
        {
            WeatherEvents.RaiseTemperatureChanged(transitionWeatherModel?.TemperatureDropPerSecond ?? CurrentWeatherModel.TemperatureDropPerSecond);
            WeatherEvents.RaiseMovementSpeedModifierChanged(transitionWeatherModel?.MovementSpeedModifier ?? CurrentWeatherModel.MovementSpeedModifier);
            WeatherEvents.RaiseNourishmentModifierChanged(transitionWeatherModel?.NourishmentModifier ?? CurrentWeatherModel.NourishmentModifier);
            WeatherEvents.RaiseFatigueModifierChanged(transitionWeatherModel?.FatigueModifier ?? CurrentWeatherModel.FatigueModifier);
            WeatherEvents.RaiseWindChanged(transitionWeatherModel?.WindInfo ?? CurrentWeatherModel.WindInfo);
            WeatherEvents.RaiseWithWindMovementSpeedModifierChanged(transitionWeatherModel?.WithWindMovementSpeedModifier ?? CurrentWeatherModel.WithWindMovementSpeedModifier);
            WeatherEvents.RaiseAgainstWindMovementSpeedModifierChanged(transitionWeatherModel?.AgainstWindMovementSpeedModifier ?? CurrentWeatherModel.AgainstWindMovementSpeedModifier);
        }
        #endregion
    }
}
