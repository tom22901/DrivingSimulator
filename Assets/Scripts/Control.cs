using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using Unity.VisualScripting.Dependencies.Sqlite;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;

public class Control : MonoBehaviour
{

    public Button acceleratorPedal;
    public Button brakePedal;
    public Button Handbrake;
    public Text Handbrake_text;
    public Slider clutchPedal;
    public Slider gearShifter;
    public Slider speedIndicator;
    public Slider rpmIndicator;
    public Text speedText;
    public Text rpmText;
    public Text gearIndocator;
    public float velocity;
    public int rpm;
    public int gear;
    public bool isPressSpeed;
    public bool isPressFootBrake;
    public bool isHandbrake;
    public Text tutorText;
    public GameObject tutorBar;
    public Button startBtn;
    public Text engingStatus;
    public bool isStart;

    public bool isHalfEngagement;
    public GameObject p_half;

    public Button leftLight;
    public Button rightLight;
    public bool isLeftLight;
    public bool isRightLight;
    public AudioSource audioSource;
    public AudioClip startSound;
    public AudioClip HandBreakSOund;
    public AudioClip turnLight;
    public AudioClip gearSound;
    private int gearRPMInc;
    private bool isReady;

    public void PlayClip(AudioClip clip)
    {
        if (audioSource != null && clip != null)
        {
            audioSource.clip = clip;
            audioSource.Play();
        }
    }

    public void PlayOneShotSound(AudioClip clip)
    {
        if (audioSource != null && clip != null)
        {
            audioSource.PlayOneShot(clip);
        }
    }

    private void playGearSoundEffect(float value)
    {
        PlayOneShotSound(gearSound);
    }





    public void switchLeftLight()
    {
        if(isRightLight)
        {
            isRightLight = false;
        }
        isLeftLight =! isLeftLight;
    }
    public void switchRightLight()
    {
        if(isLeftLight)
        {
            isLeftLight = false;
        }
        isRightLight =! isRightLight;
    }

    public void SetBrightness(float brightness,int index)
    {
        if (index == 1)
        {
            Image img = leftLight.GetComponent<Image>();
            img.color = new Color(brightness, brightness, brightness, img.color.a);
        }
        else
        {
            Image img = rightLight.GetComponent<Image>();
            img.color = new Color(brightness, brightness, brightness, img.color.a);
            
        }
    }

    IEnumerator setbrightofbutton()
    {
        while(true)
        {
            if (isLeftLight)
            {
                PlayClip(turnLight);
                SetBrightness(0.5f,1);
                yield return new WaitForSeconds(0.5f);
                SetBrightness(1f,1);
                yield return new WaitForSeconds(0.5f);
            }
            else
            {
                SetBrightness(1f,1);
                yield return null;
                
            }
            if (isRightLight)
            {
                PlayClip(turnLight);
                SetBrightness(0.5f,2);
                yield return new WaitForSeconds(0.5f);
                SetBrightness(1f,2);
                yield return new WaitForSeconds(0.5f);
            }
            else
            {
                SetBrightness(1f,2);
                yield return null;
            }
        }
    }

    IEnumerator IncRMP()
    {
        while (true)
        {
            if (isPressSpeed && isStart && isReady)
            {
                rpm += gearRPMInc;
                if (rpm >= 8000)
                {
                    rpm = 8000;
                }
                Debug.Log(rpm);
                yield return new WaitForSeconds(0.3f);
            }
            else if (!isPressSpeed && isStart && isReady)
            {
                rpm -= gearRPMInc;
                if (rpm <= 1000)
                {
                    rpm = 1000;
                }
                yield return new WaitForSeconds(0.3f);
            }
            else
            {
                yield return null;
            }
        }
    }


    

    public void footBrakeOn()
    {
        isPressFootBrake = true;
    }

    public void footBrakeOff()
    {
        isPressFootBrake = false;
    }

    public void setTutorText(string content)
    {
        tutorBar.SetActive(true);
        tutorText.text = content;
    }
    public void hideTutor()
    {
        tutorBar.SetActive(false);
    }

    public void changeHandbrake()
    {
        isHandbrake = !isHandbrake;
        PlayClip(HandBreakSOund);
    }

    void checkHalf_P()
    {
        if (clutchPedal.value >= 0.6f && clutchPedal.value <= 0.8f)
        {
            isHalfEngagement = true;
            p_half.SetActive(true);
        }
        else
        {
             isHalfEngagement = false;
             p_half.SetActive(false);
        }
    }

    public void switchEngine()
    {
        if (!isStart)
        {
            if (clutchPedal.value <= 0.9f && (!isPressFootBrake))
            {
                setTutorText("请把刹车踏板和离合踏板踩到底");
            }
            else if (clutchPedal.value <= 0.9f && (isPressFootBrake))
            {
                setTutorText("请把离合踏板踩到底");
            }
            else if (clutchPedal.value >= 0.9f && (!isPressFootBrake))
            {
                setTutorText("请把刹车踏板踩到底");
            }
            else
            {
                PlayClip(startSound);
                isStart = true;
            }
            
        }
        else
        {
            setTutorText("挂入一档");
        }
    }




