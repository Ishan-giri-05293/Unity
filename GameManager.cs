using UnityEngine;

public class GameManager : MonoBehaviour
{
    public ReelController[] reels;

    public void SpinButton()
    {
        foreach (ReelController reel in reels)
        {
            reel.StartSpin();
        }

        Invoke("CheckWin", 3f);
    }

    void CheckWin()
    {
        int first = reels[0].finalSymbol;

        bool win = true;

        foreach (ReelController reel in reels)
        {
            if (reel.finalSymbol != first)
            {
                win = false;
                break;
            }
        }

        if (win)
        {
            Debug.Log("WIN 🔥");
        }
        else
        {
            Debug.Log("LOSE ❌");
        }
    }
}