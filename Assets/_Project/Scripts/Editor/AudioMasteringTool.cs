// Written with Antigravity (Gemini); reviewed/edited for Snowglobe Ascent: Editor Audio Design toolkit creating SnowglobeAudioMixer (Music, SFX, Foley, Ambience, UI + 3 snapshots) and mastering raw WAV/MP3 files to exact 48 kHz, 16-bit PCM, -1 dB, Mono/Stereo, zero-leading-silence, click-free loop WAVs.
#if UNITY_EDITOR
using System;
using System.IO;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using UnityEngine.Audio;

namespace SnowglobeAscent.EditorTools
{
    public static class AudioMasteringTool
    {
        public const string MixerAssetPath = "Assets/_Project/Audio/SnowglobeAudioMixer.mixer";

        public static AudioMixer CreateOrUpdateSnowglobeAudioMixer()
        {
            string dir = Path.GetDirectoryName(MixerAssetPath);
            if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);

            // Use UnityEditor.Audio.AudioMixerController via Editor reflection
            Type ctrlType = Type.GetType("UnityEditor.Audio.AudioMixerController, UnityEditor");
            if (ctrlType == null)
            {
                Debug.LogError("[AudioMasteringTool] Could not locate UnityEditor.Audio.AudioMixerController.");
                return null;
            }

