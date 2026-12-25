/* ailia.voice model class */
/* Copyright 2024 AXELL CORPORATION */

using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine;
using System.Threading;
using System.Runtime.InteropServices;

using ailia;

namespace ailiaVoice{
public class AiliaVoiceModel : IDisposable
{
	// instance
	private IntPtr net = IntPtr.Zero;
	private bool debug_log = true;
	private string audio_clip_name = "";
	private float[] audio_data = new float[0];
	private uint samples = 0;
	private uint channels = 0;
	private uint sampling_rate = 0;

    /****************************************************************
     * 実行環境の取得
     */

    private string env_name = "";

    /**
    * \~japanese
    * @brief 実行環境を取得します。
    * @param is_gpu   GPUを使用するかどうか
    * @return
    *   env_id
    *   
    * \~english
    * @brief Get the environment ID.
    * @param is_gpu   Whether to use GPU
    * @return
    *   env_id
    */
    public int GetEnvironmentId(bool is_gpu){
        int env_id = Ailia.AILIA_ENVIRONMENT_ID_AUTO;
        if (is_gpu) { // GPU
            int count = 0;
            Ailia.ailiaGetEnvironmentCount(ref count);
            for (int i = 0; i < count; i++){
                IntPtr env_ptr = IntPtr.Zero;
                Ailia.ailiaGetEnvironment(ref env_ptr, (uint)i, Ailia.AILIA_ENVIRONMENT_VERSION);
                Ailia.AILIAEnvironment env = (Ailia.AILIAEnvironment)Marshal.PtrToStructure(env_ptr, typeof(Ailia.AILIAEnvironment));

                if (env.backend == Ailia.AILIA_ENVIRONMENT_BACKEND_MPS || env.backend == Ailia.AILIA_ENVIRONMENT_BACKEND_CUDA || env.backend == Ailia.AILIA_ENVIRONMENT_BACKEND_VULKAN){
                    env_id = env.id;
                    env_name = Marshal.PtrToStringAnsi(env.name);
                }
            }
        } else {
            env_name = "cpu";
        }
        return env_id;
    }

    /**
    * \~japanese
    * @brief 実行環境の名称を取得します。
    * @return
    *   env_name
    *   
    * \~english
    * @brief Get the environmen name
    * @return
    *   env_name
    */
    public string GetEnvironmentName(){
        return env_name;
    }

	/****************************************************************
	 * モデル
	 */

	/**
	* \~japanese
	* @brief インスタンスを作成します。
	* @param env_id         Ailiaの実行環境
	* @param flag           フラグの論理和（AiliaVoice.AILIA_VOICE_FLAG_*)
	* @return
	*   成功した場合はtrue、失敗した場合はfalseを返す。
	*   
	* \~english
	* @brief   Create a instance.
	* @param env_id         Environment ID of ailia
	* @param flag           OR of flags (AiliaVoice.AILIA_VOICE_FLAG_*)
	* @return
	*   If this function is successful, it returns  true  , or  false  otherwise.
	*/
	public bool Create(int env_id, int flag){
		if (net != null){
			Close();
		}

		AiliaVoice.AILIAVoiceApiCallback callback = AiliaVoice.GetCallback();

		int memory_mode = Ailia.AILIA_MEMORY_REDUCE_CONSTANT | Ailia.AILIA_MEMORY_REDUCE_CONSTANT_WITH_INPUT_INITIALIZER | Ailia.AILIA_MEMORY_REUSE_INTERSTAGE;
		int status = AiliaVoice.ailiaVoiceCreate(ref net, env_id, Ailia.AILIA_MULTITHREAD_AUTO, memory_mode, flag, callback, AiliaVoice.AILIA_VOICE_API_CALLBACK_VERSION);
		if (status != 0){
			if (debug_log){
				Debug.Log("ailiaVoiceCreate failed " + status);
			}
			return false;
		}

		return true;
	}

	/**
	* \~japanese
	* @brief ユーザ辞書を指定します。
	* @param dictionary_path ユーザ辞書ファイルのパス名
	* @param dictionary_type AILIA_VOICE_DICTIONARY_TYPE_*
	* @return
	*   成功した場合はtrue、失敗した場合はfalseを返す。
	* @details
	*   OpenDictionaryの前に呼び出す必要があります。
	*
	* \~english
	* @brief Set user dictionary file.
	* @param net A network instance pointer
	* @param dictionary_path The path name to the user dictionary file 
	* @param dictionary_type AILIA_VOICE_DICTIONARY_TYPE_*
	* @return
	*   If this function is successful, it returns  true  , or  false  otherwise.
	* @details
	*   You need to call before OpenDictionary.
	*/
	public bool SetUserDictionary(string dict_path, int dict_type){
		int status = AiliaVoice.ailiaVoiceSetUserDictionaryFile(net, dict_path, dict_type);
		if (status != 0){
			if (debug_log){
				Debug.Log("ailiaVoiceSetUserDictionaryFile faield " + status);
			}
			return false;
		}
		return true;
	}

	/**
	* \~japanese
	* @brief 辞書を指定します。
	* @param dictionary_path 辞書フォルダのパス名
	* @param dictionary_type AILIA_VOICE_DICTIONARY_TYPE_*
	* @return
	*   成功した場合はtrue、失敗した場合はfalseを返す。
	*
	* \~english
	* @brief Set dictionary path.
	* @param net A network instance pointer
	* @param dictionary_path The path name to the dictionary folder 
	* @param dictionary_type AILIA_VOICE_DICTIONARY_TYPE_*
	* @return
	*   If this function is successful, it returns  true  , or  false  otherwise.
	*/
	public bool OpenDictionary(string dict_path, int dict_type){
		int status = AiliaVoice.ailiaVoiceOpenDictionaryFile(net, dict_path, dict_type);
		if (status != 0){
			if (debug_log){
				Debug.Log("ailiaVoiceOpenDictionaryFile faield " + status);
			}
			return false;
		}
		return true;
	}

	/**
	* \~japanese
	* @brief モデルを指定します。
	* @param encoder onnxファイルのパス名
	* @param decoder1 onnxファイルのパス名
	* @param postnet onnxファイルのパス名
	* @param wave onnxファイルのパス名
	* @param ssl onnxファイルのパス名
	* @param model_type AILIA_VOICE_MODEL_TYPE_*
	* @param cleaner_type AILIA_VOICE_CLEANER_TYPE_*
	* @return
	*   成功した場合はtrue、失敗した場合はfalseを返す。
	*
	* \~english
	* @param net A network instance pointer
	* @param encoder The path name to the onnx file
	* @param decoder1 The path name to the onnx file
	* @param decoder2 The path name to the onnx file
	* @param wave The path name to the onnx file
	* @param ssl The path name to the onnx file
	* @param model_type AILIA_VOICE_MODEL_TYPE_*
	* @param cleaner_type AILIA_VOICE_CLEANER_TYPE_*
	* @return
	*   If this function is successful, it returns  true  , or  false  otherwise.
	*/
	public bool OpenModel(string encoder, string decoder1, string decoder2, string wave, string ssl, int model_type, int cleaner_type){
        AiliaLicense.CheckAndDownloadLicense();

		int status = AiliaVoice.ailiaVoiceOpenModelFile(net, encoder, decoder1, decoder2, wave, ssl, model_type, cleaner_type);
		if (status != 0){
			if (debug_log){
				Debug.Log("ailiaVoiceOpenModelFile faield " + status);
			}
			return false;
		}
		return true;
	}

