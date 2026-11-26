using System;
using UnityEngine.Rendering;

namespace UnityEngine.Experimental.Rendering
{
	internal class XROcclusionMesh
	{
		private XRPass m_Pass;

		private global::UnityEngine.Mesh m_CombinedMesh;

		private global::UnityEngine.Material m_Material;

		private int m_CombinedMeshHashCode;

		private static readonly global::UnityEngine.Rendering.ProfilingSampler k_OcclusionMeshProfilingSampler = new global::UnityEngine.Rendering.ProfilingSampler("XR Occlusion Mesh");

		internal bool hasValidOcclusionMesh
		{
			get
			{
				if (IsOcclusionMeshSupported())
				{
					return ((m_Pass.viewCount < 2) ? m_Pass.GetOcclusionMesh() : m_CombinedMesh) != null;
				}
				return false;
			}
		}

		internal XROcclusionMesh(XRPass xrPass)
		{
			m_Pass = xrPass;
		}

		internal void SetMaterial(global::UnityEngine.Material mat)
		{
			m_Material = mat;
		}

		internal void RenderOcclusionMesh(global::UnityEngine.Rendering.CommandBuffer cmd, float occlusionMeshScale, bool yFlip = false)
		{
			if (!IsOcclusionMeshSupported())
			{
				return;
			}
			global::UnityEngine.Rendering.ProfilingSampler sampler = k_OcclusionMeshProfilingSampler;
			global::UnityEngine.Rendering.ProfilingScope profilingScope = default;
			using (new global::UnityEngine.Rendering.ProfilingScope(cmd, sampler))
			{
				if (m_Pass.viewCount > 1)
				{
					if (m_CombinedMesh != null && global::UnityEngine.SystemInfo.supportsMultiview)
					{
						cmd.EnableShaderKeyword("XR_OCCLUSION_MESH_COMBINED");
						cmd.DrawMesh(m_CombinedMesh, global::UnityEngine.Matrix4x4.Scale(new global::UnityEngine.Vector3
						{
							x = occlusionMeshScale,
							y = ((!yFlip) ? (-occlusionMeshScale) : occlusionMeshScale),
							z = 1f
						}), m_Material);
						cmd.DisableShaderKeyword("XR_OCCLUSION_MESH_COMBINED");
					}
					else if (m_CombinedMesh != null && global::UnityEngine.SystemInfo.supportsRenderTargetArrayIndexFromVertexShader)
					{
						m_Pass.StopSinglePass(cmd);
						cmd.EnableShaderKeyword("XR_OCCLUSION_MESH_COMBINED");
						cmd.DrawMesh(m_CombinedMesh, global::UnityEngine.Matrix4x4.Scale(new global::UnityEngine.Vector3
						{
							x = occlusionMeshScale,
							y = ((!yFlip) ? (-occlusionMeshScale) : occlusionMeshScale),
							z = 1f
						}), m_Material);
						cmd.DisableShaderKeyword("XR_OCCLUSION_MESH_COMBINED");
						m_Pass.StartSinglePass(cmd);
					}
				}
				else
				{
					global::UnityEngine.Mesh occlusionMesh = m_Pass.GetOcclusionMesh();
					if (occlusionMesh != null)
					{
						cmd.DrawMesh(occlusionMesh, global::UnityEngine.Matrix4x4.identity, m_Material);
					}
				}
			}
		}

		internal void UpdateCombinedMesh()
		{
			if (IsOcclusionMeshSupported())
			{
				int hashCode;
				if (m_Pass.viewCount < 2)
				{
					m_CombinedMesh = null;
					m_CombinedMeshHashCode = 0;
				}
				else if (!TryGetOcclusionMeshCombinedHashCode(out hashCode))
				{
					m_CombinedMesh = null;
					m_CombinedMeshHashCode = 0;
				}
				else if (!(m_CombinedMesh == null))
				{
					int combinedMeshHashCode = m_CombinedMeshHashCode;
					if (hashCode != combinedMeshHashCode)
					{
						CreateOcclusionMeshCombined();
						m_CombinedMeshHashCode = hashCode;
					}
				}
				else
				{
					CreateOcclusionMeshCombined();
					m_CombinedMeshHashCode = hashCode;
				}
			}
			else
			{
				m_CombinedMesh = null;
				m_CombinedMeshHashCode = 0;
			}
		}

