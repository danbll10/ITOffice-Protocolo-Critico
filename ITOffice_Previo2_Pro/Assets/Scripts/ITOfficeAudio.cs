using UnityEngine;
/// <summary>Persistent 2D music and one-shot effects. All clips are bundled under Resources/Audio.</summary>
public class ITOfficeAudio : MonoBehaviour
{
    static ITOfficeAudio instance;
    AudioSource music, effects;
    int activeTrack = -1;
    public static void Ensure() { if(instance==null) { var g=new GameObject("IT Office Audio System"); instance=g.AddComponent<ITOfficeAudio>(); } instance.Refresh(); }
    public static void Sfx(string name,float volume=1f) { Ensure(); var clip=Resources.Load<AudioClip>("Audio/"+name); if(clip!=null) instance.effects.PlayOneShot(clip,volume); else Debug.LogWarning("IT Office: missing SFX "+name); }
    void Awake() {
        if(instance!=null && instance!=this) {Destroy(gameObject);return;}
        instance=this;DontDestroyOnLoad(gameObject);
        music=gameObject.AddComponent<AudioSource>();music.loop=true;music.playOnAwake=false;music.spatialBlend=0;music.volume=.65f;music.ignoreListenerPause=false;
        effects=gameObject.AddComponent<AudioSource>();effects.playOnAwake=false;effects.spatialBlend=0;effects.volume=.85f;effects.ignoreListenerPause=false;
        AudioListener.volume=1f;
    }
    void Update() { Refresh(); }
    void Refresh() {
        if(music==null)return;
        int track=!GameSession.IsRunActive?0:GameSession.Level<=3?1:GameSession.Level<=7?2:3;
        if(track!=activeTrack || music.clip==null) {
            string name=track==0?"menu_action":track==1?"office_calm":track==2?"investigation":"critical_mission";
            var clip=Resources.Load<AudioClip>("Audio/"+name);
            if(clip==null) {Debug.LogWarning("IT Office: missing music "+name);return;}
            music.Stop();music.clip=clip;activeTrack=track;music.Play();
        }
        if(!music.isPlaying && music.clip!=null && !AudioListener.pause)music.Play();
    }
}
