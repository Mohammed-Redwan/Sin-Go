
using UnityEngine;
using UnityEngine.UI;

public class HUD : MonoBehaviour
{
    private SineMove player;
    // public TMP_Text velocity;
    public Slider vSlider;
    // public TMP_Text raduis;
    public Slider rSlider;
    void Awake()
    {
        player = GameObject.Find("Player").GetComponent<SineMove>();
    }
    void OnEnable()
    {
        player.onChangeR += OnChangeR;
        player.onChangSpeed += OnChangeVelocity;
    }

    void OnDisable()
    {
        player.onChangeR -= OnChangeR;
        player.onChangSpeed -= OnChangeVelocity;
    }

    public void OnChangeVelocity()
    {
        // velocity.text = Mathf.Round(player.ForwardSpeed * 10).ToString();
        vSlider.value = player.ForwardSpeed;
    }
    public void OnChangeR()
    {
        // raduis.text = Mathf.Round(player.R * 10).ToString();
        rSlider.value = player.R;
    }
    
}