		private bool IsOcclusionMeshSupported()
		{
			if (m_Pass.viewCount >= 1)
			{
				return m_Material != null;
			}
			return false;
		}

		private bool TryGetOcclusionMeshCombinedHashCode(out int hashCode)
		{
			hashCode = 17;
			XRPass pass = m_Pass;
			int num = 0;
			int viewCount;
			while (true)
			{
				viewCount = pass.viewCount;
				if (num >= viewCount)
				{
					break;
				}
				global::UnityEngine.Mesh occlusionMesh = m_Pass.GetOcclusionMesh(num);
				if (occlusionMesh != null)
				{
					int num2 = hashCode;
					hashCode = occlusionMesh.GetHashCode() + num2 * 23;
					pass = m_Pass;
					num++;
					continue;
				}
				hashCode = 0;
				break;
			}
			return num >= viewCount;
		}

		private void CreateOcclusionMeshCombined()
		{
			global::UnityEngine.Rendering.CoreUtils.Destroy(m_CombinedMesh);
			m_CombinedMesh = new global::UnityEngine.Mesh();
			m_CombinedMesh.indexFormat = global::UnityEngine.Rendering.IndexFormat.UInt16;
			XRPass pass = m_Pass;
			int num = 0;
			int num2 = 0;
			uint num3 = 0u;
			while (num < pass.viewCount)
			{
				global::UnityEngine.Mesh occlusionMesh = m_Pass.GetOcclusionMesh(num);
				int vertexCount = occlusionMesh.vertexCount;
				uint indexCount = occlusionMesh.GetIndexCount(0);
				pass = m_Pass;
				num++;
				num2 = vertexCount + num2;
				num3 = indexCount + num3;
			}
			global::UnityEngine.Vector3[] array = new global::UnityEngine.Vector3[num2];
			ushort[] array2 = new ushort[num3];
			XRPass pass2 = m_Pass;
			int num4 = 0;
			int num5 = 0;
			ushort num6 = 0;
			int num7 = 0;
			while (num4 < pass2.viewCount)
			{
				global::UnityEngine.Mesh occlusionMesh2 = m_Pass.GetOcclusionMesh(num4);
				int[] indices = occlusionMesh2.GetIndices(0);
				occlusionMesh2.vertices.CopyTo(array, num5);
				global::UnityEngine.Vector3[] vertices = occlusionMesh2.vertices;
				long num8 = 0L;
				int num9 = num5;
				while (num8 < vertices.Length)
				{
					if ((uint)((uint)num5 + -1L + (num8 + 1L)) >= (uint)array.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					array[num9].z = num4;
					vertices = occlusionMesh2.vertices;
					num8++;
					num9++;
				}
				int num10 = indices.Length;
				if ((long)((ulong)(uint)num10 << 32) >= 1L)
				{
					long num11 = (uint)num10;
					long num12 = (uint)num7;
					long num13 = 0L;
					int num14 = num7;
					long num15 = num10;
					while (true)
					{
						if (num11 == 0L)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						if ((uint)num12 >= (uint)array2.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						array2[num14] = (ushort)((ushort)(indices[(nint)num13] & 0xFFFF) + num6);
						if (num15 + -1L == 0L)
						{
							break;
						}
						num11 += -1L;
						num12++;
						num13++;
						num14++;
						num15 += -1L;
					}
				}
				int vertexCount2 = occlusionMesh2.vertexCount;
				int num16 = indices.Length;
				pass2 = m_Pass;
				num4++;
				num5 = vertexCount2 + num5;
				num6 = (ushort)((ushort)(vertexCount2 & 0xFFFF) + num6);
				num7 += num16;
			}
			m_CombinedMesh.vertices = array;
			m_CombinedMesh.SetIndices(array2, global::UnityEngine.MeshTopology.Triangles, 0);
		}
	}
}
