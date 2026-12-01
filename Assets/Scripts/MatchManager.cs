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

    public PlayerController player1;
    public PlayerController player2;
    private FSTATE matchState;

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
                player1.playerinput.actions.Disable();
                player2.playerinput.actions.Disable();

                break;

            case FSTATE.MIDLE:
                centerText.enabled = false;
                player1.playerinput.actions.Enable();
                player2.playerinput.actions.Enable();
                FillBar();
                CheckWinner();
                Timer();
                break;
            case FSTATE.END:
                centerText.enabled = true;
                player1.playerinput.actions.Disable();
                player2.playerinput.actions.Disable();
                endMatch();

                break;
            case FSTATE.OFF:
                Application.Quit();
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
}
