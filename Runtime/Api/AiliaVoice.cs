/* ailia Voice Unity Plugin Native Interface */
/* Copyright 2023 AXELL CORPORATION */

using UnityEngine;
using System.Collections;
using System.IO;
using System;
using System.Runtime.InteropServices;

using ailia;
using ailiaAudio;

namespace ailiaVoice{
public class AiliaVoice
{
	/* Native Binary 定義 */

	#if (UNITY_IPHONE && !UNITY_EDITOR) || (UNITY_WEBGL && !UNITY_EDITOR)
		public const String LIBRARY_NAME="__Internal";
	#else
		#if (UNITY_ANDROID && !UNITY_EDITOR) || (UNITY_STANDALONE_OSX || UNITY_EDITOR_OSX)
			public const String LIBRARY_NAME="ailia_voice";
		#else
			public const String LIBRARY_NAME="ailia_voice";
		#endif
	#endif

	#if (UNITY_IPHONE && !UNITY_EDITOR) || (UNITY_WEBGL && !UNITY_EDITOR)
		private const string TOKENIZER_LIBRARY_NAME = "__Internal";
	#else
		private const string TOKENIZER_LIBRARY_NAME = "ailia_tokenizer";
	#endif

	/****************************************************************
	* 辞書定義
	**/

	/**
	* \~japanese
	* @brief OpenJtalk形式
	*
	* \~english
	* @brief Format for OpenJTalk
	*/
	public const Int32 AILIA_VOICE_DICTIONARY_TYPE_OPEN_JTALK = (0);

	/**
	* \~japanese
	* @brief G2P_EN形式
	*
	* \~english
	* @brief Format for G2P_EN
	*/
	public const Int32 AILIA_VOICE_DICTIONARY_TYPE_G2P_EN = (1);

	/**
	* \~japanese
	* @brief G2P_CN形式
	*
	* \~english
	* @brief Format for G2P_CN
	*/
	public const Int32 AILIA_VOICE_DICTIONARY_TYPE_G2P_CN = (2);

	/**
	* \~japanese
	* @brief G2PW形式(中国語多音字対応)
	*
	* \~english
	* @brief Format for G2PW (Chinese polyphone disambiguation)
	*/
	public const Int32 AILIA_VOICE_DICTIONARY_TYPE_G2PW = (3);

	/****************************************************************
	* アルゴリズム定義
	**/

	/**
	* \~japanese
	* @brief Tacotron2形式
	*
	* \~english
	* @brief Format for Tacotron2
	*/
	public const Int32 AILIA_VOICE_MODEL_TYPE_TACOTRON2 = (0);

	/**
	* \~japanese
	* @brief GPT-SoVITS形式
	*
	* \~english
	* @brief Format for GPT-SoVITS
	*/
	public const Int32 AILIA_VOICE_MODEL_TYPE_GPT_SOVITS = (1);

	/**
	* \~japanese
	* @brief GPT-SoVITS V2形式
	*
	* \~english
	* @brief Format for GPT-SoVITS V2
	*/
	public const Int32 AILIA_VOICE_MODEL_TYPE_GPT_SOVITS_V2 = (2);

	/**
	* \~japanese
	* @brief GPT-SoVITS V3形式
	*
	* \~english
	* @brief Format for GPT-SoVITS V3
	*/
	public const Int32 AILIA_VOICE_MODEL_TYPE_GPT_SOVITS_V3 = (3);

	/**
	* \~japanese
	* @brief GPT-SoVITS V2 Pro形式
	*
	* \~english
	* @brief Format for GPT-SoVITS V2 Pro
	*/
	public const Int32 AILIA_VOICE_MODEL_TYPE_GPT_SOVITS_V2_PRO = (4);

	/**
	* \~japanese
	* @brief Qwen3-TTS形式
	*
	* \~english
	* @brief Format for Qwen3-TTS
	*/
	public const Int32 AILIA_VOICE_MODEL_TYPE_QWEN3_TTS = (5);

	/**
	* \~japanese
	* @brief BasicCleaner
	*
	* \~english
	* @brief BasicCleaner
	*/
	public const Int32 AILIA_VOICE_CLEANER_TYPE_BASIC = (0);

	/**
	* \~japanese
	* @brief EnglishCleaner
	*
	* \~english
	* @brief EnglishCleaner
	*/
	public const Int32 AILIA_VOICE_CLEANER_TYPE_ENGLISH = (1);

	/****************************************************************
	* フラグ定義
	**/

	/**
	* \~japanese
	* @brief フラグを設定しません
	*
	* \~english
	* @brief Default flag
	*/
	public const Int32 AILIA_VOICE_FLAG_NONE = (0);

	/**
	* \~japanese
	* @brief 既定の推論方式を使用します。
	* \~english
	* @brief Use the default inference path.
	*/
	public const Int32 AILIA_VOICE_QUANTIZATION_NONE = (0);

	/**
	* \~japanese
	* @brief INT8 量子化を使用します。
	* \~english
	* @brief Use INT8 quantization.
	*/
	public const Int32 AILIA_VOICE_QUANTIZATION_INT8 = (1);

	/*
	* \~japanese
	* ailia Voiceの関数はAILIA_VOICE_STATUS_*を返します。ailia SDK、ailia Audio、ailia Tokenizerと共通のステータスは
	* それらのAILIA_STATUS_*と同じ値です。それ以外のステータスをailia SDKなどが返した場合は
	* AILIA_VOICE_STATUS_OTHER_ERRORを返し、元の値はailiaVoiceGetErrorDetailで取得できます。
	*
	* \~english
	* The ailia Voice functions return AILIA_VOICE_STATUS_*. The statuses shared with ailia SDK, ailia Audio and
	* ailia Tokenizer have the same values as their AILIA_STATUS_*. When ailia SDK or the others return any other status,
	* AILIA_VOICE_STATUS_OTHER_ERROR is returned, and ailiaVoiceGetErrorDetail gives the original value.
	*/

	/**
	* \~japanese
	* @brief 成功
	*
	* \~english
	* @brief Successful
	*/
	public const Int32 AILIA_VOICE_STATUS_SUCCESS = (0);

	/**
	* \~japanese
	* @brief 引数が不正
	* @remark API呼び出し時の引数を確認してください。
	*
	* \~english
	* @brief Incorrect argument
	* @remark Please check the arguments of the called API.
	*/
	public const Int32 AILIA_VOICE_STATUS_INVALID_ARGUMENT = (-1);

	/**
	* \~japanese
	* @brief ファイルアクセスに失敗した
	* @remark 指定したパスのファイルが存在するか、権限を確認してください。
	*
	* \~english
	* @brief File access failed
	* @remark Please check that the file exists and that it can be accessed.
	*/
	public const Int32 AILIA_VOICE_STATUS_ERROR_FILE_API = (-2);

	/**
	* \~japanese
	* @brief 構造体バージョンが不正
	* @remark API呼び出し時に指定した構造体バージョンを確認し、正しい構造体バージョンを指定してください。
	*
	* \~english
	* @brief Incorrect struct version
	* @remark Please check the struct version passed to the API and pass the correct one.
	*/
	public const Int32 AILIA_VOICE_STATUS_INVALID_VERSION = (-3);

	/**
	* \~japanese
	* @brief 壊れたファイルが渡された
	* @remark モデルファイルが破損していないかを確認し、正常なモデルを渡してください。
	*
	* \~english
	* @brief A corrupt file was passed
	* @remark Please check that the model file is not corrupt and pass a correct model.
	*/
	public const Int32 AILIA_VOICE_STATUS_BROKEN = (-4);

	/**
	* \~japanese
	* @brief メモリが不足している
	* @remark メインメモリやVRAMの空き容量を確保してからAPIを呼び出してください。
	*
	* \~english
	* @brief Insufficient memory
	* @remark Please free main memory or VRAM and call the API again.
	*/
	public const Int32 AILIA_VOICE_STATUS_MEMORY_INSUFFICIENT = (-5);

	/**
	* \~japanese
	* @brief スレッドの作成に失敗した
	* @remark スレッド数などシステムリソースを確認し、リソースを開放してからAPIを呼び出してください。
	*
	* \~english
	* @brief Thread creation failed
	* @remark Please check system resources such as threads, release them and call the API again.
	*/
	public const Int32 AILIA_VOICE_STATUS_THREAD_ERROR = (-6);

	/**
	* \~japanese
	* @brief 内部状態が不正
	* @remark APIドキュメントを確認し、呼び出し手順が正しいかどうかを確認してください。
	*
	* \~english
	* @brief The internal state is incorrect
	* @remark Please check the API document and the order of the API calls.
	*/
	public const Int32 AILIA_VOICE_STATUS_INVALID_STATE = (-7);

	/**
	* \~japanese
	* @brief 非対応のネットワーク
	* @remark 非対応のモデルファイルが渡されました。ドキュメント記載のサポートモデルかどうかを確認してください。
	*
	* \~english
	* @brief Unsupported network
	* @remark An unsupported model file was passed. Please check that the model is supported in the document.
	*/
	public const Int32 AILIA_VOICE_STATUS_UNSUPPORTED_NET = (-9);

	/**
	* \~japanese
	* @brief GPUで未対応のレイヤーパラメータが与えられた
	* @remark GPUで実行できないレイヤーやパラメーターが与えられました。CPUで実行するか、ドキュメント記載のサポート窓口までお問い合わせください。
	*
	* \~english
	* @brief A layer parameter not supported on the GPU was given
	* @remark A layer or parameter that cannot run on the GPU was given. Please run on the CPU or contact the support desk described in the document.
	*/
	public const Int32 AILIA_VOICE_STATUS_GPU_UNSUPPORTED_LAYER = (-13);

	/**
	* \~japanese
	* @brief GPU上での処理中にエラー
	* @remark 最新のGPUドライバーを利用しているか、VRAMが不足していないかなどを確認してください。
	*
	* \~english
	* @brief Error during processing on the GPU
	* @remark Please check that the GPU driver is the latest and that VRAM is sufficient.
	*/
	public const Int32 AILIA_VOICE_STATUS_GPU_ERROR = (-14);

	/**
	* \~japanese
	* @brief 未実装
	* @remark 指定した環境やモデルでは未実装な機能が呼び出されました。
	*
	* \~english
	* @brief Unimplemented
	* @remark A function that is not available for the environment or the model was called.
	*/
	public const Int32 AILIA_VOICE_STATUS_UNIMPLEMENTED = (-15);

	/**
	* \~japanese
	* @brief 有効なライセンスが見つからない
	* @remark トライアル版を利用する場合はライセンスファイルが必要です。ライセンスファイルに関しましては、ドキュメント記載のサポート窓口までお問い合わせください。
	*
	* \~english
	* @brief No valid license found
	* @remark The trial version requires a license file. Please contact the support desk described in the document.
	*/
	public const Int32 AILIA_VOICE_STATUS_LICENSE_NOT_FOUND = (-20);

	/**
	* \~japanese
	* @brief ライセンスが壊れている
	* @remark トライアル版を利用する際に必要なライセンスファイルが破損しています。ライセンスファイルに関しましては、ドキュメント記載のサポート窓口までお問い合わせください。
	*
	* \~english
	* @brief License is broken
	* @remark The license file required for the trial version is broken. Please contact the support desk described in the document.
	*/
	public const Int32 AILIA_VOICE_STATUS_LICENSE_BROKEN = (-21);

	/**
	* \~japanese
	* @brief ライセンスの有効期限切れ
	* @remark トライアル版を利用するのに必要なライセンスファイルの有効期限が切れています。ライセンスファイルに関しましては、ドキュメント記載のサポート窓口までお問い合わせください。
	*
	* \~english
	* @brief License expired
	* @remark The license file required for the trial version has expired. Please contact the support desk described in the document.
	*/
	public const Int32 AILIA_VOICE_STATUS_LICENSE_EXPIRED = (-22);

	/**
	* \~japanese
	* @brief 文章の終わり(EOS)を生成しないまま生成の上限に達しました
	* @remark
	*   Qwen3-TTSで、ailiaVoiceInferenceとailiaVoiceStreamingComputeが返します。生成の上限は、
	*   ailiaVoiceSetMaxNewTokensのフレーム数(既定はテキストの長さから決めます)か、モデルの最大長のどちらか早い方です。
	*   読む位置を見失って崩れた音声が続いた場合などに起きます。
	*
	*   ailiaVoiceInferenceは、文章の終わり(EOS)を生成しないまま生成の上限に達した生成を、シードを変えて
	*   ailiaVoiceSetMaxRetryCountの回数(既定は3回)まで生成し直し、どれもEOSに達しなかった場合にこのコードを返します。
	*   最後の生成の音声はailiaVoiceGetWaveで取得できますが、崩れている可能性が高い音声です。
	*
	*   ストリーミングでは音声を少しずつ返し済みのため、生成し直さずに上限で文章を終えます。
	*   ailiaVoiceStreamingFlushを呼んだ後に終わった文章の場合だけ、その文章を終えた
	*   ailiaVoiceStreamingComputeがこのコードを1回返します。失敗ではないため、その呼び出しの音声も
	*   ailiaVoiceGetWaveで取得でき、ストリーミングはそのまま次の文章へ続きます。
	*
	* \~english
	* @brief The generation limit was reached without generating the end of the sentence (EOS)
	* @remark
	*   Returned by ailiaVoiceInference and ailiaVoiceStreamingCompute for Qwen3-TTS. The limit is the number of frames
	*   of ailiaVoiceSetMaxNewTokens (by default set from the length of the text) or the model's maximum length,
	*   whichever comes first. It happens, for example, when the model loses its place and goes on with garbled audio.
	*
	*   ailiaVoiceInference retries a generation that reached the generation limit without generating the end of the
	*   sentence (EOS) with other seeds, up to ailiaVoiceSetMaxRetryCount times (3 by default), and returns this code
	*   when none of the attempts reaches EOS. The audio of the last attempt can be read with ailiaVoiceGetWave, but it
	*   is likely garbled.
	*
	*   Streaming has already returned the audio a little at a time, so it does not generate the sentence again: the
	*   sentence ends at the limit. Only for a sentence that ends after ailiaVoiceStreamingFlush has been called,
	*   the ailiaVoiceStreamingCompute call that ends it returns this code once. It is not a failure: the audio of that
	*   call can be read with ailiaVoiceGetWave, and streaming goes on with the next sentence.
	*/
	public const Int32 AILIA_VOICE_STATUS_EOS_NOT_REACHED = (-23);

