using Microsoft.ML.OnnxRuntime;
using Microsoft.ML.OnnxRuntime.Tensors;
using OpenCvSharp;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using WinForms_RTSP_Player.Data;
using WinForms_RTSP_Player.Utilities;

namespace WinForms_RTSP_Player.Business
{
    /// <summary>
    /// OCR result with recognized text and confidence
    /// </summary>
    public class OcrResult
    {
        public string Text { get; set; } = string.Empty;
        public float Confidence { get; set; }
    }

    /// <summary>
    /// fast-plate-ocr based text recognition using ONNX Runtime
    /// Singleton pattern - model loaded once
    /// Assumes plate is already detected and cropped
    /// </summary>
    public class OcrEngine : IDisposable
    {
        // Singleton instance
        private static readonly Lazy<OcrEngine> _instance =
            new Lazy<OcrEngine>(() => new OcrEngine());
        public static OcrEngine Instance => _instance.Value;

        // ONNX Runtime
        private InferenceSession? _session;
        private readonly object _sessionLock = new object();

        // fast-plate-ocr model configuration
        private const int INPUT_HEIGHT = 70;
        private const int INPUT_WIDTH = 140;
        private const string ALPHABET = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ_";
        private const int ALPHABET_SIZE = 37;
        private const int PAD_INDEX = 36; // '_' character = padding/blank
        private const int MAX_SLOTS = 10; // max plate character positions

        private readonly float _confidenceThreshold;
        private bool _disposed = false;

        private OcrEngine()
        {
            _confidenceThreshold = SystemParameters.OcrConfidence;

            try
            {
                InitializeModel();

                DatabaseManager.Instance.LogSystem("INFO",
                    $"OcrEngine başlatıldı - fast-plate-ocr (Confidence: {_confidenceThreshold}, Alphabet: {ALPHABET_SIZE} chars, MaxSlots: {MAX_SLOTS})",
                    "OcrEngine.Constructor");

#if DEBUG
                Console.WriteLine($"[{DateTime.Now}] [INFO] OcrEngine başlatıldı (fast-plate-ocr)");
#endif
            }
            catch (Exception ex)
            {
                DatabaseManager.Instance.LogSystem("ERROR",
                    "OcrEngine başlatma hatası",
                    "OcrEngine.Constructor",
                    ex.ToString());

                throw;
            }
        }

        private void InitializeModel()
        {
            string modelPath = SystemParameters.OcrModelPath;

            if (!File.Exists(modelPath))
            {
                throw new FileNotFoundException($"ONNX model bulunamadı: {modelPath}");
            }

            var sessionOptions = new SessionOptions
            {
                GraphOptimizationLevel = GraphOptimizationLevel.ORT_ENABLE_ALL
            };

            _session = new InferenceSession(modelPath, sessionOptions);

            DatabaseManager.Instance.LogSystem("INFO",
                $"OCR model yüklendi: {modelPath}",
                "OcrEngine.InitializeModel");

#if DEBUG
            Console.WriteLine($"[{DateTime.Now}] [INFO] OCR model yüklendi: {modelPath}");
#endif
        }

        /// <summary>
        /// Recognize text from cropped plate image
        /// </summary>
        public OcrResult RecognizeText(Mat croppedPlate)
        {
            if (croppedPlate == null || croppedPlate.Empty())
                return new OcrResult { Text = "", Confidence = 0f };

            if (_session == null)
            {
                DatabaseManager.Instance.LogSystem("ERROR",
                    "ONNX session null - model yüklenmemiş",
                    "OcrEngine.RecognizeText");
                return new OcrResult { Text = "", Confidence = 0f };
            }

            try
            {
                var inputTensor = PreprocessImage(croppedPlate);

                lock (_sessionLock)
                {
                    var inputs = new List<NamedOnnxValue>
                    {
                        NamedOnnxValue.CreateFromTensor(_session.InputMetadata.Keys.First(), inputTensor)
                    };

                    using var results = _session.Run(inputs);
                    var output = results.First().AsEnumerable<float>().ToArray();

                    return PostprocessResults(output);
                }
            }
            catch (Exception ex)
            {
                DatabaseManager.Instance.LogSystem("ERROR",
                    "OCR hatası",
                    "OcrEngine.RecognizeText",
                    ex.ToString());

#if DEBUG
                Console.WriteLine($"[{DateTime.Now}] [ERROR] OCR hatası: {ex.Message}");
#endif

                return new OcrResult { Text = "", Confidence = 0f };
            }
        }

