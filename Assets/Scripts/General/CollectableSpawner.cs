using System.Collections;
using UnityEngine;
using UnityEngine.AI;
using com.ootii.Cameras;

public class CollectableSpawner : MonoBehaviour
{
    [SerializeField]
    private Collectable Prefab;
    [SerializeField]
    public string tagToSearch ;
    [SerializeField]
    private Transform Player;
    [SerializeField]
    private LineRenderer Path;
    [SerializeField]
    private float PathHeightOffset = 1.25f;
    [SerializeField]
    private float SpawnHeightOffset = 1.5f;
    [SerializeField]
    private float PathUpdateSpeed = 0.25f;

   // private Collectable ActiveInstance;
    private GameObject ActiveInstance;
    private NavMeshTriangulation Triangulation;
    private Coroutine DrawPathCoroutine;

    private void Awake()
    {
        Triangulation = NavMesh.CalculateTriangulation();
    }

    private void Start()
    {
        // SpawnNewObject();
        InvokeRepeating("SpawnNewObject", 2, 2);
    }

    

    public void SpawnNewObject()
    {
        /* ActiveInstance = Instantiate(Prefab,
             Triangulation.vertices[Random.Range(0, Triangulation.vertices.Length)] + Vector3.up * SpawnHeightOffset,
             Quaternion.Euler(90, 0, 0)
         );
         ActiveInstance.Spawner = this;
        */

        // Replace with your tag
        ActiveInstance = GameObject.FindWithTag(tagToSearch);
        //  ActiveInstance = GameObject.Find("Pointer");
        if (CameraController.Instance.Anchor != null)
        {
            Player = CameraController.Instance.Anchor.gameObject.transform;
        }
        if (Player != null && ActiveInstance != null)
        {
            Path.gameObject.SetActive(true);
            if (DrawPathCoroutine != null)
            {
                StopCoroutine(DrawPathCoroutine);
            }
            DrawPathCoroutine = StartCoroutine(DrawPathToCollectable());
        }
        else
        {
            Path.gameObject.SetActive(false);
        }
    }

    private IEnumerator DrawPathToCollectable()
    {
        WaitForSeconds Wait = new WaitForSeconds(PathUpdateSpeed);
        NavMeshPath path = new NavMeshPath();

        
        while (ActiveInstance != null)
        {
            if (NavMesh.CalculatePath(Player.position, ActiveInstance.transform.position, NavMesh.AllAreas, path))
            {
                Path.positionCount = path.corners.Length;

                for (int i = 0; i < path.corners.Length; i++)
                {
                    Path.SetPosition(i, path.corners[i] + Vector3.up * PathHeightOffset);
                }
            }
            else
            {
                Debug.LogError($"Unable to calculate a path on the NavMesh between {Player.position} and {ActiveInstance.transform.position}!");
            }

            yield return Wait;
        }
    }
}
