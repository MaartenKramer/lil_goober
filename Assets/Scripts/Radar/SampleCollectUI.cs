using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SampleCollectUI : MonoBehaviour
{
    [SerializeField] private RadarUI radarUI;

    [SerializeField] private Image outline;
    [SerializeField] private Image line;
    [SerializeField] private TextMeshProUGUI nameText;

    [SerializeField] private string sampleName = "name";

    [SerializeField] private Animator animator;
    [SerializeField] private string notCollectedAnimationName;
    [SerializeField] private string collectedAnimationName;

    [SerializeField] private float minCooldown = 5;
    [SerializeField] private float maxCooldown = 15;

    [SerializeField] private bool collected = false;

    void Start()
    {
        collected = false;
        nameText.SetText("");
        //StartCoroutine(PlayNotCollectedAnimation());
    }

    void Update()
    {
        
    }

    private IEnumerator PlayNotCollectedAnimation()
    {
        float cooldown = Random.Range(minCooldown, maxCooldown);

        yield return new WaitForSeconds(cooldown);

        animator.Play(notCollectedAnimationName);
        StartCoroutine(PlayNotCollectedAnimation());
    }

    public void SetCollected()
    {
        collected = true;
        //StopAllCoroutines();
        outline.color = radarUI.green;
        line.color = radarUI.green;
        nameText.SetText(sampleName);
        //StartCoroutine(PlayCollectedAnimation());
    }

    private IEnumerator PlayCollectedAnimation()
    {
        float cooldown = Random.Range(minCooldown, maxCooldown);

        yield return new WaitForSeconds(cooldown);

        animator.Play(collectedAnimationName);
        StartCoroutine(PlayCollectedAnimation());
    }
}