	/**
	* \~japanese
	* @brief 不明なエラー
	* @remark
	*   その他のエラーが発生しました。ailiaVoiceGetErrorDetail()で詳細なエラーメッセージを確認してください。
	*   ailia SDK、ailia Audio、ailia Tokenizerが上記以外のステータスを返した場合も、このステータスになります。
	*
	* \~english
	* @brief Unknown error
	* @remark
	*   Another error occurred. Please check the detailed message with ailiaVoiceGetErrorDetail(). This status is also
	*   returned when ailia SDK, ailia Audio or ailia Tokenizer return a status other than the ones above.
	*/
	public const Int32 AILIA_VOICE_STATUS_OTHER_ERROR = (-128);

	/****************************************************************
	* G2Pの後処理
	**/

	/**
	* \~japanese
	* @brief GPT_SOVITSの英語向けの処理
	*
	* \~english
	* @brief GPT SOVITS English
	*/
	public const Int32 AILIA_VOICE_G2P_TYPE_GPT_SOVITS_EN = (1);

	/**
	* \~japanese
	* @brief GPT_SOVITSの日本語向けの処理
	*
	* \~english
	* @brief GPT SOVITS Japanese
	*/
	public const Int32 AILIA_VOICE_G2P_TYPE_GPT_SOVITS_JA = (2);

	/**
	* \~japanese
	* @brief GPT_SOVITSの中国語向けの処理
	*
	* \~english
	* @brief GPT SOVITS Chinese
	*/
	public const Int32 AILIA_VOICE_G2P_TYPE_GPT_SOVITS_ZH = (3);

	/****************************************************************
	* APIコールバック定義
	**/

	public delegate int ailiaCallbackAudioResample(IntPtr a, IntPtr b, int c, int d, int e, int f);
	public delegate int ailiaCallbackAudioGetResampleLen(IntPtr a, int b, int c, int d);
	public delegate int ailiaCallbackCreate(IntPtr a, int b, int c);
	public delegate int ailiaCallbackOpenWeightFileA(IntPtr a, IntPtr b);
	public delegate int ailiaCallbackOpenWeightFileW(IntPtr a, IntPtr b);
	public delegate int ailiaCallbackOpenWeightMem(IntPtr a, IntPtr b, UInt32 c);
	public delegate int ailiaCallbackSetMemoryMode(IntPtr a, UInt32 b);
	public delegate void ailiaCallbackDestroy(IntPtr a);
	public delegate int ailiaCallbackUpdate(IntPtr a);
	public delegate int ailiaCallbackGetBlobIndexByInputIndex(IntPtr a, IntPtr b, uint c);
	public delegate int ailiaCallbackGetBlobIndexByOutputIndex(IntPtr a, IntPtr b, uint c);
	public delegate int ailiaCallbackGetBlobData(IntPtr a, IntPtr b, uint c, uint d);
	public delegate int ailiaCallbackSetInputBlobData(IntPtr a, IntPtr b, uint c, uint d);
	public delegate int ailiaCallbackSetInputBlobShape(IntPtr a, Ailia.AILIAShape  b, uint c, uint d);
	public delegate int ailiaCallbackGetBlobShape(IntPtr a, IntPtr b, uint c, uint d);
	public delegate int ailiaCallbackGetInputBlobCount(IntPtr a, IntPtr b);
	public delegate int ailiaCallbackGetOutputBlobCount(IntPtr a, IntPtr b);
	public delegate IntPtr ailiaCallbackGetErrorDetail(IntPtr a);
	public delegate int ailiaCallbackCopyBlobData(IntPtr a, uint b, IntPtr c, uint d);
	public delegate int ailiaCallbackAudioGetFrameLen(IntPtr a, int b, int c, int d, int e);
	public delegate int ailiaCallbackAudioGetSpectrogram(IntPtr a, IntPtr b, int c, int d, int e, int f, int g, int h, int i, float j, int k);
	public delegate int ailiaCallbackAudioGetMelSpectrogram(IntPtr a, IntPtr b, int c, int d, int e, int f, int g, int h, int i, int j, float k, int l, float m, float n, int o, int p, int q);
	public delegate int ailiaCallbackTokenizerCreate(IntPtr a, int b, int c);
	public delegate int ailiaCallbackTokenizerOpenVocabFileA(IntPtr a, IntPtr b);
	public delegate int ailiaCallbackTokenizerOpenVocabFileW(IntPtr a, IntPtr b);
	public delegate int ailiaCallbackTokenizerOpenMergeFileA(IntPtr a, IntPtr b);
	public delegate int ailiaCallbackTokenizerOpenMergeFileW(IntPtr a, IntPtr b);
	public delegate int ailiaCallbackTokenizerEncode(IntPtr a, IntPtr b);
	public delegate int ailiaCallbackTokenizerGetTokenCount(IntPtr a, IntPtr b);
	public delegate int ailiaCallbackTokenizerGetTokens(IntPtr a, IntPtr b, uint c);
	public delegate void ailiaCallbackTokenizerDestroy(IntPtr a);

	/****************************************************************
	 *  引数をスルーする系のAPIに変換
	 **/

	[DllImport(Ailia.LIBRARY_NAME)]
	public static extern int ailiaCreate(IntPtr net, int env_id, int num_thread);
	[DllImport(Ailia.LIBRARY_NAME)]
	public static extern int ailiaOpenWeightFileW(IntPtr net, IntPtr path);
	[DllImport(Ailia.LIBRARY_NAME)]
	public static extern int ailiaOpenWeightFileA(IntPtr net, IntPtr path);
	[DllImport(Ailia.LIBRARY_NAME)]
	public static extern int ailiaOpenWeightMem(IntPtr net, IntPtr buf, uint buf_size);   
	[DllImport(Ailia.LIBRARY_NAME)]
	public static extern int ailiaGetBlobIndexByInputIndex(IntPtr net, IntPtr blob_idx, UInt32 input_blob_idx);
	[DllImport(Ailia.LIBRARY_NAME)]
	public static extern int ailiaGetBlobIndexByOutputIndex(IntPtr net, IntPtr blob_idx, UInt32 output_blob_idx);
	[DllImport(Ailia.LIBRARY_NAME)]
	public static extern int ailiaGetBlobShape(IntPtr net, IntPtr shape, UInt32 blob_idx, UInt32 version);
	[DllImport(Ailia.LIBRARY_NAME)]
	public static extern int ailiaGetInputBlobCount(IntPtr net, IntPtr shape);
	[DllImport(Ailia.LIBRARY_NAME)]
	public static extern int ailiaGetOutputBlobCount(IntPtr net, IntPtr shape);
	[DllImport(AiliaAudio.LIBRARY_NAME)]
	public static extern int ailiaAudioResample(IntPtr a, IntPtr b, int c, int d, int e, int f);
	[DllImport(AiliaAudio.LIBRARY_NAME)]
	public static extern int ailiaAudioGetResampleLen(IntPtr a, int b, int c, int d);
	[DllImport(AiliaAudio.LIBRARY_NAME)]
	public static extern int ailiaAudioGetFrameLen(IntPtr a, int b, int c, int d, int e);
	[DllImport(AiliaAudio.LIBRARY_NAME)]
	public static extern int ailiaAudioGetSpectrogram(IntPtr a, IntPtr b, int c, int d, int e, int f, int g, int h, int i, float j, int k);
	[DllImport(AiliaAudio.LIBRARY_NAME)]
	public static extern int ailiaAudioGetMelSpectrogram(IntPtr a, IntPtr b, int c, int d, int e, int f, int g, int h, int i, int j, float k, int l, float m, float n, int o, int p, int q);
	[DllImport(TOKENIZER_LIBRARY_NAME)]
	public static extern int ailiaTokenizerCreate(IntPtr net, int type, int flags);
	[DllImport(TOKENIZER_LIBRARY_NAME)]
	public static extern int ailiaTokenizerOpenVocabFileA(IntPtr net, IntPtr path);
	[DllImport(TOKENIZER_LIBRARY_NAME)]
	public static extern int ailiaTokenizerOpenVocabFileW(IntPtr net, IntPtr path);
	[DllImport(TOKENIZER_LIBRARY_NAME)]
	public static extern int ailiaTokenizerOpenMergeFileA(IntPtr net, IntPtr path);
	[DllImport(TOKENIZER_LIBRARY_NAME)]
	public static extern int ailiaTokenizerOpenMergeFileW(IntPtr net, IntPtr path);
	[DllImport(TOKENIZER_LIBRARY_NAME)]
	public static extern int ailiaTokenizerEncode(IntPtr net, IntPtr utf8);
	[DllImport(TOKENIZER_LIBRARY_NAME)]
	public static extern int ailiaTokenizerGetTokenCount(IntPtr net, IntPtr count);
	[DllImport(TOKENIZER_LIBRARY_NAME)]
	public static extern int ailiaTokenizerGetTokens(IntPtr net, IntPtr tokens, uint count);
	[DllImport(TOKENIZER_LIBRARY_NAME)]
	public static extern void ailiaTokenizerDestroy(IntPtr net);

	/****************************************************************
	 *  IL2CPP用
	 *  以下のエラーを抑制するために、一度、C#空間でブリッジする
	 *  NotSupportedException: To marshal a managed method, please add an attribute named 'MonoPInvokeCallback' to the method definition.
	 **/

	[AOT.MonoPInvokeCallback(typeof(ailiaCallbackAudioResample))]
	public static int ailiaCallbackAudioResampleBridge (IntPtr a, IntPtr b, int c, int d, int e, int f) {
		return ailiaAudioResample(a, b, c, d, e, f);
	}

	[AOT.MonoPInvokeCallback(typeof(ailiaCallbackAudioGetResampleLen))]
	public static int ailiaCallbackAudioGetResampleLenBridge (IntPtr a, int b, int c, int d) {
		return ailiaAudioGetResampleLen(a, b, c, d);
	}

	[AOT.MonoPInvokeCallback(typeof(ailiaCallbackCreate))]
	public static int ailiaCallbackCreateBridge (IntPtr a, int b, int c) {
		return ailiaCreate(a, b, c);
	}

	[AOT.MonoPInvokeCallback(typeof(ailiaCallbackOpenWeightFileA))]
	public static int ailiaCallbackOpenWeightFileABridge (IntPtr a, IntPtr b) {
		return ailiaOpenWeightFileA(a, b);
	}

	[AOT.MonoPInvokeCallback(typeof(ailiaCallbackOpenWeightFileW))]
	public static int ailiaCallbackOpenWeightFileWBridge (IntPtr a, IntPtr b) {
		return ailiaOpenWeightFileW(a, b);
	}

	[AOT.MonoPInvokeCallback(typeof(ailiaCallbackOpenWeightMem))]
	public static int ailiaCallbackOpenWeightMemBridge (IntPtr a, IntPtr b, uint c) {
		return ailiaOpenWeightMem(a, b, c);
	}

	[AOT.MonoPInvokeCallback(typeof(ailiaCallbackSetMemoryMode))]
	public static int ailiaCallbackSetMemoryModeBridge (IntPtr a, uint b) {
		return Ailia.ailiaSetMemoryMode(a, b);
	}

	[AOT.MonoPInvokeCallback(typeof(ailiaCallbackDestroy))]
	public static void ailiaCallbackDestroyBridge (IntPtr a) {
		Ailia.ailiaDestroy(a);
	}

	[AOT.MonoPInvokeCallback(typeof(ailiaCallbackUpdate))]
	public static int ailiaCallbackUpdateBridge (IntPtr a) {
		return Ailia.ailiaUpdate(a);
	}

	[AOT.MonoPInvokeCallback(typeof(ailiaCallbackGetBlobIndexByInputIndex))]
	public static int ailiaCallbackGetBlobIndexByInputIndexBridge (IntPtr a, IntPtr b, uint c) {
		return ailiaGetBlobIndexByInputIndex(a, b, c);
	}

	[AOT.MonoPInvokeCallback(typeof(ailiaCallbackGetBlobIndexByOutputIndex))]
	public static int ailiaCallbackGetBlobIndexByOutputIndexBridge (IntPtr a, IntPtr b, uint c) {
		return ailiaGetBlobIndexByOutputIndex(a, b, c);
	}

	[AOT.MonoPInvokeCallback(typeof(ailiaCallbackGetBlobData))]
	public static int ailiaCallbackGetBlobDataBridge (IntPtr a, IntPtr b, uint c, uint d) {
		return Ailia.ailiaGetBlobData(a, b, c, d);
	}

	[AOT.MonoPInvokeCallback(typeof(ailiaCallbackSetInputBlobData))]
	public static int ailiaCallbackSetInputBlobDataBridge (IntPtr a, IntPtr b, uint c, uint d) {
		return Ailia.ailiaSetInputBlobData(a, b, c, d);
	}

	[AOT.MonoPInvokeCallback(typeof(ailiaCallbackSetInputBlobShape))]
	public static int ailiaCallbackSetInputBlobShapeBridge (IntPtr a, Ailia.AILIAShape  b, uint c, uint d) {
		return Ailia.ailiaSetInputBlobShape(a, b, c, d);
	}

	[AOT.MonoPInvokeCallback(typeof(ailiaCallbackGetBlobShape))]
	public static int ailiaCallbackGetBlobShapeBridge (IntPtr a, IntPtr b, uint c, uint d) {
		return ailiaGetBlobShape(a, b, c, d);
	}

	[AOT.MonoPInvokeCallback(typeof(ailiaCallbackGetInputBlobCount))]
	public static int ailiaCallbackGetInputBlobCountBridge (IntPtr a, IntPtr b) {
		return ailiaGetInputBlobCount(a, b);
	}

	[AOT.MonoPInvokeCallback(typeof(ailiaCallbackGetOutputBlobCount))]
	public static int ailiaCallbackGetOutputBlobCountBridge (IntPtr a, IntPtr b) {
		return ailiaGetOutputBlobCount(a, b);
	}

	[AOT.MonoPInvokeCallback(typeof(ailiaCallbackGetErrorDetail))]
	public static IntPtr ailiaCallbackGetErrorDetailBridge (IntPtr a) {
		return Ailia.ailiaGetErrorDetail(a);
	}

	[AOT.MonoPInvokeCallback(typeof(ailiaCallbackCopyBlobData))]
	public static int ailiaCallbackCopyBlobDataBridge (IntPtr a, uint b, IntPtr c, uint d) {
		return Ailia.ailiaCopyBlobData(a, b, c, d);
	}

	[AOT.MonoPInvokeCallback(typeof(ailiaCallbackAudioGetFrameLen))]
	public static int ailiaCallbackAudioGetFrameLenBridge (IntPtr a, int b, int c, int d, int e) {
		return ailiaAudioGetFrameLen(a, b, c, d, e);
	}

