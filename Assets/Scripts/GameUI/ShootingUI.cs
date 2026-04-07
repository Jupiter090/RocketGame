using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class ShootingUI : MonoBehaviour
{
    [SerializeField] Button shootBtn;
    [SerializeField] GameObject loadingImgGO;
    RectTransform loadingImgTransform;
    [SerializeField] ShootingLogic shootingLogic;

    //Shooting cooldown
    [Range(1f, 0.1f)] public float shootingCooldown = 1f;
    float shootingDisabledFor = 0f;

    void Awake()
    {
        loadingImgTransform = loadingImgGO.GetComponent<RectTransform>();
    }

    public void SetCooldown(float cooldown)
    {
        shootingCooldown = cooldown;
    }

    public void OnShootButtonClick()
    {
        shootingLogic.Shoot();
        shootBtn.interactable = false;
        loadingImgTransform.localScale = Vector2.zero;
        StartCoroutine(ShootingTimeOut());

        AudioManager.instance.PlaySound("shoot");
    }

    IEnumerator ShootingTimeOut()
    {
        while(shootingDisabledFor < shootingCooldown)
        {
            float size = Mathf.Lerp(0, 1, shootingDisabledFor/shootingCooldown);
            loadingImgTransform.localScale = new Vector2(size, size);

            shootingDisabledFor += Time.deltaTime;

            yield return null;
        }
        shootingDisabledFor = 0f;
        shootBtn.interactable = true;
    }


}