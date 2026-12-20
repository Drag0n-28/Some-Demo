using System;
using UnityEngine;
using UnityEngine.UI;

public class HUD : MonoBehaviour
{
    private PlayerController controller;
    private Pan pan;
    [SerializeField] float interpolationSpeed;
    RectTransform chargeRectTransform;
    [SerializeField] Vector2 chargeBeatScale;
    [SerializeField] Image health;
    [SerializeField] Image charge;
    [SerializeField] Color color1;
    [SerializeField] Color color2;
    [SerializeField] Color color3;

    private void Awake()
    {
        controller = FindAnyObjectByType<PlayerController>();
        pan = FindAnyObjectByType<Pan>();
        chargeRectTransform = charge.transform.parent as RectTransform;
    }

    private void Update()
    {
        print(pan.charge % 4);
        if(pan.charge % 4 <= 0.1f  && pan.charge != 0)
        {
            chargeRectTransform.localScale = chargeBeatScale;
        }
        if(pan.charge <= 0)
        {
            charge.color = Color.Lerp(charge.color, Color.black, interpolationSpeed * Time.deltaTime);
        }
        else if (pan.charge > 0 && pan.charge <= 4)
        {
            charge.color = Color.Lerp(charge.color, color1, interpolationSpeed * Time.deltaTime);
        }
        else if (pan.charge> 4 && pan.charge <= 8)
        {
            charge.color = Color.Lerp(charge.color, color2, interpolationSpeed * Time.deltaTime);
        }
        else if (pan.charge > 8 && pan.charge <= 12)
        {
            charge.color = Color.Lerp(charge.color, color3, interpolationSpeed * Time.deltaTime);
        }

        charge.fillAmount = Mathf.Lerp(charge.fillAmount, pan.charge / 4, interpolationSpeed * Time.deltaTime);
        health.fillAmount = Mathf.Lerp(health.fillAmount, controller.health / 100, interpolationSpeed * Time.deltaTime);
        chargeRectTransform.localScale = Vector3.Lerp(chargeRectTransform.localScale, new Vector2(1, 1), interpolationSpeed * Time.deltaTime);
    }
}