	[AOT.MonoPInvokeCallback(typeof(ailiaCallbackAudioGetSpectrogram))]
	public static int ailiaCallbackAudioGetSpectrogramBridge (IntPtr a, IntPtr b, int c, int d, int e, int f, int g, int h, int i, float j, int k) {
		return ailiaAudioGetSpectrogram(a, b, c, d, e, f, g, h, i, j, k);
	}

	[AOT.MonoPInvokeCallback(typeof(ailiaCallbackAudioGetMelSpectrogram))]
	public static int ailiaCallbackAudioGetMelSpectrogramBridge (IntPtr a, IntPtr b, int c, int d, int e, int f, int g, int h, int i, int j, float k, int l, float m, float n, int o, int p, int q) {
		return ailiaAudioGetMelSpectrogram(a, b, c, d, e, f, g, h, i, j, k, l, m, n, o, p, q);
	}

	[AOT.MonoPInvokeCallback(typeof(ailiaCallbackTokenizerCreate))]
	public static int ailiaCallbackTokenizerCreateBridge (IntPtr a, int b, int c) {
		return ailiaTokenizerCreate(a, b, c);
	}

	[AOT.MonoPInvokeCallback(typeof(ailiaCallbackTokenizerOpenVocabFileA))]
	public static int ailiaCallbackTokenizerOpenVocabFileABridge (IntPtr a, IntPtr b) {
		return ailiaTokenizerOpenVocabFileA(a, b);
	}

	[AOT.MonoPInvokeCallback(typeof(ailiaCallbackTokenizerOpenVocabFileW))]
	public static int ailiaCallbackTokenizerOpenVocabFileWBridge (IntPtr a, IntPtr b) {
		return ailiaTokenizerOpenVocabFileW(a, b);
	}

	[AOT.MonoPInvokeCallback(typeof(ailiaCallbackTokenizerOpenMergeFileA))]
	public static int ailiaCallbackTokenizerOpenMergeFileABridge (IntPtr a, IntPtr b) {
		return ailiaTokenizerOpenMergeFileA(a, b);
	}

	[AOT.MonoPInvokeCallback(typeof(ailiaCallbackTokenizerOpenMergeFileW))]
	public static int ailiaCallbackTokenizerOpenMergeFileWBridge (IntPtr a, IntPtr b) {
		return ailiaTokenizerOpenMergeFileW(a, b);
	}

	[AOT.MonoPInvokeCallback(typeof(ailiaCallbackTokenizerEncode))]
	public static int ailiaCallbackTokenizerEncodeBridge (IntPtr a, IntPtr b) {
		return ailiaTokenizerEncode(a, b);
	}

	[AOT.MonoPInvokeCallback(typeof(ailiaCallbackTokenizerGetTokenCount))]
	public static int ailiaCallbackTokenizerGetTokenCountBridge (IntPtr a, IntPtr b) {
		return ailiaTokenizerGetTokenCount(a, b);
	}

	[AOT.MonoPInvokeCallback(typeof(ailiaCallbackTokenizerGetTokens))]
	public static int ailiaCallbackTokenizerGetTokensBridge (IntPtr a, IntPtr b, uint c) {
		return ailiaTokenizerGetTokens(a, b, c);
	}

	[AOT.MonoPInvokeCallback(typeof(ailiaCallbackTokenizerDestroy))]
	public static void ailiaCallbackTokenizerDestroyBridge (IntPtr a) {
		ailiaTokenizerDestroy(a);
	}

	/**
* \~japanese
* @brief 構造体バージョン
*
* \~english
* @brief Struct version
	*/
	public const int AILIA_VOICE_API_CALLBACK_VERSION = (4);

	/* APIコールバック関数構造体 */
	[StructLayout(LayoutKind.Sequential)]
	public struct AILIAVoiceApiCallback
	{
		public ailiaCallbackAudioResample ailiaAudioResample;
		public ailiaCallbackAudioGetResampleLen ailiaAudioGetResampleLen;
		public ailiaCallbackAudioGetFrameLen ailiaAudioGetFrameLen;
		public ailiaCallbackAudioGetSpectrogram ailiaAudioGetSpectrogram;
		public ailiaCallbackAudioGetMelSpectrogram ailiaAudioGetMelSpectrogram;

		public ailiaCallbackCreate ailiaCreate;
		public ailiaCallbackOpenWeightFileA ailiaOpenWeightFileA;
		public ailiaCallbackOpenWeightFileW ailiaOpenWeightFileW;
		public ailiaCallbackOpenWeightMem ailiaOpenWeightMem;
		public ailiaCallbackSetMemoryMode ailiaSetMemoryMode;
		public ailiaCallbackDestroy ailiaDestroy;
		public ailiaCallbackUpdate ailiaUpdate;
		public ailiaCallbackGetBlobIndexByInputIndex ailiaGetBlobIndexByInputIndex;
		public ailiaCallbackGetBlobIndexByOutputIndex ailiaGetBlobIndexByOutputIndex;
		public ailiaCallbackGetBlobData ailiaGetBlobData;
		public ailiaCallbackSetInputBlobData ailiaSetInputBlobData;
		public ailiaCallbackSetInputBlobShape ailiaSetInputBlobShape;
		public ailiaCallbackGetBlobShape ailiaGetBlobShape;
		public ailiaCallbackGetInputBlobCount ailiaGetInputBlobCount;
		public ailiaCallbackGetOutputBlobCount ailiaGetOutputBlobCount;
		public ailiaCallbackGetErrorDetail ailiaGetErrorDetail;
		public ailiaCallbackCopyBlobData ailiaCopyBlobData;

		public ailiaCallbackTokenizerCreate ailiaTokenizerCreate;
		public ailiaCallbackTokenizerOpenVocabFileA ailiaTokenizerOpenVocabFileA;
		public ailiaCallbackTokenizerOpenVocabFileW ailiaTokenizerOpenVocabFileW;
		public ailiaCallbackTokenizerOpenMergeFileA ailiaTokenizerOpenMergeFileA;
		public ailiaCallbackTokenizerOpenMergeFileW ailiaTokenizerOpenMergeFileW;
		public ailiaCallbackTokenizerEncode ailiaTokenizerEncode;
		public ailiaCallbackTokenizerGetTokenCount ailiaTokenizerGetTokenCount;
		public ailiaCallbackTokenizerGetTokens ailiaTokenizerGetTokens;
		public ailiaCallbackTokenizerDestroy ailiaTokenizerDestroy;
	};

	public static AiliaVoice.AILIAVoiceApiCallback GetCallback(){
		AiliaVoice.AILIAVoiceApiCallback callback=new AiliaVoice.AILIAVoiceApiCallback();

		callback.ailiaAudioResample=ailiaCallbackAudioResampleBridge;
		callback.ailiaAudioGetResampleLen=ailiaCallbackAudioGetResampleLenBridge;
		callback.ailiaAudioGetFrameLen=ailiaCallbackAudioGetFrameLenBridge;
		callback.ailiaAudioGetSpectrogram=ailiaCallbackAudioGetSpectrogramBridge;
		callback.ailiaAudioGetMelSpectrogram=ailiaCallbackAudioGetMelSpectrogramBridge;
		callback.ailiaCreate=ailiaCallbackCreateBridge;
		callback.ailiaOpenWeightFileA=ailiaCallbackOpenWeightFileABridge;
		callback.ailiaOpenWeightFileW=ailiaCallbackOpenWeightFileWBridge;
		callback.ailiaOpenWeightMem=ailiaCallbackOpenWeightMemBridge;
		callback.ailiaSetMemoryMode=ailiaCallbackSetMemoryModeBridge;
		callback.ailiaDestroy=ailiaCallbackDestroyBridge;
		callback.ailiaUpdate=ailiaCallbackUpdateBridge;
		callback.ailiaGetBlobIndexByInputIndex=ailiaCallbackGetBlobIndexByInputIndexBridge;
		callback.ailiaGetBlobIndexByOutputIndex=ailiaCallbackGetBlobIndexByOutputIndexBridge;
		callback.ailiaGetBlobData=ailiaCallbackGetBlobDataBridge;
		callback.ailiaSetInputBlobData=ailiaCallbackSetInputBlobDataBridge;
		callback.ailiaSetInputBlobShape=ailiaCallbackSetInputBlobShapeBridge;
		callback.ailiaGetBlobShape=ailiaCallbackGetBlobShapeBridge;
		callback.ailiaGetInputBlobCount=ailiaCallbackGetInputBlobCountBridge;
		callback.ailiaGetOutputBlobCount=ailiaCallbackGetOutputBlobCountBridge;
		callback.ailiaGetErrorDetail=ailiaCallbackGetErrorDetailBridge;
		callback.ailiaCopyBlobData=ailiaCallbackCopyBlobDataBridge;
		callback.ailiaTokenizerCreate=ailiaCallbackTokenizerCreateBridge;
		callback.ailiaTokenizerOpenVocabFileA=ailiaCallbackTokenizerOpenVocabFileABridge;
		callback.ailiaTokenizerOpenVocabFileW=ailiaCallbackTokenizerOpenVocabFileWBridge;
		callback.ailiaTokenizerOpenMergeFileA=ailiaCallbackTokenizerOpenMergeFileABridge;
		callback.ailiaTokenizerOpenMergeFileW=ailiaCallbackTokenizerOpenMergeFileWBridge;
		callback.ailiaTokenizerEncode=ailiaCallbackTokenizerEncodeBridge;
		callback.ailiaTokenizerGetTokenCount=ailiaCallbackTokenizerGetTokenCountBridge;
		callback.ailiaTokenizerGetTokens=ailiaCallbackTokenizerGetTokensBridge;
		callback.ailiaTokenizerDestroy=ailiaCallbackTokenizerDestroyBridge;

		return callback;
	}

	/****************************************************************
	* Voice API
	**/

	/**
	* \~japanese
	* @brief ボイスオブジェクトを作成します。
	* @param net ボイスオブジェクトポインタへのポインタ
	* @param env_id 計算に利用する推論実行環境のID( ailiaGetEnvironment() で取得)  \ref AILIA_ENVIRONMENT_ID_AUTO にした場合は自動で選択する
	* @param num_thread スレッド数の上限(  \ref AILIA_MULTITHREAD_AUTO  にした場合は自動で設定)
	* @param memory_mode メモリモード(AILIA_MEMORY_MODE_*)
	* @param flags AILIA_VOICE_FLAG_*の論理和
	* @param callback ailiaのAPIへのコールバック
	* @param version AILIA_VOICE_API_CALLBACK_VERSION
	* @return
	*   成功した場合は \ref AILIA_VOICE_STATUS_SUCCESS 、そうでなければエラーコードを返す。
	* @details
	*   ボイスオブジェクトを作成します。
	*
	* \~english
	* @brief Creates a Voice instance.
	* @param net A pointer to the Voice instance pointer
	* @param env_id The ID of the inference backend used for computation (obtained by  ailiaGetEnvironment() ). It is selected automatically if  \ref AILIA_ENVIRONMENT_ID_AUTO  is specified.
	* @param num_thread The upper limit on the number of threads (It is set automatically if
	*   \ref AILIA_MULTITHREAD_AUTO  is specified.)
	* @param memory_mode The memory mode (AILIA_MEMORY_MODE_*)
	* @param flags OR of AILIA_VOICE_FLAG_*
	* @param callback The callback for ailia API
	* @param version AILIA_VOICE_API_CALLBACK_VERSION
	* @return
	*   If this function is successful, it returns  \ref AILIA_VOICE_STATUS_SUCCESS , or an error code otherwise.
	* @details
	*   Creates a Voice instance.
	*/
	[DllImport(LIBRARY_NAME)]
	public static extern int ailiaVoiceCreate(ref IntPtr net, int env_id, int num_thread, int memory_mode, int flags, AILIAVoiceApiCallback callback, int version);

	/**
	* \~japanese
	* @brief GPT-SoVITS V2 Pro / Qwen3-TTS（0.6B、1.7B）の ONNX モデルの量子化モードを設定します。
	* @param net インスタンス
	* @param mode AILIA_VOICE_QUANTIZATION_NONE（既定値）または AILIA_VOICE_QUANTIZATION_INT8
	* @return 成功時は AILIA_VOICE_STATUS_SUCCESS。INT8 を利用できない環境では AILIA_VOICE_STATUS_UNIMPLEMENTED。
	* @details
	*   ailiaVoiceCreate の後、モデルを開く前に呼び出します。INT8 では AILIA_ENVIRONMENT_ID_AUTO で
	*   利用可能なアクセラレータと CPU を併用し、CPU 環境を指定した場合は CPU のみを使用します。
	*
	* \~english
	* @brief Set the quantization mode for GPT-SoVITS V2 Pro / Qwen3-TTS (0.6B and 1.7B) ONNX models.
	* @param net Instance
	* @param mode AILIA_VOICE_QUANTIZATION_NONE (default) or AILIA_VOICE_QUANTIZATION_INT8
	* @return AILIA_VOICE_STATUS_SUCCESS on success or AILIA_VOICE_STATUS_UNIMPLEMENTED if INT8 is unavailable.
	* @details
	*   Call after ailiaVoiceCreate and before opening a model. With INT8, AILIA_ENVIRONMENT_ID_AUTO
	*   uses available accelerators alongside the CPU. Selecting the CPU environment disables acceleration.
	*/
	[DllImport(LIBRARY_NAME)]
	public static extern int ailiaVoiceSetQuantizationMode(IntPtr net, int mode);

	/**
	* \~japanese
	* @brief ユーザ辞書を指定します。
	* @param net ネットワークオブジェクトポインタ
	* @param dictionary_path ユーザ辞書ファイルのパス名
	* @param dictionary_type AILIA_VOICE_DICTIONARY_TYPE_*
	* @return
	*   成功した場合は \ref AILIA_VOICE_STATUS_SUCCESS 、そうでなければエラーコードを返す。
	* @details
	*   ailiaVoiceOpenDictionaryFileの前に呼び出す必要があります。
	*
	* \~english
	* @brief Set user dictionary into a network instance.
	* @param net A network instance pointer
	* @param dictionary_path The path name to the user dictionary file
	* @param dictionary_type AILIA_VOICE_DICTIONARY_TYPE_*
	* @return
	*   If this function is successful, it returns  \ref AILIA_VOICE_STATUS_SUCCESS , or an error code otherwise.
	* @details
	*   You need to call before ailiaVoiceOpenDictionaryFile.
	*/
#if (UNITY_STANDALONE_WIN || UNITY_EDITOR_WIN)
	[DllImport(LIBRARY_NAME, EntryPoint = "ailiaVoiceSetUserDictionaryFileW", CharSet=CharSet.Unicode)]
	public static extern int ailiaVoiceSetUserDictionaryFile(IntPtr net, string dictionary_path, int dictionary_type);
#else
	[DllImport(LIBRARY_NAME, EntryPoint = "ailiaVoiceSetUserDictionaryFileA", CharSet=CharSet.Ansi)]
	public static extern int ailiaVoiceSetUserDictionaryFile(IntPtr net, string dictionary_path, int dictionary_type);
#endif

