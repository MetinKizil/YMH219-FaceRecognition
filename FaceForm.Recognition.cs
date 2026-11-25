using FaceRecognition.Vision;
using OpenCvSharp;

namespace FaceRecognition;

/// <summary>FaceForm'un örnek ekleme ve tanıma bölümü.</summary>
public partial class FaceForm
{
    private readonly TextBox _labelBox = new() { Width = 120, MaxLength = 30 };
    private readonly Button _addSampleButton = new() { Text = "Örnek Ekle", AutoSize = true };
    private readonly Label _samplesLabel = new() { Dock = DockStyle.Bottom, Height = 24, TextAlign = ContentAlignment.MiddleCenter };

    private readonly SampleStore _store = new(Path.Combine(AppContext.BaseDirectory, "data"));
    private readonly FaceRecognizerService _recognizer = new();

    private void InitializeRecognition()
    {
        _toolbar.Controls.AddRange(new Control[]
        {
            new Label { Text = "Etiket:", AutoSize = true, Margin = new Padding(12, 8, 0, 0) },
            _labelBox, _addSampleButton
        });
        Controls.Add(_samplesLabel);

        _addSampleButton.Click += (_, _) => AddSample();
        Load += (_, _) => TrainFromStore();
        FormClosed += (_, _) => _recognizer.Dispose();
    }

    private void AddSample()
    {
        if (_frame == null || _faces.Length != 1)
        {
            ShowError("Örnek eklemek için görüntüde tam olarak bir yüz algılanmalı.");
            return;
        }

        string label = _labelBox.Text.Trim();
        try
        {
            using var gray = new Mat();
            Cv2.CvtColor(_frame, gray, ColorConversionCodes.BGR2GRAY);
            using Mat face = FaceRecognizerService.Prepare(gray, _faces[0]);
            _store.Add(label, face);
        }
        catch (Exception ex)
        {
            ShowError("Örnek eklenemedi: " + ex.Message);
            return;
        }

        TrainFromStore();
        if (!_cameraTimer.Enabled) ShowFrame(_frame); // etiketi hemen güncelle
    }

    private void TrainFromStore()
    {
        List<(string Label, Mat Image)> samples = new();
        try
        {
            samples = _store.LoadAll();
            _recognizer.Train(samples);

            _samplesLabel.Text = samples.Count == 0
                ? "Henüz örnek yok. Etiket yazıp Örnek Ekle'ye basın."
                : "Örnekler: " + string.Join(", ", samples.GroupBy(s => s.Label).Select(g => $"{g.Key} ({g.Count()})"));
        }
        catch (Exception ex)
        {
            ShowError("Örnekler yüklenemedi: " + ex.Message);
        }
        finally
        {
            samples.ForEach(s => s.Image.Dispose());
        }
    }

    // Yüzün üstüne yazılacak metin.
    private string Describe(Mat gray, Rect face)
    {
        using Mat prepared = FaceRecognizerService.Prepare(gray, face);
        Prediction? result = _recognizer.Predict(prepared);

        return result == null ? "Yüz" : $"{result.Label} (uzaklık: {result.Distance:F0})";
    }
}