	/**
	* \~japanese
	* @brief Tacotron2モデルを指定します。
	* @param encoder onnxファイルのパス名
	* @param decoder1 onnxファイルのパス名
	* @param decoder2 onnxファイルのパス名
	* @param wave onnxファイルのパス名
	* @param cleaner_type AILIA_VOICE_CLEANER_TYPE_*
	* @return
	*   成功した場合はtrue、失敗した場合はfalseを返す。
	*
	* \~english
	* @brief Open Tacotron2 model.
	* @param encoder The path name to the onnx file
	* @param decoder1 The path name to the onnx file
	* @param decoder2 The path name to the onnx file
	* @param wave The path name to the onnx file
	* @param cleaner_type AILIA_VOICE_CLEANER_TYPE_*
	* @return
	*   If this function is successful, it returns  true  , or  false  otherwise.
	*/
	public bool OpenTacotron2ModelFile(string encoder, string decoder1, string decoder2, string wave, int cleaner_type){
		AiliaLicense.CheckAndDownloadLicense();

		int status = AiliaVoice.ailiaVoiceOpenTacotron2ModelFile(net, encoder, decoder1, decoder2, wave, cleaner_type);
		if (status != 0){
			if (debug_log){
				Debug.Log("ailiaVoiceOpenTacotron2ModelFile failed " + status);
			}
			return false;
		}
		return true;
	}

	/**
	* \~japanese
	* @brief GPT-SoVITS V1モデルを指定します。
	* @param encoder onnxファイルのパス名
	* @param decoder1 onnxファイルのパス名
	* @param decoder2 onnxファイルのパス名
	* @param wave onnxファイルのパス名
	* @param ssl onnxファイルのパス名
	* @return
	*   成功した場合はtrue、失敗した場合はfalseを返す。
	*
	* \~english
	* @brief Open GPT-SoVITS V1 model.
	* @param encoder The path name to the onnx file
	* @param decoder1 The path name to the onnx file
	* @param decoder2 The path name to the onnx file
	* @param wave The path name to the onnx file
	* @param ssl The path name to the onnx file
	* @return
	*   If this function is successful, it returns  true  , or  false  otherwise.
	*/
	public bool OpenGPTSoVITSV1ModelFile(string encoder, string decoder1, string decoder2, string wave, string ssl){
		AiliaLicense.CheckAndDownloadLicense();

		int status = AiliaVoice.ailiaVoiceOpenGPTSoVITSV1ModelFile(net, encoder, decoder1, decoder2, wave, ssl);
		if (status != 0){
			if (debug_log){
				Debug.Log("ailiaVoiceOpenGPTSoVITSV1ModelFile failed " + status);
			}
			return false;
		}
		return true;
	}

	/**
	* \~japanese
	* @brief GPT-SoVITS V2モデルを指定します。
	* @param encoder onnxファイルのパス名
	* @param decoder1 onnxファイルのパス名
	* @param decoder2 onnxファイルのパス名
	* @param wave onnxファイルのパス名
	* @param ssl onnxファイルのパス名
	* @param chinese_bert chinese-roberta.onnxファイルのパス名（nullの場合、中国語BERTを使用しない）
	* @param vocab vocab.txtファイルのパス名（nullの場合、中国語BERTを使用しない）
	* @return
	*   成功した場合はtrue、失敗した場合はfalseを返す。
	*
	* \~english
	* @brief Open GPT-SoVITS V2 model.
	* @param encoder The path name to the onnx file
	* @param decoder1 The path name to the onnx file
	* @param decoder2 The path name to the onnx file
	* @param wave The path name to the onnx file
	* @param ssl The path name to the onnx file
	* @param chinese_bert The path name to the chinese-roberta.onnx file (null to disable Chinese BERT)
	* @param vocab The path name to the vocab.txt file (null to disable Chinese BERT)
	* @return
	*   If this function is successful, it returns  true  , or  false  otherwise.
	*/
	public bool OpenGPTSoVITSV2ModelFile(string encoder, string decoder1, string decoder2, string wave, string ssl, string chinese_bert, string vocab){
		AiliaLicense.CheckAndDownloadLicense();

		int status = AiliaVoice.ailiaVoiceOpenGPTSoVITSV2ModelFile(net, encoder, decoder1, decoder2, wave, ssl, chinese_bert, vocab);
		if (status != 0){
			if (debug_log){
				Debug.Log("ailiaVoiceOpenGPTSoVITSV2ModelFile failed " + status);
			}
			return false;
		}
		return true;
	}

	/**
	* \~japanese
	* @brief GPT-SoVITS V3モデルを指定します。
	* @param encoder onnxファイルのパス名
	* @param decoder1 onnxファイルのパス名
	* @param decoder2 onnxファイルのパス名
	* @param ssl onnxファイルのパス名
	* @param vq onnxファイルのパス名
	* @param cfm onnxファイルのパス名
	* @param bigvgan onnxファイルのパス名
	* @param chinese_bert chinese-roberta.onnxファイルのパス名（nullの場合、中国語BERTを使用しない）
	* @param vocab vocab.txtファイルのパス名（nullの場合、中国語BERTを使用しない）
	* @return
	*   成功した場合はtrue、失敗した場合はfalseを返す。
	*
	* \~english
	* @brief Open GPT-SoVITS V3 model.
	* @param encoder The path name to the onnx file
	* @param decoder1 The path name to the onnx file
	* @param decoder2 The path name to the onnx file
	* @param ssl The path name to the onnx file
	* @param vq The path name to the onnx file
	* @param cfm The path name to the onnx file
	* @param bigvgan The path name to the onnx file
	* @param chinese_bert The path name to the chinese-roberta.onnx file (null to disable Chinese BERT)
	* @param vocab The path name to the vocab.txt file (null to disable Chinese BERT)
	* @return
	*   If this function is successful, it returns  true  , or  false  otherwise.
	*/
	public bool OpenGPTSoVITSV3ModelFile(string encoder, string decoder1, string decoder2, string ssl, string vq, string cfm, string bigvgan, string chinese_bert, string vocab){
		AiliaLicense.CheckAndDownloadLicense();

		int status = AiliaVoice.ailiaVoiceOpenGPTSoVITSV3ModelFile(net, encoder, decoder1, decoder2, ssl, vq, cfm, bigvgan, chinese_bert, vocab);
		if (status != 0){
			if (debug_log){
				Debug.Log("ailiaVoiceOpenGPTSoVITSV3ModelFile failed " + status);
			}
			return false;
		}
		return true;
	}

