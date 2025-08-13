using UnityEngine;
using DG.Tweening;
using System;
using System.Collections;

public class RouletteSpinner : MonoBehaviour
{
    [Header("Setup")]
    public Transform wheel;          
    public int sectorCount = 37;     
    public float zeroSectorOffsetDeg;  

    [Header("Spin Settings")]
    public float spinSpeed = 360f;     
    public Ease stopEase = Ease.OutCubic;
    public float stopDuration = 3f;    

    public Action<int> OnResult;

    Coroutine spinRoutine;
    public bool spinning = false;
    float direction = -1f; 
    Tween stopTween;
    Tween spinTween;
    public int stopSegment;
    void Start()
    {
        StartSpin(true); 
    }


    public void StartSpin(bool clockwise = true)
    {
        if (spinRoutine != null) StopCoroutine(spinRoutine);
        direction = clockwise ? -1f : 1f;
        spinning = true;
        spinRoutine = StartCoroutine(SpinLoop());
    }

    IEnumerator SpinLoop()
    {
        spinTween = wheel
            .DOLocalRotate(
                new Vector3(0, 0, direction * 360f),
                 spinSpeed,
                RotateMode.FastBeyond360
            )
            .SetEase(Ease.Linear)
            .SetLoops(-1, LoopType.Incremental);
        yield return new WaitUntil(() => !spinning);
        StopOnSector(0);
    }

 
    public void StopOnSector(int targetIndex)
    {

        if (spinTween != null && spinTween.IsActive()) spinTween.Kill();

        float sectorAngle = 360f / sectorCount;
        float targetAngleLocal = targetIndex * sectorAngle + zeroSectorOffsetDeg;
        float finalMod = Mathf.Repeat(-targetAngleLocal, 360f);

        float currentZ = Mathf.Repeat(wheel.eulerAngles.z, 360f);

        float deltaInDir = Mathf.Repeat((finalMod - currentZ) * direction, 360f);
        float finalZ = wheel.eulerAngles.z + direction * deltaInDir;

        finalZ += direction * (360f);

        stopTween = wheel
            .DOLocalRotate(new Vector3(0, 0f, finalZ), stopDuration, RotateMode.FastBeyond360)
            .SetEase(stopEase)
            .OnComplete(() => OnResult?.Invoke(targetIndex));
    }
}