        /// <summary>
        /// Preprocess image for fast-plate-ocr input
        /// Simple resize to 64x128 (no aspect ratio preservation), BGR→RGB, /255f
        /// </summary>
        private DenseTensor<byte> PreprocessImage(Mat image)
        {
            // 1. Convert to grayscale (model expects single channel)
            Mat gray;
            if (image.Channels() == 1)
            {
                gray = image;
            }
            else
            {
                gray = new Mat();
                Cv2.CvtColor(image, gray, ColorConversionCodes.BGR2GRAY);
            }

            // 2. Resize to 140x70 (Width=140, Height=70)
            using var resized = new Mat();
            Cv2.Resize(gray, resized, new OpenCvSharp.Size(INPUT_WIDTH, INPUT_HEIGHT));

            // 3. Create NHWC tensor [1, 70, 140, 1], UInt8 (0-255)
            var tensor = new DenseTensor<byte>(new[] { 1, INPUT_HEIGHT, INPUT_WIDTH, 1 });

            for (int y = 0; y < INPUT_HEIGHT; y++)
                for (int x = 0; x < INPUT_WIDTH; x++)
                    tensor[0, y, x, 0] = resized.At<byte>(y, x);

            if (image.Channels() != 1) gray.Dispose();

            return tensor;
        }

        /// <summary>
        /// Postprocess fast-plate-ocr output using per-slot argmax decoding.
        /// Output shape: [1, MAX_SLOTS * ALPHABET_SIZE] = [1, 370] (flat)
        /// or [1, MAX_SLOTS, ALPHABET_SIZE] = [1, 10, 37]
        /// Each slot: argmax across ALPHABET_SIZE → character index, PAD_INDEX = skip
        /// </summary>
        private OcrResult PostprocessResults(float[] output)
        {
            // Determine actual slots and alphabet size from output length
            int totalElements = output.Length;
            int actualSlots = MAX_SLOTS;
            int actualAlphabetSize = ALPHABET_SIZE;

            // Handle different output shapes: flat [1, 370] or any multiple
            if (totalElements != actualSlots * actualAlphabetSize)
            {
                // Try to infer: if divisible by ALPHABET_SIZE, use that
                if (totalElements % ALPHABET_SIZE == 0)
                {
                    actualSlots = totalElements / ALPHABET_SIZE;
                }
                else
                {
#if DEBUG
                    Console.WriteLine($"[OCR WARNING] Unexpected output size: {totalElements}, expected {MAX_SLOTS * ALPHABET_SIZE}");
#endif
                    return new OcrResult { Text = "", Confidence = 0f };
                }
            }

            var text = new StringBuilder();
            float totalConfidence = 0f;
            int charCount = 0;

            for (int slot = 0; slot < actualSlots; slot++)
            {
                int offset = slot * actualAlphabetSize;

                // Find argmax for this slot
                int bestIdx = 0;
                float bestVal = output[offset];
                for (int c = 1; c < actualAlphabetSize; c++)
                {
                    float val = output[offset + c];
                    if (val > bestVal)
                    {
                        bestVal = val;
                        bestIdx = c;
                    }
                }

                // Skip pad character
                if (bestIdx == PAD_INDEX) continue;

                // Map to character
                if (bestIdx < ALPHABET.Length)
                {
                    text.Append(ALPHABET[bestIdx]);

                    // Softmax confidence for this slot
                    float sumExp = 0f;
                    for (int c = 0; c < actualAlphabetSize; c++)
                    {
                        sumExp += MathF.Exp(output[offset + c] - bestVal); // subtract bestVal for numerical stability
                    }
                    float prob = 1f / sumExp; // exp(bestVal - bestVal) / sumExp = 1 / sumExp
                    totalConfidence += prob;
                    charCount++;
                }
            }

            float avgConfidence = charCount > 0 ? totalConfidence / charCount : 0f;
            string recognizedText = text.ToString();

            // Filter very short results
            if (recognizedText.Length < 2)
            {
                return new OcrResult { Text = "", Confidence = 0f };
            }

            return new OcrResult
            {
                Text = recognizedText,
                Confidence = avgConfidence
            };
        }

        public void Dispose()
        {
            if (_disposed)
                return;

            _disposed = true;

            lock (_sessionLock)
            {
                _session?.Dispose();
                _session = null;
            }

            DatabaseManager.Instance.LogSystem("INFO",
                "OcrEngine disposed",
                "OcrEngine.Dispose");

#if DEBUG
            Console.WriteLine($"[{DateTime.Now}] [INFO] OcrEngine disposed");
#endif
        }
    }
}
