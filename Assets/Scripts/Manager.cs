using UnityEngine;

public class Manager : MonoBehaviour
{
    [Header("Landscape Ayarları")]
    [SerializeField] private LineRenderer lineRenderer;
    [SerializeField] private float minX = 0f;
    [SerializeField] private float maxX = 10f;
    [SerializeField] private int pointCount = 100;
    
    [Header("Görselleştirme")]
    [SerializeField] private GameObject singleRunPeakCircle;
    [SerializeField] private GameObject globalBestCircle;
    [SerializeField] private GameObject peakMarker;
    
    [Header("Parametreler")]
    [SerializeField] private int seed = 569;
    [SerializeField] private int restartCount = 20;
    
    private void Start()
    {
        Random.InitState(seed);
        DrawLandscape();
        
        // tek rastgele başlangıç
        int singleStartIndex = GetRandomStartIndex();
        int singleEndIndex = RunSingleHillClimb(singleStartIndex);
        Vector3 singleEndPos = lineRenderer.GetPosition(singleEndIndex);
        singleRunPeakCircle.transform.position = singleEndPos;
        
        Debug.Log($"Tek rastgele başlangıç için başlangıç indeksi: {singleStartIndex}, Zirve indexi: {singleEndIndex}, Yükseklik: {singleEndPos.y:F3}");
        
        // random restart
        int globalBestIndex = -1;
        float globalBestY = float.MinValue;
        int firstFoundRestartIndex = -1;
        
        for (int i = 0; i < restartCount; i++)
        {
            int startIndex = GetRandomStartIndex();
            int finalPeakIndex = RunSingleHillClimb(startIndex);
            Vector3 peakPos = lineRenderer.GetPosition(finalPeakIndex);
            
            // her yerel maximum için bir işaret bırakılıyor
            Instantiate(peakMarker, peakPos, Quaternion.identity);
            Debug.Log($"Restart no: {i + 1} --> Başlangıç indexi: {startIndex}, Zirve indexi: {finalPeakIndex}, Yükseklik: {peakPos.y:F3}");
            
            // global maximum güncelleniyor
            if (peakPos.y > globalBestY)
            {
                globalBestY = peakPos.y;
                globalBestIndex = finalPeakIndex;
                firstFoundRestartIndex = i + 1;
            }
        }
        
        // global maximumun yerini gösteriyoruz
        Vector3 globalBestPos = lineRenderer.GetPosition(globalBestIndex);
        globalBestCircle.transform.position = globalBestPos;
        
        Debug.Log("Result...");
        Debug.Log($"Single run peak: x = {singleEndPos.x:F2}, y = {singleEndPos.y:F3}");
        Debug.Log($"Global maximum: x = {globalBestPos.x:F2}, y = {globalBestY:F3}");
        Debug.Log($"Global maximum ilk kez {firstFoundRestartIndex}. restart denemesinde bulundu");
    }
    
    private float GetY(float x)
    {
        return Mathf.Sin(x) + 0.3f * Mathf.Sin(2.7f * x) - 0.1f * Mathf.Sin(7.9f * x);
    }
    
    private void DrawLandscape()
    {
        lineRenderer.positionCount = pointCount;
        
        for (int i = 0; i < pointCount; i++)
        {
            float t = (float)i / (pointCount - 1);
            float x = Mathf.Lerp(minX, maxX, t);
            float y = GetY(x);
            lineRenderer.SetPosition(i, new Vector3(x, y, 0f));
        }
    }
    
    private int GetRandomStartIndex()
    {
        return Random.Range(0, pointCount);
    }
    
    private int GetBestNeighborIndex(int currentIndex)
    {
        int bestIndex = currentIndex;
        float bestY = lineRenderer.GetPosition(currentIndex).y;
        
        // sol komşu
        if (currentIndex > 0)
        {
            float leftY = lineRenderer.GetPosition(currentIndex - 1).y;
            if (leftY > bestY)
            {
                bestY = leftY;
                bestIndex = currentIndex - 1;
            }
        }
        
        // sağ komşu
        if (currentIndex < pointCount - 1)
        {
            float rightY = lineRenderer.GetPosition(currentIndex + 1).y;
            if (rightY > bestY)
            {
                bestY = rightY;
                bestIndex = currentIndex + 1;
            }
        }
        
        return bestIndex;
    }
    
    private int RunSingleHillClimb(int currentIndex)
    {
        while (true)
        {
            int bestNeighborIndex = GetBestNeighborIndex(currentIndex);
            
            // yerel maximum
            if (bestNeighborIndex == currentIndex)
            {
                break;
            }
            
            currentIndex = bestNeighborIndex;
        }
        
        return currentIndex;
    }
}