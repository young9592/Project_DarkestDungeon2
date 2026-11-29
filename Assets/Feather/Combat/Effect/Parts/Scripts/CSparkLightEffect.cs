using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CSparkLightEffect : CSkillEffectPart
{
    #region Inspector
    [Header("Connect")]
    [SerializeField] private Image _sparkLight;
    [SerializeField] private List<GameObject> _sparks;
    [SerializeField] private RectTransform _tr;

    [Header("Option")]
    [SerializeField] private float _delay = 1.5f;
    [SerializeField] private float _spawnDelay = 0f;
    [SerializeField] private List<float> _sparkSpawnDelay;
    [SerializeField] private List<Sprite> _sparkSprite;
    #endregion

    #region Field
    private Color _lightInitColor;
    private float _nextTime;
    private float _spawnTime;
    private bool _isSpawn = false;
    private int _sparkSpawnIdx = 0;
    #endregion

    private void Awake()
    {
        if (_sparkLight == null || _tr == null && _sparks == null && _sparks.Count == 0 && _sparkSprite == null && _sparkSprite.Count == 0)
        {
            CPrint.Error($"{gameObject.name} : Effect Null Find");
            enabled = false;
            return;
        }

        _lightInitColor = _sparkLight.color;

        _spawnTime = Time.time + _spawnDelay;
        _isSpawn = false;

        for (int i = 0; i < _sparks.Count; i++)
        {
            Image image = _sparks[i].GetComponent<Image>();
            image.sprite = _sparkSprite[Random.Range(0, _sparkSprite.Count)];
        }
    }

    private void Update()
    {
        if (_spawnTime > Time.time)
        {
            return;
        }

        // 스폰된 타이밍에 한번만 실행
        if (!_isSpawn)
        {
            _nextTime = Time.time + _delay;
            _isSpawn = true;
        }


        float t = Mathf.Clamp01((_nextTime - Time.time) / _delay);

        _sparkLight.color = new Color(_lightInitColor.r, _lightInitColor.g, _lightInitColor.b, Mathf.Lerp(_lightInitColor.a, 0, Mathf.Abs(0.5f - t) * 2));
        _tr.Translate(Vector3.right * _moveSpeed * Time.deltaTime, Space.World);

        // 스파크 스폰 타이밍
        if (_sparkSpawnIdx < _sparkSpawnDelay.Count && _sparkSpawnDelay[_sparkSpawnIdx] < 1 - t)
        {
            _sparks[_sparkSpawnIdx].SetActive(true);
            _sparkSpawnIdx++;
        }
    }
}
