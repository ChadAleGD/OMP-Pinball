//--  Includes  --//
using System;
using System.Collections;
using UnityEngine;

//--  Local  --//





public class BlackHole : MonoBehaviour
{

	private float _dampStrength = 3f;
	private float _forceStrength = 18f;
	private bool _applyForce = false;
	private float _radius;


	private Rigidbody _ballRB;
	private Vector3 _forceDirection;
	private Coroutine _sinkCoroutine;


	//----------------------------------------------------------------------------------------------------------------------------//


	private void Start() => _radius = GetComponent<SphereCollider>().radius;


	private void OnTriggerEnter(Collider other) => _ballRB = other.GetComponent<Rigidbody>();
	private void OnTriggerExit(Collider other) => _ballRB.linearDamping = 0f;



	private void OnTriggerStay(Collider other)
	{
		Vector3 direction = (other.transform.position - transform.position);

		Vector3 normalizedDirection = direction.normalized;
		float distance = direction.magnitude;



		if (distance <= _radius * .175f)
		{
			_ballRB.linearVelocity = Vector3.zero;
			_ballRB.linearDamping = 100f;

			if (_sinkCoroutine == null) _sinkCoroutine = StartCoroutine(SinkBall(other.gameObject));
		}


		var power = -(float)Math.Log(distance, 2) - _forceStrength;
		_forceDirection = normalizedDirection * power;


		_applyForce = true;
	}


	private void FixedUpdate()
	{
		if (_applyForce)
		{
			_applyForce = false;
			_ballRB.AddForce(_forceDirection, ForceMode.Acceleration);

			float factor = 1f - Mathf.Clamp01(_dampStrength * Time.fixedDeltaTime);
			_ballRB.linearDamping = factor;
		}
	}





	private IEnumerator SinkBall(GameObject ball)
	{
		yield return new WaitForSeconds(1f);

		Destroy(ball);
		FindAnyObjectByType<GameManager>().LoseBall();

		_applyForce = false;
		_sinkCoroutine = null;
	}







}
