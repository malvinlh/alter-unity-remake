using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MPBar : MonoBehaviour
{
    [SerializeField] GameObject mana;

    public void SetMP (float mpNormalized)
    {
        mana.transform.localScale = new Vector2(mpNormalized, 1f);
    }
}