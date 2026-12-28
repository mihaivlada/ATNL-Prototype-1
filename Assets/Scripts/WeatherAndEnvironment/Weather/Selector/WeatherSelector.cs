using Assets.Scripts.Utilities;
using Assets.Scripts.WeatherAndEnvironment.Weather.Enums;
using Assets.Scripts.WeatherAndEnvironment.Weather.Models;
using Assets.Scripts.WeatherAndEnvironment.Weather.WeatherSettings;
using Assets.Scripts.WeatherAndEnvironment.Weather.WeatherSettings.StatesSettings;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Assets.Scripts.WeatherAndEnvironment.Weather.Selector
{
    public class WeatherSelector
    {
        private readonly WeatherProfileSO _profile;

        public WeatherSelector(WeatherProfileSO profile)
        {
            if (profile == null)
            {
                throw new ArgumentNullException(nameof(profile), "WeatherProfileSO cannot be null.");
            }
            _profile = profile;
        }

        public WeatherModel GetCombinedWeatherStates()
        {
            var activeWeathers = new List<WeatherStateModel>();

            var firstState = GetRandomState();
            activeWeathers.Add(firstState);

            var duration = UnityEngine.Random.Range(
                firstState.State.Duration.Min,
                firstState.State.Duration.Max
            );

            AddCombinations(firstState, firstState, activeWeathers);

            // add wind info
            var windInfo = GetRandomWindInfo(activeWeathers);

            return new WeatherModel(activeWeathers, duration, windInfo);
        }

        public WeatherModel GetIntermediateWeatherState(
            WeatherModel previous,
            WeatherModel current,
            float temperatureEvaluated,
            float withWindMovementSpeedEvaluated,
            float againstWindMovementSpeedEvaluated,
            float movementSpeedEvaluated,
            float nourishmentEvaluated,
            float fatigueEvaluated,
            float windDirectionChangeEvaluated,
            float windSpeedChangeEvaluated)
        {
            return new WeatherModel(
                current.ActiveWeathers,
                current.Duration,
                new ActiveWindModel(
                    current.WindInfo.HasWind,
                    Vector3.Lerp(previous.WindInfo.Direction, current.WindInfo.Direction, windDirectionChangeEvaluated),
                    current.WindInfo.ComesInGusts,
                    Mathf.Lerp(previous.WindInfo.WindSpeed, current.WindInfo.WindSpeed, windSpeedChangeEvaluated)
                    ),
                Mathf.Lerp(previous.TemperatureDropPerSecond, current.TemperatureDropPerSecond, temperatureEvaluated),
                Mathf.Lerp(previous.WithWindMovementSpeedModifier, current.WithWindMovementSpeedModifier, withWindMovementSpeedEvaluated),
                Mathf.Lerp(previous.AgainstWindMovementSpeedModifier, current.AgainstWindMovementSpeedModifier, againstWindMovementSpeedEvaluated),
                Mathf.Lerp(previous.MovementSpeedModifier, current.MovementSpeedModifier, movementSpeedEvaluated),
                Mathf.Lerp(previous.NourishmentModifier, current.NourishmentModifier, nourishmentEvaluated),
                Mathf.Lerp(previous.FatigueModifier, current.FatigueModifier, fatigueEvaluated)
            );
        }

        #region PickingRandomWeatherStateLogic
        private WeatherStateModel GetRandomState()
        {
            var selectedState = WeightedRandom.Pick(_profile.AllStates, s => s.Weight);

            if (selectedState.AllTiers is null || selectedState.AllTiers.Count() == 0)
            {
                throw new InvalidOperationException("Selected weather state has no available tiers.");
            }

            var selectedTier = WeightedRandom.Pick(selectedState.AllTiers, t => t.Weight);

            return new WeatherStateModel(selectedState, selectedTier);
        }

        private void AddCombinations(WeatherStateModel baseState, WeatherStateModel currentState, List<WeatherStateModel> activeWeathers)
        {
            if (UnityEngine.Random.value < currentState.State.CombinationChance)
            {
                var newState = GetRandomStateFrom(currentState.State.AllowedCombinations);

                if (newState.State == baseState.State)
                    return;

                if (activeWeathers.Exists(x => x.State == newState.State))
                    return;

                activeWeathers.Add(newState);
                AddCombinations(baseState, newState, activeWeathers);
            }
        }

        private WeatherStateModel GetRandomStateFrom(IReadOnlyList<WeatherType> availableTypes)
        {
            var availableStates = availableTypes
                .Select(_profile.GetSettings)
                .ToList();

            var selectedState = WeightedRandom.Pick(availableStates, s => s.Weight);
            var selectedTier = selectedState.AllTiers != null
                && selectedState.AllTiers.Count() > 0
                    ? WeightedRandom.Pick(selectedState.AllTiers, t => t.Weight)
                    : null;

            return new WeatherStateModel(selectedState, selectedTier);
        }
        #endregion

        #region PickingWindInfoLogic
        public ActiveWindModel GetRandomWindInfo(List<WeatherStateModel> activeWeathers)
        {
            var windState = activeWeathers.FirstOrDefault(w => w.State.Type == WeatherType.Wind)?.State as WindWeatherSettings;
            var windTier = activeWeathers.FirstOrDefault(w => w.State.Type == WeatherType.Wind)?.Tier as WindTierSettings;

            if (windState == null || windTier == null)
            {
                // Default wind model
                return new ActiveWindModel(false, Vector3.zero, false, 0f);
            }

            var windDirection = new Vector3(
                UnityEngine.Random.Range(-1f, 1f),
                0,
                UnityEngine.Random.Range(-1f, 1f)
            ).normalized;

            return new ActiveWindModel(true, windDirection, windTier.ComesInGusts, windTier.TierType.Equals(WeatherTierType.Tier3) ? 4f : 2f);
        }
        #endregion
    }
}