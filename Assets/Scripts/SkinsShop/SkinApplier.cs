using UnityEngine;

public class SkinApplier : MonoBehaviour
{
    [SerializeField] private Sprite[] skins;
    private SpriteRenderer playerIMG;

    void Start()
    {
        playerIMG = GameObject.FindGameObjectWithTag("Player").GetComponent<SpriteRenderer>();

        foreach(Sprite texture in skins)
        {
            if(texture.name == ScriptReferences.instance.equipedSkin)
            {
                playerIMG.sprite = texture;
            }
        }
    }
}
