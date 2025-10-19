//--  Includes  --//
using UnityEngine;

//--  Local  --//





public class AudioController : MonoBehaviour
{


	[SerializeField] private AudioClip _loseBallClip;
	[SerializeField] private AudioClip _loseGameClip;

	private AudioSource _boardSounds;


	//----------------------------------------------------------------------------------------------------------------------------//



	private void OnEnable()
	{
		EventBus.Register(EventType.OnLoseBall, PlayLoseBallSound);
		EventBus.Register(EventType.OnLoseGame, PlayLoseGameSound);
	}

	private void OnDisable()
	{
		EventBus.Unregister(EventType.OnLoseBall, PlayLoseBallSound);
		EventBus.Unregister(EventType.OnLoseGame, PlayLoseGameSound);
	}



	public void Start() => _boardSounds = GetComponent<AudioSource>();



	private void PlayLoseBallSound()
	{
		_boardSounds.clip = _loseBallClip;
		_boardSounds.Play();
	}


	private void PlayLoseGameSound()
	{
		_boardSounds.clip = _loseGameClip;
		_boardSounds.Play();
	}


}
