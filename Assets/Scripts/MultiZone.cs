//--  Includes  --//
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

//--  Local  --//





public class MultiZone : MonoBehaviour
{


	private float _cooldown = 2f;
	private float _lastTime = 0f;


	private AudioSource _audioSource;


	[SerializeField] private List<AudioClip> _multiplierSounds = new List<AudioClip>();
	private int _currentSoundIndex = 0;

	[SerializeField] private TMP_Text _multiText;



	//----------------------------------------------------------------------------------------------------------------------------//



	private void Start()
	{
		Reset();
		_audioSource = GetComponent<AudioSource>();
	}



	private void OnEnable()
	{
		EventBus.Register(EventType.OnStartGame, Reset);
		EventBus.Register(EventType.OnLoseBall, Reset);
	}

	private void OnDisable()
	{
		EventBus.Unregister(EventType.OnStartGame, Reset);
		EventBus.Unregister(EventType.OnLoseBall, Reset);
	}

	public void Reset()
	{
		_currentSoundIndex = 0;
		_multiText.enabled = true;
		_multiText.text = "1x";
	}



	void OnTriggerEnter(Collider other)
	{
		if (_currentSoundIndex >= _multiplierSounds.Count)
		{
			EventBus.Raise(EventType.OnUpdatePoints, 1000);
			return;
		}

		if (Time.time > _lastTime + _cooldown)
		{
			_audioSource.clip = _multiplierSounds[_currentSoundIndex];
			_audioSource.Play();

			StartCoroutine(DisplayMulti());

			EventBus.Raise(EventType.OnUpdateMultiplier);
			_currentSoundIndex++;
		}

	}



	void OnTriggerExit(Collider other) => _lastTime = Time.time;



	private IEnumerator DisplayMulti()
	{

		_multiText.text = (_currentSoundIndex + 2).ToString() + "x";

		for (int i = 0; i < 20; i++)
		{
			yield return new WaitForSeconds(0.1f);

			_multiText.enabled = !_multiText.enabled;
		}

		_multiText.enabled = true;
	}

}
