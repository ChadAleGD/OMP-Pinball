//--  Includes  --//
using System.Collections;
using UnityEngine;

//--  Local  --//





public class BallSpawner : MonoBehaviour
{


	[SerializeField] private GameObject _ball;
	[SerializeField] private Transform _spawnPoint;

	[SerializeField] private GameObject _slidingWall;
	private Animator _slidingWallAnim;


	//----------------------------------------------------------------------------------------------------------------------------//



	private void Start() => _slidingWallAnim = _slidingWall.GetComponent<Animator>();


	private void OnEnable()
	{
		EventBus.Register(EventType.OnStartGame, BeginBallSpawn);
		EventBus.Register(EventType.OnLoseBall, BeginBallSpawn);
	}

	private void OnDisable() => EventBus.Unregister(EventType.OnLoseBall, BeginBallSpawn);


	private void BeginBallSpawn() => StartCoroutine(SpawnBall());


	private IEnumerator SpawnBall()
	{
		var newBall = Instantiate(_ball, _spawnPoint.position, Quaternion.identity);
		yield return new WaitForSeconds(2.5f);

		_slidingWallAnim.Play("Open");
		yield return new WaitForSeconds(.75f);

		newBall.GetComponent<Rigidbody>().AddForce(Vector3.left * 1500f);
		yield return new WaitForSeconds(2f);


		_slidingWallAnim.Play("Idle");

	}


}