	/**
	* \~japanese
	* @brief GPT-SoVITS V2 Proモデルを指定します。
	* ONNXでリファレンスデータを作成・復元するには、vits に vits_ge.onnx を指定します。
	* QNNまたはNeuronで合成する場合は、decoder1 にモデルファイルを指定し、decoder2 と vits を null にします。
	* 作成専用の場合は decoder1 と decoder2 を null にし、QNNまたはNeuronでは vits に指定します。
	* 保存したデータから合成する場合は ssl と sv を null にできます。
	* @param encoder onnxファイルのパス名
	* @param decoder1 モデルのパス名 (t2s_fsdec.onnx、.qnn または .neuron)
	* @param decoder2 逐次デコーダーのパス名（QNNまたはNeuronでは null）
	* @param ssl onnxファイルのパス名
	* @param vits ONNXでは通常の合成に vits.onnx、リファレンスデータの作成・復元には vits_ge.onnx を指定します。
	*    QNNまたはNeuronでは、作成専用の場合はモデルファイル（.qnn または .neuron）のパス、合成時は null を指定します。
	* @param sv onnxファイルのパス名
	* @param chinese_bert chinese-roberta.onnxファイルのパス名（nullの場合、中国語BERTを使用しない）
	* @param vocab vocab.txtファイルのパス名（nullの場合、中国語BERTを使用しない）
	* @return
	*   成功した場合はtrue、失敗した場合はfalseを返す。
	*
	* \~english
	* @brief Open GPT-SoVITS V2 Pro model.
	* ONNX requires vits_ge.onnx for both reference data export and restore.
	* For QNN or Neuron synthesis, pass the package as decoder1 and null for decoder2 and vits.
	* For export only, pass null for both decoders. For QNN or Neuron, pass the model file as vits.
	* To synthesize from saved data, you can pass null for both ssl and sv.
	* @param encoder The path name to the onnx file
	* @param decoder1 Model path (t2s_fsdec.onnx, .qnn or .neuron)
	* @param decoder2 Step decoder path, or null for a .qnn or .neuron package
	* @param ssl The path name to the onnx file
	* @param vits For ONNX, use vits.onnx for ordinary synthesis. Reference data export and restore require vits_ge.onnx.
	*    For QNN or Neuron, pass the .qnn or .neuron file for export only and null for synthesis.
	* @param sv The path name to the onnx file
	* @param chinese_bert The path name to the chinese-roberta.onnx file (null to disable Chinese BERT)
	* @param vocab The path name to the vocab.txt file (null to disable Chinese BERT)
	* @return
	*   If this function is successful, it returns  true  , or  false  otherwise.
	*/
	public bool OpenGPTSoVITSV2ProModelFile(string encoder, string decoder1, string decoder2, string ssl, string vits, string sv, string chinese_bert, string vocab){
		AiliaLicense.CheckAndDownloadLicense();

		int status = AiliaVoice.ailiaVoiceOpenGPTSoVITSV2ProModelFile(net, encoder, decoder1, decoder2, ssl, vits, sv, chinese_bert, vocab);
		if (status != 0){
			if (debug_log){
				Debug.Log("ailiaVoiceOpenGPTSoVITSV2ProModelFile failed " + status);
			}
			return false;
		}
		return true;
	}

	/**
	* \~japanese
	* @brief Qwen3-TTSモデルを指定します。
	* @param encoder onnxファイルのパス名 (qwen3_tts_encoder_*.onnx)
	* @param prompt onnxファイルのパス名 (qwen3_tts_prompt_*.onnx)
	* @param codec_embedding onnxファイルのパス名 (qwen3_tts_codec_embedding_*.onnx)
	* @param talker Talkerのパス名 (ONNX: qwen3_tts_talker_*_static_fp16.onnx、Core ML: qwen3_tts_talker_*_0.mlmodelc)
	* @param talker_1 Core MLのTalkerの後半のパス名 (qwen3_tts_talker_*_1.mlmodelc)。ONNX、Neuron Adapter または QNNの場合はnull
	* @param code_predictor onnxファイルのパス名 (qwen3_tts_code_predictor_*.onnx)
	* @param decoder onnxファイルのパス名 (qwen3_tts_decoder_window_*.onnx)
	* @param vocab vocab.jsonファイルのパス名
	* @param merges merges.txtファイルのパス名
	* @return
	*   成功した場合はtrue、失敗した場合はfalseを返す。
	* @details
	*   ailia SDK 1.7.0以降とailia Tokenizerが必要です。
	*   QNNまたはNeuronではdecoderに .qnn または .neuron を指定し、prompt、codec_embedding、talker、talker_1、code_predictorはnullにします。
	*   macOS 15以降とiOS 18以降では、.mlmodelcディレクトリを指定するとCore MLで推論します。
	*   Core MLのTalkerは2つに分割されているため、talkerに_0.mlmodelc、talker_1に_1.mlmodelcを指定します。
	*   Core MLのモデルは初回に開くときにOSが端末向けにコンパイルするため1分程度かかり、2回目以降はOSのキャッシュを
	*   使用します。その間はアプリが応答しなくなるため、メインスレッド以外から呼び出し、その前にメインスレッドで
	*   AiliaLicense.CheckAndDownloadLicenseを呼んでください。
	*
	* \~english
	* @brief Open Qwen3-TTS model.
	* @param encoder The path name to the onnx file (qwen3_tts_encoder_*.onnx)
	* @param prompt The path name to the onnx file (qwen3_tts_prompt_*.onnx)
	* @param codec_embedding The path name to the onnx file (qwen3_tts_codec_embedding_*.onnx)
	* @param talker The path name to the Talker (ONNX: qwen3_tts_talker_*_static_fp16.onnx, Core ML: qwen3_tts_talker_*_0.mlmodelc)
	* @param talker_1 The path to the second part of the Core ML Talker, or null for ONNX, Neuron Adapter or QNN
	* @param code_predictor The path name to the onnx file (qwen3_tts_code_predictor_*.onnx)
	* @param decoder The path name to the onnx file (qwen3_tts_decoder_window_*.onnx)
	* @param vocab The path name to the vocab.json file
	* @param merges The path name to the merges.txt file
	* @return
	*   If this function is successful, it returns  true  , or  false  otherwise.
	* @details
	*   Requires ailia SDK 1.7.0 or later and ailia Tokenizer.
	*   For QNN or Neuron, pass only decoder and set prompt, codec_embedding, talker, talker_1 and code_predictor to null.
	*   On macOS 15+ and iOS 18+, a .mlmodelc directory selects Core ML. The Core ML Talker is split in two:
	*   pass _0.mlmodelc as talker and _1.mlmodelc as talker_1.
	*   The OS compiles Core ML models for the device the first time they are opened, which takes about a minute;
	*   later opens use the OS cache. The app does not respond meanwhile, so call this function on a thread other
	*   than the main thread, after calling AiliaLicense.CheckAndDownloadLicense on the main thread.
	*/
	public bool OpenQwen3TTSModelFile(string encoder, string prompt, string codec_embedding, string talker, string talker_1, string code_predictor, string decoder, string vocab, string merges){
		AiliaLicense.CheckAndDownloadLicense();

		int status = AiliaVoice.ailiaVoiceOpenQwen3TTSModelFile(net, encoder, prompt, codec_embedding, talker, talker_1, code_predictor, decoder, vocab, merges);
		if (status != 0){
			if (debug_log){
				// The detail explains e.g. a missing ailia Tokenizer 1.7.0+
				Debug.Log("ailiaVoiceOpenQwen3TTSModelFile failed " + status + " " + Marshal.PtrToStringAnsi(AiliaVoice.ailiaVoiceGetErrorDetail(net)));
			}
			return false;
		}
		return true;
	}

