using FaceRecognition.Vision;
using OpenCvSharp;

namespace FaceRecognition;

/// <summary>FaceForm'un kamera ile ilgili bölümü.</summary>
public partial class FaceForm
{
    private const int MaxFailedReads = 30;

    private readonly Button _startCameraButton = new() { Text = "Kamera Başlat", AutoSize = true };
    private readonly Button _stopCameraButton = new() { Text = "Kamera Durdur", AutoSize = true, Enabled = false };
    private readonly System.Windows.Forms.Timer _cameraTimer = new() { Interval = 50 };

    private CameraSource? _camera;
    private int _failedReads;

    private void InitializeCamera()
    {
        _toolbar.Controls.AddRange(new Control[] { _startCameraButton, _stopCameraButton });
        _startCameraButton.Click += (_, _) => StartCamera();
        _stopCameraButton.Click += (_, _) => StopCamera();
        _cameraTimer.Tick += (_, _) => ReadFrame();
        FormClosing += (_, _) => StopCamera();
    }

    private void StartCamera()
    {
        _infoLabel.Text = "Kamera açılıyor...";
        _infoLabel.Refresh();

        try
        {
            _camera = new CameraSource();
        }
        catch (Exception ex)
        {
            _infoLabel.Text = "Kamera kapalı.";
            ShowError(ex.Message);
            return;
        }

        _failedReads = 0;
        _startCameraButton.Enabled = false;
        _stopCameraButton.Enabled = true;
        _cameraTimer.Start();
    }

    private void StopCamera()
    {
        if (_camera == null) return;

        _cameraTimer.Stop();
        _camera.Dispose();
        _camera = null;
        _startCameraButton.Enabled = _detector != null;
        _stopCameraButton.Enabled = false;
        _infoLabel.Text = "Kamera kapalı.";
    }

    private void ReadFrame()
    {
        Mat? frame = _camera?.Read();
        if (frame != null)
        {
            _failedReads = 0;
            ShowFrame(frame);
        }
        else if (++_failedReads >= MaxFailedReads)
        {
            StopCamera();
            ShowError("Kameradan görüntü alınamıyor.");
        }
    }
}
