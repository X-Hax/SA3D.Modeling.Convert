using J113D.Json;
using SA3D.Modeling.Convert.Weighted;
using SA3D.Modeling.Mesh.Chunk;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace SA3D.Modeling.Convert
{
	/// <summary>
	/// Mesh conversion options
	/// </summary>
	[JsonConverter(typeof(JsonConverter))]
	public class MeshConversionInfo
	{
		/// <summary>
		/// Json converter
		/// </summary>
		public class JsonConverter : SimpleJsonObjectConverter<MeshConversionInfo>
		{
			private const string _mesh = nameof(Mesh);
			private const string _attachedNodeIndex = nameof(AttachedNodeIndex);
			private const string _hasNormals = nameof(HasNormals);
			private const string _hasVertexUserAttributes = nameof(HasVertexUserAttributes);
			private const string _hasDiffuseColors = nameof(HasDiffuseColors);
			private const string _hasSpecularColors = nameof(HasSpecularColors);
			private const string _volumeMesh = nameof(VolumeMesh);
			private const string _chunkVertexType = nameof(ChunkVertexType);
			private const string _noBounds = nameof(NoBounds);

			/// <inheritdoc/>
			public override ReadOnlyDictionary<string, PropertyDefinition> PropertyDefinitions { get; } = new(new Dictionary<string, PropertyDefinition>()
			{
				{ _mesh, new(PropertyTokenType.Object, null) },
				{ _attachedNodeIndex, new(PropertyTokenType.Number, 0) },
				{ _hasNormals, new(PropertyTokenType.Bool, false) },
				{ _hasVertexUserAttributes, new(PropertyTokenType.Bool, false) },
				{ _hasDiffuseColors, new(PropertyTokenType.Bool, false) },
				{ _hasSpecularColors, new(PropertyTokenType.Bool, false) },
				{ _volumeMesh, new(PropertyTokenType.Bool, false) },
				{ _chunkVertexType, new(PropertyTokenType.String | PropertyTokenType.Number, VertexChunkType.Blank) },
				{ _noBounds, new(PropertyTokenType.Bool, false) },
			});

			/// <inheritdoc/>
			protected override object? ReadValue(ref Utf8JsonReader reader, string propertyName, ReadOnlyDictionary<string, object?> values, JsonSerializerOptions options)
			{
				switch(propertyName)
				{
					case _mesh:
						return JsonSerializer.Deserialize<WeightedMesh>(ref reader, options);
					case _attachedNodeIndex:
						return reader.GetInt32();
					case _hasNormals:
					case _hasVertexUserAttributes:
					case _hasDiffuseColors:
					case _hasSpecularColors:
					case _volumeMesh:
					case _noBounds:
						return reader.GetBoolean();
					case _chunkVertexType:
						return JsonSerializer.Deserialize<VertexChunkType>(ref reader, options);
					default:
						throw new InvalidPropertyException();
				}
			}

			/// <inheritdoc/>
			protected override MeshConversionInfo Create(ReadOnlyDictionary<string, object?> values)
			{
				return new((WeightedMesh)values[_mesh]!)
				{
					AttachedNodeIndex = (int)values[_attachedNodeIndex]!,
					HasNormals = (bool)values[_hasNormals]!,
					HasVertexUserAttributes = (bool)values[_hasVertexUserAttributes]!,
					HasDiffuseColors = (bool)values[_hasDiffuseColors]!,
					HasSpecularColors = (bool)values[_hasSpecularColors]!,
					VolumeMesh = (bool)values[_volumeMesh]!,
					ChunkVertexType = (VertexChunkType)values[_chunkVertexType]!,
					NoBounds = (bool)values[_noBounds]!,
				};
			}

			/// <inheritdoc/>
			protected override void WriteValues(Utf8JsonWriter writer, MeshConversionInfo value, JsonSerializerOptions options)
			{
				writer.WriteNumber(_attachedNodeIndex, value.AttachedNodeIndex);

				if(value.HasNormals)
				{
					writer.WriteBoolean(_hasNormals, value.HasNormals);
				}

				if(value.HasVertexUserAttributes)
				{
					writer.WriteBoolean(_hasVertexUserAttributes, value.HasVertexUserAttributes);
				}

				if(value.HasDiffuseColors)
				{
					writer.WriteBoolean(_hasDiffuseColors, value.HasDiffuseColors);
				}

				if(value.HasSpecularColors)
				{
					writer.WriteBoolean(_hasSpecularColors, value.HasSpecularColors);
				}

				if(value.VolumeMesh)
				{
					writer.WriteBoolean(_volumeMesh, value.VolumeMesh);
				}

				if(value.ChunkVertexType != default)
				{
					writer.WritePropertyName(_chunkVertexType);
					JsonSerializer.Serialize(writer, value.ChunkVertexType, options);
				}

				if(value.NoBounds)
				{
					writer.WriteBoolean(_noBounds, value.NoBounds);
				}

				writer.WritePropertyName(_mesh);
				JsonSerializer.Serialize(writer, value.Mesh, options);
			}
		}

		/// <summary>
		/// Mesh to convert
		/// </summary>
		public WeightedMesh Mesh { get; set; }

		/// <summary>
		/// Index to the node at which the mesh is attached
		/// </summary>
		public int AttachedNodeIndex { get; set; }


		/// <summary>
		/// Whether the mesh has normals (even if all normals point in the same direction).
		/// </summary>
		public bool HasNormals { get; set; }

		/// <summary>
		/// Whether vertices have user attributes
		/// </summary>
		public bool HasVertexUserAttributes { get; set; }

		/// <summary>
		/// Whether the mesh has diffuse colors (even if they are all white).
		/// </summary>
		public bool HasDiffuseColors { get; set; }

		/// <summary>
		/// Whether the mesh has specular colors (even if they are all black).
		/// </summary>
		public bool HasSpecularColors { get; set; }

		/// <summary>
		/// Whether the mesh is a (chunk-) volume mesh
		/// </summary>
		public bool VolumeMesh { get; set; }

		/// <summary>
		/// Chunk vertex type converted from / to convert to
		/// </summary>
		public VertexChunkType ChunkVertexType { get; set; }

		/// <summary>
		/// Resulting mesh data will have no bounds calculated.
		/// </summary>
		public bool NoBounds { get; set; }


		/// <summary>
		/// Initializes a new instance of the <see cref="MeshConversionInfo"/> class with a mesh
		/// </summary>
		/// <param name="mesh"></param>
		public MeshConversionInfo(WeightedMesh mesh)
		{
			Mesh = mesh;
		}

		/// <inheritdoc/>
		public override string ToString()
		{
			return Mesh.ToString();
		}
	}
}
