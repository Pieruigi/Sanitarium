using System;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;

namespace Baloon
{
    public class BaloonSpeakerController : MonoBehaviour
    {
        public delegate void AltitudeAlertDelegate(bool tooLow);
        public static AltitudeAlertDelegate OnAltitudeAlert;

        [SerializeField]
        AudioClip landAndShutDownClip;

        [SerializeField]
        AudioClip landAndRefuelClip;

        [SerializeField]
        AudioClip noFuelClip;

        [SerializeField]
        AudioClip gainAltitudeClip;

        [SerializeField]
        AudioClip reduceAltitudeClip;

        [SerializeField]
        AudioClip altitudeChangedClip;

        float warningTime = 5f;
        float warningElapsed = 0;

        bool forcedByLauncher = false;
        public bool ForcedByLauncher
        {
            get { return forcedByLauncher; }
            set
            {
                if(forcedByLauncher == value) return;
                forcedByLauncher = value;
                warningElapsed = forcedByLauncher ? -5 : 0;
            }
        }
                

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {

        }

        // Update is called once per frame
        void Update()
        {
#if UNITY_EDITOR
            //if (Input.GetKeyDown(KeyCode.X))
            //    GetComponent<BaloonSpeaker>().Play(landAndShutDownClip, 1);
#endif
        }

        private void LateUpdate()
        {
            if ((BaloonPathManager.Instance.HasPath()||ForcedByLauncher) && BaloonControlPanel.Instance.IsRunning)
            {
                if(AltitudeManager.Instance.GetCurrentRange() == AltitudeRange.Red)// || AltitudeManager.Instance.GetCurrentRange() == AltitudeRange.Yellow)
                {
                    warningElapsed += Time.deltaTime;
                    if(warningElapsed > warningTime)
                    {
                        warningElapsed -= warningTime;
                        var altitude = BaloonController.Instance.Altitude;
                        AudioClip clip = gainAltitudeClip;
                        
                        if (altitude > AltitudeManager.Instance.TargetAltitude)
                            clip = reduceAltitudeClip;
                        PlayAltitudeWarning(clip);

                        OnAltitudeAlert?.Invoke(clip == gainAltitudeClip);
                    }
                }
                else
                {
                    warningElapsed = 0;
                }
            }
            
        }

        private void OnEnable()
        {
            BaloonPathManager.OnPathCleared += HandleOnPathCleared;
            BaloonControlPanel.OnStarted += HandleOnStarted;
            BoilerController.OnGasDepleted += HandleOnGasDepleted;
            BaloonPathManager.OnPathSet += HandleOnPathSet;
            AltitudeManager.OnSafeAltitudeChanged += HandleOnSafeAltitudeChanged;
        }

        private void OnDisable()
        {
            BaloonPathManager.OnPathCleared -= HandleOnPathCleared;
            BaloonControlPanel.OnStarted -= HandleOnStarted;
            BoilerController.OnGasDepleted -= HandleOnGasDepleted;
            BaloonPathManager.OnPathSet -= HandleOnPathSet;
            AltitudeManager.OnSafeAltitudeChanged -= HandleOnSafeAltitudeChanged;
        }

        private void HandleOnSafeAltitudeChanged()
        {
            //if (!BaloonPathManager.Instance.HasPath()) return;

            //var speaker = GetComponent<BaloonSpeaker>();
            //speaker.Play(altitudeChangedClip);
        }

        private void HandleOnPathSet()
        {
            warningElapsed = 0;
        }

        private void HandleOnGasDepleted()
        {
            HandleOnStarted();
        }

        private void HandleOnStarted()
        {
            if(BoilerController.Instance.GasLeft == 0)
            {
                PlayNoFuelClip();
            }
        }

        private void HandleOnPathCleared()
        {
            ForcedByLauncher = false;

            // Get the current launcher
            var launcher = FindObjectsByType<BaloonLauncherController>(FindObjectsSortMode.None).ToList().Find(l => l.Inside);

            // Get the speaker
            var speaker = GetComponent<BaloonSpeaker>();

            // If it's playing (altitude warning for example) then stop it 
            if (speaker.IsPlaying()) speaker.Stop();

            if (!launcher.GetComponentInParent<BaloonLauncher>().CompareTag("Fuel"))
            {
                speaker.Play(landAndShutDownClip);
            }
            else
            {
                //Debug.Log("TEST - Land and refuel");
                speaker.Play(landAndRefuelClip);
            }

        }

        void PlayNoFuelClip()
        {
            var speaker = GetComponent<BaloonSpeaker>();
            if (!speaker.IsPlaying()) speaker.Play(noFuelClip);
        }

        void PlayAltitudeWarning(AudioClip clip)
        {
            var speaker = GetComponent<BaloonSpeaker>();
            if (!speaker.IsPlaying()) speaker.Play(clip, speaker.VolumeDefault * 2f);
        }
    }
}