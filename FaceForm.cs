using FaceRecognition.Vision;
using OpenCvSharp;
using OpenCvSharp.Extensions;
using DrawingSize = System.Drawing.Size;

namespace FaceRecognition;

/// <summary>Arayüz: görüntüyü gösterir ve algılanan yüzleri işaretler.</summary>
public partial class FaceForm : Form
{
    private const int MaxImageWidth = 960; // büyük resimler küçültülür

    private readonly PictureBox _pictureBox = new() { Dock = DockStyle.Fill, SizeMode = PictureBoxSizeMode.Zoom, BackColor = Color.Black };
    private readonly Button _openButton = new() { Text = "Görüntü Seç", AutoSize = true };
    private readonly FlowLayoutPanel _toolbar = new() { Dock = DockStyle.Top, AutoSize = true, Padding = new Padding(6) };
    private readonly Label _infoLabel = new() { Dock = DockStyle.Bottom, Height = 48, TextAlign = ContentAlignment.MiddleCenter };

    private FaceDetector? _detector;
    private Mat? _frame;                 // ekranda işlenen son görüntü
    private Rect[] _faces = Array.Empty<Rect>();

    public FaceForm()
    {
        Text = "Yüz Algılama ve Tanıma";
        ClientSize = new DrawingSize(820, 600);
        MinimumSize = new DrawingSize(700, 480);
        StartPosition = FormStartPosition.CenterScreen;

        _toolbar.Controls.Add(_openButton);
        InitializeCamera();
        InitializeRecognition();

        // Dock sırası: son eklenen önce yerleşir
        Controls.Add(_pictureBox);
        Controls.Add(_infoLabel);
        Controls.Add(_toolbar);
        Controls.Add(_samplesLabel); // en altta durur

        _openButton.Click += (_, _) => { StopCamera(); OpenImage(); };
        Load += (_, _) => LoadDetector();
        FormClosed += (_, _) =>
        {
            _frame?.Dispose();
            _detector?.Dispose();
        };

        _infoLabel.Text = "Bir görüntü seçin.";
    }

    private void LoadDetector()
    {
        try
        {
            _detector = new FaceDetector(Path.Combine(AppContext.BaseDirectory, "models", "haarcascade_frontalface_default.xml"));
        }
        catch (Exception ex)
        {
            ShowError(ex.Message);
            _openButton.Enabled = _startCameraButton.Enabled = false;
        }
    }

    private void OpenImage()
    {
        using var dialog = new OpenFileDialog { Filter = "Resim dosyaları|*.jpg;*.jpeg;*.png;*.bmp" };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;

        try
        {
            LoadImage(dialog.FileName);
        }
        catch (Exception ex)
        {
            ShowError("Görüntü açılamadı: " + ex.Message);
        }
    }

    private void LoadImage(string path)
    {
        // Dosya .NET ile okunur; böylece yoldaki Türkçe karakterler sorun çıkarmaz.
        Mat image = Cv2.ImDecode(File.ReadAllBytes(path), ImreadModes.Color);
        if (image.Empty())
        {
            image.Dispose();
            throw new InvalidDataException("Dosya geçerli bir resim değil.");
        }

        if (image.Width > MaxImageWidth)
        {
            double scale = (double)MaxImageWidth / image.Width;
            Cv2.Resize(image, image, new OpenCvSharp.Size(), scale, scale);
        }

        ShowFrame(image);
    }

    /// <summary>Görüntüyü saklar, yüzleri bulur ve dikdörtgenlerle gösterir.</summary>
    private void ShowFrame(Mat frame)
    {
        if (_detector == null) return;

        if (!ReferenceEquals(_frame, frame)) _frame?.Dispose();
        _frame = frame;

        using var gray = new Mat();
        Cv2.CvtColor(frame, gray, ColorConversionCodes.BGR2GRAY);
        _faces = _detector.Detect(gray);

        Bitmap bitmap = BitmapConverter.ToBitmap(frame);
        using (Graphics g = Graphics.FromImage(bitmap))
        using (var pen = new Pen(Color.LimeGreen, 3))
        using (var font = new Font("Segoe UI", 12, FontStyle.Bold))
        {
            foreach (Rect face in _faces)
            {
                g.DrawRectangle(pen, face.X, face.Y, face.Width, face.Height);

                string caption = Describe(gray, face);
                SizeF size = g.MeasureString(caption, font);
                float y = Math.Max(0, face.Y - size.Height);
                g.FillRectangle(Brushes.Black, face.X, y, size.Width, size.Height);
                g.DrawString(caption, font, Brushes.LimeGreen, face.X, y);
            }
        }

        Image? old = _pictureBox.Image;
        _pictureBox.Image = bitmap;
        old?.Dispose();

        _infoLabel.Text = _faces.Length == 0 ? "Yüz algılanmadı." : $"Algılanan yüz sayısı: {_faces.Length}";
    }

    private void ShowError(string message) =>
        MessageBox.Show(this, message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
}
