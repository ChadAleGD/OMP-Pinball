//--  Includes  --//
using UnityEngine;
using UnityEngine.UI;

//--  Local  --//





public class Spring : MonoBehaviour
{
	private AudioSource _audioSource;
	private Rigidbody _ballRB;
	[SerializeField] private Slider _powerSlider;


	private float _power = 0f;
	private float _dampening = 6.3f;

	private bool _incrementing = true;

	private bool _activated = false;
	private bool _requestFire = false;



	//----------------------------------------------------------------------------------------------------------------------------//



	public void OnCollisionEnter(Collision collision)
	{
		_ballRB = collision.gameObject.GetComponent<Rigidbody>();
		_activated = true;
	}

	public void OnCollisionExit(Collision collision) => _activated = false;



	private void Awake()
	{
		_audioSource = GetComponent<AudioSource>();
	}



	private void Update()
	{

		if (!_activated) return;

		if (Input.GetKey(KeyCode.Space))
		{
			if (_power >= 100f) _incrementing = false;
			else if (_power <= 0f) _incrementing = true;

			if (_incrementing) _power += 100f * Time.deltaTime;
			else _power -= 100f * Time.deltaTime;

			_power = Mathf.Clamp(_power, 0f, 100f);
			_powerSlider.value = _power / 100f;

		}

		if (Input.GetKeyUp(KeyCode.Space)) _requestFire = true;
	}


	private void FixedUpdate()
	{
		if (_requestFire)
		{
			Vector3 velocity = _ballRB.linearVelocity;
			velocity.y = 0f;
			_ballRB.linearVelocity = velocity;

			_ballRB.AddForce(transform.up * _power / _dampening, ForceMode.Impulse);
			_audioSource.Play();

			_power = 0f;
			_powerSlider.value = 0f;

			_requestFire = false;
		}
	}


}
