using UnityEngine;

public class ShieldGauge : MonoBehaviour
{
    [SerializeField] private Shield _shield;
    [SerializeField] private Transform _fillPivot;

    private void OnEnable()
    {
        BindEvents();
    }
    
    private void OnDisable()
    {
        UnbindEvents();
    }
    
    // Shield.Awake에서 게이지를 채운 뒤 읽도록 처음 값은 Start에서 반영한다
    private void Start()
    {
        ApplyRatio(_shield.GauageRatio);
    }

    private void BindEvents()
    {
        _shield.GaugeChanged += ApplyRatio;
    }

    private void UnbindEvents()
    {
        _shield.GaugeChanged -= ApplyRatio;
    }
    
    private void ApplyRatio(float ratio)
    {
        // transform.localScale.x 에 직접 대입할경우 값타입이므로 복사본만 생성됨
        // x값만 바꾼 변수를 생성하여 통째로 다시 대입
        Vector3 scale = _fillPivot.localScale;
        scale.x = ratio;
        _fillPivot.localScale = scale;
    }
    
}
