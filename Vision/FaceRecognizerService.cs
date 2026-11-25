using OpenCvSharp;
using OpenCvSharp.Face;

namespace FaceRecognition.Vision;

/// <summary>Tahmin sonucu. Distance küçüldükçe benzerlik artar.</summary>
public record Prediction(string Label, double Distance);

/// <summary>LBPH yöntemiyle yerel örneklerden öğrenir ve yüzü etiketler.</summary>
public sealed class FaceRecognizerService : IDisposable
{
    private const double UnknownThreshold = 80; // bundan uzak yüzler "Bilinmiyor" sayılır
    private const int FaceSize = 200;

    private readonly List<string> _labels = new();
    private LBPHFaceRecognizer? _model;

    public IReadOnlyList<string> Labels => _labels;

    /// <summary>Yüz bölgesini kırpar, boyutunu ve ışığını standartlaştırır.</summary>
    public static Mat Prepare(Mat gray, Rect face)
    {
        using var region = new Mat(gray, face);
        var result = new Mat();
        Cv2.Resize(region, result, new OpenCvSharp.Size(FaceSize, FaceSize));
        Cv2.EqualizeHist(result, result);
        return result;
    }

    public void Train(IReadOnlyList<(string Label, Mat Image)> samples)
    {
        _model?.Dispose();
        _model = null;
        _labels.Clear();
        if (samples.Count == 0) return;

        _labels.AddRange(samples.Select(s => s.Label).Distinct());

        _model = LBPHFaceRecognizer.Create();
        _model.Train(samples.Select(s => s.Image), samples.Select(s => _labels.IndexOf(s.Label)));
    }

    /// <summary>Henüz örnek yoksa null döner.</summary>
    public Prediction? Predict(Mat preparedFace)
    {
        if (_model == null) return null;

        _model.Predict(preparedFace, out int index, out double distance);
        bool known = index >= 0 && distance <= UnknownThreshold;
        return new Prediction(known ? _labels[index] : "Bilinmiyor", distance);
    }

    public void Dispose() => _model?.Dispose();
}
