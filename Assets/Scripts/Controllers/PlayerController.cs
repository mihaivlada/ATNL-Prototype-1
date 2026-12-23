using Assets.Scripts.WeatherAndEnvironment.FatigueHandler.Events;
using Assets.Scripts.WeatherAndEnvironment.MovementSpeedHandler.Events;
using Assets.Scripts.WeatherAndEnvironment.NourishmentHandler.Events;
using Assets.Scripts.WeatherAndEnvironment.TemperatureHandler.Events;
using Assets.Scripts.WeatherAndEnvironment.Weather.Events;
using Assets.Scripts.WeatherAndEnvironment.Weather.Models;
using System.Linq;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    #region blabla
    [SerializeField] private PlayerView view;
    private PlayerRepository _playerRepository;
    private PlayerModel model;
    private Vector2 input;
    private PlayerModel _playerData = new PlayerModel("Harkyl", 100, 100);

    private float _baseMovementSpeed = Helper.playerSpeed;
    private float _movementSpeedModifier = 0f;
    private float _withWindMovementSpeedModifier = 0f;
    private float _againstWindMovementSpeedModifier = 0f;
    private float _nourishmentModifier = 0f;
    private float _fatigueModifier = 0f;

    private float CurrentMovementSpeed => _baseMovementSpeed + (_baseMovementSpeed * _movementSpeedModifier);
    private WeatherModel _currentWeather;


    void Awake()
    {
        _playerRepository = new PlayerRepository();
        model = new PlayerModel(_playerData.Name, _playerData.Health, _playerData.Temperature);
    }
    #endregion

    private void OnEnable()
    {
        WeatherEvents.OnWeatherChanged += HandleWeatherChanged;
        TemperatureEvents.OnTemperatureChanged += HandleTemperatureDrop;
        MovementSpeedEvents.OnMovementSpeedChanged += HandleMovementSpeedChanged;
        MovementSpeedEvents.OnWithWindMovementSpeedChanged += HandleWithWindMovementSpeedModified;
        MovementSpeedEvents.OnAgainstWindMovementSpeedChanged += HandleAgainstWindMovementSpeedModified;
        NourishmentEvents.OnNourishmentModifierChanged += HandleNourishmentModifierChanged;
        FatigueEvents.OnFatigueModifierChanged += HandleFatigueModifierChanged;
        WeatherEvents.OnWindChanged += HandleWindChanged;
    }
    private void OnDisable()
    {
        WeatherEvents.OnWeatherChanged -= HandleWeatherChanged;
        TemperatureEvents.OnTemperatureChanged -= HandleTemperatureDrop;
        MovementSpeedEvents.OnMovementSpeedChanged -= HandleMovementSpeedChanged;
        MovementSpeedEvents.OnWithWindMovementSpeedChanged -= HandleWithWindMovementSpeedModified;
        MovementSpeedEvents.OnAgainstWindMovementSpeedChanged -= HandleAgainstWindMovementSpeedModified;
        NourishmentEvents.OnNourishmentModifierChanged -= HandleNourishmentModifierChanged;
        FatigueEvents.OnFatigueModifierChanged -= HandleFatigueModifierChanged;
        WeatherEvents.OnWindChanged -= HandleWindChanged;
    }

    void Start()
    {
        //_playerData = _saveManager.Load().PlayerData;

        RefreshView();
    }

    void Update()
    {
        input.x = Input.GetAxisRaw("Horizontal");
        input.y = Input.GetAxisRaw("Vertical");
    }

    private void FixedUpdate()
    {
        // Aici punem codul care se executa la un interval fix de timp, indiferent de framerate (de exemplu, calculele fizice)
        // Default FixedUpdate interval is 0.02 seconds (50 times per second)

        Vector3 movement = new Vector3(input.x, 0, input.y).normalized * CurrentMovementSpeed * Time.fixedDeltaTime;

        if (_currentWeather == null || !_currentWeather.WindInfo.HasWind)
        {
            view.MovePlayer(movement);
            return;
        }

        var sameDirection = Vector3.Dot(input.normalized, _currentWeather.WindInfo.Direction.normalized);

        if (sameDirection > 0)
        {
            movement.x += _withWindMovementSpeedModifier * Time.fixedDeltaTime;
            movement.z += _withWindMovementSpeedModifier * Time.fixedDeltaTime;
        }
        else if (sameDirection < 0)
        {
            movement.x -= _againstWindMovementSpeedModifier * Time.fixedDeltaTime;
            movement.z -= _againstWindMovementSpeedModifier * Time.fixedDeltaTime;
        }

        view.MovePlayer(movement);
    }


    private void HandleWeatherChanged(WeatherModel currentWeather)
    {
        _currentWeather = currentWeather;
        Debug.Log($"Weather changed to: {string.Join(", ", currentWeather.ActiveWeathers.Select(w => $"{w.State.Type} - {w.Tier.TierType}"))}");
    }

    private void HandleMovementSpeedChanged(float speed)
    {
        _movementSpeedModifier = speed;
    }

    private void HandleWithWindMovementSpeedModified(float modifier)
    {
        _withWindMovementSpeedModifier = modifier;
    }

    private void HandleAgainstWindMovementSpeedModified(float modifier)
    {
        _againstWindMovementSpeedModifier = modifier;
    }

    private void HandleNourishmentModifierChanged(float modifier)
    {
        _nourishmentModifier = modifier;
    }

    private void HandleFatigueModifierChanged(float modifier)
    {
        _fatigueModifier = modifier;
    }

    private void HandleWindChanged(ActiveWindModel windInfo)
    {
        // Handle wind change logic here
    }

    public void DamagePlayer(int damage)
    {
        model.TakeDamage(damage);
        _playerData.Health = model.Health;

        RefreshView();
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Tree"))
        {
            Debug.Log("Player collided with a tree and took damage!");
            DamagePlayer(5);
        }
    }

    private void RefreshView()
    {
        view.UpdateHealth(model.Health);
        view.UpdateTemperature(model.Temperature);
        _playerRepository.Save(_playerData);
    }

    private void HandleTemperatureDrop(float temperature)
    {
        //Debug.Log($"Temperature droppes by: {temperature * (1 / Helper.weatherModifiersInterval)} per second");
        model.DropTemperature(temperature);
        _playerData.Temperature = model.Temperature;

        RefreshView();
    }
}
