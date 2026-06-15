using UnityEngine;

namespace Game.Scripts.GameObjects.Components.Move
{
    public class JumpView : MonoBehaviour
    {
        [SerializeField] private AudioSource _audioSource;
        [SerializeField] private AudioClip _clip;

        private JumpComponent _jumpComponent;

        private void Awake() => _jumpComponent = GetComponentInParent<JumpComponent>();

        private void OnEnable()
        {
            _jumpComponent.OnJump += Play;
        }

        private void OnDisable()
        {
            _jumpComponent.OnJump -= Play;
        }

        private void Play()
        {
            _audioSource.PlayOneShot(_clip);
        }
    }
}