	/**
	* \~japanese
	* @brief モデルを開く前にMediaTekのSoC名を取得し、検出できない場合はQNNに問い合わせます。
	* \~english
	* @brief Detects the MediaTek SoC before model open, falling back to QNN.
	* @return The SoC selector (e.g. mt6991) or null if detection fails.
	*/
	public static string GetModelName(){
		int status = AiliaVoice.ailiaVoiceGetModelName(out IntPtr name);
		return status == 0 ? Marshal.PtrToStringAnsi(name) : null;
	}

	/**
	* \~japanese
	* @brief Create の後、モデルを開く前に量子化モードを設定します。
	* @param mode AILIA_VOICE_QUANTIZATION_NONE（既定値）または AILIA_VOICE_QUANTIZATION_INT8
	* @return 成功した場合は true を返します。
	* \~english
	* @brief Sets the quantization mode after Create and before opening a model.
	* @param mode AILIA_VOICE_QUANTIZATION_NONE (default) or AILIA_VOICE_QUANTIZATION_INT8
	* @return true on success.
	*/
	public bool SetQuantizationMode(int mode){
		int status = AiliaVoice.ailiaVoiceSetQuantizationMode(net, mode);
		if (status != 0 && debug_log){
			Debug.Log("ailiaVoiceSetQuantizationMode failed " + status);
		}
		return status == 0;
	}

	/**
	* \~japanese
	* @brief モデル読込前にQNN Graph Switchingを設定します。
	* @param enabled trueで有効
	* \~english
	* @brief Configures QNN graph switching before opening a model.
	* @param enabled true to enable
	*/
	public bool SetQNNGraphSwitching(bool enabled){
		int status = AiliaVoice.ailiaVoiceSetQNNGraphSwitching(net, enabled ? 1u : 0u);
		if (status != 0 && debug_log){
			Debug.Log("ailiaVoiceSetQNNGraphSwitching failed " + status);
		}
		return status == 0;
	}

	/**
	* \~japanese
	* @brief Qwen3-TTSのテキスト入力ストリーミングを開始します。
	* @return
	*   成功した場合はtrue、失敗した場合はfalseを返す。
	* @details
	*   モデルとリファレンス音声を設定してから呼びます。実行中なら未処理のテキストと文章を破棄して再初期化します。
	*   テキストの追加(StreamingPushText、StreamingFlush)は計算せずにすぐ戻り、計算はStreamingComputeで行います。
	*   同じインスタンスのAPIはスレッドセーフではないため、StreamingPushTextとStreamingFlushも含めて、
	*   メインスレッドかワーカースレッドのどちらかから統一して呼び出してください。
	*   生成に失敗した場合はStreamingStartで再開してください。
	*
	* \~english
	* @brief Start incremental text input for Qwen3-TTS.
	* @return
	*   If this function is successful, it returns  true  , or  false  otherwise.
	* @details
	*   Call after the model and reference audio are set. Calling it again discards unprocessed text and the current
	*   sentence. Adding text (StreamingPushText, StreamingFlush) returns immediately without computing; StreamingCompute
	*   computes. The APIs of one instance are not thread-safe: call them all from either the main thread or a worker
	*   thread, StreamingPushText and StreamingFlush included.
	*   Restart with StreamingStart after a generation error.
	*/
	public bool StreamingStart(){
		if (AiliaVoice.ailiaVoiceStreamingStart(net) != 0) return false;
		audio_data = new float[0];
		return true;
	}

	/**
	* \~japanese
	* @brief ストリーミングにテキストを追加します。計算は行いません。
	* @param text 追加するテキスト(LLMの出力の差分、空文字列も可)
	* @return
	*   成功した場合はtrue、失敗した場合はfalseを返す。
	*
	* \~english
	* @brief Add text to the stream without computing.
	* @param text Text to add (an LLM delta, possibly empty)
	* @return
	*   If this function is successful, it returns  true  , or  false  otherwise.
	*/
	public bool StreamingPushText(string text){
		byte[] bytes = System.Text.Encoding.UTF8.GetBytes(text+"\u0000");
		GCHandle handle = GCHandle.Alloc(bytes, GCHandleType.Pinned);
		int status = AiliaVoice.ailiaVoiceStreamingPushText(net, handle.AddrOfPinnedObject());
		handle.Free();
		return status == 0;
	}

	/**
	* \~japanese
	* @brief それまでに追加したテキストを終えます。計算は行いません。
	* @return
	*   成功した場合はtrue、失敗した場合はfalseを返す。
	* @details
	*   テキストの終わり(LLMの応答の終わり)に1回だけ呼んでください。長いテキストは自動的に文章に区切ります。
	*   残りの音声はStreamingComputeで少しずつ生成します。この後に追加したテキストは次の文章になります。
	*
	* \~english
	* @brief End the text added so far, without computing.
	* @return
	*   If this function is successful, it returns  true  , or  false  otherwise.
	* @details
	*   Call it once at the end of the text (the end of an LLM response); long text is split into sentences automatically.
	*   StreamingCompute generates the rest chunk by chunk. Text added afterwards starts the next sentence.
	*/
	public bool StreamingFlush(){ return AiliaVoice.ailiaVoiceStreamingFlush(net) == 0; }

