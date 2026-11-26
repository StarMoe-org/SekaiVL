using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using UnityEngine.Scripting;

public class FastAESAlgorithmUniversal : IFastAESAlgorithm
{
	private class Transform
	{
		[global::UnityEngine.Scripting.PreserveAttribute]
		private static global::System.Delegate _onErrorDelegateReference;
	}

	private static bool? _isSupported;

	public static bool IsSupported
	{
		get
		{
			bool valueOrDefault = (bool?)_isSupported == true;
			bool flag;
			if (((bool?)_isSupported).HasValue)
			{
				flag = valueOrDefault;
			}
			else
			{
				flag = CheckIsSupported();
				bool? flag2 = null;
				_isSupported = flag;
			}
			return flag;
		}
	}

	private static bool CheckIsSupported()
	{
		int num;
		try
		{
			num = is_supported();
		}
		catch (global::System.Exception ex)
		{
			if (ex is global::System.DllNotFoundException)
			{
				return false;
			}
			throw ex;
		}
		return num != 0;
	}

	[global::System.Runtime.InteropServices.DllImportAttribute("libfastaes_universal", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl)]
	private static extern int is_supported();

	[global::System.Runtime.InteropServices.DllImportAttribute("libfastaes_universal", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl)]
	private unsafe static extern int encrypt(byte* output, global::System.IntPtr outputLength, byte* input, global::System.IntPtr inputLength, global::System.Security.Cryptography.PaddingMode padding, global::System.Security.Cryptography.CipherMode cipherMode, byte* key, global::System.IntPtr keyLength, byte* iv);

	[global::System.Runtime.InteropServices.DllImportAttribute("libfastaes_universal", CallingConvention = global::System.Runtime.InteropServices.CallingConvention.Cdecl)]
	private unsafe static extern int decrypt(byte* output, global::System.IntPtr outputLength, byte* input, global::System.IntPtr inputLength, global::System.Security.Cryptography.PaddingMode padding, global::System.Security.Cryptography.CipherMode cipherMode, byte* key, global::System.IntPtr keyLength, byte* iv);

	public unsafe int Encrypt(global::System.ReadOnlySpan<byte> plain, global::System.Security.Cryptography.CipherMode mode, global::System.Security.Cryptography.PaddingMode padding, byte[] key, byte[] iv, byte[] output)
	{
		//The blocks IL_0232, IL_0251, IL_0257, IL_025b, IL_0285, IL_02f8 are reachable both inside and outside the pinned region starting at IL_00de. ILSpy has duplicated these blocks in order to place them both within and outside the `fixed` statement.
		//The blocks IL_02ff are reachable both inside and outside the pinned region starting at IL_0096. ILSpy has duplicated these blocks in order to place them both within and outside the `fixed` statement.
		//The blocks IL_0361, IL_0366, IL_036b, IL_036f are reachable both inside and outside the pinned region starting at IL_01ba. ILSpy has duplicated these blocks in order to place them both within and outside the `fixed` statement.
		//The blocks IL_02e9, IL_02ee, IL_02f3, IL_02f7 are reachable both inside and outside the pinned region starting at IL_013c. ILSpy has duplicated these blocks in order to place them both within and outside the `fixed` statement.
		global::System.ReadOnlySpan<byte> readOnlySpan;
		byte referenceHolder = default;
		ref readonly byte reference = ref referenceHolder;
		byte[] array;
		int result;
		int result2;
		if (IsSupported)
		{
			readOnlySpan = plain;
			reference = ref readOnlySpan.GetPinnableReference();
			if (output != null)
			{
				if (key == null)
				{
					goto IL_0081;
				}
			}
			else if (key == null)
			{
				goto IL_0081;
			}
			int num = key.Length;
			if (iv != null)
			{
				fixed (byte* ptr = output)
				{
					fixed (byte* ptr2 = key)
					{
						byte* key2 = ptr2;
						byte* output2 = ptr;
						int num2 = iv.Length;
						if (output == null)
						{
							throw new global::System.NullReferenceException();
						}
						array = iv;
						fixed (byte* ptr3 = array)
						{
							byte* iv2 = ptr3;
							int num3 = output.Length;
							result = encrypt(output: output2, outputLength: (global::System.IntPtr)num3, input: (byte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::System.Runtime.CompilerServices.Unsafe.AsRef(in reference)), inputLength: (global::System.IntPtr)readOnlySpan.Length, padding: padding, cipherMode: mode, key: key2, keyLength: (global::System.IntPtr)key.Length, iv: iv2);
						}
					}
					return result;
				}
			}
			fixed (byte* ptr4 = output)
			{
				fixed (byte* ptr5 = key)
				{
					byte* key2 = ptr5;
					byte* output2 = ptr4;
					byte* iv2 = null;
					int num3 = output.Length;
					result2 = encrypt(output: output2, outputLength: (global::System.IntPtr)num3, input: (byte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::System.Runtime.CompilerServices.Unsafe.AsRef(in reference)), inputLength: (global::System.IntPtr)readOnlySpan.Length, padding: padding, cipherMode: mode, key: key2, keyLength: (global::System.IntPtr)key.Length, iv: iv2);
				}
				return result2;
			}
		}
		throw new global::System.PlatformNotSupportedException();
		IL_0081:
		if (iv == null)
		{
			fixed (byte* ptr6 = output)
			{
				byte* key2 = null;
				byte* output2 = ptr6;
				byte* iv2 = null;
				int num3 = output.Length;
				result2 = encrypt(output: output2, outputLength: (global::System.IntPtr)num3, input: (byte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::System.Runtime.CompilerServices.Unsafe.AsRef(in reference)), inputLength: (global::System.IntPtr)readOnlySpan.Length, padding: padding, cipherMode: mode, key: key2, keyLength: (global::System.IntPtr)key.Length, iv: iv2);
			}
			return result2;
		}
		fixed (byte* ptr7 = output)
		{
			byte* key2 = null;
			byte* output2 = ptr7;
			int num2 = iv.Length;
			if (output == null)
			{
				throw new global::System.NullReferenceException();
			}
			array = iv;
			fixed (byte* ptr3 = array)
			{
				byte* iv2 = ptr3;
				int num3 = output.Length;
				result = encrypt(output: output2, outputLength: (global::System.IntPtr)num3, input: (byte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::System.Runtime.CompilerServices.Unsafe.AsRef(in reference)), inputLength: (global::System.IntPtr)readOnlySpan.Length, padding: padding, cipherMode: mode, key: key2, keyLength: (global::System.IntPtr)key.Length, iv: iv2);
			}
		}
		return result;
	}

