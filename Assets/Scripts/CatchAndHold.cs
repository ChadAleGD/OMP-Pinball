//--  Includes  --//
using System.Collections;
using TMPro;
using UnityEngine;

//--  Local  --//





public class CatchAndHold : MonoBehaviour
{

	public int BumpCount = 0;

	[SerializeField] private Transform _holdPoint;

	private Rigidbody _caughtBall;
	private bool _isCatching = false;

	private AudioSource _audioSource;
	[SerializeField] private AudioClip _catchSound;
	[SerializeField] private AudioClip _releaseSound;
	[SerializeField] private AudioClip _pointUpSound;

	[SerializeField] private TextMeshPro _bumpText;


	//----------------------------------------------------------------------------------------------------------------------------//



	private void OnEnable() => EventBus.Register(EventType.OnStartGame, Reset);
	private void OnDisable() => EventBus.Unregister(EventType.OnStartGame, Reset);


	private void Start() => _audioSource = GetComponent<AudioSource>();


	private void OnTriggerEnter(Collider other)
	{
		if (_isCatching) return;
		if (!other.CompareTag("Ball")) return;


		var rb = other.attachedRigidbody;
		if (rb == _caughtBall) return;
		_audioSource.PlayOneShot(_catchSound);
		StartCoroutine(Payout(rb));
		_isCatching = true;
	}

	public void Bump()
	{
		BumpCount++;
		_bumpText.text = BumpCount.ToString();
	}


	private void Reset()
	{
		BumpCount = 0;
		_bumpText.text = BumpCount.ToString();
	}



	private IEnumerator Payout(Rigidbody ball)
	{

		ball.isKinematic = true;
		ball.transform.position = transform.position;
		ball.transform.rotation = _holdPoint.transform.rotation;

		Bump();
		yield return new WaitForSeconds(.75f);

		float initialTimeout = .55f;
		int initialMultiplier = 1;

		var go = FindAnyObjectByType<GameManager>();
		var bumpTemp = BumpCount;


		for (int i = 0; i < BumpCount; i++)
		{
			if (i > 30) initialMultiplier = 5;
			else if (i > 20) initialMultiplier = 3;
			else if (i > 10) initialMultiplier = 2;

			go.AddPoints(250 * initialMultiplier);

			_bumpText.text = (--bumpTemp).ToString();

			_audioSource.Stop();
			_audioSource.PlayOneShot(_pointUpSound);

			yield return new WaitForSeconds(initialTimeout);

			initialTimeout *= .9f;
		}

		BumpCount = 0;


		yield return new WaitForSeconds(1.5f);

		_caughtBall = null;

		ball.isKinematic = false;
		ball.AddForce(Vector3.down * 7f, ForceMode.Impulse);
		_audioSource.PlayOneShot(_releaseSound);


		StartCoroutine(ReleaseDelay());
	}



	private IEnumerator ReleaseDelay()
	{
		yield return new WaitForSeconds(1f);
		_isCatching = false;
	}


}