	/**
	* \~japanese
	* @brief 追加されたテキストから最大8音声フレーム(0.64秒)分の音声を生成します。
	* @param more 続けて計算できるかどうか(新しいテキストを待たずに計算できる場合はtrue)
	* @return
	*   成功した場合はtrue、失敗した場合はfalseを返す。
	* @details
	*   この呼び出しで生成された音声だけを、GetAudioData(ワーカースレッドから呼べます)またはGetAudioClipで
	*   取得できます。0サンプルの場合、GetAudioDataは長さ0の配列、GetAudioClipはnullを返します。
	*   moreがtrueの間は繰り返し呼び、falseになったらテキストの追加を待ってください。
	*   文章が上限で終わった場合はEosNotReachedを参照してください。
	*
	* \~english
	* @brief Generate up to 8 audio frames (0.64 s) of audio from the added text.
	* @param more Whether another call can make progress (true when it can without new text)
	* @return
	*   If this function is successful, it returns  true  , or  false  otherwise.
	* @details
	*   Only the audio generated by this call can be read, with GetAudioData (callable from a worker thread) or
	*   GetAudioClip. For 0 samples GetAudioData returns an empty array and GetAudioClip returns null.
	*   Call again while more is true, and wait for more text when it is false.
	*   See EosNotReached for a sentence that reaches the generation limit.
	*/
	public bool StreamingCompute(out bool more){
		uint more_value = 0;
		int status = AiliaVoice.ailiaVoiceStreamingCompute(net, ref more_value);
		more = more_value != 0;
		return StreamingStatus(status, "ailiaVoiceStreamingCompute") && ReadWave();
	}

	/**
	* \~japanese
	* @brief ストリーミングをすぐに終了し、通常の推論に戻ります。
	* @return
	*   成功した場合はtrue、失敗した場合はfalseを返す。
	* @details
	*   計算は行わず、まだ計算していないテキストと生成中の文章は捨てます。テキストの終わりでは、StreamingFlushを
	*   呼び、moreがfalseになるまでStreamingComputeを呼んでから呼んでください。途中で止めるときも、
	*   StreamingEndを呼んでください。
	*
	* \~english
	* @brief End streaming at once and restore normal inference.
	* @return
	*   If this function is successful, it returns  true  , or  false  otherwise.
	* @details
	*   It computes nothing: text not yet computed and the sentence being generated are discarded. At the end of the
	*   text, call StreamingFlush and StreamingCompute until more is false before it. To stop midway, call it as well.
	*/
	public bool StreamingEnd(){
		int status = AiliaVoice.ailiaVoiceStreamingEnd(net);
		if (status != 0){
			if (debug_log){
				Debug.Log("ailiaVoiceStreamingEnd failed " + status);
			}
			return false;
		}
		return ReadWave(); // no audio: GetAudioClip returns null
	}

	/**
	* \~japanese
	* @brief 直前のInference、StreamingComputeで、文章の終わり(EOS)を生成しないまま生成の上限に達したかどうか。
	* @details
	*   Qwen3-TTSで、読む位置を見失って崩れた音声が続いた場合などにtrueになります(上限はSetMaxNewTokens)。
	*   Inferenceでは、シードを変えて生成し直しても(SetMaxRetryCount)EOSに達しなかった場合にfalseを返しますが、
	*   最後の生成の音声(崩れている可能性があります)をGetAudioClipで取得できます。ストリーミングでは生成し直さず、
	*   StreamingFlushの後に終わった文章の場合だけtrueになります。その呼び出しは成功して音声を取得でき、
	*   ストリーミングは次の文章へ続きます。
	*
	* \~english
	* @brief Whether the last Inference or StreamingCompute reached the generation limit without generating the end of the sentence (EOS).
	* @details
	*   It becomes true for Qwen3-TTS, for example when the model loses its place and goes on with garbled audio (the
	*   limit is SetMaxNewTokens). Inference returns false when generating again with other seeds (SetMaxRetryCount) does
	*   not reach EOS either, but the audio of the last generation, possibly garbled, can be read with GetAudioClip.
	*   Streaming does not generate again, and it becomes true only for a sentence that ends after StreamingFlush; the
	*   call succeeds with its audio and streaming goes on with the next sentence.
	*/
	public bool EosNotReached { get; private set; }

	// A sentence that ran on is reported through EosNotReached, not as a failure: the stream and its audio stay valid.
	private bool StreamingStatus(int status, string api){
		EosNotReached = status == AiliaVoice.AILIA_VOICE_STATUS_EOS_NOT_REACHED;
		if (status != 0 && !EosNotReached){
			if (debug_log){
				Debug.Log(api + " failed " + status);
			}
			return false;
		}
		return true;
	}

	/**
	* \~japanese
	* @brief CFMのサンプリングステップ数を設定します。
	* @param steps サンプリングステップ数
	* @return
	*   成功した場合はtrue、失敗した場合はfalseを返す。
	*
	* \~english
	* @brief Set CFM sampling steps.
	* @param steps Number of sampling steps
	* @return
	*   If this function is successful, it returns  true  , or  false  otherwise.
	*/
	public bool SetSampleSteps(int steps){
		int status = AiliaVoice.ailiaVoiceSetSampleSteps(net, steps);
		if (status != 0){
			if (debug_log){
				Debug.Log("ailiaVoiceSetSampleSteps failed " + status);
			}
			return false;
		}
		return true;
	}

	/**
	* \~japanese
	* @brief 音声合成の速度を設定します。
	* @param speed 速度(既定1.0、0より大きい値)
	* @return
	*   成功した場合はtrue、失敗した場合はfalseを返す。
	* @details
	*   GPT-SoVITS V2およびV3で使用できます。V1では無効です。
	*
	* \~english
	* @brief Set the speech speed for synthesis.
	* @param speed Speed value (default 1.0, must be greater than 0)
	* @return
	*   If this function is successful, it returns  true  , or  false  otherwise.
	* @details
	*   Supported by GPT-SoVITS V2 and V3. Not effective for V1.
	*/
	public bool SetSpeed(float speed){
		int status = AiliaVoice.ailiaVoiceSetSpeed(net, speed);
		if (status != 0){
			if (debug_log){
				Debug.Log("ailiaVoiceSetSpeed failed " + status);
			}
			return false;
		}
		return true;
	}

