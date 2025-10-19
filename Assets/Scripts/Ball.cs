//--  Includes  --//
using UnityEngine;

//--  Local  --//





public class Ball : MonoBehaviour
{

	public Transform basePosition;

	public float MaxSpeed = 10f;

	[SerializeField] private AudioSource _rollingSound;
	[SerializeField] private AudioSource _impactSound;
	private Rigidbody _rigidbody;

	[SerializeField] private GameObject _floor;


	//----------------------------------------------------------------------------------------------------------------------------//


	private void Start()
	{
		_rigidbody = GetComponent<Rigidbody>();
		_rollingSound.Play();

	}





	private void FixedUpdate()
	{
		var targetPitch = Mathf.Clamp(1 + (_rigidbody.linearVelocity.magnitude * .2f), .5f, 2f);
		_rollingSound.pitch = Mathf.Lerp(_rollingSound.pitch, targetPitch, Time.fixedDeltaTime * 10f);

		var targetVolume = Mathf.Clamp01(_rigidbody.linearVelocity.magnitude / 12.5f) - .3f;
		_rollingSound.volume = Mathf.Lerp(_rollingSound.volume, targetVolume, Time.fixedDeltaTime * 10f);

		if (_rigidbody.linearVelocity.magnitude > MaxSpeed) _rigidbody.linearVelocity = _rigidbody.linearVelocity.normalized * MaxSpeed;
	}

	private void OnCollisionEnter(Collision collision)
	{

		if (_rigidbody.linearVelocity.magnitude < .5f) return;

		_impactSound.pitch = Random.Range(0.9f, 1.1f);
		_impactSound.volume = Mathf.Clamp01(collision.relativeVelocity.magnitude / 20f);

		_impactSound.Play();
	}


}