	/**
	* \~japanese
	* @brief 辞書を指定します。
	* @param net ネットワークオブジェクトポインタ
	* @param dictionary_path 辞書フォルダのパス名
	* @param dictionary_type AILIA_VOICE_DICTIONARY_TYPE_*
	* @return
	*   成功した場合は \ref AILIA_VOICE_STATUS_SUCCESS 、そうでなければエラーコードを返す。
	* @details
	*   中国語を使用する場合、GPT-SoVITS V1では \ref AILIA_VOICE_DICTIONARY_TYPE_G2P_CN のみ必要です。
	*   GPT-SoVITS V2およびV3では \ref AILIA_VOICE_DICTIONARY_TYPE_G2P_CN と
	*   \ref AILIA_VOICE_DICTIONARY_TYPE_G2PW の両方が必要です。
	*   G2PWを使用する場合、先にG2P_CNを読み込んでください。
	*
	* \~english
	* @brief Set dictionary into a network instance.
	* @param net A network instance pointer
	* @param dictionary_path The path name to the dictionary folder
	* @param dictionary_type AILIA_VOICE_DICTIONARY_TYPE_*
	* @return
	*   If this function is successful, it returns  \ref AILIA_VOICE_STATUS_SUCCESS , or an error code otherwise.
	* @details
	*   For Chinese, GPT-SoVITS V1 requires only \ref AILIA_VOICE_DICTIONARY_TYPE_G2P_CN .
	*   GPT-SoVITS V2 and V3 require both \ref AILIA_VOICE_DICTIONARY_TYPE_G2P_CN and
	*   \ref AILIA_VOICE_DICTIONARY_TYPE_G2PW .
	*   When using G2PW, load G2P_CN first.
	*/
#if (UNITY_STANDALONE_WIN || UNITY_EDITOR_WIN)
	[DllImport(LIBRARY_NAME, EntryPoint = "ailiaVoiceOpenDictionaryFileW", CharSet=CharSet.Unicode)]
	public static extern int ailiaVoiceOpenDictionaryFile(IntPtr net, string dictionary_path, int dictionary_type);
#else
	[DllImport(LIBRARY_NAME, EntryPoint = "ailiaVoiceOpenDictionaryFileA", CharSet=CharSet.Ansi)]
	public static extern int ailiaVoiceOpenDictionaryFile(IntPtr net, string dictionary_path, int dictionary_type);
#endif

	/**
	* \~japanese
	* @brief モデルを指定します。
	* @param net ネットワークオブジェクトポインタ
	* @param encoder onnxファイルのパス名
	* @param decoder1 onnxファイルのパス名
	* @param decoder2 onnxファイルのパス名
	* @param wave onnxファイルのパス名
	* @param ssl onnxファイルのパス名
	* @param model_type AILIA_VOICE_MODEL_TYPE_*
	* @param cleaner_type AILIA_VOICE_CLEANER_TYPE_*
	* @return
	*   成功した場合は \ref AILIA_VOICE_STATUS_SUCCESS 、そうでなければエラーコードを返す。
	* @details
	*   この関数は非推奨です。代わりにailiaVoiceOpenTacotron2ModelFile、ailiaVoiceOpenGPTSoVITSV1ModelFile、
	*   ailiaVoiceOpenGPTSoVITSV2ModelFileを使用してください。
	*
	* \~english
	* @brief Set models into a network instance.
	* @param net A network instance pointer
	* @param encoder The path name to the onnx file
	* @param decoder1 The path name to the onnx file
	* @param decoder2 The path name to the onnx file
	* @param wave The path name to the onnx file
	* @param ssl The path name to the onnx file
	* @param model_type AILIA_VOICE_MODEL_TYPE_*
	* @param cleaner_type AILIA_VOICE_CLEANER_TYPE_*
	* @return
	*   If this function is successful, it returns  \ref AILIA_VOICE_STATUS_SUCCESS , or an error code otherwise.
	* @details
	*   This function is deprecated. Use ailiaVoiceOpenTacotron2ModelFile, ailiaVoiceOpenGPTSoVITSV1ModelFile,
	*   ailiaVoiceOpenGPTSoVITSV2ModelFile instead.
	*/

#if (UNITY_STANDALONE_WIN || UNITY_EDITOR_WIN)
	[DllImport(LIBRARY_NAME, EntryPoint = "ailiaVoiceOpenModelFileW", CharSet=CharSet.Unicode)]
	public static extern int ailiaVoiceOpenModelFile(IntPtr net, string encoder, string decoder1, string decoder2, string wave, string ssl, int model_type, int cleaner_type);
#else
	[DllImport(LIBRARY_NAME, EntryPoint = "ailiaVoiceOpenModelFileA", CharSet=CharSet.Ansi)]
	public static extern int ailiaVoiceOpenModelFile(IntPtr net, string encoder, string decoder1, string decoder2, string wave, string ssl, int model_type, int cleaner_type);
#endif

	/**
	* \~japanese
	* @brief Tacotron2向けのモデルを指定します。
	* @param net ネットワークオブジェクトポインタ
	* @param encoder onnxファイルのパス名 (encoder.onnx)
	* @param decoder1 onnxファイルのパス名 (decoder_iter.onnx)
	* @param decoder2 onnxファイルのパス名 (postnet.onnx)
	* @param wave onnxファイルのパス名 (waveglow.onnx)
	* @param cleaner_type AILIA_VOICE_CLEANER_TYPE_*
	* @return
	*   成功した場合は \ref AILIA_VOICE_STATUS_SUCCESS 、そうでなければエラーコードを返す。
	*
	* \~english
	* @brief Set Tacotron2 models into a network instance.
	* @param net A network instance pointer
	* @param encoder The path name to the onnx file (encoder.onnx)
	* @param decoder1 The path name to the onnx file (decoder_iter.onnx)
	* @param decoder2 The path name to the onnx file (postnet.onnx)
	* @param wave The path name to the onnx file (waveglow.onnx)
	* @param cleaner_type AILIA_VOICE_CLEANER_TYPE_*
	* @return
	*   If this function is successful, it returns  \ref AILIA_VOICE_STATUS_SUCCESS , or an error code otherwise.
	*/
#if (UNITY_STANDALONE_WIN || UNITY_EDITOR_WIN)
	[DllImport(LIBRARY_NAME, EntryPoint = "ailiaVoiceOpenTacotron2ModelFileW", CharSet=CharSet.Unicode)]
	public static extern int ailiaVoiceOpenTacotron2ModelFile(IntPtr net, string encoder, string decoder1, string decoder2, string wave, int cleaner_type);
#else
	[DllImport(LIBRARY_NAME, EntryPoint = "ailiaVoiceOpenTacotron2ModelFileA", CharSet=CharSet.Ansi)]
	public static extern int ailiaVoiceOpenTacotron2ModelFile(IntPtr net, string encoder, string decoder1, string decoder2, string wave, int cleaner_type);
#endif

	/**
	* \~japanese
	* @brief GPT-SoVITS V1向けのモデルを指定します。
	* @param net ネットワークオブジェクトポインタ
	* @param encoder onnxファイルのパス名 (t2s_encoder.onnx)
	* @param decoder1 onnxファイルのパス名 (t2s_fsdec.onnx)
	* @param decoder2 onnxファイルのパス名 (t2s_sdec.onnx)
	* @param wave onnxファイルのパス名 (vits.onnx)
	* @param ssl onnxファイルのパス名 (cnhubert.onnx)
	* @return
	*   成功した場合は \ref AILIA_VOICE_STATUS_SUCCESS 、そうでなければエラーコードを返す。
	*
	* \~english
	* @brief Set GPT-SoVITS V1 models into a network instance.
	* @param net A network instance pointer
	* @param encoder The path name to the onnx file (t2s_encoder.onnx)
	* @param decoder1 The path name to the onnx file (t2s_fsdec.onnx)
	* @param decoder2 The path name to the onnx file (t2s_sdec.onnx)
	* @param wave The path name to the onnx file (vits.onnx)
	* @param ssl The path name to the onnx file (cnhubert.onnx)
	* @return
	*   If this function is successful, it returns  \ref AILIA_VOICE_STATUS_SUCCESS , or an error code otherwise.
	*/
#if (UNITY_STANDALONE_WIN || UNITY_EDITOR_WIN)
	[DllImport(LIBRARY_NAME, EntryPoint = "ailiaVoiceOpenGPTSoVITSV1ModelFileW", CharSet=CharSet.Unicode)]
	public static extern int ailiaVoiceOpenGPTSoVITSV1ModelFile(IntPtr net, string encoder, string decoder1, string decoder2, string wave, string ssl);
#else
	[DllImport(LIBRARY_NAME, EntryPoint = "ailiaVoiceOpenGPTSoVITSV1ModelFileA", CharSet=CharSet.Ansi)]
	public static extern int ailiaVoiceOpenGPTSoVITSV1ModelFile(IntPtr net, string encoder, string decoder1, string decoder2, string wave, string ssl);
#endif

	/**
	* \~japanese
	* @brief GPT-SoVITS V2向けのモデルを指定します。
	* @param net ネットワークオブジェクトポインタ
	* @param encoder onnxファイルのパス名 (t2s_encoder.onnx)
	* @param decoder1 onnxファイルのパス名 (t2s_fsdec.onnx)
	* @param decoder2 onnxファイルのパス名 (t2s_sdec.onnx)
	* @param wave onnxファイルのパス名 (vits.onnx)
	* @param ssl onnxファイルのパス名 (cnhubert.onnx)
	* @param chinese_bert onnxファイルのパス名 (chinese-roberta.onnx)(nullの場合はBERTを使用しない)
	* @param vocab vocab.txtのパス名(nullの場合はBERTを使用しない)
	* @return
	*   成功した場合は \ref AILIA_VOICE_STATUS_SUCCESS 、そうでなければエラーコードを返す。
	*
	* \~english
	* @brief Set GPT-SoVITS V2 models into a network instance.
	* @param net A network instance pointer
	* @param encoder The path name to the onnx file (t2s_encoder.onnx)
	* @param decoder1 The path name to the onnx file (t2s_fsdec.onnx)
	* @param decoder2 The path name to the onnx file (t2s_sdec.onnx)
	* @param wave The path name to the onnx file (vits.onnx)
	* @param ssl The path name to the onnx file (cnhubert.onnx)
	* @param chinese_bert The path name to the onnx file (chinese-roberta.onnx) (null to disable BERT)
	* @param vocab The path name to the vocab file (vocab.txt) (null to disable BERT)
	* @return
	*   If this function is successful, it returns  \ref AILIA_VOICE_STATUS_SUCCESS , or an error code otherwise.
	*/
#if (UNITY_STANDALONE_WIN || UNITY_EDITOR_WIN)
	[DllImport(LIBRARY_NAME, EntryPoint = "ailiaVoiceOpenGPTSoVITSV2ModelFileW", CharSet=CharSet.Unicode)]
	public static extern int ailiaVoiceOpenGPTSoVITSV2ModelFile(IntPtr net, string encoder, string decoder1, string decoder2, string wave, string ssl, string chinese_bert, string vocab);
#else
	[DllImport(LIBRARY_NAME, EntryPoint = "ailiaVoiceOpenGPTSoVITSV2ModelFileA", CharSet=CharSet.Ansi)]
	public static extern int ailiaVoiceOpenGPTSoVITSV2ModelFile(IntPtr net, string encoder, string decoder1, string decoder2, string wave, string ssl, string chinese_bert, string vocab);
#endif

	/**
	* \~japanese
	* @brief GPT-SoVITS V3向けのモデルを指定します。
	* @param net ネットワークオブジェクトポインタ
	* @param encoder onnxファイルのパス名 (t2s_encoder.onnx)
	* @param decoder1 onnxファイルのパス名 (t2s_fsdec.onnx)
	* @param decoder2 onnxファイルのパス名 (t2s_sdec.onnx)
	* @param ssl onnxファイルのパス名 (cnhubert.onnx)
	* @param vq onnxファイルのパス名 (vq_model.onnx)
	* @param cfm onnxファイルのパス名 (vq_cfm.onnx)
	* @param bigvgan onnxファイルのパス名 (bigvgan_model.onnx)
	* @param chinese_bert onnxファイルのパス名 (chinese-roberta.onnx)(nullの場合はBERTを使用しない)
	* @param vocab vocab.txtのパス名(nullの場合はBERTを使用しない)
	* @return
	*   成功した場合は \ref AILIA_VOICE_STATUS_SUCCESS 、そうでなければエラーコードを返す。
	*
	* \~english
	* @brief Set GPT-SoVITS V3 models into a network instance.
	* @param net A network instance pointer
	* @param encoder The path name to the onnx file (t2s_encoder.onnx)
	* @param decoder1 The path name to the onnx file (t2s_fsdec.onnx)
	* @param decoder2 The path name to the onnx file (t2s_sdec.onnx)
	* @param ssl The path name to the onnx file (cnhubert.onnx)
	* @param vq The path name to the onnx file (vq_model.onnx)
	* @param cfm The path name to the onnx file (vq_cfm.onnx)
	* @param bigvgan The path name to the onnx file (bigvgan_model.onnx)
	* @param chinese_bert The path name to the onnx file (chinese-roberta.onnx) (null to disable BERT)
	* @param vocab The path name to the vocab file (vocab.txt) (null to disable BERT)
	* @return
	*   If this function is successful, it returns  \ref AILIA_VOICE_STATUS_SUCCESS , or an error code otherwise.
	*/
#if (UNITY_STANDALONE_WIN || UNITY_EDITOR_WIN)
	[DllImport(LIBRARY_NAME, EntryPoint = "ailiaVoiceOpenGPTSoVITSV3ModelFileW", CharSet=CharSet.Unicode)]
	public static extern int ailiaVoiceOpenGPTSoVITSV3ModelFile(IntPtr net, string encoder, string decoder1, string decoder2, string ssl, string vq, string cfm, string bigvgan, string chinese_bert, string vocab);
#else
	[DllImport(LIBRARY_NAME, EntryPoint = "ailiaVoiceOpenGPTSoVITSV3ModelFileA", CharSet=CharSet.Ansi)]
	public static extern int ailiaVoiceOpenGPTSoVITSV3ModelFile(IntPtr net, string encoder, string decoder1, string decoder2, string ssl, string vq, string cfm, string bigvgan, string chinese_bert, string vocab);
#endif

