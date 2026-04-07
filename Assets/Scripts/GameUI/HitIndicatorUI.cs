using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HitIndicatorUI : MonoBehaviour
{
    [SerializeField] GameObject hitIndicator;
    RectTransform hitIndicatorTransform;
    Image hitIndicatorImg;
    [SerializeField] [Range(1f, 10f)] float hitIndicatorSpeed = 2f;
    const float INDICATOR_SCALE_WHEN_SHOWN = 1.25f;
    const float INDICATOR_SCALE_WHEN_HIDDEN = 1.75f;

    public enum DamageOrRegen{
        Damage,
        Regen
    }
    readonly Dictionary<DamageOrRegen, Color> HealthChangeTypeToColor = new(){
        {DamageOrRegen.Damage, new Color(204f/255f, 51f/255f, 51f/255f)},
        {DamageOrRegen.Regen, new Color(57f/255f, 255f/255f, 51f/255f)}
    };



    void Start()
    {
        hitIndicatorTransform = hitIndicator.GetComponent<RectTransform>();
        hitIndicatorImg = hitIndicator.GetComponent<Image>();
    }

    public IEnumerator IndicateToPlayer(DamageOrRegen healthChangeType)
    {
        hitIndicatorImg.color = HealthChangeTypeToColor[healthChangeType];
        //The transition into the players screen
        while(hitIndicatorTransform.localScale.x > INDICATOR_SCALE_WHEN_SHOWN)
        {
            float scale = Mathf.MoveTowards(hitIndicatorTransform.localScale.x, INDICATOR_SCALE_WHEN_SHOWN, Time.deltaTime * hitIndicatorSpeed);
            hitIndicatorTransform.localScale = new Vector2(scale, scale);
            yield return null;
        }

        yield return new WaitForSeconds(0.1f);

        //The transition out of the players screen
        while(hitIndicatorTransform.localScale.x < INDICATOR_SCALE_WHEN_HIDDEN)
        {
            float scale = Mathf.MoveTowards(hitIndicatorTransform.localScale.x, INDICATOR_SCALE_WHEN_HIDDEN, Time.deltaTime * hitIndicatorSpeed);
            hitIndicatorTransform.localScale = new Vector2(scale, scale);
            yield return null;
        }
    }

}