	/**
	* \~japanese
	* @brief 音声合成のサンプリングのパラメータ(temperature、top_k、top_p、repetition_penalty)をまとめて設定します。
	* @param temperature 温度(0より大きい値、負の値でモデルの既定値)
	* @param top_k 確率の高い順に選ぶトークンの数(1以上、負の値でモデルの既定値)
	* @param top_p 確率の高い順に選ぶトークンの累積確率(0より大きく1以下、1で無効、負の値でモデルの既定値)
	* @param repetition_penalty 生成済みのトークンのスコアを割る係数(0より大きい値、1で無効、負の値でモデルの既定値)
	* @return
	*   成功した場合はtrue、失敗した場合はfalseを返す。
	* @details
	*   GPT-SoVITSとQwen3-TTSで使用できます。Tacotron2では使用しません。Qwen3-TTSの既定値はtemperature 0.9、
	*   top_k 50、top_p 1.0、repetition_penalty 1.5(直近に生成した64トークンに適用)です。
	*   詳細はAiliaVoice.ailiaVoiceSetSamplingParametersを参照してください。
	*
	* \~english
	* @brief Set the sampling parameters of speech synthesis (temperature, top_k, top_p, repetition_penalty) at once.
	* @param temperature Temperature (greater than 0; a negative value uses the model's default)
	* @param top_k Number of the most likely tokens to sample from (1 or more; a negative value uses the model's default)
	* @param top_p Cumulative probability of the most likely tokens to sample from (greater than 0 and at most 1; 1 disables it; a negative value uses the model's default)
	* @param repetition_penalty Divisor of the scores of tokens already generated (greater than 0; 1 disables it; a negative value uses the model's default)
	* @return
	*   If this function is successful, it returns  true  , or  false  otherwise.
	* @details
	*   Supported by GPT-SoVITS and Qwen3-TTS. Tacotron2 does not use them. The Qwen3-TTS defaults are temperature 0.9,
	*   top_k 50, top_p 1.0 and repetition_penalty 1.5 (over the last 64 generated tokens).
	*   See AiliaVoice.ailiaVoiceSetSamplingParameters for details.
	*/
	public bool SetSamplingParameters(float temperature = -1.0f, int top_k = -1, float top_p = -1.0f, float repetition_penalty = -1.0f){
		int status = AiliaVoice.ailiaVoiceSetSamplingParameters(net, temperature, top_k, top_p, repetition_penalty);
		if (status != 0){
			if (debug_log){
				Debug.Log("ailiaVoiceSetSamplingParameters failed " + status);
			}
			return false;
		}
		return true;
	}

	/**
	* \~japanese
	* @brief 音声合成の乱数のシードを設定します。
	* @param seed シード(0以上、既定は0)
	* @return
	*   成功した場合はtrue、失敗した場合はfalseを返す。
	* @details
	*   Qwen3-TTSでは、文章ごとに指定したシードでTalkerとCode Predictorの乱数を初期化します。
	*   SetMaxRetryCountで生成し直す場合は、指定したシードと再試行回数からシードを決めます。
	*   詳細はAiliaVoice.ailiaVoiceSetSeedを参照してください。
	*
	* \~english
	* @brief Set the seed of the random numbers of speech synthesis.
	* @param seed Seed (0 or more, 0 by default)
	* @return
	*   If this function is successful, it returns  true  , or  false  otherwise.
	* @details
	*   Qwen3-TTS initializes the Talker and Code Predictor with this seed for each sentence.
	*   Each retry uses a seed derived from the specified seed and the retry number.
	*   See AiliaVoice.ailiaVoiceSetSeed for details.
	*/
	public bool SetSeed(int seed){
		int status = AiliaVoice.ailiaVoiceSetSeed(net, seed);
		if (status != 0){
			if (debug_log){
				Debug.Log("ailiaVoiceSetSeed failed " + status);
			}
			return false;
		}
		return true;
	}

	/**
	* \~japanese
	* @brief 1回の生成で生成する音声フレーム数の上限を設定します。
	* @param max_new_tokens フレーム数の上限(1以上、既定の0はテキストの長さから自動で決める、-1はモデルの最大値)
	* @return
	*   成功した場合はtrue、失敗した場合はfalseを返す。
	* @details
	*   Qwen3-TTSで使用できます。1フレームは0.08秒です。既定ではテキストの長さに応じて決め、192フレーム(約15秒)
	*   以上です。詳細はAiliaVoice.ailiaVoiceSetMaxNewTokensを参照してください。
	*
	* \~english
	* @brief Set the limit of the audio frames one generation generates.
	* @param max_new_tokens The limit of frames (1 or more; the default 0 sets it from the length of the text, and -1 is the model's maximum)
	* @return
	*   If this function is successful, it returns  true  , or  false  otherwise.
	* @details
	*   Supported by Qwen3-TTS. A frame is 0.08 s. By default it is set from the length of the text, at least 192 frames
	*   (about 15 s). See AiliaVoice.ailiaVoiceSetMaxNewTokens for details.
	*/
	public bool SetMaxNewTokens(int max_new_tokens){
		int status = AiliaVoice.ailiaVoiceSetMaxNewTokens(net, max_new_tokens);
		if (status != 0){
			if (debug_log){
				Debug.Log("ailiaVoiceSetMaxNewTokens failed " + status);
			}
			return false;
		}
		return true;
	}

	/**
	* \~japanese
	* @brief 文章の終わり(EOS)に達しなかった生成を、生成し直す回数の上限を設定します。
	* @param max_retry_count 生成し直す回数の上限(0以上、既定は3、0で生成し直さない)
	* @return
	*   成功した場合はtrue、失敗した場合はfalseを返す。
	* @details
	*   Qwen3-TTSのInferenceで使用できます。シードを変えてテキストの最初から生成し直し、EOSに達した生成の音声だけを
	*   取得できます。ストリーミングでは生成し直しません(EosNotReachedを参照)。
	*   詳細はAiliaVoice.ailiaVoiceSetMaxRetryCountを参照してください。
	*
	* \~english
	* @brief Set how many times a generation that did not reach the end of the sentence (EOS) is run again at most.
	* @param max_retry_count The most times to generate again (0 or more, 3 by default, 0 never generates again)
	* @return
	*   If this function is successful, it returns  true  , or  false  otherwise.
	* @details
	*   Supported by Inference of Qwen3-TTS. The text is generated again from its beginning with another seed, and only the audio
	*   of the generation that reached EOS is kept. Streaming does not generate again (see EosNotReached).
	*   See AiliaVoice.ailiaVoiceSetMaxRetryCount for details.
	*/
	public bool SetMaxRetryCount(int max_retry_count){
		int status = AiliaVoice.ailiaVoiceSetMaxRetryCount(net, max_retry_count);
		if (status != 0){
			if (debug_log){
				Debug.Log("ailiaVoiceSetMaxRetryCount failed " + status);
			}
			return false;
		}
		return true;
	}

	/**
	* \~japanese
	* @brief 音声合成する言語を設定します。
	* @param language 言語コード ("auto"、"zh"、"en"、"ja"、"ko"、"de"、"fr"、"ru"、"pt"、"es"、"it")
	* @return
	*   成功した場合はtrue、失敗した場合はfalseを返す。
	* @details
	*   Qwen3-TTSで使用できます。既定は"auto"です。GPT-SoVITSでは言語をG2Pのタイプで指定するため使用しません。
	*
	* \~english
	* @brief Set the language for speech synthesis.
	* @param language Language code ("auto", "zh", "en", "ja", "ko", "de", "fr", "ru", "pt", "es" or "it")
	* @return
	*   If this function is successful, it returns  true  , or  false  otherwise.
	* @details
	*   Supported by Qwen3-TTS. The default is "auto". GPT-SoVITS selects the language with the G2P type, so this is
	*   not used.
	*/
	public bool SetLanguage(string language){
		byte[] text = System.Text.Encoding.UTF8.GetBytes(language+"\u0000");
		GCHandle handle = GCHandle.Alloc(text, GCHandleType.Pinned);
		IntPtr input = handle.AddrOfPinnedObject();
		int status = AiliaVoice.ailiaVoiceSetLanguage(net, input);
		handle.Free();
		if (status != 0){
			if (debug_log){
				Debug.Log("ailiaVoiceSetLanguage failed " + status);
			}
			return false;
		}
		return true;
	}

