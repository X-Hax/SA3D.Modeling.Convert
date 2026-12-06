using J113D.Json;
using SA3D.Common.Converters;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Numerics;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace SA3D.Modeling.Convert.Weighted
{
	/// <summary>
	/// Vertex with a position, direction and weight values.
	/// </summary>
	[JsonConverter(typeof(JsonConverter))]
	public struct WeightedVertex : IEquatable<WeightedVertex>, ICloneable
	{
		/// <summary>
		/// Json converters
		/// </summary>
		public class JsonConverter : SimpleJsonObjectConverter<WeightedVertex>
		{
			private const string _position = nameof(Position);
			private const string _normal = nameof(Normal);
			private const string _weights = nameof(Weights);
			private const string _userAttributes = nameof(UserAttributes);


			/// <inheritdoc/>
			public override ReadOnlyDictionary<string, PropertyDefinition> PropertyDefinitions { get; } = new(new Dictionary<string, PropertyDefinition>()
			{
				{ _position, new(PropertyTokenType.String, Vector3.Zero) },
				{ _normal, new(PropertyTokenType.String, DefaultNormal) },
				{ _weights, new(PropertyTokenType.Object, null, true) },
				{ _userAttributes, new(PropertyTokenType.String, 0u) },
			});

			/// <inheritdoc/>
			protected override object? ReadValue(ref Utf8JsonReader reader, string propertyName, ReadOnlyDictionary<string, object?> values, JsonSerializerOptions options)
			{
				switch(propertyName)
				{
					case _position:
					case _normal:
						return JsonSerializer.Deserialize<Vector3>(ref reader, options);
					case _weights:
						return JsonSerializer.Deserialize<float[]?>(ref reader, options);
					case _userAttributes:
						return UInt32HexConverter.ConvertFrom(reader.GetString()!, propertyName);
					default:
						throw new InvalidPropertyException();
				}
			}

			/// <inheritdoc/>
			protected override WeightedVertex Create(ReadOnlyDictionary<string, object?> values)
			{
				return new()
				{
					Position = (Vector3)values[_position]!,
					Normal = (Vector3)values[_normal]!,
					Weights = (float[]?)values[_weights],
					UserAttributes = (uint)values[_userAttributes]!,
				};
			}

			/// <inheritdoc/>
			protected override void WriteValues(Utf8JsonWriter writer, WeightedVertex value, JsonSerializerOptions options)
			{
				writer.WritePropertyName(_position);
				JsonSerializer.Serialize(writer, value.Position, options);

				if(value.Normal != DefaultNormal)
				{
					writer.WritePropertyName(_normal);
					JsonSerializer.Serialize(writer, value.Normal, options);
				}

				if(value.Weights != null)
				{
					writer.WritePropertyName(_weights);
					JsonSerializer.Serialize(writer, value.Weights, options);
				}

				if(value.UserAttributes != 0)
				{
					writer.WriteString(_userAttributes, UInt32HexConverter.ConvertTo(value.UserAttributes));
				}
			}
		}

		/// <summary>
		/// Default normal direction for weighted vertices.
		/// </summary>
		public static readonly Vector3 DefaultNormal = Vector3.UnitY;


		/// <summary>
		/// Position in 3D space.
		/// </summary>
		public Vector3 Position { get; set; }

		/// <summary>
		/// Normalized direction.
		/// </summary>
		public Vector3 Normal { get; set; }

		/// <summary>
		/// Weights per node based on the node weight map defined by the mesh the vertex belong to. <br/>
		/// The weights array should be one larger than the node weight map, with 0 indicating the directly attached node. <br/>
		/// <see langword="null"/> indicates no weights (basically the same as [1, 0...])
		/// </summary>
		public float[]? Weights { get; set; }

		/// <summary>
		/// User attributes for custom usage
		/// </summary>
		public uint UserAttributes { get; set; }


		/// <summary>
		/// Create a new vertex with no weight values.
		/// </summary>
		/// <param name="position">Position in 3D space.</param>
		/// <param name="normal">Normalized direction.</param>
		public WeightedVertex(Vector3 position, Vector3 normal)
		{
			Position = position;
			Normal = normal;
			Weights = null;
		}

		/// <summary>
		/// Create a new vertex with empty weight values.
		/// </summary>
		/// <param name="position">Position in 3D space.</param>
		/// <param name="normal">Normalized direction.</param>
		/// <param name="nodeCount">Number of nodes that this vertex covers.</param>
		public WeightedVertex(Vector3 position, Vector3 normal, int nodeCount)
		{
			Position = position;
			Normal = normal;
			Weights = new float[nodeCount];
		}

		/// <summary>
		/// Create a new vertex.
		/// </summary>
		/// <param name="position">Position in 3D space.</param>
		/// <param name="normal">Normalized direction.</param>
		/// <param name="weights">Weight values to use.</param>
		public WeightedVertex(Vector3 position, Vector3 normal, float[]? weights)
		{
			Position = position;
			Normal = normal;
			Weights = weights;
		}


		/// <summary>
		/// Returns a clone of the vertex with a normalized normal
		/// </summary>
		/// <returns></returns>
		public readonly WeightedVertex Normalized()
		{
			return new(Position, Vector3.Normalize(Normal), (float[]?)Weights?.Clone());
		}

		/// <summary>
		/// Checks whether the vertex has more than one weight.
		/// </summary>
		/// <returns>Whether the vertex has more than one weight.</returns>
		public readonly bool IsWeighted()
		{
			if(Weights == null)
			{
				return false;
			}

			bool oneWeight = false;
			for(int i = 0; i < Weights.Length; i++)
			{
				if(Weights[i] > 0f)
				{
					if(oneWeight)
					{
						return true;
					}

					oneWeight = true;
				}
			}

			return false;
		}

		/// <summary>
		/// Gets the number of weight values greater than 0.
		/// </summary>
		/// <returns>The number of weight values greater than 0.</returns>
		public readonly int GetWeightCount()
		{
			if(Weights == null)
			{
				return 0;
			}

			int count = 0;
			for(int i = 0; i < Weights.Length; i++)
			{
				float weight = Weights[i];
				if(weight > 0f)
				{
					count++;
				}
			}

			return count;
		}

		/// <summary>
		/// Compiles an array of node indices mapped to their weight values for weights greater than 0.
		/// </summary>
		/// <returns>The mapped weight values.</returns>
		/// <exception cref="InvalidOperationException"/>
		public readonly (int nodeIndex, float weight)[] GetWeightMap()
		{
			if(Weights == null)
			{
				throw new InvalidOperationException();
			}

			List<(int nodeIndex, float weight)> result = [];
			for(int i = 0; i < Weights.Length; i++)
			{
				float weight = Weights[i];
				if(weight > 0f)
				{
					result.Add((i, weight));
				}
			}

			return result.ToArray();
		}

		/// <summary>
		/// Determines the index of the first weight greater than 0.
		/// </summary>
		/// <returns>The index of the first weight greater than 0</returns>
		/// <exception cref="InvalidOperationException"/>
		public readonly int GetFirstWeightIndex()
		{
			if(Weights == null)
			{
				throw new InvalidOperationException();
			}

			for(int i = 0; i < Weights.Length; i++)
			{
				if(Weights[i] > 0f)
				{
					return i;
				}
			}

			return -1;
		}

		/// <summary>
		/// Determines the index of the last weight greater than 0.
		/// </summary>
		/// <returns>The index of the last weight greater than 0</returns>
		/// <exception cref="InvalidOperationException"/>
		public readonly int GetLastWeightIndex()
		{
			if(Weights == null)
			{
				throw new InvalidOperationException();
			}

			for(int i = Weights.Length - 1; i >= 0; i--)
			{
				if(Weights[i] > 0f)
				{
					return i;
				}
			}

			return -1;
		}

		/// <summary>
		/// Determines the index of the greatest weight greater than 0. If all weights are 0, it will return -1.
		/// </summary>
		/// <returns>The index of the greatest weight greater than 0.</returns>
		/// <exception cref="InvalidOperationException"/>
		public readonly int GetMaxWeightIndex()
		{
			if(Weights == null)
			{
				throw new InvalidOperationException();
			}

			int result = -1;
			float weightCheck = 0;
			for(int i = 0; i < Weights.Length; i++)
			{
				float weight = Weights[i];
				if(weight > weightCheck)
				{
					weightCheck = weight;
					result = i;
				}
			}

			return result;
		}

		/// <summary>
		/// Normalizes the weights.
		/// </summary>
		public readonly void NormalizeWeights()
		{
			if(Weights == null)
			{
				return;
			}

			float total = 0;

			for(int i = 0; i < Weights.Length; i++)
			{
				total += Weights[i];
			}

			if(total == 1f)
			{
				return;
			}

			float fac = 1f / total;
			for(int i = 0; i < Weights.Length; i++)
			{
				Weights[i] *= fac;
			}
		}

		/// <summary>
		/// Normalizes and rounds the weights so their packed (0 - 255 instead of 0.0 - 1.0) values add up to exactly 255.
		/// </summary>
		public readonly void NormalizedPackedWeights()
		{
			const float fac = 1f / 255f;

			if(Weights == null)
			{
				return;
			}

			NormalizeWeights();

			int[] packedWeights = new int[Weights.Length];
			int total = 0;
			int weightCount = 0;

			for(int i = 0; i < Weights.Length; i++)
			{
				float weight = Weights[i];
				if(weight == 0)
				{
					continue;
				}

				int packedWeight = (int)Math.Round(weight * 255f);
				packedWeights[i] = packedWeight;
				total += packedWeight;
				weightCount++;
			}

			if(total != 255)
			{
				int dif = 255 - total;

				int lowerDifPerVert = dif / weightCount;
				int upperDifPerVert = lowerDifPerVert + (dif > 0 ? 1 : -1);
				int upperDifVerts = int.Abs(dif) % weightCount;

				int weightNum = 0;
				for(int i = 0; i < packedWeights.Length; i++)
				{
					int packedWeight = packedWeights[i];
					if(packedWeight != 0)
					{
						if(weightNum < upperDifVerts)
						{
							packedWeight += upperDifPerVert;
						}
						else
						{
							packedWeight += lowerDifPerVert;
						}

						packedWeights[i] = packedWeight;

						weightNum++;
					}
				}
			}

			for(int i = 0; i < Weights.Length; i++)
			{
				Weights[i] = packedWeights[i] * fac;
			}
		}

		#region Comparisons

		/// <inheritdoc/>
		public override readonly bool Equals(object? obj)
		{
			return obj is WeightedVertex vertex &&
				   Position.Equals(vertex.Position) &&
				   Normal.Equals(vertex.Normal) &&
				   EqualityComparer<float[]?>.Default.Equals(Weights, vertex.Weights);
		}

		/// <inheritdoc/>
		public override readonly int GetHashCode()
		{
			return HashCode.Combine(Position, Normal, Weights);
		}

		readonly bool IEquatable<WeightedVertex>.Equals(WeightedVertex other)
		{
			return Equals(other);
		}

		/// <summary>
		/// Compares two weighted vertices for equality.
		/// </summary>
		/// <param name="left">Lefthand vertex.</param>
		/// <param name="right">Righthand vertex.</param>
		/// <returns>Whether the vertices are equal.</returns>
		public static bool operator ==(WeightedVertex left, WeightedVertex right)
		{
			return left.Equals(right);
		}

		/// <summary>
		/// Compares two weighted vertices for inequality.
		/// </summary>
		/// <param name="left">Lefthand vertex.</param>
		/// <param name="right">Righthand vertex.</param>
		/// <returns>Whether the vertices are inequal.</returns>
		public static bool operator !=(WeightedVertex left, WeightedVertex right)
		{
			return !(left == right);
		}

		#endregion

		/// <summary>
		/// Creates a clone of the vertex.
		/// </summary>
		/// <returns>The cloned vertex.</returns>
		public readonly WeightedVertex Clone()
		{
			return new(Position, Normal, (float[]?)Weights?.Clone());
		}

		readonly object ICloneable.Clone()
		{
			return Clone();
		}

		/// <inheritdoc/>
		public override readonly string ToString()
		{
			if(Weights == null)
			{
				return "NULL";
			}

			int weightCount = 0;
			string result = "";

			for(int i = 0; i < Weights.Length; i++)
			{
				float weight = Weights[i];
				if(weight == 0f)
				{
					continue;
				}

				weightCount++;
				result += i + ", ";
			}

			return $"{weightCount} - {result}";
		}

	}
}
