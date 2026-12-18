using UnityEngine;

public class CameraManager : Singleton<CameraManager>
{
    [SerializeField] Camera mainCam;
    [SerializeField] Transform cameraTf;
    [SerializeField] Transform target;

    [Range(0.01f, 1f)]
    [SerializeField] float trackKP, zoomKP;

    [SerializeField] float ZOffset, baseZoom, distanceAddedZoom;
    [SerializeField] bool tracks;

    void Start()
    {
        cameraTf = mainCam.transform;
    }

    // Update is called once per frame
    void Update()
    {
        TargetTrack();
    }

    public void SetTarget(Transform newTarget)
    {
        target = newTarget;
    }

    public void TargetTrack()
    {
        if(target != null && tracks)
        {
            cameraTf.position = Vector2.Lerp(cameraTf.position, target.position, trackKP);
            cameraTf.position += new Vector3(0, 0, ZOffset);

            var distance = Vector2.Distance(cameraTf.position, target.position);
            var targetZoom = baseZoom + distance * distanceAddedZoom;
            
            mainCam.orthographicSize = Mathf.Lerp(mainCam.orthographicSize, targetZoom, zoomKP);
        }
    }
}
