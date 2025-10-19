//--  Includes  --//
using UnityEngine;

//--  Local  --//





public class PointZone : MonoBehaviour
{

	[SerializeField] private int _points;
	private AudioSource _audioSource;


	private Renderer _renderer;
	private MaterialPropertyBlock _propBlock;
	private static readonly int EmissionColor = Shader.PropertyToID("_EmissionColor");



	//----------------------------------------------------------------------------------------------------------------------------//



	private void Start()
	{
		_audioSource = GetComponent<AudioSource>();
		_renderer = GetComponent<Renderer>();
		_propBlock = new();
	}


	void OnTriggerEnter(Collider other)
	{
		_audioSource.Play();

		_renderer.GetPropertyBlock(_propBlock);
		_propBlock.SetColor(EmissionColor, Color.red * 1.5f);
		_renderer.SetPropertyBlock(_propBlock);

		FindAnyObjectByType<GameManager>().AddPoints(_points);

	}

	private void OnTriggerExit(Collider other)
	{
		_renderer.GetPropertyBlock(_propBlock);
		_propBlock.SetColor(EmissionColor, Color.black);
		_renderer.SetPropertyBlock(_propBlock);
	}

}
