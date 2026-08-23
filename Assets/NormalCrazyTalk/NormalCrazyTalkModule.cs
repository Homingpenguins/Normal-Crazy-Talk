using UnityEngine;
using UnityEngine.UI;
using System;
using System.Linq;
using System.Collections;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Newtonsoft.Json;
using KModkit;

public class NormalCrazyTalkOption
{
    public String txt;
    public Int32 down;
    public Int32 up;
}

public class NormalCrazyTalkOptions
{
    public List<NormalCrazyTalkOption> options;
}

public class NormalCrazyTalkModule : MonoBehaviour
{
    public TextAsset NormalCrazyTalkJson;
    public Text textDisplay;
    public Text switchertext;
    public KMSelectable toggleSwitch;

    private static int _moduleIdCounter = 1;
    private int _moduleId = _moduleIdCounter++;

    NormalCrazyTalkOptions mOptions;
    NormalCrazyTalkOption mOption;
    KMBomb mBombInfo;
    System.Random random = new System.Random();

    bool bSwitchState = true;
    bool bActive = false;
    int mCorrectSwitches = 0;
    bool isUp;

	void Start ()
    {
        mOptions = JsonConvert.DeserializeObject<NormalCrazyTalkOptions>(NormalCrazyTalkJson.text);
        mOption = mOptions.options[UnityEngine.Random.Range(0, mOptions.options.Count)];
        GetComponent<KMBombModule>().OnActivate += OnActivate;
        toggleSwitch.OnInteract += delegate () { PressButton(); return false; };
        toggleSwitch.OnInteractEnded += delegate () { ReleaseButton();};
	}

    void OnActivate()
    {
        bActive = true;
        textDisplay.text = mOption.txt;
        var initialDirection = random.Next(0, 2);
        DebugLog("Display Reads: {0}", mOption.txt);

        if (initialDirection == 0)
        {
            bSwitchState = true;
            switchertext.text = "==>";
            DebugLog("The switch started in the down position.");
            DebugLog("The correct times to flip the switch are {0} and {1}.", mOption.down, mOption.up);
            isUp = true;
        }
        else
        {
            bSwitchState = false;
            switchertext.text = "<==";
            DebugLog("The switch started in the up position.");
            DebugLog("The correct times to flip the switch are {0} and {1}.", mOption.up, mOption.down);
            isUp = false;
        }
    }

    void PressButton()
    {
        switchertext.text = "●";

        if (mCorrectSwitches == 0)
        {
            GetComponent<KMAudio>().PlaySoundAtTransform("C", transform);
        }
        else
        {
            GetComponent<KMAudio>().PlaySoundAtTransform("E", transform);
        }
    }
    
    bool ReleaseButton()
    {
        bSwitchState = !bSwitchState;
        isUp = bSwitchState;

        if (bSwitchState == false)
        {
            switchertext.text = "<==";
        }
        else
        {   
            switchertext.text = "==>";
        }


        int second = (int)Math.Floor(GetComponent<KMBombInfo>().GetTime()) % 60;
        if (bActive && ((isUp && second == mOption.up) || (!isUp && second == mOption.down)))
        {
            mCorrectSwitches++;
            if (mCorrectSwitches >= 2)
            {
                GetComponent<KMAudio>().PlaySoundAtTransform("F", transform);
                GetComponent<KMBombModule>().HandlePass();
                DebugLog("The Module has been Solved!");
            }
            else
            {
                GetComponent<KMAudio>().PlaySoundAtTransform("D", transform);
                DebugLog("You have successfully flipped the switch once.");
            }  
        }
        else
        {
            mCorrectSwitches = 0;
            GetComponent<KMBombModule>().HandleStrike();
            if (isUp == true)
            {
                DebugLog("You flipped the switch at the wrong time, You were supposed to flip it at {0}! The switch is now Up", mOption.up);
            }
            else
            {
                DebugLog("You flipped the switch at the wrong time, You were supposed to flip it at {0}! The switch is now Down", mOption.down);
            }
        }

        return false;
    }

    private void DebugLog(string log, params object[] args)
    {
        var logData = string.Format(log, args);
        Debug.LogFormat("[Normal Crazy Talk #{0}] {1}", _moduleId, logData);
    }

    private string TwitchHelpMessage = "Press the switch by using !{0} press at 52. Or !{0} submit 13, 24.";

    IEnumerator ProcessTwitchCommand(string command)
    {
        command = command.ToLowerInvariant();
        var match = Regex.Match(command, "^(press|tap|submit) ([0-5][0-9])$");
        var chainMatch = Regex.Match(command, "^(press|tap|submit) ([0-5][0-9])(?:;|,|:)(?: |)([0-5][0-9])$");
        if (!match.Success && !chainMatch.Success)
            yield break;
        yield return null;
        var time = match.Success ? match.Groups[2].Value : chainMatch.Groups[2].Value;
        while (Mathf.FloorToInt(GetComponent<KMBombInfo>().GetTime() % 60) != int.Parse(time))
            yield return string.Format("trycancel Normal Crazy Talk was not Pressed due to a request to cancel.");
        if (chainMatch.Success)
        {
            ReleaseButton();
            time = chainMatch.Groups[3].Value;
            while (Mathf.FloorToInt(GetComponent<KMBombInfo>().GetTime() % 60) != int.Parse(time))
                yield return string.Format("trycancel Normal Crazy Talk was not Pressed a second time due to a request to cancel.");
        }
        ReleaseButton();
    }

    IEnumerator TwitchHandleForcedSolve()
    {
        GetComponent<KMAudio>().PlaySoundAtTransform("C", transform);
        switchertext.text = "●";
        yield return new WaitForSeconds(.75f);
        GetComponent<KMAudio>().PlaySoundAtTransform("D", transform);
        switchertext.text = "==>";
        yield return new WaitForSeconds(.75f);
        GetComponent<KMAudio>().PlaySoundAtTransform("E", transform);
        switchertext.text = "●";
        yield return new WaitForSeconds(.75f);
        GetComponent<KMAudio>().PlaySoundAtTransform("F", transform);
        switchertext.text = "<==";
        yield return new WaitForSeconds(.75f);
        GetComponent<KMBombModule>().HandlePass();
    }
}
