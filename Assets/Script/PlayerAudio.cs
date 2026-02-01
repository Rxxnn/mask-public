using UnityEngine;

public class PlayerAudio : MonoBehaviour
{
    [Header("Audio Source")]
    [SerializeField] private AudioSource audioSource;

    [Header("Footsteps (6个会轮播)")]
    [SerializeField] private AudioClip[] footstepClips;

    [Header("Jump (3个随机)")]
    [SerializeField] private AudioClip[] jumpClips;

    [Header("Landing (3个随机)")]
    [SerializeField] private AudioClip[] landingClips;

    private int lastFootstepIndex = -1;

    private void Awake()
    {
        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();
    }

    // ------------------------
    // 👣 脚步声（6个轮播+不重复）
    // ------------------------
    public void PlayFootstep()
    {
        if (footstepClips.Length == 0) return;

        int index = GetRandomIndexNoRepeat(footstepClips.Length, lastFootstepIndex);
        lastFootstepIndex = index;

        PlayClip(footstepClips[index]);
    }

    // ------------------------
    // ⬆️ 跳跃声（3个随机）
    // ------------------------
    public void PlayJump()
    {
        if (jumpClips.Length == 0) return;

        int index = Random.Range(0, jumpClips.Length);
        PlayClip(jumpClips[index]);
    }

    // ------------------------
    // ⬇️ 落地声（3个随机）
    // ------------------------
    public void PlayLanding()
    {
        if (landingClips.Length == 0) return;

        int index = Random.Range(0, landingClips.Length);
        PlayClip(landingClips[index]);
    }

    private void PlayClip(AudioClip clip)
    {
        if (clip == null) return;

        // 轻微 pitch 变化让声音更自然
        audioSource.pitch = Random.Range(0.95f, 1.05f);
        audioSource.PlayOneShot(clip);
        audioSource.pitch = 1f;
    }

    private int GetRandomIndexNoRepeat(int length, int lastIndex)
    {
        if (length <= 1) return 0;

        int index;
        do
        {
            index = Random.Range(0, length);
        } while (index == lastIndex);

        return index;
    }
}