	/**
	* \~japanese
	* @brief G2Pで使用するモデルタイプを設定します。
	* @param model_type AILIA_VOICE_MODEL_TYPE_*
	* @return
	*   成功した場合はtrue、失敗した場合はfalseを返す。
	* @details
	*   G2Pを単独で使用する際に、モデルファイルを与えずにモデルタイプを設定します。
	*   モデルを開いた場合は自動的に設定されます。
	*
	* \~english
	* @brief Set the model type for G2P processing.
	* @param model_type AILIA_VOICE_MODEL_TYPE_*
	* @return
	*   If this function is successful, it returns  true  , or  false  otherwise.
	* @details
	*   Sets the model type when using G2P standalone without loading model files.
	*   It is set automatically when a model is opened.
	*/
	public bool SetModelType(int model_type){
		int status = AiliaVoice.ailiaVoiceSetModelType(net, model_type);
		if (status != 0){
			if (debug_log){
				Debug.Log("ailiaVoiceSetModelType failed " + status);
			}
			return false;
		}
		return true;
	}

	/****************************************************************
	 * 開放する
	 */
	/**
	* \~japanese
	* @brief インスタンスを破棄します。
	* @details
	*   インスタンスを破棄し、初期化します。
	*   
	*  \~english
	* @brief   Destroys instance
	* @details
	*   Destroys and initializes the instance.
	*/
	public virtual void Close()
	{
		if (net != IntPtr.Zero){
			AiliaVoice.ailiaVoiceDestroy(net);
			net = IntPtr.Zero;
		}
	}

	/**
	* \~japanese
	* @brief リソースを解放します。
	*   
	*  \~english
	* @brief   Release resources.
	*/
	public virtual void Dispose()
	{
		Dispose(true);
	}

	protected virtual void Dispose(bool disposing)
	{
		if (disposing){
			// release managed resource
		}
		Close(); // release unmanaged resource
	}

	~AiliaVoiceModel(){
		Dispose(false);
	}

	/****************************************************************
	 * 音声合成
	 */

	/**
	* \~japanese
	* @brief 音素を取得します。
	* @param utf8    入力文字列
	* @param g2p_type G2Pタイプ
	* @return
	*   成功した場合はstring、失敗した場合は空文字を返す。
	*   
	* \~english
	* @brief   Get features
	* @param utf8    Input string
	* @param g2p_type G2P type
	* @return
	*   If this function is successful, it returns string  , or  empty string otherwise.
	*/
	public string G2P(string utf8, int g2p_type){
		byte[] text = System.Text.Encoding.UTF8.GetBytes(utf8+"\u0000");
		//Debug.Log(text[text.Length - 1]);
        GCHandle handle = GCHandle.Alloc(text, GCHandleType.Pinned);
        IntPtr input = handle.AddrOfPinnedObject();
		int status = AiliaVoice.ailiaVoiceGraphemeToPhoneme(net, input, g2p_type);
		handle.Free();
		if (status != 0){
			if (debug_log){
				Debug.Log("ailiaVoiceGraphemeToPhoneme faield " + status);
			}
			return "";
		}
		uint count = 0;
		status = AiliaVoice.ailiaVoiceGetFeatureLength(net, ref count);
		if (status != 0){
			if (debug_log){
				Debug.Log("ailiaVoiceGetFeatureLength faield " + status);
			}
			return "";
		}
		byte[] texts = new byte [count];
        handle = GCHandle.Alloc(texts, GCHandleType.Pinned);
        IntPtr output = handle.AddrOfPinnedObject();
		status = AiliaVoice.ailiaVoiceGetFeatures(net, output, count);
		handle.Free();
		if (status != 0){
			if (debug_log){
				Debug.Log("ailiaVoiceGetFeatures faield " + status);
			}
			return "";
		}
		return System.Text.Encoding.UTF8.GetString(texts).TrimEnd('\0');
	}

	/**
	* \~japanese
	* @brief リファレンス音声を設定します。
	* @param ref_audio    入力音声
	* @param ref_text    入力音声に対応するテキスト
	* @return
	*   成功した場合はtrue、失敗した場合はfalseを返す。
	* @details
	*   GPT-SoVITSでは、ref_textにG2Pで変換した音素を指定します。Qwen3-TTSでは、読み上げ内容をそのまま指定します。
	*
	* \~english
	* @brief   Set reference audio
	* @param ref_audio    Reference audio
	* @param ref_text    Reference text
	* @return
	*   If this function is successful, it returns  true  , or  false  otherwise.
	* @details
	*   For GPT-SoVITS, give the phonemes converted by G2P as ref_text. For Qwen3-TTS, give the transcript as it is.
	*/
	public bool SetReference(AudioClip ref_audio, string ref_text)
	{
		float[] audio_data = new float[ref_audio.samples * ref_audio.channels];
		ref_audio.GetData(audio_data, 0);

		GCHandle audio_handle = GCHandle.Alloc(audio_data, GCHandleType.Pinned);
		IntPtr audio_input = audio_handle.AddrOfPinnedObject();

		byte[] text = System.Text.Encoding.UTF8.GetBytes(ref_text+"\u0000");
		GCHandle text_handle = GCHandle.Alloc(text, GCHandleType.Pinned);
		IntPtr text_input = text_handle.AddrOfPinnedObject();
		int status = AiliaVoice.ailiaVoiceSetReference(net, audio_input, (uint)(ref_audio.samples * ref_audio.channels * 4), (uint)(ref_audio.channels), (uint)(ref_audio.frequency), text_input);
		text_handle.Free();
		audio_handle.Free();

		if (status != 0){
			if (debug_log){
				Debug.Log("ailiaVoiceSetReference faield " + status);
			}
			return false;
		}

		return true;
	}

