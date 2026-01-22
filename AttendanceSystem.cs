using System;
using System.Drawing;
using System.IO;
using OpenCvSharp;
using OpenCvSharp.Extensions;

namespace JSA_Offshore_Monitoring.FaceRecognition
{
    public class AttendanceSystem : IDisposable
    {
        private VideoCapture _camera;
        private CascadeClassifier _faceCascade;
        private FaceRecognizer _faceRecognizer;
        
        public AttendanceSystem()
        {
            // Inisialisasi OpenCV untuk face recognition
            _faceCascade = new CascadeClassifier("haarcascade_frontalface_default.xml");
            
            // Load trained model untuk face recognition
            _faceRecognizer = FaceRecognizer.CreateLBPHFaceRecognizer();
            LoadFaceModel();
        }
        
        public async Task<AttendanceResult> ProcessAttendanceAsync()
        {
            Console.WriteLine("Sistem Absensi - Silahkan hadap ke kamera");
            
            using (var frame = CaptureImage())
            {
                if (frame == null)
                    return new AttendanceResult { Success = false, Message = "Tidak terdeteksi wajah" };
                
                // Face Detection
                var faces = DetectFaces(frame);
                
                if (faces.Length == 0)
                    return new AttendanceResult { Success = false, Message = "Wajah tidak terdeteksi" };
                
                // Face Recognition
                var workerId = RecognizeFace(frame, faces[0]);
                
                if (workerId > 0)
                {
                    // Record attendance
                    var record = new AttendanceRecord
                    {
                        WorkerId = workerId,
                        CheckInTime = DateTime.Now,
                        Location = GetGPSLocation(),
                        ImagePath = SaveAttendanceImage(frame),
                        VerificationMethod = "Face Recognition"
                    };
                    
                    await SaveAttendanceAsync(record);
                    
                    return new AttendanceResult 
                    { 
                        Success = true, 
                        WorkerId = workerId,
                        Message = "Absensi berhasil dicatat"
                    };
                }
            }
            
            return new AttendanceResult { Success = false, Message = "Wajah tidak dikenali" };
        }
        
        private Mat CaptureImage()
        {
            // Capture dari webcam atau CCTV
            _camera = new VideoCapture(0); // 0 untuk default camera
            var frame = new Mat();
            _camera.Read(frame);
            
            if (frame.Empty())
                return null;
                
            return frame;
        }
        
        private Rect[] DetectFaces(Mat image)
        {
            var gray = new Mat();
            Cv2.CvtColor(image, gray, ColorConversionCodes.BGR2GRAY);
            
            // Deteksi wajah
            var faces = _faceCascade.DetectMultiScale(
                gray,
                scaleFactor: 1.1,
                minNeighbors: 5,
                minSize: new Size(30, 30)
            );
            
            return faces;
        }
        
        private int RecognizeFace(Mat image, Rect faceRect)
        {
            // Crop wajah
            var faceImage = new Mat(image, faceRect);
            var grayFace = new Mat();
            Cv2.CvtColor(faceImage, grayFace, ColorConversionCodes.BGR2GRAY);
            Cv2.Resize(grayFace, grayFace, new Size(100, 100));
            
            // Predict menggunakan model yang sudah trained
            int label;
            double confidence;
            _faceRecognizer.Predict(grayFace, out label, out confidence);
            
            // Jika confidence cukup tinggi, return workerId
            return confidence < 70 ? label : -1;
        }
        
        // Fitur tambahan: PPE Detection
        public async Task<PPECheckResult> CheckPPECompliance(Mat image)
        {
            var result = new PPECheckResult();
            
            // Deteksi apakah pekerja memakai:
            // 1. Helmet
            // 2. Safety Glasses
            // 3. Safety Vest
            // 4. Safety Shoes
            
            // Implementasi menggunakan YOLO atau custom model
            result.IsHelmetDetected = await DetectObjectAsync(image, "helmet");
            result.IsVestDetected = await DetectObjectAsync(image, "safety_vest");
            result.IsGlassesDetected = await DetectObjectAsync(image, "safety_glasses");
            
            result.ComplianceScore = CalculateComplianceScore(result);
            
            return result;
        }
    }
    
    public class AttendanceResult
    {
        public bool Success { get; set; }
        public int WorkerId { get; set; }
        public string WorkerName { get; set; }
        public string Message { get; set; }
        public DateTime Timestamp { get; set; }
    }
}