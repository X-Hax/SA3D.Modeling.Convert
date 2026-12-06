using J113D.Json;
using SA3D.Modeling.Mesh;
using SA3D.Modeling.Mesh.Ginja.Parameters;
using SA3D.Modeling.Structs;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace SA3D.Modeling.Convert.Weighted
{
	/// <summary>
	/// Material (surface rendering) properties for a weighted mesh.
	/// </summary>
	[JsonConverter(typeof(JsonConverter))]
	public struct WeightedMaterial : IEquatable<WeightedMaterial>
	{
		/// <summary>
		/// Json converter
		/// </summary>
		public class JsonConverter : SimpleJsonObjectConverter<WeightedMaterial>
		{
			private const string _diffuse = nameof(Diffuse);
			private const string _specular = nameof(Specular);
			private const string _specularExponent = nameof(SpecularExponent);
			private const string _ambient = nameof(Ambient);
			private const string _textureIndex = nameof(TextureIndex);
			private const string _textureFilterMode = nameof(TextureFilterMode);
			private const string _mipmapDistanceMultiplier = nameof(MipmapDistanceMultiplier);
			private const string _sourceBlendMode = nameof(SourceBlendMode);
			private const string _destinationBlendMode = nameof(DestinationBlendMode);
			private const string _texcoordPrecisionLevel = nameof(TexcoordPrecisionLevel);
			private const string _polygonAttributeCount = nameof(PolygonAttributeCount);
			private const string _alphaMode = nameof(AlphaMode);
			private const string _doubleSided = nameof(DoubleSided);
			private const string _useTexture = nameof(UseTexture);
			private const string _anisotropicFiltering = nameof(AnisotropicFiltering);
			private const string _clampU = nameof(ClampU);
			private const string _clampV = nameof(ClampV);
			private const string _mirrorU = nameof(MirrorU);
			private const string _mirrorV = nameof(MirrorV);
			private const string _environmentMapping = nameof(EnvironmentMapping);
			private const string _ignoreLighting = nameof(IgnoreLighting);
			private const string _ignoreAmbient = nameof(IgnoreAmbient);
			private const string _ignoreSpecular = nameof(IgnoreSpecular);
			private const string _flatShading = nameof(FlatShading);
			private const string _forceIncludeTextureCoordinates = nameof(ForceIncludeTextureCoordinates);
			private const string _ginjaUseVertexColorForDiffuse = nameof(GinjaUseVertexColorForDiffuse);
			private const string _ginjaUseVertexColorForAmbient = nameof(GinjaUseVertexColorForAmbient);
			private const string _ginjaTevStageParameter = nameof(GinjaTevStageParameter);
			private const string _ginjaTexGenParameter = nameof(GinjaTexGenParameter);

			/// <inheritdoc/>
			public override ReadOnlyDictionary<string, PropertyDefinition> PropertyDefinitions { get; } = new(new Dictionary<string, PropertyDefinition>()
			{
				{ _diffuse, new(PropertyTokenType.String, DefaultValues.Diffuse) },
				{ _specular, new(PropertyTokenType.String, DefaultValues.Specular) },
				{ _specularExponent, new(PropertyTokenType.Number, DefaultValues.SpecularExponent) },
				{ _ambient, new(PropertyTokenType.String, DefaultValues.Ambient) },
				{ _textureIndex, new(PropertyTokenType.Number, DefaultValues.TextureIndex) },
				{ _textureFilterMode, new(PropertyTokenType.String, DefaultValues.TextureFilterMode) },
				{ _mipmapDistanceMultiplier, new(PropertyTokenType.Number, DefaultValues.MipmapDistanceMultiplier) },
				{ _sourceBlendMode, new(PropertyTokenType.String, DefaultValues.SourceBlendMode) },
				{ _destinationBlendMode, new(PropertyTokenType.String, DefaultValues.DestinationBlendMode) },
				{ _texcoordPrecisionLevel, new(PropertyTokenType.Number, DefaultValues.TexcoordPrecisionLevel) },
				{ _polygonAttributeCount, new(PropertyTokenType.Number, DefaultValues.PolygonAttributeCount) },
				{ _alphaMode, new(PropertyTokenType.String, DefaultValues.AlphaMode) },
				{ _doubleSided, new(PropertyTokenType.Bool, DefaultValues.DoubleSided) },
				{ _useTexture, new(PropertyTokenType.Bool, DefaultValues.UseTexture) },
				{ _anisotropicFiltering, new(PropertyTokenType.Bool, DefaultValues.AnisotropicFiltering) },
				{ _clampU, new(PropertyTokenType.Bool, DefaultValues.ClampU) },
				{ _clampV, new(PropertyTokenType.Bool, DefaultValues.ClampV) },
				{ _mirrorU, new(PropertyTokenType.Bool, DefaultValues.MirrorU) },
				{ _mirrorV, new(PropertyTokenType.Bool, DefaultValues.MirrorV) },
				{ _environmentMapping, new(PropertyTokenType.Bool, DefaultValues.EnvironmentMapping) },
				{ _ignoreLighting, new(PropertyTokenType.Bool, DefaultValues.IgnoreLighting) },
				{ _ignoreAmbient, new(PropertyTokenType.Bool, DefaultValues.IgnoreAmbient) },
				{ _ignoreSpecular, new(PropertyTokenType.Bool, DefaultValues.IgnoreSpecular) },
				{ _flatShading, new(PropertyTokenType.Bool, DefaultValues.FlatShading) },
				{ _forceIncludeTextureCoordinates, new(PropertyTokenType.Bool, DefaultValues.ForceIncludeTextureCoordinates) },
				{ _ginjaUseVertexColorForDiffuse, new(PropertyTokenType.Bool, DefaultValues.GinjaUseVertexColorForDiffuse) },
				{ _ginjaUseVertexColorForAmbient, new(PropertyTokenType.Bool, DefaultValues.GinjaUseVertexColorForAmbient) },
				{ _ginjaTevStageParameter, new(PropertyTokenType.Object, DefaultValues.GinjaTevStageParameter) },
				{ _ginjaTexGenParameter, new(PropertyTokenType.Object, DefaultValues.GinjaTexGenParameter) },
			});

			/// <inheritdoc/>
			protected override object? ReadValue(ref Utf8JsonReader reader, string propertyName, ReadOnlyDictionary<string, object?> values, JsonSerializerOptions options)
			{
				switch(propertyName)
				{
					case _diffuse:
					case _specular:
					case _ambient:
						return JsonSerializer.Deserialize<Color>(ref reader, options);
					case _specularExponent:
					case _mipmapDistanceMultiplier:
						return reader.GetSingle();
					case _textureIndex:
						return reader.GetUInt32();
					case _textureFilterMode:
						return JsonSerializer.Deserialize<FilterMode>(ref reader, options);
					case _sourceBlendMode:
					case _destinationBlendMode:
						return JsonSerializer.Deserialize<BlendMode>(ref reader, options);
					case _texcoordPrecisionLevel:
					case _polygonAttributeCount:
						return reader.GetByte();
					case _alphaMode:
						return JsonSerializer.Deserialize<AlphaMode>(ref reader, options);
					case _doubleSided:
					case _useTexture:
					case _anisotropicFiltering:
					case _clampU:
					case _clampV:
					case _mirrorU:
					case _mirrorV:
					case _environmentMapping:
					case _ignoreLighting:
					case _ignoreAmbient:
					case _ignoreSpecular:
					case _flatShading:
					case _forceIncludeTextureCoordinates:
					case _ginjaUseVertexColorForDiffuse:
					case _ginjaUseVertexColorForAmbient:
						return reader.GetBoolean();
					case _ginjaTevStageParameter:
						return JsonSerializer.Deserialize<GinjaTevStageParameter>(ref reader, options);
					case _ginjaTexGenParameter:
						return JsonSerializer.Deserialize<GinjaTexGenParameter>(ref reader, options);
					default:
						throw new InvalidPropertyException();

				}
			}

			/// <inheritdoc/>
			protected override WeightedMaterial Create(ReadOnlyDictionary<string, object?> values)
			{
				return new()
				{
					Diffuse = (Color)values[_diffuse]!,
					Specular = (Color)values[_specular]!,
					SpecularExponent = (float)values[_specularExponent]!,
					Ambient = (Color)values[_ambient]!,
					TextureIndex = (uint)values[_textureIndex]!,
					TextureFilterMode = (FilterMode)values[_textureFilterMode]!,
					MipmapDistanceMultiplier = (float)values[_mipmapDistanceMultiplier]!,
					SourceBlendMode = (BlendMode)values[_sourceBlendMode]!,
					DestinationBlendMode = (BlendMode)values[_destinationBlendMode]!,
					TexcoordPrecisionLevel = (byte)values[_texcoordPrecisionLevel]!,
					PolygonAttributeCount = (byte)values[_polygonAttributeCount]!,
					AlphaMode = (AlphaMode)values[_alphaMode]!,
					DoubleSided = (bool)values[_doubleSided]!,
					UseTexture = (bool)values[_useTexture]!,
					AnisotropicFiltering = (bool)values[_anisotropicFiltering]!,
					ClampU = (bool)values[_clampU]!,
					ClampV = (bool)values[_clampV]!,
					MirrorU = (bool)values[_mirrorU]!,
					MirrorV = (bool)values[_mirrorV]!,
					EnvironmentMapping = (bool)values[_environmentMapping]!,
					IgnoreLighting = (bool)values[_ignoreLighting]!,
					IgnoreAmbient = (bool)values[_ignoreAmbient]!,
					IgnoreSpecular = (bool)values[_ignoreSpecular]!,
					FlatShading = (bool)values[_flatShading]!,
					ForceIncludeTextureCoordinates = (bool)values[_forceIncludeTextureCoordinates]!,
					GinjaUseVertexColorForDiffuse = (bool)values[_ginjaUseVertexColorForDiffuse]!,
					GinjaUseVertexColorForAmbient = (bool)values[_ginjaUseVertexColorForAmbient]!,
					GinjaTevStageParameter = (GinjaTevStageParameter)values[_ginjaTevStageParameter]!,
					GinjaTexGenParameter = (GinjaTexGenParameter)values[_ginjaTexGenParameter]!,
				};
			}

			/// <inheritdoc/>
			protected override void WriteValues(Utf8JsonWriter writer, WeightedMaterial value, JsonSerializerOptions options)
			{
				void Serialize<T>(string name, T propertyValue, T defaultValue) where T : struct
				{
					if(!propertyValue.Equals(defaultValue))
					{
						writer.WritePropertyName(name);
						JsonSerializer.Serialize(writer, propertyValue, options);
					}
				}

				void WriteBool(string name, bool propertyValue)
				{
					if(propertyValue)
					{
						writer.WriteBoolean(name, propertyValue);
					}
				}


				Serialize(_diffuse, value.Diffuse, DefaultValues.Diffuse);
				Serialize(_specular, value.Specular, DefaultValues.Specular);

				if(value.SpecularExponent != DefaultValues.SpecularExponent)
				{
					writer.WriteNumber(_specularExponent, value.SpecularExponent);
				}

				Serialize(_ambient, value.Ambient, DefaultValues.Ambient);

				if(value.TextureIndex != DefaultValues.TextureIndex)
				{
					writer.WriteNumber(_textureIndex, value.TextureIndex);
				}

				Serialize(_textureFilterMode, value.TextureFilterMode, DefaultValues.TextureFilterMode);

				if(value.MipmapDistanceMultiplier != DefaultValues.MipmapDistanceMultiplier)
				{
					writer.WriteNumber(_mipmapDistanceMultiplier, value.MipmapDistanceMultiplier);
				}

				Serialize(_sourceBlendMode, value.SourceBlendMode, DefaultValues.SourceBlendMode);
				Serialize(_destinationBlendMode, value.DestinationBlendMode, DefaultValues.DestinationBlendMode);

				if(value.TexcoordPrecisionLevel != DefaultValues.TexcoordPrecisionLevel)
				{
					writer.WriteNumber(_texcoordPrecisionLevel, value.TexcoordPrecisionLevel);
				}

				if(value.PolygonAttributeCount != DefaultValues.PolygonAttributeCount)
				{
					writer.WriteNumber(_polygonAttributeCount, value.PolygonAttributeCount);
				}

				Serialize(_alphaMode, value.AlphaMode, DefaultValues.AlphaMode);
				WriteBool(_doubleSided, value.DoubleSided);
				WriteBool(_useTexture, value.UseTexture);
				WriteBool(_anisotropicFiltering, value.AnisotropicFiltering);
				WriteBool(_clampU, value.ClampU);
				WriteBool(_clampV, value.ClampV);
				WriteBool(_mirrorU, value.MirrorU);
				WriteBool(_mirrorV, value.MirrorV);
				WriteBool(_environmentMapping, value.EnvironmentMapping);
				WriteBool(_ignoreLighting, value.IgnoreLighting);
				WriteBool(_ignoreAmbient, value.IgnoreAmbient);
				WriteBool(_ignoreSpecular, value.IgnoreSpecular);
				WriteBool(_flatShading, value.FlatShading);
				WriteBool(_forceIncludeTextureCoordinates, value.ForceIncludeTextureCoordinates);
				WriteBool(_ginjaUseVertexColorForDiffuse, value.GinjaUseVertexColorForDiffuse);
				WriteBool(_ginjaUseVertexColorForAmbient, value.GinjaUseVertexColorForAmbient);
				Serialize(_ginjaTevStageParameter, value.GinjaTevStageParameter, DefaultValues.GinjaTevStageParameter);
				Serialize(_ginjaTexGenParameter, value.GinjaTexGenParameter, DefaultValues.GinjaTexGenParameter);
			}
		}

		/// <summary>
		/// Default material values.
		/// </summary>
		public static readonly WeightedMaterial DefaultValues = new()
		{
			Diffuse = Color.ColorWhite,
			Specular = Color.ColorWhite,
			SpecularExponent = 11,
			Ambient = Color.ColorWhite,
			MipmapDistanceMultiplier = 1,
			SourceBlendMode = BlendMode.SrcAlpha,
			DestinationBlendMode = BlendMode.SrcAlphaInverted,
			TextureFilterMode = FilterMode.Bilinear,
			UseTexture = true,

			GinjaTevStageParameter = GinjaTevStageParameter.DefaultValues,
			GinjaTexGenParameter = GinjaTexGenParameter.DefaultValues,
			GinjaUseVertexColorForDiffuse = true
		};

		#region Storage properties

		/// <summary>
		/// The diffuse color.
		/// </summary>
		public Color Diffuse { readonly get; set; }

		/// <summary>
		/// The specular color.
		/// </summary>
		public Color Specular { readonly get; set; }

		/// <summary>
		/// The specular exponent.
		/// </summary>
		public float SpecularExponent { readonly get; set; }

		/// <summary>
		/// The Ambient color.
		/// </summary>
		public Color Ambient { readonly get; set; }

		/// <summary>
		/// Texture Index.
		/// </summary>
		public uint TextureIndex { readonly get; set; }

		/// <summary>
		/// Texture filtering mode.
		/// </summary>
		public FilterMode TextureFilterMode { readonly get; set; }

		/// <summary>
		/// Mipmap distance multiplier.
		/// </summary>
		public float MipmapDistanceMultiplier { readonly get; set; }

		/// <summary>
		/// Source blend mode.
		/// </summary>
		public BlendMode SourceBlendMode { readonly get; set; }

		/// <summary>
		/// Destination blend mode.
		/// </summary>
		public BlendMode DestinationBlendMode { readonly get; set; }

		/// <summary>
		/// Additional Material attributes.
		/// </summary>
		public WeightedMaterialAttributes Attributes { readonly get; set; }

		/// <summary>
		/// Texture coordinate precision level. Every level higher allows for double the previous precision, but also reduces range by half.
		/// <br/> Supported:
		/// <br/> - Basic: 0
		/// <br/> - Chunk: 0 or 2
		/// <br/> - Gamecube: 0-7
		/// <br/>
		/// <br/> When converting, the lowest supported precision is used.
		/// </summary>
		public byte TexcoordPrecisionLevel { get; set; }

		/// <summary>
		/// Number of polygon attributes (ranges from 0 to 3)
		/// </summary>
		public byte PolygonAttributeCount
		{
			get;
			set
			{
				if(value is < 0 or > 3)
				{
					throw new ArgumentOutOfRangeException(nameof(value), "Value out of range. Must be between 0 and 3.");
				}

				field = value;
			}
		}

		/// <summary>
		/// Whether texture coordinates are actually used by the material
		/// </summary>
		public readonly bool UsesTextureCoordinates => UseTexture && !EnvironmentMapping;

		/// <summary>
		/// Wether texture coordinates are (to be) included in the mesh data
		/// </summary>
		public readonly bool IncludeTextureCoordinates => UsesTextureCoordinates || ForceIncludeTextureCoordinates;

		#endregion

		#region Attribute Properties

		/// <summary>
		/// Disable alpha testing
		/// <br/> Wrapper around flag in <see cref="Attributes"/>.
		/// </summary>
		public AlphaMode AlphaMode
		{
			readonly get => (AlphaMode)(Attributes & WeightedMaterialAttributes.AlphaMode);
			set => Attributes = (Attributes & ~WeightedMaterialAttributes.AlphaMode) | (WeightedMaterialAttributes)value;
		}

		/// <summary>
		/// Disables backface culling.
		/// <br/> Wrapper around flag in <see cref="Attributes"/>.
		/// </summary>
		public bool DoubleSided
		{
			readonly get => HasAttributes(WeightedMaterialAttributes.DoubleSided);
			set => SetAttributes(WeightedMaterialAttributes.DoubleSided, value);
		}

		/// <summary>
		/// Whether textures should be rendered.
		/// <br/> Wrapper around flag in <see cref="Attributes"/>.
		/// </summary>
		public bool UseTexture
		{
			readonly get => HasAttributes(WeightedMaterialAttributes.UseTexture);
			set => SetAttributes(WeightedMaterialAttributes.UseTexture, value);
		}

		/// <summary>
		/// Enables anisotropic filtering.
		/// <br/> Wrapper around flag in <see cref="Attributes"/>.
		/// </summary>
		public bool AnisotropicFiltering
		{
			readonly get => HasAttributes(WeightedMaterialAttributes.AnisotropicFiltering);
			set => SetAttributes(WeightedMaterialAttributes.AnisotropicFiltering, value);
		}

		/// <summary>
		/// Clamps texture corrdinates along the horizontal axis between -1 and 1.
		/// <br/> Wrapper around flag in <see cref="Attributes"/>.
		/// </summary>
		public bool ClampU
		{
			readonly get => HasAttributes(WeightedMaterialAttributes.ClampU);
			set => SetAttributes(WeightedMaterialAttributes.ClampU, value);
		}

		/// <summary>
		/// Clamps texture corrdinates along the vertical axis between -1 and 1.
		/// <br/> Wrapper around flag in <see cref="Attributes"/>.
		/// </summary>
		public bool ClampV
		{
			readonly get => HasAttributes(WeightedMaterialAttributes.ClampV);
			set => SetAttributes(WeightedMaterialAttributes.ClampV, value);
		}

		/// <summary>
		/// Mirrors texture coordinates along the horizontal axis every other full unit.
		/// <br/> Wrapper around flag in <see cref="Attributes"/>.
		/// </summary>
		public bool MirrorU
		{
			readonly get => HasAttributes(WeightedMaterialAttributes.MirrorU);
			set => SetAttributes(WeightedMaterialAttributes.MirrorU, value);
		}

		/// <summary>
		/// Mirrors texture coordinates along the vertical axis every other full unit.
		/// <br/> Wrapper around flag in <see cref="Attributes"/>.
		/// </summary>
		public bool MirrorV
		{
			readonly get => HasAttributes(WeightedMaterialAttributes.MirrorV);
			set => SetAttributes(WeightedMaterialAttributes.MirrorV, value);
		}

		/// <summary>
		/// Whether to use normal mapping for textures.
		/// <br/> Wrapper around flag in <see cref="Attributes"/>.
		/// </summary>
		public bool EnvironmentMapping
		{
			readonly get => HasAttributes(WeightedMaterialAttributes.EnvironmentMapping);
			set => SetAttributes(WeightedMaterialAttributes.EnvironmentMapping, value);
		}

		/// <summary>
		/// Ignores lighting as a whole.
		/// <br/> Wrapper around flag in <see cref="Attributes"/>.
		/// </summary>
		public bool IgnoreLighting
		{
			readonly get => HasAttributes(WeightedMaterialAttributes.IgnoreLighting);
			set => SetAttributes(WeightedMaterialAttributes.IgnoreLighting, value);
		}

		/// <summary>
		/// Ignores ambient lighting.
		/// <br/> Wrapper around flag in <see cref="Attributes"/>.
		/// </summary>
		public bool IgnoreAmbient
		{
			readonly get => HasAttributes(WeightedMaterialAttributes.IgnoreAmbient);
			set => SetAttributes(WeightedMaterialAttributes.IgnoreAmbient, value);
		}

		/// <summary>
		/// Ignores specular lighting.
		/// <br/> Wrapper around flag in <see cref="Attributes"/>.
		/// </summary>
		public bool IgnoreSpecular
		{
			readonly get => HasAttributes(WeightedMaterialAttributes.IgnoreSpecular);
			set => SetAttributes(WeightedMaterialAttributes.IgnoreSpecular, value);
		}

		/// <summary>
		/// Ignores interpolated normals and instead renders every polygon flat.
		/// <br/> Wrapper around flag in <see cref="Attributes"/>.
		/// </summary>
		public bool FlatShading
		{
			readonly get => HasAttributes(WeightedMaterialAttributes.FlatShading);
			set => SetAttributes(WeightedMaterialAttributes.FlatShading, value);
		}

		/// <summary>
		/// Force-includes texture coordinates into the export
		/// </summary>
		public bool ForceIncludeTextureCoordinates
		{
			readonly get => HasAttributes(WeightedMaterialAttributes.ForceIncludeTextureCoordinates);
			set => SetAttributes(WeightedMaterialAttributes.ForceIncludeTextureCoordinates, value);
		}

		#endregion

		#region Gamecube Properties

		/// <summary>
		/// Use vertex colors for diffuse color, instead of <see cref="Diffuse"/>
		/// </summary>
		public bool GinjaUseVertexColorForDiffuse { readonly get; set; }

		/// <summary>
		/// Use vertex colors for ambient color, instead of <see cref="Ambient"/>
		/// </summary>
		public bool GinjaUseVertexColorForAmbient { readonly get; set; }

		/// <summary>
		/// Ginja tev stage parameter container
		/// </summary>
		public GinjaTevStageParameter GinjaTevStageParameter { readonly get; set; }

		/// <summary>
		/// Ginja tex gen parameter container
		/// </summary>
		public GinjaTexGenParameter GinjaTexGenParameter { readonly get; set; }

		#endregion

		/// <summary>
		/// Empty default constructor.
		/// </summary>
		public WeightedMaterial() : this(DefaultValues) { }

		/// <summary>
		/// Creates a new weighted material from a template.
		/// </summary>
		/// <param name="template">The template to use.</param>
		public WeightedMaterial(WeightedMaterial template)
		{
			Diffuse = template.Diffuse;
			Specular = template.Specular;
			SpecularExponent = template.SpecularExponent;
			Ambient = template.Ambient;
			TextureIndex = template.TextureIndex;
			TextureFilterMode = template.TextureFilterMode;
			MipmapDistanceMultiplier = template.MipmapDistanceMultiplier;
			SourceBlendMode = template.SourceBlendMode;
			DestinationBlendMode = template.DestinationBlendMode;
			Attributes = template.Attributes;

			GinjaTevStageParameter = template.GinjaTevStageParameter;
			GinjaTexGenParameter = template.GinjaTexGenParameter;
			GinjaUseVertexColorForDiffuse = template.GinjaUseVertexColorForDiffuse;
			GinjaUseVertexColorForAmbient = template.GinjaUseVertexColorForAmbient;
		}


		/// <summary>
		/// Set material attributes.
		/// </summary>
		/// <param name="attrib">The attributes to set.</param>
		/// <param name="state">New state for the attributes.</param>
		public void SetAttributes(WeightedMaterialAttributes attrib, bool state)
		{
			if(state)
			{
				Attributes |= attrib;
			}
			else
			{
				Attributes &= ~attrib;
			}
		}

		/// <summary>
		/// Checks if materials attributes are set.
		/// </summary>
		/// <param name="attrib">The attributes to check.</param>
		/// <returns>Whether all specified attributes are set.</returns>
		public readonly bool HasAttributes(WeightedMaterialAttributes attrib)
		{
			return Attributes.HasFlag(attrib);
		}


		readonly bool IEquatable<WeightedMaterial>.Equals(WeightedMaterial other)
		{
			return Equals(other);
		}

		/// <inheritdoc/>
		public override readonly bool Equals(object? obj)
		{
			return obj is WeightedMaterial material &&
				   Diffuse.Equals(material.Diffuse) &&
				   Specular.Equals(material.Specular) &&
				   SpecularExponent == material.SpecularExponent &&
				   Ambient.Equals(material.Ambient) &&
				   TextureIndex == material.TextureIndex &&
				   TextureFilterMode == material.TextureFilterMode &&
				   MipmapDistanceMultiplier == material.MipmapDistanceMultiplier &&
				   SourceBlendMode == material.SourceBlendMode &&
				   DestinationBlendMode == material.DestinationBlendMode &&
				   Attributes == material.Attributes &&
				   TexcoordPrecisionLevel == material.TexcoordPrecisionLevel &&
				   PolygonAttributeCount == material.PolygonAttributeCount &&
				   GinjaUseVertexColorForDiffuse == material.GinjaUseVertexColorForDiffuse &&
				   GinjaUseVertexColorForAmbient == material.GinjaUseVertexColorForAmbient &&
				   GinjaTevStageParameter.Data == material.GinjaTevStageParameter.Data &&
				   GinjaTexGenParameter.Data == material.GinjaTexGenParameter.Data;
		}

		/// <inheritdoc/>
		public override readonly int GetHashCode()
		{
			HashCode hash = new();
			hash.Add(Diffuse);
			hash.Add(Specular);
			hash.Add(SpecularExponent);
			hash.Add(Ambient);
			hash.Add(TextureIndex);
			hash.Add(TextureFilterMode);
			hash.Add(MipmapDistanceMultiplier);
			hash.Add(SourceBlendMode);
			hash.Add(DestinationBlendMode);
			hash.Add(Attributes);
			hash.Add(TexcoordPrecisionLevel);
			hash.Add(PolygonAttributeCount);
			hash.Add(AlphaMode);
			hash.Add(DoubleSided);
			hash.Add(UseTexture);
			hash.Add(AnisotropicFiltering);
			hash.Add(ClampU);
			hash.Add(ClampV);
			hash.Add(MirrorU);
			hash.Add(MirrorV);
			hash.Add(EnvironmentMapping);
			hash.Add(IgnoreLighting);
			hash.Add(IgnoreAmbient);
			hash.Add(IgnoreSpecular);
			hash.Add(FlatShading);
			hash.Add(GinjaUseVertexColorForDiffuse);
			hash.Add(GinjaUseVertexColorForAmbient);
			hash.Add(GinjaTevStageParameter);
			hash.Add(GinjaTexGenParameter);
			return hash.ToHashCode();
		}



		/// <summary>
		/// Compares two materials for equality.
		/// </summary>
		/// <param name="l">Lefthand materials.</param>
		/// <param name="r">Righthand materials.</param>
		/// <returns>Whether the two materials are equal.</returns>
		public static bool operator ==(WeightedMaterial l, WeightedMaterial r)
		{
			return l.Equals(r);
		}

		/// <summary>
		/// Compares two materials for inequality.
		/// </summary>
		/// <param name="l">Lefthand materials.</param>
		/// <param name="r">Righthand materials.</param>
		/// <returns>Whether the two materials are inequal.</returns>
		public static bool operator !=(WeightedMaterial l, WeightedMaterial r)
		{
			return !l.Equals(r);
		}
	}
}