	/**
	* \~japanese
	* @brief GPT-SoVITS V2 Pro向けのモデルを指定します。
	* ONNXでリファレンスデータを作成・復元するには、vits に vits_ge.onnx を指定します。
	* QNNまたはNeuronで合成する場合は、decoder1 にモデルファイルを指定し、decoder2 と vits を null にします。
	* 作成専用の場合は decoder1 と decoder2 を null にし、QNNまたはNeuronでは vits に指定します。
	* 保存したデータから合成する場合は ssl と sv を null にできます。
	* @param net ネットワークオブジェクトポインタ
	* @param encoder onnxファイルのパス名 (t2s_encoder.onnx)
	* @param decoder1 モデルのパス名 (t2s_fsdec.onnx、.qnn または .neuron)
	* @param decoder2 逐次デコーダーのパス名（QNNまたはNeuronでは null）
	* @param ssl onnxファイルのパス名 (cnhubert.onnx)
	* @param vits ONNXでは通常の合成に vits.onnx、リファレンスデータの作成・復元には vits_ge.onnx を指定します。
	*    QNNまたはNeuronでは、作成専用の場合はモデルファイル（.qnn または .neuron）のパス、合成時は null を指定します。
	* @param sv onnxファイルのパス名 (sv.onnx)
	* @param chinese_bert onnxファイルのパス名 (chinese-roberta.onnx)(nullの場合はBERTを使用しない)
	* @param vocab vocab.txtのパス名(nullの場合はBERTを使用しない)
	* @return
	*   成功した場合は \ref AILIA_VOICE_STATUS_SUCCESS 、そうでなければエラーコードを返す。
	*
	* \~english
	* @brief Set GPT-SoVITS V2 Pro models into a network instance.
	* ONNX requires vits_ge.onnx for both reference data export and restore.
	* For QNN or Neuron synthesis, pass the package as decoder1 and null for decoder2 and vits.
	* For export only, pass null for both decoders. For QNN or Neuron, pass the model file as vits.
	* To synthesize from saved data, you can pass null for both ssl and sv.
	* @param net A network instance pointer
	* @param encoder The path name to the onnx file (t2s_encoder.onnx)
	* @param decoder1 Model path (t2s_fsdec.onnx, .qnn or .neuron)
	* @param decoder2 Step decoder path, or null for a .qnn or .neuron package
	* @param ssl The path name to the onnx file (cnhubert.onnx)
	* @param vits For ONNX, use vits.onnx for ordinary synthesis. Reference data export and restore require vits_ge.onnx.
	*    For QNN or Neuron, pass the .qnn or .neuron file for export only and null for synthesis.
	* @param sv The path name to the onnx file (sv.onnx)
	* @param chinese_bert The path name to the onnx file (chinese-roberta.onnx) (null to disable BERT)
	* @param vocab The path name to the vocab file (vocab.txt) (null to disable BERT)
	* @return
	*   If this function is successful, it returns  \ref AILIA_VOICE_STATUS_SUCCESS , or an error code otherwise.
	*/
#if (UNITY_STANDALONE_WIN || UNITY_EDITOR_WIN)
	[DllImport(LIBRARY_NAME, EntryPoint = "ailiaVoiceOpenGPTSoVITSV2ProModelFileW", CharSet=CharSet.Unicode)]
	public static extern int ailiaVoiceOpenGPTSoVITSV2ProModelFile(IntPtr net, string encoder, string decoder1, string decoder2, string ssl, string vits, string sv, string chinese_bert, string vocab);
#else
	[DllImport(LIBRARY_NAME, EntryPoint = "ailiaVoiceOpenGPTSoVITSV2ProModelFileA", CharSet=CharSet.Ansi)]
	public static extern int ailiaVoiceOpenGPTSoVITSV2ProModelFile(IntPtr net, string encoder, string decoder1, string decoder2, string ssl, string vits, string sv, string chinese_bert, string vocab);
#endif

	/**
	* \~japanese
	* @brief Qwen3-TTS向けのモデルを指定します。
	* @param net ネットワークオブジェクトポインタ
	* @param encoder onnxファイルのパス名 (qwen3_tts_encoder_*.onnx)
	* @param prompt onnxファイルのパス名 (qwen3_tts_prompt_*.onnx)
	* @param codec_embedding onnxファイルのパス名 (qwen3_tts_codec_embedding_*.onnx)
	* @param talker Talkerのパス名 (ONNX: qwen3_tts_talker_*_static_fp16.onnx、
	*   Core ML: qwen3_tts_talker_*_0.mlmodelc)
	* @param talker_1 Core MLのTalkerの後半のパス名 (qwen3_tts_talker_*_1.mlmodelc、ONNXのTalkerの場合はnull)
	*
	* @param code_predictor onnxファイルのパス名 (qwen3_tts_code_predictor_*.onnx)
	* @param decoder onnxファイルのパス名 (qwen3_tts_decoder_window_*.onnx)
	* @param vocab vocab.jsonのパス名
	* @param merges merges.txtのパス名
	* @return
	*   成功した場合は \ref AILIA_VOICE_STATUS_SUCCESS 、そうでなければエラーコードを返す。
	* @details
	*   ailia SDK 1.7.0以降が必要です。
	*   decoderに .qnn または .neuronを指定し、prompt、codec_embedding、talker、talker_1、code_predictorはnullにします。
	*   .mlmodelcディレクトリを指定したモデルは、macOS 15以降とiOS 18以降でCore MLを使用します。
	*   他のプラットフォームでは \ref AILIA_VOICE_STATUS_UNIMPLEMENTED を返します。
	*   Core MLのTalkerは2つに分割されているため、talkerに_0.mlmodelc、talker_1に_1.mlmodelcを指定します。
	*   ONNX、Neuron Adapter または QNNではtalker_1にnullを指定します。組み合わせが正しくない場合は \ref AILIA_VOICE_STATUS_INVALID_ARGUMENT を
	*   返します。
	*   ONNXとCore MLはモデルごとに混在できます。リファレンス音声のEncoderはONNXを使用してください。
	*   Core MLのモデルは初回に開くときにOSが端末向けにコンパイルするため、1分程度かかります。2回目以降はOSの
	*   キャッシュを使用します。UIスレッド以外から呼び出してください。
	*   ailiaVoiceInferenceで1回に合成できる長さは、モデルの最大長(ailiaVoiceSetMaxNewTokensを参照)に制限されます。
	*   Qwen3-TTSはテキストのトークン化にailia Tokenizerを使用するため、ailiaVoiceCreate() のコールバックに
	*   ailiaTokenizer系のAPIを設定する必要があります。設定されていない場合は \ref AILIA_VOICE_STATUS_INVALID_STATE を
	*   返します。
	*
	* \~english
	* @brief Set Qwen3-TTS models into a network instance.
	* @param net A network instance pointer
	* @param encoder The path name to the onnx file (qwen3_tts_encoder_*.onnx)
	* @param prompt The path name to the onnx file (qwen3_tts_prompt_*.onnx)
	* @param codec_embedding The path name to the onnx file (qwen3_tts_codec_embedding_*.onnx)
	* @param talker The path name to the Talker (ONNX: qwen3_tts_talker_*_static_fp16.onnx,
	*   Core ML: qwen3_tts_talker_*_0.mlmodelc)
	* @param talker_1 The path name to the second part of the Core ML Talker (qwen3_tts_talker_*_1.mlmodelc), or null
	*   for the ONNX Talker
	* @param code_predictor The path name to the onnx file (qwen3_tts_code_predictor_*.onnx)
	* @param decoder The path name to the onnx file (qwen3_tts_decoder_window_*.onnx)
	* @param vocab The path name to the vocab file (vocab.json)
	* @param merges The path name to the merge file (merges.txt)
	* @return
	*   If this function is successful, it returns  \ref AILIA_VOICE_STATUS_SUCCESS , or an error code otherwise.
	* @details
	*   Qwen3-TTS requires ailia SDK 1.7.0 or later.
	*   Pass one .qnn or .neuron as decoder and null for prompt, codec_embedding, talker, talker_1 and code_predictor.
	*   A model given as a .mlmodelc directory uses Core ML on macOS 15+ and iOS 18+.
	*   Other platforms return \ref AILIA_VOICE_STATUS_UNIMPLEMENTED .
	*   The Core ML Talker is split in two: pass _0.mlmodelc as talker and _1.mlmodelc as talker_1.
	*   Pass null as talker_1 for ONNX, Neuron Adapter or QNN. Other combinations return \ref AILIA_VOICE_STATUS_INVALID_ARGUMENT .
	*   ONNX and Core ML can be mixed per model. Use ONNX for the encoder of the reference audio.
	*   The OS compiles Core ML models for the device the first time they are opened, which takes about a minute. Later
	*   opens use the OS cache. Call this function on a thread other than the UI thread.
	*   The length one ailiaVoiceInference synthesizes is limited by the model's maximum length (see
	*   ailiaVoiceSetMaxNewTokens).
	*   Qwen3-TTS uses ailia Tokenizer to tokenize the text, so the ailiaTokenizer APIs must be set in the callback given
	*   to ailiaVoiceCreate() . Otherwise \ref AILIA_VOICE_STATUS_INVALID_STATE is returned.
	*/
#if (UNITY_STANDALONE_WIN || UNITY_EDITOR_WIN)
	[DllImport(LIBRARY_NAME, EntryPoint = "ailiaVoiceOpenQwen3TTSModelFileW", CharSet=CharSet.Unicode)]
	public static extern int ailiaVoiceOpenQwen3TTSModelFile(IntPtr net, string encoder, string prompt, string codec_embedding, string talker, string talker_1, string code_predictor, string decoder, string vocab, string merges);
#else
	[DllImport(LIBRARY_NAME, EntryPoint = "ailiaVoiceOpenQwen3TTSModelFileA", CharSet=CharSet.Ansi)]
	public static extern int ailiaVoiceOpenQwen3TTSModelFile(IntPtr net, string encoder, string prompt, string codec_embedding, string talker, string talker_1, string code_predictor, string decoder, string vocab, string merges);
#endif

	/**
	* \~japanese
	* @brief モデルを開く前にMediaTekのSoC名を取得し、検出できない場合はQNNに問い合わせます。
	* \~english
	* @brief Detects the MediaTek SoC before model open, falling back to QNN.
	* @param model_name Receives a library-owned string on success or NULL on failure.
	*/
	[DllImport(LIBRARY_NAME)]
	public static extern int ailiaVoiceGetModelName(out IntPtr model_name);

	/**
	* \~japanese
	* @brief モデル読込前にQNN Graph Switchingを設定します。
	* @param net ボイスオブジェクトポインタ
	* @param enabled 0で無効、1で有効
	* \~english
	* @brief Configures QNN graph switching before opening a model.
	* @param net The voice instance
	* @param enabled 0 to disable, 1 to enable
	*/
	[DllImport(LIBRARY_NAME)]
	public static extern int ailiaVoiceSetQNNGraphSwitching(IntPtr net, uint enabled);

	/**
	* \~japanese
	* @brief GPT-SoVITS V3のCFMサンプリングステップ数を設定します。
	* @param net ボイスオブジェクトポインタ
	* @param steps CFMのEuler ODEステップ数(既定4)
	* @return
	*   成功した場合は \ref AILIA_VOICE_STATUS_SUCCESS 、そうでなければエラーコードを返す。
	*
	* \~english
	* @brief Set the number of CFM sampling steps for GPT-SoVITS V3.
	* @param net A Voice instance pointer
	* @param steps Number of Euler ODE steps for CFM (default 4)
	* @return
	*   If this function is successful, it returns  \ref AILIA_VOICE_STATUS_SUCCESS , or an error code otherwise.
	*/
	[DllImport(LIBRARY_NAME)]
	public static extern int ailiaVoiceSetSampleSteps(IntPtr net, int steps);

	/**
	* \~japanese
	* @brief 音声合成の速度を設定します。
	* @param net ボイスオブジェクトポインタ
	* @param speed 速度(既定1.0、0より大きい値)
	* @return
	*   成功した場合は \ref AILIA_VOICE_STATUS_SUCCESS 、そうでなければエラーコードを返す。
	* @details
	*   GPT-SoVITS V2およびV3で使用できます。V1では無効です。
	*
	* \~english
	* @brief Set the speech speed for synthesis.
	* @param net A Voice instance pointer
	* @param speed Speed value (default 1.0, must be greater than 0)
	* @return
	*   If this function is successful, it returns  \ref AILIA_VOICE_STATUS_SUCCESS , or an error code otherwise.
	* @details
	*   Supported by GPT-SoVITS V2 and V3. Not effective for V1.
	*/
	[DllImport(LIBRARY_NAME)]
	public static extern int ailiaVoiceSetSpeed(IntPtr net, float speed);

