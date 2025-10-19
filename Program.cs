using System;
using System.IO;
using System.Threading.Tasks;   
using Amazon;
using Amazon.Polly;
using Amazon.Polly.Model;
using Amazon.TranscribeService;
using Amazon.TranscribeService.Model;

namespace AwsSpeechAssistant
{
    class Program
    {
        static async Task Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            // 🔑 AWS Anahtarlarını yaz
            string awsAccessKey = "YOUR_ACCESS_KEY";
            string awsSecretKey = "YOUR_SECRET_KEY";

            var region = RegionEndpoint.EUNorth1; // Hesabın bölgesine göre değiştir (örnek: USEast1)

            Console.WriteLine("🎤 AWS Speech Assistant");
            Console.WriteLine("1 - Metni sese çevir (TTS)");
            Console.WriteLine("2 - Konuşmayı yazıya çevir (STT)");
            Console.Write("Seçimini yap (1 veya 2): ");
            string secim = Console.ReadLine();

            if (secim == "1")
                await TextToSpeech(awsAccessKey, awsSecretKey, region);
            else if (secim == "2")
                await SpeechToText(awsAccessKey, awsSecretKey, region);
            else
                Console.WriteLine("❌ Geçersiz seçim.");
        }

        // 🔊 TTS - Text to Speech (Amazon Polly)
        static async Task TextToSpeech(string accessKey, string secretKey, RegionEndpoint region)
        {
            using var polly = new AmazonPollyClient(accessKey, secretKey, region);
            Console.Write("Seslendirilecek metni yaz: ");
            string text = Console.ReadLine();

            var request = new SynthesizeSpeechRequest
            {
                Text = text,
                OutputFormat = OutputFormat.Mp3,
                VoiceId = VoiceId.Filiz, // Türkçe ses
                LanguageCode = "tr-TR"
            };

            var response = await polly.SynthesizeSpeechAsync(request);
            string path = "output.mp3";

            using (var fileStream = File.Create(path))
                await response.AudioStream.CopyToAsync(fileStream);

            Console.WriteLine($"✅ Ses dosyası oluşturuldu: {path}");
        }

        // 🗣️ STT - Speech to Text (Amazon Transcribe)
        static async Task SpeechToText(string accessKey, string secretKey, RegionEndpoint region)
        {
            using var transcribe = new AmazonTranscribeServiceClient(accessKey, secretKey, region);

            Console.WriteLine("🎧 Dönüştürülmesini istediğin ses dosyasının yolunu yaz (örnek: audio.mp3): ");
            string audioPath = Console.ReadLine();

            string jobName = "SpeechJob_" + DateTime.Now.Ticks;
            string s3Uri = "s3://YOUR_BUCKET_NAME/audio.mp3"; // Ses dosyasını S3'e yüklemen gerekir.

            var request = new StartTranscriptionJobRequest
            {
                TranscriptionJobName = jobName,
                LanguageCode = "tr-TR",
                Media = new Media { MediaFileUri = s3Uri },
                OutputBucketName = "YOUR_BUCKET_NAME"
            };

            await transcribe.StartTranscriptionJobAsync(request);

            Console.WriteLine("⏳ AWS ses dosyasını işliyor... birkaç dakika sürebilir.");
            Console.WriteLine("AWS Transcribe üzerinden sonuç dosyasını S3’te görebilirsin.");
        }
    }
}

