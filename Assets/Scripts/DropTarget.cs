//--  Includes  --//
using UnityEngine;

//--  Local  --//





public class DropTarget : MonoBehaviour
{


	private bool _isHit = false;

	[SerializeField] private Transform _upPosition;
	[SerializeField] private Transform _downPosition;

	private AudioSource _audioSource;



	//----------------------------------------------------------------------------------------------------------------------------//



	private void Start() => _audioSource = GetComponent<AudioSource>();

	private void OnEnable()
	{
		EventBus.Register(EventType.OnStartGame, ResetPosition);
		EventBus.Register(EventType.ResetDropTargets, ResetPosition);
	}


	private void OnDisable()
	{
		EventBus.Unregister(EventType.OnStartGame, ResetPosition);
		EventBus.Unregister(EventType.ResetDropTargets, ResetPosition);
	}


	private void OnCollisionEnter(Collision collision)
	{
		if (!collision.gameObject.CompareTag("Ball") && _isHit) return;

		EventBus.Raise(EventType.DropTargetHit);
		FindAnyObjectByType<GameManager>().AddPoints(100);

		_isHit = true;
		_audioSource.Play();
		transform.position = _downPosition.position;
		GetComponent<Collider>().enabled = false;
	}



	private void ResetPosition()
	{
		_isHit = false;
		transform.position = _upPosition.position;
		GetComponent<Collider>().enabled = true;
		_audioSource.Play();
	}



}
