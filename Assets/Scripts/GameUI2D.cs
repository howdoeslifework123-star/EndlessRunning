using UnityEngine;
using UnityEngine.UI;
using TMPro;


public class GameUI2D : MonoBehaviour
{
    [Header("Player")]
    [SerializeField] private PlayerController2D player;

    [Header("HP Bar")]
    [SerializeField] private Slider   hpSlider;
    [SerializeField] private Image    hpFill;
    [SerializeField] private TMP_Text hpText;
    [SerializeField] private Color colFull = Color.green;
    [SerializeField] private Color colLow  = Color.red;

    [Header("Score")]
    [SerializeField] private TMP_Text scoreText;
    private float _score = 0f;

   
    private void Update()
    {
        DrawHP();
        DrawScore();
    }

   
    private void DrawHP()
    {
        if (player == null) return;

        float ratio = player.currentHP / player.maxHP;   

        if (hpSlider != null) hpSlider.value = ratio;
        if (hpFill != null) hpFill.color   = Color.Lerp(colLow, colFull, ratio);
        if (hpText != null)
            hpText.text = $"HP  {Mathf.CeilToInt(player.currentHP)} / {(int)player.maxHP}";
    }

   
    private void DrawScore()
    {
        _score = _score + Time.deltaTime;   

        if (scoreText != null)
            scoreText.text = $"Score  {Mathf.FloorToInt(_score)}";
    }
}