	/**
	* \~japanese
	* @brief 音声合成のサンプリングのパラメータ(temperature、top_k、top_p、repetition_penalty)をまとめて設定します。
	* @param net ボイスオブジェクトポインタ
	* @param temperature 温度(0より大きい値、負の値でモデルの既定値)
	* @param top_k 確率の高い順に選ぶトークンの数(1以上、負の値でモデルの既定値)
	* @param top_p 確率の高い順に選ぶトークンの累積確率(0より大きく1以下、1で無効、負の値でモデルの既定値)
	* @param repetition_penalty 生成済みのトークンのスコアを割る係数(0より大きい値、1で無効、負の値でモデルの既定値)
	* @return
	*   成功した場合は \ref AILIA_VOICE_STATUS_SUCCESS 、そうでなければエラーコードを返す。
	* @details
	*   値が範囲外の場合は \ref AILIA_VOICE_STATUS_INVALID_ARGUMENT を返します。モデルの既定値に戻すには負の値を指定して
	*   ください。
	*   設定はモデルを開き直しても保持されます。次のailiaVoiceInferenceから使用します。ストリーミングでは、次に
	*   生成を始める文章から使用します。
	*
	*   各モデルでの用途と既定値は次のとおりです。
	*   - Qwen3-TTS:Talker(コードの1段目)のサンプリングに使用します。既定値はtemperature 0.9、top_k 50、top_p 1.0、
	*     repetition_penalty 1.5です。repetition_penaltyは、その文章で直近に生成した64個のトークンに適用します。
	*     Code Predictor(コードの2〜16段目)はtemperature 0.9、top_k 50で固定です。文章の終わり(EOS)が最も確率の高い
	*     トークンの場合は、サンプリングによらず文章を終えます。
	*   - GPT-SoVITS(V1、V2、V3、V2 Pro):T2Sモデルの意味トークンのサンプリングに使用します。既定値は
	*     temperature 1.0、top_p 1.0、repetition_penalty 1.35、top_kはV1とV2が5、V3とV2 Proが15です。
	*   - Tacotron2:サンプリングを行わないため使用しません。
	*
	* \~english
	* @brief Set the sampling parameters of speech synthesis (temperature, top_k, top_p, repetition_penalty) at once.
	* @param net A Voice instance pointer
	* @param temperature Temperature (greater than 0; a negative value uses the model's default)
	* @param top_k The number of the most likely tokens to sample from (1 or more; a negative value uses the model's
	*   default)
	* @param top_p The cumulative probability of the most likely tokens to sample from (greater than 0 and at most 1;
	*   1 disables it; a negative value uses the model's default)
	* @param repetition_penalty Divisor of the scores of tokens already generated (greater than 0; 1 disables it;
	*   a negative value uses the model's default)
	* @return
	*   If this function is successful, it returns  \ref AILIA_VOICE_STATUS_SUCCESS , or an error code otherwise.
	* @details
	*   \ref AILIA_VOICE_STATUS_INVALID_ARGUMENT is returned for a value out of range. Pass a negative value to go back to the
	*   model's default.
	*   The setting is kept when a model is opened again. It applies from the next ailiaVoiceInference, and in streaming
	*   from the next sentence that starts generating.
	*
	*   How each model uses it, and its defaults:
	*   - Qwen3-TTS: the sampling of the Talker (the first code group). The defaults are temperature 0.9, top_k 50,
	*     top_p 1.0 and repetition_penalty 1.5. repetition_penalty applies to the last 64 tokens generated in the
	*     sentence. The Code Predictor (code groups 2 to 16) is fixed at temperature 0.9 and top_k 50. When the end of
	*     the sentence (EOS) is the most likely token, the sentence ends regardless of sampling.
	*   - GPT-SoVITS (V1, V2, V3, V2 Pro): the sampling of semantic tokens in the T2S model. The defaults are
	*     temperature 1.0, top_p 1.0, repetition_penalty 1.35, and top_k 5 for V1 and V2, 15 for V3 and V2 Pro.
	*   - Tacotron2: not used, as it does not sample.
	*/
	[DllImport(LIBRARY_NAME)]
	public static extern int ailiaVoiceSetSamplingParameters(IntPtr net, float temperature, int top_k, float top_p, float repetition_penalty);

	/**
	* \~japanese
	* @brief 音声合成の乱数のシードを設定します。
	* @param net ボイスオブジェクトポインタ
	* @param seed シード(0以上、既定は0)
	* @return
	*   成功した場合は \ref AILIA_VOICE_STATUS_SUCCESS 、そうでなければエラーコードを返す。
	* @details
	*   負の値を指定すると \ref AILIA_VOICE_STATUS_INVALID_ARGUMENT を返します。
	*   Qwen3-TTSでは、次のailiaVoiceInference呼び出しから、生成ごとに指定したシードで乱数を初期化します。
	*   ストリーミングでは次の文章から設定を適用し、文章ごとに乱数を初期化します。
	*   設定はモデルを開き直しても保持されます。
	*
	*   EOSに達せず生成し直す場合は、指定したシードと再試行回数から新しいシードを計算します。
	*   同じ入力と設定で再度生成すると、再試行時のシードも同じになります。
	*   詳細は \ref AILIA_VOICE_STATUS_EOS_NOT_REACHED を参照してください。
	*
	*   各モデルでの用途は次のとおりです。
	*   - Qwen3-TTS:TalkerとCode Predictorのサンプリングに使用します。
	*   - GPT-SoVITS(V1、V2、V3、V2 Pro):使用しません。
	*   - Tacotron2:使用しません。
	*
	* \~english
	* @brief Set the seed of the random numbers of speech synthesis.
	* @param net A Voice instance pointer
	* @param seed Seed (0 or more, 0 by default)
	* @return
	*   If this function is successful, it returns  \ref AILIA_VOICE_STATUS_SUCCESS , or an error code otherwise.
	* @details
	*   \ref AILIA_VOICE_STATUS_INVALID_ARGUMENT is returned for a negative seed.
	*   Qwen3-TTS uses the specified seed at the start of each generation, beginning with the next
	*   ailiaVoiceInference call. In streaming mode, it resets the seed for each sentence, starting with
	*   the next sentence. The setting persists when the model is reopened.
	*
	*   If generation does not reach EOS, each retry uses a seed derived from the specified seed and
	*   the retry number. Repeating the same input and settings reproduces the sequence of retry seeds.
	*   See \ref AILIA_VOICE_STATUS_EOS_NOT_REACHED for details.
	*
	*   How each model uses the seed:
	*   - Qwen3-TTS: sampling for the Talker and Code Predictor.
	*   - GPT-SoVITS (V1, V2, V3, V2 Pro): not used.
	*   - Tacotron2: not used.
	*/
	[DllImport(LIBRARY_NAME)]
	public static extern int ailiaVoiceSetSeed(IntPtr net, int seed);

	/**
	* \~japanese
	* @brief 1回の生成で生成する音声フレーム数の上限を設定します。
	* @param net ボイスオブジェクトポインタ
	* @param max_new_tokens 音声フレーム数の上限(0でテキストの長さから自動で決める(既定)、-1でモデルの最大長、
	*   1以上でそのフレーム数)
	* @return
	*   成功した場合は \ref AILIA_VOICE_STATUS_SUCCESS 、そうでなければエラーコードを返す。
	* @details
	*   Qwen3-TTSで使用します。GPT-SoVITSとTacotron2では使用しません。-2以下の場合は
	*   \ref AILIA_VOICE_STATUS_INVALID_ARGUMENT を返します。
	*   1フレームは0.08秒(12.5フレームで1秒)です。上限に達した場合は \ref AILIA_VOICE_STATUS_EOS_NOT_REACHED を
	*   参照してください。
	*   - 0(既定):テキストのトークン数の12倍と192フレーム(約15秒)のうち多い方で、テキストの長さに応じた上限です。
	*   - -1:モデルの最大長(ONNXは512フレーム、Core MLは1024フレームで、リファレンス音声のプロンプトの分を含みます)まで
	*     生成します。
	*   - 1以上:そのフレーム数で打ち切ります。テキストを読み終える前でも打ち切ります。ストリーミングでは、
	*     ailiaVoiceStreamingFlushの前もそのフレーム数を超えて生成しません。
	*   どの設定でも、モデルの最大長で文章を終えます。
	*   ailiaVoiceInferenceでは入力したテキスト全体に、ストリーミングでは自動で区切った文章ごとに適用します。
	*   設定はモデルを開き直しても保持されます。次のailiaVoiceInferenceから使用します。ストリーミングでは、次に
	*   生成を始める文章から使用します。
	*
	* \~english
	* @brief Set the limit of the audio frames one generation generates.
	* @param net A Voice instance pointer
	* @param max_new_tokens The limit of the audio frames (0 sets it from the length of the text (the default), -1 is
	*   the model's maximum length, and 1 or more is the number of frames)
	* @return
	*   If this function is successful, it returns  \ref AILIA_VOICE_STATUS_SUCCESS , or an error code otherwise.
	* @details
	*   Used by Qwen3-TTS. GPT-SoVITS and Tacotron2 do not use it. \ref AILIA_VOICE_STATUS_INVALID_ARGUMENT is returned for -2
	*   or less.
	*   A frame is 0.08 s (12.5 frames per second). For a generation that reaches the limit, see
	*   \ref AILIA_VOICE_STATUS_EOS_NOT_REACHED .
	*   - 0 (default): the larger of 12 times the number of text tokens and 192 frames (about 15 s), a limit set from the
	*     length of the text.
	*   - -1: up to the model's maximum length (512 frames for ONNX, 1024 for Core ML, including the prompt of the
	*     reference audio).
	*   - 1 or more: it stops at that number of frames, even before the text has been read. In streaming, a sentence
	*     does not generate more frames before ailiaVoiceStreamingFlush either.
	*   With any setting, the sentence ends at the model's maximum length.
	*   It applies to the whole text of ailiaVoiceInference, and in streaming to each sentence split automatically.
	*   The setting is kept when a model is opened again. It applies from the next ailiaVoiceInference, and in streaming
	*   from the next sentence that starts generating.
	*/
	[DllImport(LIBRARY_NAME)]
	public static extern int ailiaVoiceSetMaxNewTokens(IntPtr net, int max_new_tokens);

	/**
	* \~japanese
	* @brief 文章の終わり(EOS)を生成しないまま生成の上限に達した生成を、生成し直す回数の上限を設定します。
	* @param net ボイスオブジェクトポインタ
	* @param max_retry_count 生成し直す回数の上限(0以上、既定は3、0で生成し直さない)
	* @return
	*   成功した場合は \ref AILIA_VOICE_STATUS_SUCCESS 、そうでなければエラーコードを返す。
	* @details
	*   Qwen3-TTSのailiaVoiceInferenceで使用します。GPT-SoVITSとTacotron2では使用しません。負の値の場合は
	*   \ref AILIA_VOICE_STATUS_INVALID_ARGUMENT を返します。
	*   最大で1+max_retry_count回生成し、生成し直すたびに、その文章の生成時間が追加でかかります。生成し直しの詳細と、
	*   ストリーミングでは生成し直さないことは \ref AILIA_VOICE_STATUS_EOS_NOT_REACHED を参照してください。
	*   設定はモデルを開き直しても保持されます。次のailiaVoiceInferenceから使用します。
	*
	* \~english
	* @brief Set how many times a generation that reached the generation limit without generating the end of the
	*   sentence (EOS) is run again at most.
	* @param net A Voice instance pointer
	* @param max_retry_count The most times to generate again (0 or more, 3 by default, 0 does not generate again)
	* @return
	*   If this function is successful, it returns  \ref AILIA_VOICE_STATUS_SUCCESS , or an error code otherwise.
	* @details
	*   Used by ailiaVoiceInference of Qwen3-TTS. GPT-SoVITS and Tacotron2 do not use it.
	*   \ref AILIA_VOICE_STATUS_INVALID_ARGUMENT is returned for a negative value.
	*   The text is generated up to 1+max_retry_count times, and each new attempt takes the generation time of the
	*   sentence again. See \ref AILIA_VOICE_STATUS_EOS_NOT_REACHED for how it generates again, and that streaming does
	*   not.
	*   The setting is kept when a model is opened again. It applies from the next ailiaVoiceInference.
	*/
	[DllImport(LIBRARY_NAME)]
	public static extern int ailiaVoiceSetMaxRetryCount(IntPtr net, int max_retry_count);

	/**
	* \~japanese
	* @brief 音声合成する言語を設定します。
	* @param net ボイスオブジェクトポインタ
	* @param language 言語コード(UTF8)
	* @return
	*   成功した場合は \ref AILIA_VOICE_STATUS_SUCCESS 、そうでなければエラーコードを返す。
	* @details
	*   Qwen3-TTSで使用します。GPT-SoVITSではailiaVoiceGraphemeToPhonemeのg2p_typeで
	*   言語を指定するため、この設定は使用しません。
	*   languageには"auto"、"zh"、"en"、"ja"、"ko"、"de"、"fr"、"ru"、"pt"、"es"、"it"を
	*   指定できます。既定は"auto"で、テキストから言語を自動で判定します。
	*   Qwen3-TTSのストリーミングで文章を生成している間に言語を変更すると \ref AILIA_VOICE_STATUS_INVALID_STATE を返します。
	*
	* \~english
	* @brief Set the language for speech synthesis.
	* @param net A Voice instance pointer
	* @param language Language code (UTF8)
	* @return
	*   If this function is successful, it returns  \ref AILIA_VOICE_STATUS_SUCCESS , or an error code otherwise.
	* @details
	*   Used by Qwen3-TTS. GPT-SoVITS selects the language with the g2p_type argument of
	*   ailiaVoiceGraphemeToPhoneme, so this setting is not used.
	*   The language can be "auto", "zh", "en", "ja", "ko", "de", "fr", "ru", "pt", "es" or "it".
	*   The default is "auto", which detects the language from the text.
	*   Changing the language while Qwen3-TTS streaming generates a sentence returns \ref AILIA_VOICE_STATUS_INVALID_STATE .
	*/
	[DllImport(LIBRARY_NAME)]
	public static extern int ailiaVoiceSetLanguage(IntPtr net, IntPtr language);

	/**
	* \~japanese
	* @brief G2Pで使用するモデルタイプを設定します。
	* @param net ボイスオブジェクトポインタ
	* @param model_type モデルタイプ(AILIA_VOICE_MODEL_TYPE_GPT_SOVITS、AILIA_VOICE_MODEL_TYPE_GPT_SOVITS_V2、
	*   AILIA_VOICE_MODEL_TYPE_GPT_SOVITS_V3、AILIA_VOICE_MODEL_TYPE_GPT_SOVITS_V2_PRO)
	* @return
	*   成功した場合は \ref AILIA_VOICE_STATUS_SUCCESS 、そうでなければエラーコードを返す。
	* @details
	*   G2Pを単独で使用する際に、モデルファイルを与えずにモデルタイプを設定することに使用します。
	*   モデルを開く関数(ailiaVoiceOpenGPTSoVITSV2ModelFileなど)を呼び出した場合は自動的に設定されるため、
	*   本APIの呼び出しは不要です。
	*
	* \~english
	* @brief Set the model type used for G2P processing.
	* @param net A Voice instance pointer
	* @param model_type Model type (AILIA_VOICE_MODEL_TYPE_GPT_SOVITS, AILIA_VOICE_MODEL_TYPE_GPT_SOVITS_V2,
	*   AILIA_VOICE_MODEL_TYPE_GPT_SOVITS_V3, AILIA_VOICE_MODEL_TYPE_GPT_SOVITS_V2_PRO)
	* @return
	*   If this function is successful, it returns  \ref AILIA_VOICE_STATUS_SUCCESS , or an error code otherwise.
	* @details
	*   Used to set the model type when using G2P standalone without opening model files.
	*   A function that opens models (such as ailiaVoiceOpenGPTSoVITSV2ModelFile) sets the model type automatically, so
	*   calling this API is not required then.
	*/
	[DllImport(LIBRARY_NAME)]
	public static extern int ailiaVoiceSetModelType(IntPtr net, int model_type);

