using ReadyPlayerMe.Core;
using UnityEngine;

public class CharacterScript : MonoBehaviour
{
    public Animator animator;
    public AudioSource audioSource;
    public OVRLipSyncContext lipSyncContext;
    public AudioListener audioListener;
    public VoiceHandler voiceHandler;


    // Awake is called when the script instance is being loaded
    void Awake()
    {
        animator = GetComponent<Animator>();
        audioSource = GetComponent<AudioSource>();
        lipSyncContext = GetComponent<OVRLipSyncContext>();
        audioListener = GetComponent<AudioListener>();
        voiceHandler = GetComponent<VoiceHandler>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        animator.SetBool("talking", true);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