            AudioMixer existing = AssetDatabase.LoadAssetAtPath<AudioMixer>(MixerAssetPath);
            object controller = existing;
            if (controller == null)
            {
                MethodInfo createMethod = ctrlType.GetMethod("CreateMixerControllerAtPath", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
                controller = createMethod.Invoke(null, new object[] { MixerAssetPath });
                AssetDatabase.ImportAsset(MixerAssetPath, ImportAssetOptions.ForceUpdate);
            }

            PropertyInfo masterProp = ctrlType.GetProperty("masterGroup", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
            object masterGroup = masterProp.GetValue(controller);

            MethodInfo createNewGroup = ctrlType.GetMethod("CreateNewGroup", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
            MethodInfo addChildToParent = ctrlType.GetMethod("AddChildToParent", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
            MethodInfo addNewSnapshot = ctrlType.GetMethod("CloneNewSnapshotFromTarget", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

            AudioMixer mixer = (AudioMixer)controller;
            string[] desiredGroups = { "Music", "Ambience", "SFX", "Foley", "UI" };
            foreach (string gName in desiredGroups)
            {
                if (mixer.FindMatchingGroups(gName).Length == 0)
                {
                    object newGroup = createNewGroup.Invoke(controller, new object[] { gName, false });
                    addChildToParent.Invoke(controller, new object[] { newGroup, masterGroup });
                }
            }

            // Configure 3 Snapshots: NormalGameplay, ModalDucking, LowHealthTension
            PropertyInfo snapshotsProp = ctrlType.GetProperty("snapshots", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
            Array snaps = (Array)snapshotsProp.GetValue(controller);
            UnityEngine.Object baseSnap = snaps.Length > 0 ? (UnityEngine.Object)snaps.GetValue(0) : null;
            if (baseSnap != null)
            {
                baseSnap.name = "NormalGameplay";
                EditorUtility.SetDirty(baseSnap);

                EnsureSnapshot(controller, ctrlType, snapshotsProp, addNewSnapshot, baseSnap, "ModalDucking");
                EnsureSnapshot(controller, ctrlType, snapshotsProp, addNewSnapshot, baseSnap, "LowHealthTension");

                // Set clean balanced dB levels per group across the 3 snapshots
                AudioMixerSnapshot snapNormal = mixer.FindSnapshot("NormalGameplay");
                AudioMixerSnapshot snapDuck = mixer.FindSnapshot("ModalDucking");
                AudioMixerSnapshot snapLowHp = mixer.FindSnapshot("LowHealthTension");

                SetGroupVolume(mixer, "Music", snapNormal, -7.5f);
                SetGroupVolume(mixer, "Ambience", snapNormal, -6.0f);
                SetGroupVolume(mixer, "SFX", snapNormal, 0.0f);
                SetGroupVolume(mixer, "Foley", snapNormal, -1.5f);
                SetGroupVolume(mixer, "UI", snapNormal, -2.5f);

                SetGroupVolume(mixer, "Music", snapDuck, -16.0f);
                SetGroupVolume(mixer, "Ambience", snapDuck, -14.0f);
                SetGroupVolume(mixer, "SFX", snapDuck, -1.0f);
                SetGroupVolume(mixer, "Foley", snapDuck, -6.0f);
                SetGroupVolume(mixer, "UI", snapDuck, 0.0f);

                SetGroupVolume(mixer, "Music", snapLowHp, -13.0f);
                SetGroupVolume(mixer, "Ambience", snapLowHp, -9.0f);
                SetGroupVolume(mixer, "SFX", snapLowHp, 0.0f);
                SetGroupVolume(mixer, "Foley", snapLowHp, -2.0f);
                SetGroupVolume(mixer, "UI", snapLowHp, -2.5f);
            }

            EditorUtility.SetDirty(mixer);
            AssetDatabase.SaveAssets();
            AssetDatabase.ImportAsset(MixerAssetPath, ImportAssetOptions.ForceUpdate);
            Debug.Log("[AudioMasteringTool] Created/verified SnowglobeAudioMixer with 5 groups (Music, Ambience, SFX, Foley, UI) and 3 Snapshots.");
            return mixer;
        }

        private static void EnsureSnapshot(object controller, Type ctrlType, PropertyInfo snapshotsProp, MethodInfo cloneMethod, UnityEngine.Object baseSnap, string snapName)
        {
            AudioMixer mixer = (AudioMixer)controller;
            if (mixer.FindSnapshot(snapName) != null) return;
            if (cloneMethod != null)
            {
                int pCount = cloneMethod.GetParameters().Length;
                if (pCount == 1)
                    cloneMethod.Invoke(controller, new object[] { false });
                else if (pCount == 2)
                    cloneMethod.Invoke(controller, new object[] { baseSnap, false });
                else
                    cloneMethod.Invoke(controller, new object[0]);
            }
            Array updated = (Array)snapshotsProp.GetValue(controller);
            UnityEngine.Object newest = (UnityEngine.Object)updated.GetValue(updated.Length - 1);
            newest.name = snapName;
            EditorUtility.SetDirty(newest);
        }

        private static void SetGroupVolume(AudioMixer mixer, string groupName, AudioMixerSnapshot snapshot, float dB)
        {
            if (mixer == null || snapshot == null) return;
            AudioMixerGroup[] groups = mixer.FindMatchingGroups(groupName);
            if (groups == null || groups.Length == 0) return;

            object groupCtrl = groups[0];
            MethodInfo getVolGuid = groupCtrl.GetType().GetMethod("GetGUIDForVolume", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
            MethodInfo setVal = snapshot.GetType().GetMethod("SetValue", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
            if (getVolGuid != null && setVal != null)
            {
                object guid = getVolGuid.Invoke(groupCtrl, null);
                setVal.Invoke(snapshot, new object[] { guid, dB });
                EditorUtility.SetDirty(snapshot);
            }
        }

        /// <summary>
        /// Masters any AudioClip into exact Audio Design course spec:
        /// 48,000 Hz, 16-bit PCM WAV, normalized to -1.0 dB (0.891 peak),
        /// leading silence trimmed, Mono (3D) or Stereo (2D), seamless click-free crossfade if looping.
        /// </summary>
        public static void MasterClipToCourseWav(AudioClip sourceClip, string outputAssetPath, bool stereo, bool seamlessLoop, float silenceThreshold = 0.004f)
        {
            if (sourceClip == null) throw new ArgumentNullException(nameof(sourceClip));

            int srcCh = sourceClip.channels;
            int srcRate = sourceClip.frequency;
            int srcFrames = sourceClip.samples;
            float[] raw = new float[srcFrames * srcCh];
            sourceClip.GetData(raw, 0);

            // 1. Convert channel layout (Mono or Stereo)
            int outCh = stereo ? 2 : 1;
            float[] chData = new float[srcFrames * outCh];
            for (int f = 0; f < srcFrames; f++)
            {
                if (outCh == 1)
                {
                    float sum = 0f;
                    for (int c = 0; c < srcCh; c++) sum += raw[f * srcCh + c];
                    chData[f] = sum / srcCh;
                }
                else
                {
                    float l = raw[f * srcCh];
                    float r = srcCh > 1 ? raw[f * srcCh + 1] : l;
                    chData[f * 2] = l;
                    chData[f * 2 + 1] = r;
                }
            }

            // 2. Trim leading silence (and trailing dead silence for non-loops)
            int firstFrame = 0;
            while (firstFrame < srcFrames - 1)
            {
                float amp = 0f;
                for (int c = 0; c < outCh; c++) amp = Mathf.Max(amp, Mathf.Abs(chData[firstFrame * outCh + c]));
                if (amp >= silenceThreshold) break;
                firstFrame++;
            }
            int lastFrame = srcFrames - 1;
            if (!seamlessLoop)
            {
                while (lastFrame > firstFrame + 64)
                {
                    float amp = 0f;
                    for (int c = 0; c < outCh; c++) amp = Mathf.Max(amp, Mathf.Abs(chData[lastFrame * outCh + c]));
                    if (amp >= silenceThreshold * 0.5f) break;
                    lastFrame--;
                }
            }
            int trimmedFrames = Mathf.Max(1, lastFrame - firstFrame + 1);

            // 3. Linear resample to exact 48,000 Hz
            const int targetRate = 48000;
            int outFrames = Mathf.Max(1, Mathf.RoundToInt((long)trimmedFrames * targetRate / (float)srcRate));
            float[] resampled = new float[outFrames * outCh];
            double step = (double)(trimmedFrames - 1) / Math.Max(1, outFrames - 1);
            for (int i = 0; i < outFrames; i++)
            {
                double srcPos = firstFrame + i * step;
                int i0 = Mathf.Clamp((int)srcPos, firstFrame, lastFrame);
                int i1 = Mathf.Clamp(i0 + 1, firstFrame, lastFrame);
                float frac = (float)(srcPos - i0);
                for (int c = 0; c < outCh; c++)
                {
                    float v0 = chData[i0 * outCh + c];
                    float v1 = chData[i1 * outCh + c];
                    resampled[i * outCh + c] = Mathf.Lerp(v0, v1, frac);
                }
            }

            // 4. Seamless click-free loop crossfade (overlap last 5% onto first 5%, NO silence fade!)
            if (seamlessLoop && outFrames > 4800)
            {
                int xfade = Mathf.Min(outFrames / 12, targetRate / 3);
                int loopLen = outFrames - xfade;
                float[] looped = new float[loopLen * outCh];
                for (int i = 0; i < loopLen; i++)
                {
                    for (int c = 0; c < outCh; c++)
                    {
                        if (i < xfade)
                        {
                            float w = i / (float)xfade;
                            // Equal-power crossfade keeps constant loudness across loop seam
                            float a = Mathf.Sin(w * Mathf.PI * 0.5f);
                            float b = Mathf.Cos(w * Mathf.PI * 0.5f);
                            looped[i * outCh + c] = resampled[i * outCh + c] * a + resampled[(loopLen + i) * outCh + c] * b;
                        }
                        else
                        {
                            looped[i * outCh + c] = resampled[i * outCh + c];
                        }
                    }
                }
                resampled = looped;
                outFrames = loopLen;
            }

            // 5. Peak normalize to exact -1.0 dB (0.89125f)
            float peak = 0.0001f;
            for (int i = 0; i < resampled.Length; i++)
                peak = Mathf.Max(peak, Mathf.Abs(resampled[i]));
            float gain = 0.89125f / peak;
            for (int i = 0; i < resampled.Length; i++)
                resampled[i] = Mathf.Clamp(resampled[i] * gain, -0.999f, 0.999f);

            // 6. Write 48 kHz 16-bit PCM WAV
            string fullPath = Path.Combine(Directory.GetCurrentDirectory(), outputAssetPath);
            string outDir = Path.GetDirectoryName(fullPath);
            if (!Directory.Exists(outDir)) Directory.CreateDirectory(outDir);

            using (FileStream fs = new FileStream(fullPath, FileMode.Create))
            using (BinaryWriter bw = new BinaryWriter(fs))
            {
                int dataBytes = resampled.Length * 2;
                bw.Write(System.Text.Encoding.ASCII.GetBytes("RIFF"));
                bw.Write(36 + dataBytes);
                bw.Write(System.Text.Encoding.ASCII.GetBytes("WAVE"));
                bw.Write(System.Text.Encoding.ASCII.GetBytes("fmt "));
                bw.Write(16);
                bw.Write((short)1); // PCM
                bw.Write((short)outCh);
                bw.Write(targetRate);
                bw.Write(targetRate * outCh * 2);
                bw.Write((short)(outCh * 2));
                bw.Write((short)16);
                bw.Write(System.Text.Encoding.ASCII.GetBytes("data"));
                bw.Write(dataBytes);
                for (int i = 0; i < resampled.Length; i++)
                {
                    short sample = (short)Mathf.RoundToInt(resampled[i] * 32767f);
                    bw.Write(sample);
                }
            }

            AssetDatabase.ImportAsset(outputAssetPath, ImportAssetOptions.ForceUpdate);
            AudioImporter importer = AssetImporter.GetAtPath(outputAssetPath) as AudioImporter;
            if (importer != null)
            {
                importer.forceToMono = !stereo;
                AudioImporterSampleSettings settings = importer.defaultSampleSettings;
                settings.sampleRateSetting = AudioSampleRateSetting.PreserveSampleRate;
                settings.loadType = seamlessLoop ? AudioClipLoadType.Streaming : AudioClipLoadType.DecompressOnLoad;
                importer.defaultSampleSettings = settings;
                importer.SaveAndReimport();
            }
        }
    }
}
#endif
