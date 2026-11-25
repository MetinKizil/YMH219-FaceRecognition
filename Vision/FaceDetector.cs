using OpenCvSharp;

namespace FaceRecognition.Vision;

/// <summary>Haar cascade ile görüntüdeki yüzlerin yerini bulur.</summary>
public sealed class FaceDetector : IDisposable
{
    private readonly CascadeClassifier _cascade = new();

    public FaceDetector(string cascadePath)
    {
        if (!File.Exists(cascadePath))
            throw new FileNotFoundException("Yüz algılama dosyası bulunamadı: " + cascadePath);

        if (!_cascade.Load(cascadePath))
            throw new InvalidOperationException("Yüz algılama dosyası okunamadı: " + cascadePath);
    }

    /// <summary>Gri görüntüdeki yüz dikdörtgenlerini soldan sağa döndürür.</summary>
    public Rect[] Detect(Mat gray)
    {
        using var equalized = new Mat();
        Cv2.EqualizeHist(gray, equalized); // ışık farklarını azaltır

        return _cascade
            .DetectMultiScale(equalized, scaleFactor: 1.1, minNeighbors: 5, minSize: new OpenCvSharp.Size(60, 60))
            .OrderBy(r => r.X)
            .ToArray();
    }

    public void Dispose() => _cascade.Dispose();
}