	/**
	* \~japanese
	* @brief G2Pを行います。
	* @param net ボイスオブジェクトポインタ
	* @param utf8 テキスト(UTF8)
	* @param g2p_type AILIA_VOICE_G2P_TYPE_*
	* @return
	*   成功した場合は \ref AILIA_VOICE_STATUS_SUCCESS 、そうでなければエラーコードを返す。
	* @details
	*   認識した結果はailiaVoiceGetFeatures APIで取得します。
	*
	* \~english
	* @brief Perform g2p
	* @param net A Voice instance pointer
	* @param utf8 Text(UTF8)
	* @param g2p_type AILIA_VOICE_G2P_TYPE_*
	* @return
	*   If this function is successful, it returns  \ref AILIA_VOICE_STATUS_SUCCESS , or an error code otherwise.
	* @details
	*   Get the result with ailiaVoiceGetFeatures API.
	*/
	[DllImport(LIBRARY_NAME)]
	public static extern int ailiaVoiceGraphemeToPhoneme(IntPtr net, IntPtr utf8, int g2p_type);

	/**
	* \~japanese
	* @brief ExtractFullContextを行います。
	* @param net ボイスオブジェクトポインタ
	* @param utf8 テキスト(UTF8)
	* @return
	*   成功した場合は \ref AILIA_VOICE_STATUS_SUCCESS 、そうでなければエラーコードを返す。
	* @details
	*   認識した結果はailiaVoiceGetFeaturesAPIで取得します。
	*
	* \~english
	* @brief Perform ExtractFullContext
	* @param net A Voice instance pointer
	* @param utf8 Text (UTF8)
	* @return
	*   If this function is successful, it returns  \ref AILIA_VOICE_STATUS_SUCCESS , or an error code otherwise.
	* @details
	*   Get the result with ailiaVoiceGetFeatures API.
	*/
	[DllImport(LIBRARY_NAME)]
	public static extern int ailiaVoiceExtractFullContext(IntPtr net, IntPtr utf8);

	/**
	* \~japanese
	* @brief フィーチャーの長さを取得します。(NULL文字含む)
	* @param net   ボイスオブジェクトポインタ
	* @param len  フィーチャーの長さ
	* @return
	*   成功した場合は \ref AILIA_VOICE_STATUS_SUCCESS 、そうでなければエラーコードを返す。
	*
	* \~english
	* @brief Gets the size of features. (Include null)
	* @param net   A Voice instance pointer
	* @param len  The length of features
	* @return
	*   If this function is successful, it returns  \ref AILIA_VOICE_STATUS_SUCCESS , or an error code otherwise.
	*/
	[DllImport(LIBRARY_NAME)]
	public static extern int ailiaVoiceGetFeatureLength(IntPtr net, ref uint len);

	/**
	* \~japanese
	* @brief フィーチャーを取得します。
	* @param net   ボイスオブジェクトポインタ
	* @param features  フィーチャー(UTF8)
	* @param len フィーチャーの長さ
	* @return
	*   成功した場合は \ref AILIA_VOICE_STATUS_SUCCESS 、そうでなければエラーコードを返す。
	* @details
	*   ailiaVoiceGraphemeToPhoneme() もしくは ailiaVoiceExtractFullContext() を一度も実行していない場合は \ref AILIA_VOICE_STATUS_INVALID_STATE が返ります。
	*
	* \~english
	* @brief Gets the decoded features.
	* @param net   A Voice instance pointer
	* @param features  Features(UTF8)
	* @param len  The length of features
	* @return
	*   If this function is successful, it returns  \ref AILIA_VOICE_STATUS_SUCCESS , or an error code otherwise.
	* @details
	*   If  ailiaVoiceGraphemeToPhoneme()  or ailiaVoiceExtractFullContext() is not run at all, the function returns  \ref AILIA_VOICE_STATUS_INVALID_STATE .
	*/
	[DllImport(LIBRARY_NAME)]
	public static extern int ailiaVoiceGetFeatures(IntPtr net, IntPtr features, uint len);

	/**
	* \~japanese
	* @brief 0ショット音声合成のリファレンスとなる波形とテキストを設定します。
	* @param net   ボイスオブジェクトポインタ
	* @param buf  PCM波形 (0 - 1で正規化)
	* @param buf_size バッファサイズ(byte単位)
	* @param channels チャンネル数
	* @param sampling_rate サンプリングレート
	* @param features フィーチャー(UTF8)
	* @return
	*   成功した場合は \ref AILIA_VOICE_STATUS_SUCCESS 、そうでなければエラーコードを返す。
	* @details
	*   GPT-SoVITSでは、リファレンス音声のテキストをailiaVoiceGraphemeToPhonemeで変換したフィーチャーを指定します。
	*   Qwen3-TTSでは、リファレンス音声のテキストをそのまま指定します。
	*   Qwen3-TTSのストリーミングで文章を生成している間は \ref AILIA_VOICE_STATUS_INVALID_STATE を返します。
	*
	* \~english
	* @brief Set the waveform and text as references for zero-shot voice synthesis.
	* @param net   A Voice instance pointer
	* @param buf   PCM Wave (Normalized by 0 - 1)
	* @param buf_size buffer size (byte unit)
	* @param channels num channels
	* @param sampling_rate sampling rate
	* @param features Feature (UTF8)
	* @return
	*   If this function is successful, it returns  \ref AILIA_VOICE_STATUS_SUCCESS , or an error code otherwise.
	* @details
	*   For GPT-SoVITS, pass the features of the text of the reference audio converted by ailiaVoiceGraphemeToPhoneme.
	*   For Qwen3-TTS, pass the text of the reference audio as it is.
	*   \ref AILIA_VOICE_STATUS_INVALID_STATE is returned while Qwen3-TTS streaming generates a sentence.
	*/
	[DllImport(LIBRARY_NAME)]
	public static extern int ailiaVoiceSetReference(IntPtr net, IntPtr buf, uint buf_size, uint channels, uint sampling_rate, IntPtr features);

	/**
	* \~japanese
	* @brief リファレンスデータのサイズを取得します。
	* @param net   ボイスオブジェクトポインタ
	* @param size  リファレンスデータのサイズ(byte単位)
	* @return
	*   成功した場合は \ref AILIA_VOICE_STATUS_SUCCESS 、そうでなければエラーコードを返す。
	* @details
	*   リファレンスデータの説明はailiaVoiceGetReferenceDataを参照してください。リファレンス音声をまだ計算していない
	*   場合は、ここで計算します。
	*
	* \~english
	* @brief Gets the size of the reference data.
	* @param net   A Voice instance pointer
	* @param size  The size of the reference data (byte unit)
	* @return
	*   If this function is successful, it returns  \ref AILIA_VOICE_STATUS_SUCCESS , or an error code otherwise.
	* @details
	*   See ailiaVoiceGetReferenceData for the reference data. The reference audio is computed here if it is not yet.
	*/
	[DllImport(LIBRARY_NAME)]
	public static extern int ailiaVoiceGetReferenceDataSize(IntPtr net, ref uint size);

	/**
	* \~japanese
	* @brief リファレンスデータを取得します。
	* @param net   ボイスオブジェクトポインタ
	* @param buf  リファレンスデータの格納先
	* @param buf_size バッファサイズ(byte単位、ailiaVoiceGetReferenceDataSizeで取得したサイズ以上)
	* @return
	*   成功した場合は \ref AILIA_VOICE_STATUS_SUCCESS 、そうでなければエラーコードを返す。
	* @details
	*   リファレンスデータは、ailiaVoiceSetReferenceで設定したリファレンス音声から、開いているモデルが計算した結果
	*   です。ailiaVoiceSetReferenceDataで設定すると、リファレンス音声なしで同じ音声合成ができます。リファレンス音声を
	*   まだ計算していない場合は、ここで計算します。
	*
	*   Qwen3-TTSとGPT-SoVITS V2 Pro（GE版VITS）で使用できます。その他のGPT-SoVITSでは \ref AILIA_VOICE_STATUS_UNIMPLEMENTED 、Tacotron2では
	*   \ref AILIA_VOICE_STATUS_INVALID_STATE を返します。モデルを開き、リファレンスを設定してから呼んでください。そうでない
	*   場合と、Qwen3-TTSのストリーミングで文章を生成している間は \ref AILIA_VOICE_STATUS_INVALID_STATE を返します。
	*
	*   リファレンスデータには、リファレンスのテキスト、リファレンス音声を符号化したコード、話者埋め込みが含まれます。
	*   リファレンス音声は含みません。
	*
	* \~english
	* @brief Gets the reference data.
	* @param net   A Voice instance pointer
	* @param buf  The buffer for the reference data
	* @param buf_size  Buffer size (byte unit, at least the size from ailiaVoiceGetReferenceDataSize)
	* @return
	*   If this function is successful, it returns  \ref AILIA_VOICE_STATUS_SUCCESS , or an error code otherwise.
	* @details
	*   The reference data is what the open model computes from the reference audio set with ailiaVoiceSetReference.
	*   Setting it with ailiaVoiceSetReferenceData gives the same speech without the reference audio. The reference
	*   audio is computed here if it is not yet.
	*
	*   Available for Qwen3-TTS and GPT-SoVITS V2 Pro with a GE-enabled VITS model. Other GPT-SoVITS variants return \ref AILIA_VOICE_STATUS_UNIMPLEMENTED , and Tacotron2
	*   \ref AILIA_VOICE_STATUS_INVALID_STATE . Call it after opening the model and setting a reference; otherwise, and while
	*   Qwen3-TTS streaming generates a sentence, \ref AILIA_VOICE_STATUS_INVALID_STATE is returned.
	*
	*   The reference data holds the reference text, the codes the reference audio is encoded into, and the speaker
	*   embedding. It holds no reference audio.
	*/
	[DllImport(LIBRARY_NAME)]
	public static extern int ailiaVoiceGetReferenceData(IntPtr net, byte[] buf, uint buf_size);

	/**
	* \~japanese
	* @brief ailiaVoiceGetReferenceDataで取得したリファレンスデータを、0ショット音声合成のリファレンスとして設定します。
	* @param net   ボイスオブジェクトポインタ
	* @param buf  リファレンスデータ
	* @param buf_size リファレンスデータのサイズ(byte単位)
	* @return
	*   成功した場合は \ref AILIA_VOICE_STATUS_SUCCESS 、そうでなければエラーコードを返す。
	* @details
	*   ailiaVoiceSetReferenceで設定したリファレンスと同じように使われ、リファレンス音声は不要です。
	*   ailiaVoiceSetReferenceと同じく、モデルを開く前にも設定でき、モデルを開き直しても保持されます。
	*
	*   同じGPT-SoVITS V2 Proモデル（GE版VITS）または同じサイズのQwen3-TTSで使用できます。リファレンスデータが壊れている
	*   場合と、開いているモデルと種類が異なる場合は \ref AILIA_VOICE_STATUS_INVALID_ARGUMENT を返します。モデルを開く前に
	*   設定した場合は、音声合成のときにモデルの種類を確認し、違う場合は \ref AILIA_VOICE_STATUS_INVALID_STATE を返します。
	*   Qwen3-TTSのストリーミングで文章を生成している間は \ref AILIA_VOICE_STATUS_INVALID_STATE を返します。
	*
	* \~english
	* @brief Set the reference data from ailiaVoiceGetReferenceData as the reference for zero-shot voice synthesis.
	* @param net   A Voice instance pointer
	* @param buf   The reference data
	* @param buf_size  The size of the reference data (byte unit)
	* @return
	*   If this function is successful, it returns  \ref AILIA_VOICE_STATUS_SUCCESS , or an error code otherwise.
	* @details
	*   It is used in the same way as a reference set with ailiaVoiceSetReference, but needs no reference audio. As with
	*   ailiaVoiceSetReference, it can be set before opening the model and is kept when a model is opened again.
	*
	*   Use the same GPT-SoVITS V2 Pro model (GE-enabled VITS) or the same size of Qwen3-TTS. \ref AILIA_VOICE_STATUS_INVALID_ARGUMENT is
	*   returned for broken reference data and when the model types differ. When the data is set before opening
	*   the model, the model type is checked at synthesis, which returns \ref AILIA_VOICE_STATUS_INVALID_STATE for another type.
	*   \ref AILIA_VOICE_STATUS_INVALID_STATE is also returned while Qwen3-TTS streaming generates a sentence.
	*/
	[DllImport(LIBRARY_NAME)]
	public static extern int ailiaVoiceSetReferenceData(IntPtr net, byte[] buf, uint buf_size);

	/**
	* \~japanese
	* @brief 推論を行います。
	* @param net ボイスオブジェクトポインタ
	* @param utf8 テキスト(UTF8)
	* @return
	*   成功した場合は \ref AILIA_VOICE_STATUS_SUCCESS 、そうでなければエラーコードを返す。
	* @details
	*   音声合成した結果はailiaVoiceGetWave APIで取得します。
	*   Qwen3-TTSのストリーミング中(ailiaVoiceStreamingStartの後)は \ref AILIA_VOICE_STATUS_INVALID_STATE を返します。
	*   ストリーミング中はailiaVoiceStreamingPushTextとailiaVoiceStreamingComputeを使用してください。
	*   Qwen3-TTSで、生成し直しても文章の終わり(EOS)に達しなかった場合は \ref AILIA_VOICE_STATUS_EOS_NOT_REACHED を
	*   返します。
	*
	* \~english
	* @brief Perform inference
	* @param net A Voice instance pointer
	* @param utf8 Text(UTF8)
	* @return
	*   If this function is successful, it returns  \ref AILIA_VOICE_STATUS_SUCCESS , or an error code otherwise.
	* @details
	*   Get the result with ailiaVoiceGetWave API.
	*   Returns \ref AILIA_VOICE_STATUS_INVALID_STATE while Qwen3-TTS is streaming (after ailiaVoiceStreamingStart);
	*   use ailiaVoiceStreamingPushText and ailiaVoiceStreamingCompute instead.
	*   For Qwen3-TTS, \ref AILIA_VOICE_STATUS_EOS_NOT_REACHED is returned when generating again does not reach the end
	*   of the sentence (EOS) either.
	*/
	[DllImport(LIBRARY_NAME)]
	public static extern int ailiaVoiceInference(IntPtr net, IntPtr utf8);

