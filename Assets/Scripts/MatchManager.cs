using System.Text.RegularExpressions;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class MatchManager : MonoBehaviour
{


    enum FSTATE
    {
        START,
        MIDLE,
        END,
        OFF
    }


    [Header("Spawn Points")]

    [SerializeField] private RuntimeAnimatorController BoxerAOC;
    [SerializeField] private RuntimeAnimatorController ShotoAOC;


    public PlayerController player1;
    public PlayerController player2;

    public Animator player;
    public Animator bot;
    private FSTATE matchState;


    public AudioClip MCallejon;
    public AudioClip MCementeiro;
    public AudioClip MEstacion;

    public Sprite Callejon;
    public Sprite Policia;
    public Sprite Cementerio;

    public SpriteRenderer background;
    public AudioSource OST;

    public Image Player2Bar;
    public Image Player1Bar;
    public TMP_Text timerText;

    public TMP_Text centerText;

    private bool P2win = false;
    private bool P1win = false;
    private bool draw = false;
    private float HPplayer1;
    private float HPplayer2;
    private float TIME = 99.0f;
    float count = 3f;
    float endCount = 2.5f;


    void Start()
    {

        player = GetComponent<Animator>();
        SetCharacterStage();

        HPplayer1 = player1.CurrentHP;
        HPplayer2 = player2.CurrentHP;

    }

    void Update()
    {
        UpdateState();
        Debug.Log(matchState);

    }

    void FixedUpdate()
    {
        switch (matchState)
        {
            case FSTATE.START:
                startMatch();
                SetControls(false);
                break;

            case FSTATE.MIDLE:
                centerText.enabled = false;
                SetControls(true);
                FillBar();
                CheckWinner();
                Timer();
                break;

            case FSTATE.END:
                centerText.enabled = true;
                SetControls(false);
                endMatch();
                break;
        }
    }


    public void UpdateState()
    {
        switch (matchState)
        {
            case FSTATE.START:
                if (count <= 0) matchState = FSTATE.MIDLE;
                break;
            case FSTATE.MIDLE:
                if (P1win || P2win) matchState = FSTATE.END;
                break;
            case FSTATE.END:
                break;
        }

    }

    public void FillBar()
    {
        HPplayer1 = player1.CurrentHP;
        HPplayer2 = player2.CurrentHP;

        Player1Bar.fillAmount = HPplayer1 / player1.HP;
        Player2Bar.fillAmount = HPplayer2 / player2.HP;
    }

    public void Timer()
    {
        TIME -= Time.deltaTime;

        if (TIME > 0)
        {
            timerText.text = Mathf.RoundToInt(TIME).ToString();
        }

        else if (P1win || P2win)
        {
            timerText.text = TIME.ToString();
        }
        else
        {
            timerText.text = "00";
        }



    }

    private RuntimeAnimatorController GetController(string character)
    {
        switch (character)
        {
            case "Shoto": return ShotoAOC;
            default: return BoxerAOC;      // "Boxer" o vacío
        }
    }

    public void SetCharacterStage()
    {
        GameManager settings = GameManager.Instance;
        string character = settings != null ? settings.characterSelection : "Boxer";
        string stage = settings != null ? settings.stageSelection : "Callejon";

        // Personajes: un Animator por jugador
        player1.GetComponent<Animator>().runtimeAnimatorController = GetController(character);

        string rivalCharacter = Random.value < 0.5f ? "Boxer" : "Shoto";   // cámbialo si quieres otra regla
        player2.GetComponent<Animator>().runtimeAnimatorController = GetController(rivalCharacter);

        // Escenario
        switch (stage)
        {
            case "Cementerio":
                background.sprite = Cementerio;
                OST.clip = MCementeiro;
                break;
            case "Estacion":
                background.sprite = Policia;
                OST.clip = MEstacion;
                break;
            default:                        // "Callejon" o vacío
                background.sprite = Callejon;
                OST.clip = MCallejon;
                break;
        }

        OST.Play();
    }
    public void CheckWinner()
    {
        if (HPplayer1 <= 0 && HPplayer2 > 0)
        {
            P2win = true;
        }
        else if (HPplayer2 <= 0 && HPplayer1 > 0)
        {
            P1win = true;
        }

        else if (HPplayer1 <= 0 && HPplayer2 <= 0)
        {

        }

        if (TIME < 0)
        {
            if (HPplayer1 > HPplayer2)
            {
                P1win = true;
            }
            else
            {
                P2win = true;
            }
        }
    }

    public void startMatch()
    {
        count -= Time.deltaTime;
        if (count > 1.5)
        {
            centerText.text = "READY";
        }

        else if (count <= 1.5)
        {
            centerText.text = "FIGTH!";
        }
    }

    public void endMatch()
    {
        endCount -= Time.deltaTime;

        if (P1win) centerText.text = "PLAYER 1 WINS";

        else if (P2win) centerText.text = "PLAYER 2 WINS";

        else if (draw) centerText.text = "DRAW";

        if (endCount <= 0)
        {
            Application.Quit();
        }
    }

    private void SetControls(bool on)
    {
        player1.ctrls = on;
        player2.ctrls = on;
    }
}
