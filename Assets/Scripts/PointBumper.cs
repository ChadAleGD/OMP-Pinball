//--  Includes  --//
using System.Collections;
using UnityEngine;

//--  Local  --//





public class PointBumper : MonoBehaviour
{

	public float BounceForce;
	private int _pointValue = 200;

	private AudioSource _audioSource;
	private ParticleSystem _particleSystem;

	private Animator _animator;

	private Renderer _renderer;
	private MaterialPropertyBlock _propBlock;

	private static readonly int EmissionColor = Shader.PropertyToID("_EmissionColor");

	private Coroutine _animRoutine;

	private CatchAndHold _catchAndHold;



	//----------------------------------------------------------------------------------------------------------------------------//



	private void Start()
	{
		_audioSource = GetComponent<AudioSource>();
		_particleSystem = GetComponent<ParticleSystem>();
		_renderer = GetComponent<Renderer>();
		_animator = GetComponent<Animator>();
		_propBlock = new();

		_catchAndHold = FindAnyObjectByType<CatchAndHold>();
	}


	private void OnCollisionEnter(Collision collision)
	{
		Rigidbody rb = collision.gameObject.GetComponent<Rigidbody>();

		_catchAndHold.Bump();

		var randomness = Random.Range(-1f, 1f);

		var direction = (collision.transform.position - transform.position).normalized;

		rb.linearVelocity = Vector3.zero;
		rb.rotation = Quaternion.identity;
		rb.AddForce(direction * (BounceForce + randomness), ForceMode.Impulse);

		FindAnyObjectByType<GameManager>().AddPoints(_pointValue);
		_audioSource.Play();
		_particleSystem.Play();

		_renderer.GetPropertyBlock(_propBlock);
		_propBlock.SetColor(EmissionColor, Color.red * 1.5f);
		_renderer.SetPropertyBlock(_propBlock);

		if (_animRoutine != null) StopCoroutine(_animRoutine);

		_animRoutine = StartCoroutine(HandleAnimation());


	}

	private void OnCollisionExit(Collision collision)
	{
		_renderer.GetPropertyBlock(_propBlock);
		_propBlock.SetColor(EmissionColor, Color.black);
		_renderer.SetPropertyBlock(_propBlock);
	}


	private IEnumerator HandleAnimation()
	{
		_animator.Play("BumperIdle");
		yield return new WaitForEndOfFrame();
		_animator.Play("BumperHit");
		yield return new WaitForEndOfFrame();
	}



}
