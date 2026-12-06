using J113D.Json;
using SA3D.Common.Converters;
using SA3D.Modeling.Structs;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Numerics;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace SA3D.Modeling.Convert.Weighted
{
	/// <summary>
	/// A single corner in a triangle
	/// </summary>
	[JsonConverter(typeof(JsonConverter))]
	public struct WeightedCorner : IEquatable<WeightedCorner>
	{
		/// <summary>
		/// Json converter
		/// </summary>
		public class JsonConverter : SimpleJsonObjectConverter<WeightedCorner>
		{
			private const string _vertexIndex = nameof(VertexIndex);
			private const string _diffuse = nameof(Diffuse);
			private const string _specular = nameof(Specular);
			private const string _texCoord = nameof(TexCoord);
			private const string _attributes1 = nameof(Attributes1);
			private const string _attributes2 = nameof(Attributes2);
			private const string _attributes3 = nameof(Attributes3);

			/// <inheritdoc/>
			public override ReadOnlyDictionary<string, PropertyDefinition> PropertyDefinitions { get; } = new(new Dictionary<string, PropertyDefinition>()
			{
				{ _vertexIndex, new(PropertyTokenType.Number, (ushort)0) },
				{ _diffuse, new(PropertyTokenType.String, DefaultDiffuse) },
				{ _specular, new(PropertyTokenType.String, DefaultSpecular) },
				{ _texCoord, new(PropertyTokenType.String, Vector2.Zero) },
				{ _attributes1, new(PropertyTokenType.String, (ushort)0) },
				{ _attributes2, new(PropertyTokenType.String, (ushort)0) },
				{ _attributes3, new(PropertyTokenType.String, (ushort)0) },
			});

			/// <inheritdoc/>
			protected override object? ReadValue(ref Utf8JsonReader reader, string propertyName, ReadOnlyDictionary<string, object?> values, JsonSerializerOptions options)
			{
				switch(propertyName)
				{
					case _vertexIndex:
						return reader.GetUInt16();
					case _diffuse:
					case _specular:
						return JsonSerializer.Deserialize<Color>(ref reader, options);
					case _texCoord:
						return JsonSerializer.Deserialize<Vector2>(ref reader, options);
					case _attributes1:
					case _attributes2:
					case _attributes3:
						return UInt16HexConverter.ConvertFrom(reader.GetString()!, propertyName);
					default:
						throw new InvalidPropertyException();

				}
			}

			/// <inheritdoc/>
			protected override WeightedCorner Create(ReadOnlyDictionary<string, object?> values)
			{
				return new()
				{
					VertexIndex = (ushort)values[_vertexIndex]!,
					Diffuse = (Color)values[_diffuse]!,
					Specular = (Color)values[_specular]!,
					TexCoord = (Vector2)values[_texCoord]!,
					Attributes1 = (ushort)values[_attributes1]!,
					Attributes2 = (ushort)values[_attributes2]!,
					Attributes3 = (ushort)values[_attributes3]!
				};
			}

			/// <inheritdoc/>
			protected override void WriteValues(Utf8JsonWriter writer, WeightedCorner value, JsonSerializerOptions options)
			{
				writer.WriteNumber(_vertexIndex, value.VertexIndex);

				if(value.Diffuse != DefaultDiffuse)
				{
					writer.WritePropertyName(_diffuse);
					JsonSerializer.Serialize(writer, value.Diffuse, options);
				}

				if(value.Specular != DefaultSpecular)
				{
					writer.WritePropertyName(_specular);
					JsonSerializer.Serialize(writer, value.Specular, options);
				}

				if(value.TexCoord != Vector2.Zero)
				{
					writer.WritePropertyName(_texCoord);
					JsonSerializer.Serialize(writer, value.TexCoord, options);
				}

				if(value.Attributes1 != 0)
				{
					writer.WriteString(_attributes1, UInt16HexConverter.ConvertTo(value.Attributes1));
				}

				if(value.Attributes2 != 0)
				{
					writer.WriteString(_attributes2, UInt16HexConverter.ConvertTo(value.Attributes2));
				}

				if(value.Attributes3 != 0)
				{
					writer.WriteString(_attributes3, UInt16HexConverter.ConvertTo(value.Attributes3));
				}
			}
		}

		/// <summary>
		/// Default color for <see cref="Diffuse"/>.
		/// </summary>
		public static readonly Color DefaultDiffuse = Color.ColorWhite;

		/// <summary>
		/// Default color for <see cref="Specular"/>.
		/// </summary>
		public static readonly Color DefaultSpecular = Color.ColorBlack;


		/// <summary>
		/// Vertex index.
		/// </summary>
		public ushort VertexIndex { get; set; }

		/// <summary>
		/// Diffuse color.
		/// </summary>
		public Color Diffuse { get; set; }

		/// <summary>
		/// Specular color.
		/// </summary>
		public Color Specular { get; set; }

		/// <summary>
		/// Coordinates for texture rendering.
		/// </summary>
		public Vector2 TexCoord { get; set; }

		/// <summary>
		/// First custom attribute
		/// </summary>
		public ushort Attributes1 { get; set; }

		/// <summary>
		/// Second custom attribute
		/// </summary>
		public ushort Attributes2 { get; set; }

		/// <summary>
		/// Third custom attribute
		/// </summary>
		public ushort Attributes3 { get; set; }


		/// <summary>
		/// Creates a new weighted corner.
		/// </summary>
		/// <param name="vertexIndex">Vertex index.</param>
		/// <param name="diffuse">Diffuse color.</param>
		/// <param name="specular">Specular color.</param>
		/// <param name="texcoord">Coordinates for texture rendering.</param>
		public WeightedCorner(ushort vertexIndex, Color diffuse, Color specular, Vector2 texcoord)
		{
			VertexIndex = vertexIndex;
			Diffuse = diffuse;
			Specular = specular;
			TexCoord = texcoord;
		}

		/// <summary>
		/// Creates a new weighted corner.
		/// </summary>
		/// <param name="vertexIndex">Vertex index.</param>
		/// <param name="diffuse">Color.</param>
		/// <param name="texcoord">Coordinates for texture rendering.</param>
		public WeightedCorner(ushort vertexIndex, Color diffuse, Vector2 texcoord)
		{
			VertexIndex = vertexIndex;
			Diffuse = diffuse;
			Specular = DefaultSpecular;
			TexCoord = texcoord;
		}

		/// <summary>
		/// Creates a new white weighted corner with default values
		/// </summary>
		/// <param name="vertexIndex">Vertex index.</param>
		public WeightedCorner(ushort vertexIndex)
		{
			VertexIndex = vertexIndex;
			Diffuse = DefaultDiffuse;
			Specular = DefaultSpecular;
			TexCoord = Vector2.Zero;
		}


		/// <inheritdoc/>
		public override readonly bool Equals(object? obj)
		{
			return obj is WeightedCorner corner &&
				   VertexIndex == corner.VertexIndex &&
				   Diffuse == corner.Diffuse &&
				   Specular == corner.Specular &&
				   TexCoord == corner.TexCoord &&
				   Attributes1 == corner.Attributes1 &&
				   Attributes2 == corner.Attributes2 &&
				   Attributes3 == corner.Attributes3;
		}

		/// <inheritdoc/>
		public override readonly int GetHashCode()
		{
			return HashCode.Combine(
				VertexIndex,
				Diffuse,
				Specular,
				TexCoord,
				Attributes1,
				Attributes2,
				Attributes3
			);
		}

		/// <inheritdoc/>
		readonly bool IEquatable<WeightedCorner>.Equals(WeightedCorner other)
		{
			return Equals(other);
		}

		/// <summary>
		/// Compares two corners for equality.
		/// </summary>
		/// <param name="l">Lefthand corners.</param>
		/// <param name="r">Righthand corners.</param>
		/// <returns>Whether the two corners are equal.</returns>
		public static bool operator ==(WeightedCorner l, WeightedCorner r)
		{
			return l.Equals(r);
		}

		/// <summary>
		/// Compares two corners for inequality.
		/// </summary>
		/// <param name="l">Lefthand corners.</param>
		/// <param name="r">Righthand corners.</param>
		/// <returns>Whether the two corners are inequal.</returns>
		public static bool operator !=(WeightedCorner l, WeightedCorner r)
		{
			return !l.Equals(r);
		}


		/// <inheritdoc/>
		public override readonly string ToString()
		{
			return $"{VertexIndex}: \t{Diffuse}, \t{Specular} \t{TexCoord.DebugString()}";
		}
	}
}