	/**
	* \~japanese
	* @brief リファレンスデータを取得します。
	* @return
	*   成功した場合はリファレンスデータ、失敗した場合はnullを返す。
	* @details
	*   リファレンスデータは、SetReferenceで設定したリファレンス音声から、開いているモデルが計算した結果です。
	*   SetReferenceDataで設定すると、リファレンス音声なしで同じ音声合成ができます。Qwen3-TTSとGPT-SoVITS V2 Pro（GE版VITS）で使用できます。
	*   リファレンスデータに含まれる情報は、AiliaVoice.ailiaVoiceGetReferenceDataを参照してください。
	*
	* \~english
	* @brief Get the reference data.
	* @return
	*   If this function is successful, it returns the reference data, or  null  otherwise.
	* @details
	*   The reference data is what the open model computed from the reference audio of SetReference. Set with
	*   SetReferenceData, it synthesizes the same speech without the reference audio. Available for Qwen3-TTS and GPT-SoVITS V2 Pro with a GE-enabled VITS model.
	*   See AiliaVoice.ailiaVoiceGetReferenceData for what the reference data contains.
	*/
	public byte[] GetReferenceData(){
		uint size = 0;
		int status = AiliaVoice.ailiaVoiceGetReferenceDataSize(net, ref size);
		if (status != 0){
			if (debug_log){
				Debug.Log("ailiaVoiceGetReferenceDataSize failed " + status);
			}
			return null;
		}
		byte[] data = new byte[size];
		status = AiliaVoice.ailiaVoiceGetReferenceData(net, data, size);
		if (status != 0){
			if (debug_log){
				Debug.Log("ailiaVoiceGetReferenceData failed " + status);
			}
			return null;
		}
		return data;
	}

	/**
	* \~japanese
	* @brief GetReferenceDataで取得したリファレンスデータを、リファレンスとして設定します。
	* @param data リファレンスデータ
	* @return
	*   成功した場合はtrue、失敗した場合はfalseを返す。
	* @details
	*   SetReferenceの代わりに使い、リファレンス音声は不要です。モデルを開く前にも設定できます。
	*   同じGPT-SoVITS V2 Proモデル（GE版VITS）または同じサイズのQwen3-TTSで取得したデータを使ってください。
	*   詳細はAiliaVoice.ailiaVoiceSetReferenceDataを参照してください。
	*
	* \~english
	* @brief Set the reference data of GetReferenceData as the reference.
	* @param data Reference data
	* @return
	*   If this function is successful, it returns  true  , or  false  otherwise.
	* @details
	*   Used in place of SetReference, without the reference audio. It can be set before opening the model. Use data
	*   from the same GPT-SoVITS V2 Pro model (GE-enabled VITS) or a Qwen3-TTS model of the same size.
	*   See AiliaVoice.ailiaVoiceSetReferenceData for details.
	*/
	public bool SetReferenceData(byte[] data){
		if (data == null || data.Length == 0){
			return false;
		}
		int status = AiliaVoice.ailiaVoiceSetReferenceData(net, data, (uint)data.Length);
		if (status != 0){
			if (debug_log){
				Debug.Log("ailiaVoiceSetReferenceData failed " + status);
			}
			return false;
		}
		return true;
	}

	/**
	* \~japanese
	* @brief 音声合成を実行します。
	* @param feature    入力フューチャ
	* @return
	*   成功した場合はtrue、失敗した場合はfalseを返す。
	* @details
	*   Qwen3-TTSで、生成し直しても文章の終わり(EOS)に達しなかった場合はfalseを返します(EosNotReachedを参照)。
	*
	* \~english
	* @brief   Perform inference
	* @param feature    Input feature string
	* @return
	*   If this function is successful, it returns  true  , or  false  otherwise.
	* @details
	*   For Qwen3-TTS, it returns false when generating again does not reach the end of the sentence (EOS) either (see
	*   EosNotReached).
	*/
	public bool Inference(string feature)
	{
		byte[] text = System.Text.Encoding.UTF8.GetBytes(feature+"\u0000");
		GCHandle handle = GCHandle.Alloc(text, GCHandleType.Pinned);
		IntPtr input = handle.AddrOfPinnedObject();
		int status = AiliaVoice.ailiaVoiceInference(net, input);
		handle.Free();
		EosNotReached = status == AiliaVoice.AILIA_VOICE_STATUS_EOS_NOT_REACHED;
		if (EosNotReached){
			// Every attempt ran on; the audio of the last one, up to the limit, stays readable with GetAudioClip.
			audio_clip_name = feature;
			ReadWave();
			return false;
		}
		if (status != 0){
			if (debug_log){
				Debug.Log("ailiaVoiceInference faield " + status);
			}
			return false;
		}
		audio_clip_name = feature;
		return ReadWave();
	}

	private bool ReadWave(){
		int status = AiliaVoice.ailiaVoiceGetWaveInfo(net, ref samples, ref channels, ref sampling_rate);
		if (status != 0){
			if (debug_log){
				Debug.Log("ailiaVoiceGetWaveInfo faield " + status);
			}
			return false;
		}

		uint count = samples * channels;
		audio_data = new float [count];
		if (count == 0) return true;
		GCHandle handle = GCHandle.Alloc(audio_data, GCHandleType.Pinned);
		IntPtr output = handle.AddrOfPinnedObject();
		status = AiliaVoice.ailiaVoiceGetWave(net, output, count * sizeof(float));
		handle.Free();
		if (status != 0){
			if (debug_log){
				Debug.Log("ailiaVoiceGetWave faield " + status);
			}
			return false;
		}

		return true;
	}

	/**
	* \~japanese
	* @brief 音声合成結果を取得します。
	* @return
	*   成功した場合はAudioClip、失敗した場合はnullを返す。音声が0サンプルの場合もnullを返す。
	*
	* \~english
	* @brief   Get audio clip
	* @return
	*   If this function is successful, it returns AudioClip  , or  null  otherwise. It also returns null when the
	*   audio has 0 samples.
	*/
	public AudioClip GetAudioClip()
	{
		if (audio_data == null || audio_data.Length == 0) return null;
		AudioClip audioClip = AudioClip.Create(audio_clip_name, audio_data.Length, (int)channels, (int)sampling_rate, false);
		audioClip.SetData(audio_data, 0);
		return audioClip;
	}

	/**
	* \~japanese
	* @brief 音声合成結果をPCMで取得します。
	* @param channels チャンネル数
	* @param sampling_rate サンプリングレート
	* @return
	*   チャンネルがインターリーブされたPCM。音声がない場合は長さ0の配列を返す。
	* @details
	*   GetAudioClipと同じ音声を返します。UnityのAPIを使わないため、ワーカースレッドから呼び出せます。
	*   ストリーミングでは、StreamingComputeをワーカースレッドで続けて呼び、
	*   その都度この関数で取得した音声をメインスレッドで再生できます。
	*
	* \~english
	* @brief Get the synthesized audio as PCM.
	* @param channels Number of channels
	* @param sampling_rate Sampling rate
	* @return
	*   PCM with interleaved channels, or an empty array when there is no audio.
	* @details
	*   Returns the same audio as GetAudioClip. It uses no Unity API, so it can be called from a worker thread.
	*   For streaming, call StreamingCompute repeatedly on a worker thread,
	*   take the audio of each call with this function and play it on the main thread.
	*/
	public float[] GetAudioData(out int channels, out int sampling_rate)
	{
		channels = (int)this.channels;
		sampling_rate = (int)this.sampling_rate;
		if (audio_data == null) return new float[0];
		return (float[])audio_data.Clone();
	}
}
} // namespace ailiaVoice