    // Start is called before the first frame update
    void Start()
    {
        hideTutor();
        gear = 0;
        gearShifter.maxValue = 7;
        gearShifter.minValue = 0;
        speedIndicator.minValue = 0;
        speedIndicator.maxValue = 8000;
        rpmIndicator.minValue = 0;
        rpmIndicator.maxValue = 8000;
        clutchPedal.maxValue = 1;
        clutchPedal.minValue = 0;
        isHandbrake = true;
        isStart = false;
        setTutorText("请启动发动机");
        p_half.SetActive(false);
        isLeftLight = false;
        isRightLight = false;
        StartCoroutine(setbrightofbutton());
        gearShifter.onValueChanged.AddListener(playGearSoundEffect);
        gearRPMInc = 100;
        isReady = false;
        StartCoroutine(IncRMP());

        
    }
    public void updateUI()
    {
        if (isHandbrake)
        {
            Handbrake_text.text = "手刹:开启";
        }
        else
        {
            Handbrake_text.text = "手刹:关闭";
        }
        gear = (int)gearShifter.value;
        if (gear == 0)
        {
            gearIndocator.text = "档位:空挡";
        }
        else if (gear > 0 && gear <7)
        {
            gearIndocator.text = "档位:"+gear.ToString();
        }
        else if (gear == 7)
        {
            gearIndocator.text = "档位:R";
        }

        if (isStart)
        {
            engingStatus.text = "发动机:启动";
        }
        else
        {
            engingStatus.text = "发动机:关闭";
        }
    }

    public void checkStartCondition()
    {
        if (!isStart)
        {
            setTutorText("请启动发动机");
        }
        else if (clutchPedal.value <= 0.9f && !isHalfEngagement)
        {
            setTutorText("请将离合踩到底");
        }
        else if (gear == 0)
        {
            setTutorText("当前档位是空挡，需要挂入 1 档");
        }
        else if (isHandbrake)
        {
            setTutorText("请关闭手刹");
        }
        else if (!isHalfEngagement)
        {
            setTutorText("请将离合器抬值得半联动点");
        }
        else
        {
            isStart = true;
            setTutorText("请起步");
            isReady = true;
        }
        
    }

    public void keyBoardFootBrake()
    {
        if (Input.GetKey(KeyCode.S))
        {
            isPressFootBrake = true;
        }
        else if(Input.GetKeyUp(KeyCode.S))
        {
            isPressFootBrake = false;
        }
    }

    void handleSpeed()
    {
        if (Input.GetKey(KeyCode.W))
        {
            checkStartCondition();
            isPressSpeed = true;
        }
        else if (Input.GetKeyUp(KeyCode.W))
        {
            isPressSpeed = false;
        }
    }

    private void accessClutch()
    {
        if (!isStart)
        {
            if (clutchPedal.value < 0.5f)
            {
                gearShifter.interactable = false;
            }
            else
            {
                gearShifter.interactable = true;
            }
        }
        else
        {
            if (velocity > 10)
            {
                gearShifter.interactable = false;
            }
            else
            {
                gearShifter.interactable = true;
            }
        }
    }

    private void updatesliderUI()
    {
        rpmIndicator.value = rpm;
        rpmText.text = "转速:"+(rpm/100).ToString();

        speedIndicator.value = velocity;
        speedText.text = "速度:"+velocity.ToString()+" km/h";
    }

    private float geatToRate(int num)
    {
        if (num ==1)
        {
            return 3.8f;
        }
        else if (num ==2)
        {
            return 2.15f;
        }
        else if (num ==3)
        {
            return 1.45f;
        }
        else if (num ==4)
        {
            return 1.05f;
        }
        else if (num ==5)
        {
            return 0.85f;
        }
        else if (num ==6)
        {
            return 0.68f;
        }
        else
        {
            return 2.15f;
        }
        
    }

    private void calculateVelocity()
    {
        if (gear >= 1)
        {
            velocity = (rpm*1.985f*60)/(geatToRate(gear)*3.9f*1000);
        }
    }

    private void updategearRPMInc()
    {
        if (gear ==1)
        {
            gearRPMInc = 1000;
        }
        else if (gear ==2)
        {
            gearRPMInc = 900;
        }
        else if (gear ==3)
        {
            gearRPMInc = 800;
        }
        else if (gear ==4)
        {
            gearRPMInc = 700;
        }
        else if (gear ==5)
        {
            gearRPMInc = 600;
        }
        else if (gear ==6)
        {
            gearRPMInc = 500;
        }
        else
        {
            gearRPMInc = 1000;
        }
        

    }

   

    private void handlebreak()
    {
        if (isPressFootBrake)
        {
            velocity = 0;
        }
    }







    // Update is called once per frame
    void Update()
    {
         updateUI();
         handleSpeed();
         keyBoardFootBrake();
         checkHalf_P();
         accessClutch();
         updatesliderUI();
         calculateVelocity();
         updategearRPMInc();
         handlebreak();
    }
}
