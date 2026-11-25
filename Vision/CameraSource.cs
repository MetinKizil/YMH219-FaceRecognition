using OpenCvSharp;

namespace FaceRecognition.Vision;

/// <summary>Bilgisayarın ilk kamerasından kare okur.</summary>
public sealed class CameraSource : IDisposable
{
    private readonly VideoCapture _capture;

    public CameraSource()
    {
        _capture = new VideoCapture(0, VideoCaptureAPIs.ANY);
        if (!_capture.IsOpened())
        {
            _capture.Dispose();
            throw new InvalidOperationException(
                "Kamera açılamadı. Kameranın bağlı olduğunu, başka uygulamanın kullanmadığını " +
                "ve Windows gizlilik ayarlarında izin verildiğini kontrol edin.");
        }
    }

    /// <summary>Kare alınamazsa null döner.</summary>
    public Mat? Read()
    {
        var frame = new Mat();
        if (_capture.Read(frame) && !frame.Empty()) return frame;

        frame.Dispose();
        return null;
    }

    public void Dispose() => _capture.Dispose();
}