	/**
	* \~japanese
	* @brief Qwen3-TTSのテキスト入力ストリーミングを開始します。
	* @param net ボイスオブジェクトポインタ
	* @return
	*   成功した場合は \ref AILIA_VOICE_STATUS_SUCCESS 、そうでなければエラーコードを返す。
	* @details
	*   モデルとリファレンス音声を設定してから呼んでください。Qwen3-TTS以外のモデルでは
	*   \ref AILIA_VOICE_STATUS_UNIMPLEMENTED を返します。ストリーミング中に呼んだ場合は、計算していないテキストと
	*   生成中の文章を捨てて開始し直します。
	*   ストリーミングは、テキストの追加(ailiaVoiceStreamingPushText、ailiaVoiceStreamingFlush)と
	*   計算(ailiaVoiceStreamingCompute)を分けて行います。追加は計算を行わずにすぐに戻ります。
	*   音声は文章ごとに生成します。文章は、ailiaVoiceStreamingFlushまでに追加したテキストか、長いテキストを
	*   自動で区切った一部分で、1回の発話として生成します。
	*   同じインスタンスのAPIはスレッドセーフではないため、ailiaVoiceStreamingPushTextとailiaVoiceStreamingFlushも
	*   含めて、同じスレッドから呼び出してください。
	*   ストリーミング中はailiaVoiceInferenceを使用できません。
	*
	* \~english
	* @brief Starts text input streaming for Qwen3-TTS.
	* @param net A Voice instance pointer
	* @return
	*   If this function is successful, it returns  \ref AILIA_VOICE_STATUS_SUCCESS , or an error code otherwise.
	* @details
	*   Call it after setting the models and the reference audio. \ref AILIA_VOICE_STATUS_UNIMPLEMENTED is returned for
	*   models other than Qwen3-TTS. Called while streaming, it discards the text not yet computed and the sentence being
	*   generated, and starts again.
	*   Streaming separates adding text (ailiaVoiceStreamingPushText, ailiaVoiceStreamingFlush), which returns at once
	*   without computing, from computing (ailiaVoiceStreamingCompute).
	*   The audio is generated sentence by sentence. A sentence is the text added up to ailiaVoiceStreamingFlush, or a
	*   part of a long text split automatically, and is generated as one utterance.
	*   The APIs of one instance are not thread-safe: call them from the same thread, ailiaVoiceStreamingPushText and
	*   ailiaVoiceStreamingFlush included.
	*   ailiaVoiceInference is unavailable while streaming.
	*/
	[DllImport(LIBRARY_NAME)]
	public static extern int ailiaVoiceStreamingStart(IntPtr net);

	/**
	* \~japanese
	* @brief ストリーミングにテキストを追加します。
	* @param net ボイスオブジェクトポインタ
	* @param utf8 追加するテキスト(UTF8、空文字列も可)
	* @return
	*   成功した場合は \ref AILIA_VOICE_STATUS_SUCCESS 、そうでなければエラーコードを返す。
	* @details
	*   テキストを保持するだけで計算は行いません。音声はailiaVoiceStreamingComputeで生成します。
	*   LLMの出力の差分をそのまま渡せます。文字の途中で分割されたUTF8も、続きと合わせて処理します。
	*   ailiaVoiceStreamingStartの前と、生成に失敗した後は \ref AILIA_VOICE_STATUS_INVALID_STATE を返します。
	*
	* \~english
	* @brief Adds text to the stream.
	* @param net A Voice instance pointer
	* @param utf8 Text to add (UTF8, an empty string is accepted)
	* @return
	*   If this function is successful, it returns  \ref AILIA_VOICE_STATUS_SUCCESS , or an error code otherwise.
	* @details
	*   Only stores the text; ailiaVoiceStreamingCompute generates the audio. LLM output deltas can be passed as they
	*   are, including UTF8 split inside a character.
	*   \ref AILIA_VOICE_STATUS_INVALID_STATE is returned before ailiaVoiceStreamingStart and after a generation error.
	*/
	[DllImport(LIBRARY_NAME)]
	public static extern int ailiaVoiceStreamingPushText(IntPtr net, IntPtr utf8);

	/**
	* \~japanese
	* @brief それまでに追加したテキストで文章を終えます。
	* @param net ボイスオブジェクトポインタ
	* @return
	*   成功した場合は \ref AILIA_VOICE_STATUS_SUCCESS 、そうでなければエラーコードを返す。
	* @details
	*   文章の終わりを記録するだけで計算は行いません。ailiaVoiceStreamingComputeが文章の残りの音声を生成します。
	*   この後に追加したテキストは次の文章になります。
	*   テキストの終わり(LLMの応答の終わり)に1回だけ呼ぶことを推奨します。長いテキストは、文の終わり
	*   (。！？. ! ?など、各言語の句読点)や、長い文では読点や空白で自動的に区切って生成します。
	*   文の終わりごとに呼ぶと短い文章を単独で生成することになり、読む位置を見失って崩れた音声が続く場合が
	*   あります。
	*   ailiaVoiceStreamingStartの前と、生成に失敗した後は \ref AILIA_VOICE_STATUS_INVALID_STATE を返します。
	*
	* \~english
	* @brief Ends the sentence with the text added so far.
	* @param net A Voice instance pointer
	* @return
	*   If this function is successful, it returns  \ref AILIA_VOICE_STATUS_SUCCESS , or an error code otherwise.
	* @details
	*   Only records the end of the sentence; ailiaVoiceStreamingCompute generates the rest of it. Text added afterwards
	*   forms the next sentence.
	*   Calling it once at the end of the text (the end of an LLM response) is recommended. Long text is split
	*   automatically at the end of a sentence in the text (。！？. ! ? and the like in each language), and in a long
	*   sentence of the text at commas or spaces. Calling it at the end of every sentence in the text generates short
	*   sentences on their own, which may lose their place and go on with garbled audio.
	*   \ref AILIA_VOICE_STATUS_INVALID_STATE is returned before ailiaVoiceStreamingStart and after a generation error.
	*/
	[DllImport(LIBRARY_NAME)]
	public static extern int ailiaVoiceStreamingFlush(IntPtr net);

	/**
	* \~japanese
	* @brief 追加されたテキストから音声を少しずつ生成します。
	* @param net ボイスオブジェクトポインタ
	* @param more 新しいテキストを待たずに続けて計算できるかの格納先(できる場合は1、そうでなければ0)
	* @return
	*   成功した場合は \ref AILIA_VOICE_STATUS_SUCCESS 、そうでなければエラーコードを返す。
	* @details
	*   1回の呼び出しで最大8音声フレーム(0.64秒)分を生成し、ailiaVoiceGetWaveで取得できる音声は
	*   その呼び出しで生成した分だけです(0サンプルの場合もあります)。moreが1の間は繰り返し呼び、
	*   0になったらテキストの追加を待ってください。ailiaVoiceStreamingFlushの前の文章は追加済みのテキストに応じて
	*   生成するため、テキストが少ないうちは0サンプルの場合があります。
	*   ailiaVoiceStreamingFlush済みの文章は最後まで生成するまでmoreが1になり、その間に追加したテキストは次の文章として
	*   保持します。
	*   ailiaVoiceStreamingStartの前と、生成に失敗した後は \ref AILIA_VOICE_STATUS_INVALID_STATE を返します。生成に失敗した
	*   場合はailiaVoiceStreamingStartで開始し直してください。
	*   文章の終わり(EOS)を生成しないまま生成の上限に達した文章では \ref AILIA_VOICE_STATUS_EOS_NOT_REACHED を返す
	*   場合があります(そのコードを参照)。
	*
	* \~english
	* @brief Generates audio from the added text a little at a time.
	* @param net A Voice instance pointer
	* @param more Where to store whether another call can make progress without new text (1 if it can, 0 otherwise)
	* @return
	*   If this function is successful, it returns  \ref AILIA_VOICE_STATUS_SUCCESS , or an error code otherwise.
	* @details
	*   Each call generates up to 8 audio frames (0.64 s); ailiaVoiceGetWave returns only the audio generated by that
	*   call (possibly zero samples). Call it again while more is 1, and wait for more text when it is 0. A sentence
	*   before ailiaVoiceStreamingFlush is generated only as far as its text allows, so a call may yield zero samples
	*   while little text has been added. A sentence ended by ailiaVoiceStreamingFlush keeps more at 1 until it has been
	*   generated to the end; text added meanwhile is kept for the next sentence.
	*   \ref AILIA_VOICE_STATUS_INVALID_STATE is returned before ailiaVoiceStreamingStart and after a generation error; start
	*   again with ailiaVoiceStreamingStart after an error.
	*   \ref AILIA_VOICE_STATUS_EOS_NOT_REACHED may be returned for a sentence that reached the generation limit without
	*   generating the end of the sentence (EOS) (see that code).
	*/
	[DllImport(LIBRARY_NAME)]
	public static extern int ailiaVoiceStreamingCompute(IntPtr net, ref uint more);

	/**
	* \~japanese
	* @brief ストリーミングを終了し、通常推論モードに戻ります。
	* @param net ボイスオブジェクトポインタ
	* @return
	*   成功した場合は \ref AILIA_VOICE_STATUS_SUCCESS 、そうでなければエラーコードを返す。
	* @details
	*   計算は行わずにすぐに終了します。計算していないテキストと生成中の文章は捨てます。
	*   テキストの最後まで合成するには、ailiaVoiceStreamingFlushを呼び、moreが0になるまで
	*   ailiaVoiceStreamingComputeを呼んでから終了してください。
	*   途中で止める場合も、この関数でストリーミングを終了してください。
	*   ailiaVoiceStreamingStartの前は \ref AILIA_VOICE_STATUS_INVALID_STATE を返します。
	*
	* \~english
	* @brief Ends streaming and restores normal inference mode.
	* @param net A Voice instance pointer
	* @return
	*   If this function is successful, it returns  \ref AILIA_VOICE_STATUS_SUCCESS , or an error code otherwise.
	* @details
	*   Ends at once without computing: text not yet computed and the sentence being generated are discarded. To
	*   synthesize to the end of the text, call ailiaVoiceStreamingFlush and then ailiaVoiceStreamingCompute until more
	*   is 0 before ending.
	*   Call this function to stop midway as well.
	*   \ref AILIA_VOICE_STATUS_INVALID_STATE is returned before ailiaVoiceStreamingStart.
	*/
	[DllImport(LIBRARY_NAME)]
	public static extern int ailiaVoiceStreamingEnd(IntPtr net);


	/**
	* \~japanese
	* @brief 波形の情報を取得します。
	* @param net   ボイスオブジェクトポインタ
	* @param samples  サンプル数(チャンネル単位)
	* @param channels  チャンネル数
	* @param sampling_rate  サンプリングレート
	* @return
	*   成功した場合は \ref AILIA_VOICE_STATUS_SUCCESS 、そうでなければエラーコードを返す。
	* @details
	*   ストリーミングでは、直前のailiaVoiceStreamingComputeで生成した分の情報を返します。
	*
	* \~english
	* @brief Gets the information of wave.
	* @param net   A Voice instance pointer
	* @param samples  Number of samples (per channel)
	* @param channels  Number of channels
	* @param sampling_rate  Sampling rate
	* @return
	*   If this function is successful, it returns  \ref AILIA_VOICE_STATUS_SUCCESS , or an error code otherwise.
	* @details
	*   In streaming, it returns the information of the audio generated by the last ailiaVoiceStreamingCompute.
	*/
	[DllImport(LIBRARY_NAME)]
	public static extern int ailiaVoiceGetWaveInfo(IntPtr net, ref uint samples, ref uint channels, ref uint sampling_rate);

	/**
	* \~japanese
	* @brief 波形を取得します。
	* @param net   ボイスオブジェクトポインタ
	* @param buf  PCM波形 (0 - 1で正規化)
	* @param buf_size バッファサイズ(byte単位)
	* @return
	*   成功した場合は \ref AILIA_VOICE_STATUS_SUCCESS 、そうでなければエラーコードを返す。
	* @details
	*   ailiaVoiceInference() を一度も実行していない場合は \ref AILIA_VOICE_STATUS_INVALID_STATE が返ります。
	*   ストリーミングでは、直前のailiaVoiceStreamingComputeで生成した分だけを返します。
	*
	* \~english
	* @brief Gets the wave.
	* @param net   A Voice instance pointer
	* @param buf   PCM Wave (Normalized by 0 - 1)
	* @param buf_size  Buffer size (Byte unit)
	* @return
	*   If this function is successful, it returns  \ref AILIA_VOICE_STATUS_SUCCESS , or an error code otherwise.
	* @details
	*   If  ailiaVoiceInference() is not run at all, the function returns  \ref AILIA_VOICE_STATUS_INVALID_STATE .
	*   In streaming, it returns only the audio generated by the last ailiaVoiceStreamingCompute.
	*/
	[DllImport(LIBRARY_NAME)]
	public static extern int ailiaVoiceGetWave(IntPtr net, IntPtr buf, uint buf_size);

	/**
	* \~japanese
	* @brief ボイスオブジェクトを破棄します。
	* @param net ボイスオブジェクトポインタ
	*
	* \~english
	* @brief It destroys the Voice instance.
	* @param net A Voice instance pointer
	*/
	[DllImport(LIBRARY_NAME)]
	public static extern void ailiaVoiceDestroy(IntPtr net);

	/**
	* \~japanese
	* @brief エラーの詳細を返します
	* @param net   ネットワークオブジェクトポインタ
	* @return
	*   エラー詳細
	* @details
	*   返値は解放する必要はありません。
	*   文字列の有効期間は次にailiaVoiceのAPIを呼ぶまでです。
	*   直前に呼んだAPIのエラーの詳細を返します。ailiaVoiceGetWaveInfo、ailiaVoiceGetWave、ailiaVoiceGetFeatureLength、
	*   ailiaVoiceGetFeaturesは、その前に呼んだAPIの詳細を変えません。
	*   ailia SDK、ailia Audio、ailia Tokenizerのステータスを \ref AILIA_VOICE_STATUS_OTHER_ERROR として返した場合は、
	*   先頭に「ailia status」と元の値が付きます。
	*
	* \~english
	* @brief Returns the details of errors.
	* @param net   The network instance pointer
	* @return
	*   Error details
	* @details
	*   The return value does not have to be released.
	*   The string is valid until the next ailiaVoice API function is called.
	*   It is the detail of the API function called last. ailiaVoiceGetWaveInfo, ailiaVoiceGetWave,
	*   ailiaVoiceGetFeatureLength and ailiaVoiceGetFeatures keep the detail of the function called before them.
	*   When a status of ailia SDK, ailia Audio or ailia Tokenizer is returned as \ref AILIA_VOICE_STATUS_OTHER_ERROR ,
	*   the detail starts with "ailia status" and the original value.
	*/
	[DllImport(LIBRARY_NAME)]
	public static extern IntPtr ailiaVoiceGetErrorDetail(IntPtr net);
}
} // namespace ailiaVoice