	public unsafe int Decrypt(global::System.ReadOnlySpan<byte> cipher, global::System.Security.Cryptography.CipherMode mode, global::System.Security.Cryptography.PaddingMode padding, byte[] key, byte[] iv, byte[] output)
	{
		//The blocks IL_0232, IL_0251, IL_0257, IL_025b, IL_0285, IL_02f8 are reachable both inside and outside the pinned region starting at IL_00de. ILSpy has duplicated these blocks in order to place them both within and outside the `fixed` statement.
		//The blocks IL_02ff are reachable both inside and outside the pinned region starting at IL_0096. ILSpy has duplicated these blocks in order to place them both within and outside the `fixed` statement.
		//The blocks IL_0361, IL_0366, IL_036b, IL_036f are reachable both inside and outside the pinned region starting at IL_01ba. ILSpy has duplicated these blocks in order to place them both within and outside the `fixed` statement.
		//The blocks IL_02e9, IL_02ee, IL_02f3, IL_02f7 are reachable both inside and outside the pinned region starting at IL_013c. ILSpy has duplicated these blocks in order to place them both within and outside the `fixed` statement.
		global::System.ReadOnlySpan<byte> readOnlySpan;
		byte referenceHolder = default;
		ref readonly byte reference = ref referenceHolder;
		byte[] array;
		int result;
		int result2;
		if (IsSupported)
		{
			readOnlySpan = cipher;
			reference = ref readOnlySpan.GetPinnableReference();
			if (output != null)
			{
				if (key == null)
				{
					goto IL_0081;
				}
			}
			else if (key == null)
			{
				goto IL_0081;
			}
			int num = key.Length;
			if (iv != null)
			{
				fixed (byte* ptr = output)
				{
					fixed (byte* ptr2 = key)
					{
						byte* key2 = ptr2;
						byte* output2 = ptr;
						int num2 = iv.Length;
						if (output == null)
						{
							throw new global::System.NullReferenceException();
						}
						array = iv;
						fixed (byte* ptr3 = array)
						{
							byte* iv2 = ptr3;
							int num3 = output.Length;
							result = decrypt(output: output2, outputLength: (global::System.IntPtr)num3, input: (byte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::System.Runtime.CompilerServices.Unsafe.AsRef(in reference)), inputLength: (global::System.IntPtr)readOnlySpan.Length, padding: padding, cipherMode: mode, key: key2, keyLength: (global::System.IntPtr)key.Length, iv: iv2);
						}
					}
					return result;
				}
			}
			fixed (byte* ptr4 = output)
			{
				fixed (byte* ptr5 = key)
				{
					byte* key2 = ptr5;
					byte* output2 = ptr4;
					byte* iv2 = null;
					int num3 = output.Length;
					result2 = decrypt(output: output2, outputLength: (global::System.IntPtr)num3, input: (byte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::System.Runtime.CompilerServices.Unsafe.AsRef(in reference)), inputLength: (global::System.IntPtr)readOnlySpan.Length, padding: padding, cipherMode: mode, key: key2, keyLength: (global::System.IntPtr)key.Length, iv: iv2);
				}
				return result2;
			}
		}
		throw new global::System.PlatformNotSupportedException();
		IL_0081:
		if (iv == null)
		{
			fixed (byte* ptr6 = output)
			{
				byte* key2 = null;
				byte* output2 = ptr6;
				byte* iv2 = null;
				int num3 = output.Length;
				result2 = decrypt(output: output2, outputLength: (global::System.IntPtr)num3, input: (byte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::System.Runtime.CompilerServices.Unsafe.AsRef(in reference)), inputLength: (global::System.IntPtr)readOnlySpan.Length, padding: padding, cipherMode: mode, key: key2, keyLength: (global::System.IntPtr)key.Length, iv: iv2);
			}
			return result2;
		}
		fixed (byte* ptr7 = output)
		{
			byte* key2 = null;
			byte* output2 = ptr7;
			int num2 = iv.Length;
			if (output == null)
			{
				throw new global::System.NullReferenceException();
			}
			array = iv;
			fixed (byte* ptr3 = array)
			{
				byte* iv2 = ptr3;
				int num3 = output.Length;
				result = decrypt(output: output2, outputLength: (global::System.IntPtr)num3, input: (byte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::System.Runtime.CompilerServices.Unsafe.AsRef(in reference)), inputLength: (global::System.IntPtr)readOnlySpan.Length, padding: padding, cipherMode: mode, key: key2, keyLength: (global::System.IntPtr)key.Length, iv: iv2);
			}
		}
		return result;
	}
}
