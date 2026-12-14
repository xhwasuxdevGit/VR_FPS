using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class HPVignette : MonoBehaviour
{
    // [HP: 1] - 4단계 비네트 상태 표시를 위한 열거형
    private enum PulseState
    {
        Off,    // 박동 연출 적용안함   
        High,   // Intensity 1.0
        Low     // 최소 비네트 효과
    }
    
    [SerializeField] private PlayerHP _playerHP;
    [SerializeField] private HPVignetteDataSO _vignetteData;
    [SerializeField] private Volume _healthVolume;
    [SerializeField] private Volume _hitVolume;
    
    private Vignette _healthVignette;
    private PulseState _pulseState;
    private float _nextPulseTime;
    

    private void Awake()
    {
        CacheComponents();
    }

    private void OnEnable()
    {
        BindEvents();
    }

    private void Start()
    {
        ApplyHP(_playerHP.CurrentHP);
    }

    private void Update()
    {
        FadeHitVignette();
        UpdatePulse();
    }

    private void OnDisable()
    {
        UnbindEvents();
    }

    private void CacheComponents()
    {
        // 원본 에셋값이 수정되지 않도록 sharedProfile(X), profile(O) 사용
        _healthVolume.profile.TryGet(out _healthVignette);
    }

    private void BindEvents()
    {
        _playerHP.HPChanged += PlayerHPChanged;
    }

    private void UnbindEvents()
    {
        _playerHP.HPChanged -= PlayerHPChanged;
    }

    private void PlayerHPChanged(int currentHP)
    {
        ApplyHP(currentHP);
        StartHitVignette();
    }

    private void ApplyHP(int currentHP)
    {
        // 배열에 [HP: 0] 단계가 입력되어 인덱스값이 -1이 되는경우 방지
        // [HP: 0] 단계는 [HP: 1] 단계의 비네트 세기와 동일하게 표현하고 박동만 적용하지 않기
        int displayHP = Mathf.Max(currentHP, 1);
        _healthVignette.intensity.value = _vignetteData.GetIntensity(displayHP);
        
        if (currentHP == 1)
        {
            ChangePulseState(PulseState.High);
        }
        else
        {
            ChangePulseState(PulseState.Off);
        }
    }

    private void ChangePulseState(PulseState newState)
    {
        _pulseState = newState;
        // 박동 표시 시간내에 1.0과 최소 비네트 상태를 모두 보여줘야하므로 박동 표시 시간의 절반안에 상태가 전환되어야햠
        _nextPulseTime = Time.time + _vignetteData.PulsePeriod * 0.5f;

        switch (_pulseState)
        {
            case PulseState.High:
                _healthVignette.intensity.value = _vignetteData.GetIntensity(1);
                break;
            case PulseState.Low:
                _healthVignette.intensity.value = _vignetteData.PulseMinIntensity;
                break;
        }
    }

    private void UpdatePulse()
    {
        if (_pulseState == PulseState.Off) return;
        if (Time.time < _nextPulseTime) return;

        switch (_pulseState)
        {
            case PulseState.High:
                ChangePulseState(PulseState.Low);
                break;
            case PulseState.Low:
                ChangePulseState(PulseState.High);
                break;
        }
    }

    private void StartHitVignette()
    {
        _hitVolume.weight = 1f;
    }
    
    private void FadeHitVignette()
    {
        if (_hitVolume.weight <= 0f) return;
        /*
         MoveToward(현재값, 목표값, 최대 이동량) -> 일정하게 변화 및 목표값에서 정확히 멈춤
         
         Time.deltaTime / _vignetteData.HitFadeDuration
         -> 1초를 기준으로(매 프레임단위로) 얼마만큼 줄여야 비네트 표시 제한시간인 0.3초안에 0으로 될까
        */
        _hitVolume.weight = Mathf.MoveTowards(_hitVolume.weight, 0f, Time.deltaTime / _vignetteData.HitFadeDuration);
    }
    
    
}
