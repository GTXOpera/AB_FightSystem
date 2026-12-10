using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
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

    public AudioClip[] startMatchClip;
    public AudioClip[] endMatchClip;
    public AudioClip resetGame;
    public AudioSource narrator;

    public Sprite Callejon;
    public Sprite Policia;
    public Sprite Cementerio;

    public SpriteRenderer background;
    public AudioSource OST;

    public Image Player2Bar;
    public Image Player1Bar;
    public TMP_Text timerText;

    public TMP_Text centerText;

    public bool P2win = false;
    public bool P1win = false;
    public bool draw = false;
    private float HPplayer1;
    private float HPplayer2;
    private float TIME = 99.0f;
    float count = 3f;
    // float endCount = 2.5f;
    // int num = 0;
    // int Snum = 0;
    private bool timedOut;

    void Start()
    {
        SetCharacterStage();

        HPplayer1 = player1.CurrentHP;
        HPplayer2 = player2.CurrentHP;
        NarratorStartMatch();

    }

    void Update()
    {
        UpdateState();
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
                if (P1win || P2win)
                {
                    matchState = FSTATE.END;
                    StartCoroutine(EndSequence());
                }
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
            draw = true;
        }

        if (TIME < 0)
        {
            timedOut = true;
            if (HPplayer1 > HPplayer2) P1win = true;
            else if (HPplayer2 > HPplayer1) P2win = true;
            else draw = true;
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
        if (P1win) centerText.text = "PLAYER 1 WINS";
        else if (P2win) centerText.text = "PLAYER 2 WINS";
        else if (draw) centerText.text = "DRAW";
    }

    public void NarratorStartMatch()
    {
        narrator.clip = startMatchClip[Random.Range(0, startMatchClip.Length)];
        narrator.Play();
    }

    private IEnumerator EndSequence()
    {
        if (timedOut) yield return PlayNarrator(endMatchClip[6]);
        yield return PlayNarrator(GetEndClip());
        yield return PlayNarrator(resetGame);
        yield return new WaitForSecondsRealtime(0.5f);
        SceneManager.LoadScene("MainMenu");
    }

    private IEnumerator PlayNarrator(AudioClip clip)
    {
        if (clip == null)
        {
            Debug.LogWarning("Falta un clip del narrador en el Inspector");
            yield break;
        }

        narrator.Stop();
        narrator.clip = clip;
        narrator.Play();
        yield return new WaitForSecondsRealtime(clip.length);
    }

    private AudioClip GetEndClip()
    {
        if (draw) return endMatchClip[3];

        if (P1win)
        {
            bool perfect = player1.CurrentHP >= player1.HP;
            return perfect ? endMatchClip[0] : endMatchClip[Random.Range(1, 3)]; 
        }

        return endMatchClip[Random.Range(3, 6)];
    }

    private void SetControls(bool on)
    {
        player1.ctrls = on;
        player2.ctrls = on;
    }
}
