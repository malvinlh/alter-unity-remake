using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class CommandHUD : MonoBehaviour
{
    [SerializeField] GameObject actionSelector;
    [SerializeField] GameObject attackActionSelector;
    [SerializeField] GameObject summonActionSelector;
    [SerializeField] GameObject itemActionSelector;

    [SerializeField] GameObject actionDetails;

    [SerializeField] List<TextMeshProUGUI> actionTexts;
    [SerializeField] List<TextMeshProUGUI> attackActionTexts;
    [SerializeField] List<TextMeshProUGUI> summonActionTexts;
    [SerializeField] List<TextMeshProUGUI> itemActionTexts;
    [SerializeField] List<TextMeshProUGUI> moveTexts;

    [SerializeField] TextMeshProUGUI spText;
}
