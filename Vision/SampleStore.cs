using OpenCvSharp;

namespace FaceRecognition.Vision;

/// <summary>Yüz örneklerini yerel diskte "data/etiket/dosya.png" düzeninde saklar.</summary>
public class SampleStore
{
    private readonly string _root;

    public SampleStore(string root) => _root = root;

    public void Add(string label, Mat face)
    {
        if (label.Length == 0 || label.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0 || label.Trim('.').Length == 0)
            throw new ArgumentException("Geçerli bir etiket yazın (dosya adında kullanılamayan karakter olmasın).");

        string folder = Path.Combine(_root, label);
        Directory.CreateDirectory(folder);

        // OpenCV Türkçe karakterli yollara yazamayabildiği için dosya .NET ile yazılır.
        Cv2.ImEncode(".png", face, out byte[] png);
        File.WriteAllBytes(Path.Combine(folder, $"{DateTime.Now:yyyyMMdd-HHmmss-fff}.png"), png);
    }

    /// <summary>Tüm örnekleri etiketleriyle okur. Dönen görüntüleri çağıran serbest bırakır.</summary>
    public List<(string Label, Mat Image)> LoadAll()
    {
        var samples = new List<(string, Mat)>();
        if (!Directory.Exists(_root)) return samples;

        foreach (string folder in Directory.GetDirectories(_root))
        {
            foreach (string file in Directory.GetFiles(folder, "*.png"))
            {
                Mat image = Cv2.ImDecode(File.ReadAllBytes(file), ImreadModes.Grayscale);
                if (!image.Empty())
                    samples.Add((Path.GetFileName(folder), image));
                else
                    image.Dispose();
            }
        }

        return samples;
    }
}
