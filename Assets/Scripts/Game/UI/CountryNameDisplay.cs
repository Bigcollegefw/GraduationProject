using System.Collections;
using UnityEngine;
using TMPro;
using GeoGame.Localization;

/// <summary>
/// 当玩家进入新国家时，显示国家名称（淡入淡出效果）
/// </summary>
public class CountryNameDisplay : MonoBehaviour
{
    [Header("References")]
    public Player player;
    public WorldLookup worldLookup;
    public CountryData countryData;
    public TextMeshProUGUI countryNameText;

    [Header("Settings")]
    public float fadeInDuration = 0.5f;
    public float displayDuration = 2f;
    public float fadeOutDuration = 0.5f;
    public float checkInterval = 0.5f; // 检测间隔（秒）

    // 私有变量
    private int lastCountryIndex = -2; // -2 表示未初始化, -1 表示海洋
    private Coroutine fadeCoroutine;
    private float nextCheckTime;
    private bool isInitialized;

    void Start()
    {
        if (countryNameText != null)
        {
            // 初始化为透明
            SetTextAlpha(0);
        }
    }

    public void Init()
    {
        isInitialized = true;
        lastCountryIndex = -2;
    }

    void Update()
    {
        if (!isInitialized || worldLookup == null || player == null)
            return;

        if (!GameController.IsState(GameState.Playing))
            return;

        // 按间隔检测，避免每帧都查询
        if (Time.time < nextCheckTime)
            return;

        nextCheckTime = Time.time + checkInterval;

        // 异步获取当前位置的地形信息
        Vector3 playerPos = player.transform.position;
        worldLookup.GetTerrainInfoAsync(playerPos, OnTerrainInfoReceived);
    }

    void OnTerrainInfoReceived(TerrainInfo info)
    {
        int currentCountryIndex = info.countryIndex;

        // 如果国家没变，不做处理
        if (currentCountryIndex == lastCountryIndex)
            return;

        // 如果是第一次检测，只记录不显示
        if (lastCountryIndex == -2)
        {
            lastCountryIndex = currentCountryIndex;
            return;
        }

        lastCountryIndex = currentCountryIndex;

        // 如果在海洋上，不显示
        if (info.inOcean)
            return;

        // 获取国家名称
        if (currentCountryIndex >= 0 && currentCountryIndex < countryData.NumCountries)
        {
            Country country = countryData.Countries[currentCountryIndex];
            string countryName = GetLocalizedCountryName(country);
            ShowCountryName(countryName);
        }
    }

    /// <summary>
    /// 获取本地化的国家名称
    /// </summary>
    string GetLocalizedCountryName(Country country)
    {
        // 尝试从本地化系统获取翻译的国家名称
        string localizationKey = $"countryCode3.{country.alpha3Code}";
        
        try
        {
            string localizedName = LocalizationManager.Localize(localizationKey);
            
            // 如果本地化失败，返回默认名称
            if (localizedName.StartsWith("Missing entry:"))
            {
                return country.GetPreferredDisplayName();
            }
            
            return localizedName;
        }
        catch
        {
            // 如果出错，返回默认名称
            return country.GetPreferredDisplayName();
        }
    }

    void ShowCountryName(string countryName)
    {
        if (countryNameText == null)
            return;

        // 停止之前的淡入淡出协程
        if (fadeCoroutine != null)
        {
            StopCoroutine(fadeCoroutine);
        }

        fadeCoroutine = StartCoroutine(FadeSequence(countryName));
    }

    IEnumerator FadeSequence(string countryName)
    {
        countryNameText.text = countryName;

        // 淡入
        float elapsed = 0;
        while (elapsed < fadeInDuration)
        {
            elapsed += Time.deltaTime;
            float alpha = Mathf.Clamp01(elapsed / fadeInDuration);
            SetTextAlpha(alpha);
            yield return null;
        }
        SetTextAlpha(1);

        // 显示一段时间
        yield return new WaitForSeconds(displayDuration);

        // 淡出
        elapsed = 0;
        while (elapsed < fadeOutDuration)
        {
            elapsed += Time.deltaTime;
            float alpha = 1 - Mathf.Clamp01(elapsed / fadeOutDuration);
            SetTextAlpha(alpha);
            yield return null;
        }
        SetTextAlpha(0);

        fadeCoroutine = null;
    }

    void SetTextAlpha(float alpha)
    {
        if (countryNameText != null)
        {
            Color color = countryNameText.color;
            color.a = alpha;
            countryNameText.color = color;
        }
    }

    void OnDestroy()
    {
        if (fadeCoroutine != null)
        {
            StopCoroutine(fadeCoroutine);
        }
    }
}
