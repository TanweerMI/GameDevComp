using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public class ProgressBar : MonoBehaviour
{
    [Header("Title Setting")]
    public string Title;
    public Color TitleColor;
    public Font TitleFont;
    public int TitleFontSize = 10;

    [Header("Bar Setting")]
    public Color BarColor;
    public Color BarBackGroundColor;
    public Sprite BarBackGroundSprite;
    [Range(1f, 100f)]
    public int Alert = 20;
    public Color BarAlertColor;

    private Image bar, barBackground;
    private Text txtTitle;
    private float barValue;
    public float BarValue
    {
        get { return barValue; }

        set
        {
            value = Mathf.Clamp(value, 0, 100);
            barValue = value;
            UpdateValue(barValue);

        }
    }

    private void Awake()
    {
        bar = transform.Find("Bar").GetComponent<Image>();
        barBackground = transform.Find("BarBackground").GetComponent<Image>();
        txtTitle = transform.Find("Text").GetComponent<Text>();

        // Set size for the progress bar and background
        RectTransform barRectTransform = bar.GetComponent<RectTransform>();
        barRectTransform.sizeDelta = new Vector2(80, 20);

        RectTransform barBackgroundRectTransform = barBackground.GetComponent<RectTransform>();
        barBackgroundRectTransform.sizeDelta = new Vector2(80, 20);
    }

    private void Start()
    {
        txtTitle.text = Title;
        txtTitle.color = TitleColor;
        txtTitle.font = TitleFont;
        txtTitle.fontSize = TitleFontSize;

        bar.color = BarColor;
        barBackground.color = BarBackGroundColor;
        barBackground.sprite = BarBackGroundSprite;

        UpdateValue(barValue);
    }

    void UpdateValue(float val)
    {
        int roundedValue = Mathf.RoundToInt(val);

        bar.fillAmount = roundedValue / 100f;
        txtTitle.text = Title + " " + roundedValue + "%";

        if (Alert >= roundedValue)
        {
            bar.color = BarAlertColor;
        }
        else
        {
            bar.color = BarColor;
            Debug.Log(".");
        }

        IEnumerator ZeroTimer()
        {
            yield return new WaitForSeconds(10f);
            if (roundedValue <= 0)
            {
                SceneManager.LoadScene("restartScreen");
            }
        }
    }
}
