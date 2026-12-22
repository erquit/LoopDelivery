#if UNITY_EDITOR
using System;
using System.IO;
using System.Text;
using System.Threading;
using UnityEngine;

namespace Oakhaven
{
    /// <summary>
    /// Play Mode evidence only. Attach to the camera's listener during a test. Read this
    /// game's output without touching the microphone or system volume. All allocations
    /// and file operations are on the main thread.
    /// </summary>
    public sealed class MixCapture : MonoBehaviour
    {
        sealed class Buffer
        {
            public float[] mono;
            public int count, rate;
        }
        Buffer active;

        public void Begin(int seconds = 12)
        {
            int rate = AudioSettings.outputSampleRate;
            Interlocked.Exchange(ref active,new Buffer { mono=new float[seconds * rate], rate=rate });
        }

        void OnAudioFilterRead(float[] data, int channels)
        {
            var target = Volatile.Read(ref active);
            if (target == null || channels < 1) return;
            int count = target.count;
            for (int index = 0; index < data.Length && count < target.mono.Length; index+=channels)
            {
                float sum = 0;
                for (int channel=0; channel<channels; channel++) sum += data[index+channel];
                target.mono[count++] = sum / channels;
            }
            Volatile.Write(ref target.count,count);
        }

        public string Save(string path)
        {
            var pcm = Interlocked.Exchange(ref active,null);
            int step = pcm.rate % 24000 == 0 ? pcm.rate/24000 : 1;
            int rate = pcm.rate/step;
            int count = Volatile.Read(ref pcm.count) / step;
            if (count == 0) throw new InvalidOperationException("The listener received no samples for " + path);
            double squares = 0;
            float peak = 0;
            using var output = new BinaryWriter(File.Create(path));
            void Code(string value) => output.Write(Encoding.ASCII.GetBytes(value));
            Code("RIFF"); output.Write(36 + count * 2); Code("WAVE");
            Code("fmt "); output.Write(16); output.Write((short)1); output.Write((short)1);
            output.Write(rate); output.Write(rate*2); output.Write((short)2); output.Write((short)16);
            Code("data"); output.Write(count*2);
            for (int sample=0; sample<count; sample++)
            {
                float value = 0;
                for (int part=0; part<step; part++) value += pcm.mono[sample*step+part];
                value /= step;
                squares += value*value;
                peak = Mathf.Max(peak,Mathf.Abs(value));
                output.Write((short)Mathf.RoundToInt(Mathf.Clamp(value,-1,1)*32767f));
            }
            if (peak < .0001f) throw new InvalidOperationException("Silent game audio in " + path);
            return $"{Path.GetFileName(path)}   {count/(float)rate:0.000} s   peak {peak:0.0000}   RMS {Math.Sqrt(squares/count):0.0000}";
        }
    }
}
#endif
