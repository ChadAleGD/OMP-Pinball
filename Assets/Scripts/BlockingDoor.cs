//--  Includes  --//
using System.Collections;
using UnityEngine;

//--  Local  --//





public class BlockingDoor : MonoBehaviour
{


	[SerializeField] private Transform _closedPosition;
	[SerializeField] private Transform _openPosition;


	//----------------------------------------------------------------------------------------------------------------------------//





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


	private void OnTriggerEnter(Collider other)
	{
		if (!other.CompareTag("Ball")) return;

		StartCoroutine(OpenDoor());
	}


	private IEnumerator OpenDoor()
	{
		yield return new WaitForSeconds(.5f);
		transform.position = _closedPosition.position;
	}


	private void Reset() => transform.position = _openPosition.position;


}
