using UnityEngine;
using TMPro;
using System.Collections.Generic;

public class RadarUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI radarRightText;
    [SerializeField] private string originalText;

    [SerializeField] private Transform bunkerTransform;
    [SerializeField] private Transform gooberTransform;

    public Color green;

    [SerializeField] private List<SampleCollectUI> samplesInFrequencyMatchOrder;

    void Start()
    {
        originalText = radarRightText.text;
    }

    void Update()
    {
        radarRightText.SetText(ReplaceRightTextVariables());
    }

    public string ReplaceRightTextVariables()
    {
        string collectedSamples = GooberCollectManager.instance.currentScanAmount.ToString();
        string totalSamples = GooberCollectManager.instance.totalScanAmount.ToString();
        string gooberDistance = $"{(int)Vector3.Distance(bunkerTransform.position, gooberTransform.position)}";
        string sampleDistance = "999"; //use Maarten's debug command thing for this

        string newText = originalText;

        if (newText != null)
        {
            if (newText.Contains("{collectedSamples}"))
                newText = newText.Replace("{collectedSamples}", collectedSamples);

            if (newText.Contains("{totalSamples}"))
                newText = newText.Replace("{totalSamples}", totalSamples);

            if (newText.Contains("{gooberDistance}"))
                newText = newText.Replace("{gooberDistance}", gooberDistance);

            if (newText.Contains("{sampleDistance}"))
                newText = newText.Replace("{sampleDistance}", sampleDistance);
        }
        else
            Debug.LogError("No text found");

        return newText;
    }

    public void SetSampleActive(int index)
    {
        samplesInFrequencyMatchOrder[index].SetCollected();
    }
}
