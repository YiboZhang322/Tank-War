using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(LineRenderer))]
public class Shooting : MonoBehaviour
{
    public GameObject spherePrefab;
    public Transform firePoint;
    public GameObject Cylinder;
    public float speedM = 15f;         
    public float speedR = 20.0f;        
    public float projectileSpeed = 15f; 
    public int num = 10;               
    public Text shelltext;
    public GameObject endGameBackground;
    public LineRenderer lineRenderer;
    public int trajectoryResolution = 50;
    public float timeStep = 0.05f;
    public bool stopAtGround = true;
    public bool isBoss;
    private float ShoTime;
    void Start()
    {
        ShoTime = 10;
        shelltext.text = "X " + num;

        if (lineRenderer == null)
            lineRenderer = GetComponent<LineRenderer>();

        lineRenderer.positionCount = trajectoryResolution;
        lineRenderer.enabled = true;
    }

    void Update()
    {
        Move();
        DrawTrajectory();
        if(isBoss)
        {
            ShoTime += Time.deltaTime;
            if(ShoTime>=3)
            {
                Shoot();
            }
        }
        else
        {
            Shoot();
        }
       
    }
    private bool isEnd;
    private void Shoot()
    {
        if(num<=0&& !isEnd)
        {
            isEnd = true;
            Invoke("End", 3f);
        }
        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (num > 0)
            {
                ShoTime = 0;
                Vector3 launchDir = firePoint.forward.normalized;

                GameObject bullet = Instantiate(spherePrefab, firePoint.position, firePoint.rotation);


                Rigidbody rb = bullet.GetComponent<Rigidbody>();
                if (rb == null)
                    rb = bullet.AddComponent<Rigidbody>();

                rb.useGravity = true;
                rb.mass = 1f;
                rb.linearDamping = 0f;


                rb.AddForce(launchDir * projectileSpeed, ForceMode.Impulse);


                Destroy(bullet, 20f);

                num--;
            }
            else
            {
             
            }

            shelltext.text = "X " + num;
        }
    }
    public void End()
    {
        endGameBackground.SetActive(true);
    }
    private void Move()
    {
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");

        transform.Translate(new Vector3(h, 0, 0) * Time.deltaTime * speedM);
        Cylinder.transform.Rotate(Vector3.forward, v * Time.deltaTime * speedR, Space.Self);


        float currentZ = Cylinder.transform.localEulerAngles.z;
        if (currentZ > 180f)
            currentZ -= 360f;


        float clampedZ = Mathf.Clamp(currentZ, -10f, 30f);


        Cylinder.transform.localEulerAngles = new Vector3(0, 0, clampedZ);
    }

    private void DrawTrajectory()
    {
        Vector3 startPos = firePoint.position;
        Vector3 startVel = firePoint.forward.normalized * projectileSpeed;
        Vector3[] points = new Vector3[trajectoryResolution];

        for (int i = 0; i < trajectoryResolution; i++)
        {
            float t = i * timeStep;
            Vector3 pos = startPos + startVel * t + 0.5f * Physics.gravity * t * t;
            points[i] = pos;


            if (stopAtGround && i > 0 && points[i].y < 0f)
            {
                lineRenderer.positionCount = i + 1;
                break;
            }
        }

        lineRenderer.SetPositions(points);
    }
}
