//--  Includes  --//
using UnityEngine;

//--  Local  --//





public class BallDrainZone : MonoBehaviour
{

	[SerializeField] private GameObject _ball;
	[SerializeField] private Transform _startPosition;



	//----------------------------------------------------------------------------------------------------------------------------//




	private void OnTriggerEnter(Collider other)
	{
		if (!other.CompareTag("Ball")) return;

		Destroy(other.gameObject);
		FindAnyObjectByType<GameManager>().LoseBall();

	}


}
